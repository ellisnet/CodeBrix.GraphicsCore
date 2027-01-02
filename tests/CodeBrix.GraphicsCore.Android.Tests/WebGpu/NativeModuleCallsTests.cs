using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.Tests;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
using Engine = CodeBrix.WebGpu.Native;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>
/// The function table for native modules: which entry is the engine's own function and which is an entry point in C#, and what
/// an entry point does when a call fails. The work of a module is in GpuSharing/NativeModuleTests.cs, and the tests of the
/// table that hold on every platform are the main library's CodebrixProcTableTests and CodebrixHandoffTests.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class NativeModuleCallsTests : IClassFixture<GpuFixture>
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly List<string> Logged = new List<string>();

    private static readonly string[] Symbols = CodebrixProcTable.Symbols.ToArray();

    // Read from the compiled overrides, not from the script that writes the table: all an override may do for a direct entry is
    // to cast and to call the engine's function of its name.
    private static readonly HashSet<string> OnlyCast = typeof(AndroidWebGpu).GetMethods(Declared).Where(method => method.IsVirtual && OnlyCasts(method)).Select(method => "wgpu" + method.Name).ToHashSet();

    private readonly GpuSession gpu;

    public NativeModuleCallsTests(GpuFixture fixture) => gpu = fixture.Session;

    [Fact]
    public void an_entry_is_the_engines_function_only_where_the_override_only_casts()
    {
        //Arrange
        nint* entries = NativeModuleCalls.Entries(CodeBrixWebGpuNative.GetProcTable());

        //Act
        string[] empty = Symbols.Where((_, index) => entries[index] == 0).ToArray();
        string[] direct = Symbols.Where((symbol, index) => entries[index] == EngineFunction(symbol)).ToArray();

        //Assert
        empty.Should().BeEmpty();
        direct.Should().BeEquivalentTo(OnlyCast);
        direct.Should().Contain("wgpuRenderPassEncoderDraw").And.NotContain("wgpuQueueSubmit");
        Enumerable.Range(0, Symbols.Length).Where(index => !direct.Contains(Symbols[index])).Select(index => entries[index]).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void no_entry_is_an_engine_function_that_the_shared_calls_must_see()
    {
        //Arrange
        nint* entries = NativeModuleCalls.Entries(CodeBrixWebGpuNative.GetProcTable());
        string[] shared = typeof(SharedGpuCalls).GetMethods(Declared).Select(method => "wgpu" + method.Name).ToArray();

        //Act
        string[] past = shared.Where(symbol => entries[CodeBrixWebGpuNative.ProcOrdinal(symbol)] == EngineFunction(symbol)).ToArray();

        //Assert
        shared.Should().NotBeEmpty();
        Symbols.Should().Contain(shared);
        past.Should().BeEmpty();
    }

    [Fact]
    public void every_entry_point_calls_the_main_librarys_function_of_its_name_and_lets_no_exception_out()
    {
        //Arrange
        MethodInfo[] points = typeof(NativeModuleCalls).GetMethods(Declared).Where(method => method.GetCustomAttribute<UnmanagedCallersOnlyAttribute>() != null).ToArray();

        //Act
        string[] wrong = points.Where(point => !Calls.Of(point).Any(callee => callee.DeclaringType == typeof(Gpu) && callee.Name == point.Name)).Select(point => point.Name).ToArray();
        string[] open = points.Where(point => !CatchesEverything(point)).Select(point => point.Name).ToArray();
        string[] convention = points.Where(point => !(point.GetCustomAttribute<UnmanagedCallersOnlyAttribute>().CallConvs ?? Type.EmptyTypes).SequenceEqual(new[] { typeof(CallConvCdecl) })).Select(point => point.Name).ToArray();

        //Assert
        points.Select(point => "wgpu" + point.Name).Should().BeEquivalentTo(Symbols.Except(OnlyCast));
        wrong.Should().BeEmpty();
        open.Should().BeEmpty();
        convention.Should().BeEmpty();
    }

    [Fact]
    public void the_address_of_a_function_is_its_entry_in_the_table()
    {
        //Arrange
        nint* entries = NativeModuleCalls.Entries(CodeBrixWebGpuNative.GetProcTable());

        //Act
        string[] different = Symbols.Where((symbol, index) => Address(symbol) != entries[index]).ToArray();
        string[] ofTheEngineOnly = Engine.CodebrixProcTable.Symbols.Except(Symbols).Where(symbol => Address(symbol) != 0).ToArray();

        //Assert
        different.Should().BeEmpty();
        ofTheEngineOnly.Should().BeEmpty();
        ((nint)Gpu.GetProcAddress(WgpuString.Null)).Should().Be(0);
        ((nint)CodeBrixWebGpuNative.GetProcTable()->GetProcAddress(WgpuString.Null)).Should().Be(0);
    }

    [Fact]
    public void the_entries_answer_for_the_main_librarys_contract()
    {
        //Arrange
        CodebrixProcTable* table = CodeBrixWebGpuNative.GetProcTable();
        CodebrixBuildInfo info = default;
        SupportedInstanceFeatures features = default;

        //Act
        table->CodebrixGetBuildInfo(&info);
        table->GetInstanceFeatures(&features);
        CodebrixProcStatus[] states = Symbols.Select((_, ordinal) => CodeBrixWebGpuNative.GetProcTable()->CodebrixGetProcStatus((uint)ordinal)).ToArray();

        //Assert
        table->CodebrixGetApiVersion().Should().Be(CodeBrixWebGpuNative.ExpectedApiVersion);
        info.ApiVersion.Should().Be(CodeBrixWebGpuNative.ExpectedApiVersion);
        states.Should().Equal(Symbols.Select(CodeBrixWebGpuNative.GetProcStatus));
        table->CodebrixGetProcStatus((uint)Symbols.Length).Should().Be(CodebrixProcStatus.Unknown);
        table->HasInstanceFeature(InstanceFeatureName.ShaderSourceSPIRV).Should().Be(0u);
        new ReadOnlySpan<InstanceFeatureName>(features.Features, (int)features.FeatureCount).ToArray().Should().NotContain(InstanceFeatureName.ShaderSourceSPIRV);
    }

    [Fact]
    public void operations_that_are_not_supported_are_logged_and_return_a_failure()
    {
        //Arrange
        RequireGpu();
        CodebrixProcTable* table = CodeBrixWebGpuNative.GetProcTable();
        InstanceLimits limits = new InstanceLimits { TimedWaitAnyMaxCount = 1 };
        InstanceDescriptor timed = new InstanceDescriptor { RequiredLimits = &limits };
        byte* memory = stackalloc byte[256];
        BufferHostMappedPointer host = new BufferHostMappedPointer { Pointer = memory };
        host.Chain.SType = BufferHostMappedPointer.StructType;
        BufferDescriptor overMemory = new BufferDescriptor { NextInChain = &host.Chain, Usage = BufferUsage.CopySrc, Size = 256 };
        nint timedAddress = (nint)(&timed);
        nint overMemoryAddress = (nint)(&overMemory);
        ulong lost = 1;
        WaitStatus wait = WaitStatus.Success;
        Instance instance = default;
        Buffer buffer = default;

        //Act
        string[] logged = Log(table, () =>
        {
            CodebrixProcTable* t = CodeBrixWebGpuNative.GetProcTable();
            lost = t->DeviceGetLostFuture(gpu.Device).Id;
            wait = t->InstanceWaitAny(gpu.Instance, 0, null, 0);
            t->ExternalTextureAddRef(ExternalTexture.Null);
            t->ExternalTextureRelease(ExternalTexture.Null);
            t->ExternalTextureSetLabel(ExternalTexture.Null, WgpuString.Null);
        });
        string[] notWithThese = Log(table, () =>
        {
            CodebrixProcTable* t = CodeBrixWebGpuNative.GetProcTable();
            instance = t->CreateInstance((InstanceDescriptor*)timedAddress);
            buffer = t->DeviceCreateBuffer(gpu.Device, (BufferDescriptor*)overMemoryAddress);
        });

        //Assert
        lost.Should().Be(0ul);
        wait.Should().Be(WaitStatus.Error);
        instance.IsNull.Should().BeTrue();
        buffer.IsNull.Should().BeTrue();
        logged.Should().HaveCount(5).And.OnlyContain(line => line.Contains("is not supported on Android"));
        logged.Select(line => Symbols.Single(symbol => line.Contains(" " + symbol + " "))).Should()
            .Equal("wgpuDeviceGetLostFuture", "wgpuInstanceWaitAny", "wgpuExternalTextureAddRef", "wgpuExternalTextureRelease", "wgpuExternalTextureSetLabel");
        notWithThese.Should().HaveCount(2);
        notWithThese[0].Should().Contain("wgpuCreateInstance").And.Contain("timed waits");
        notWithThese[1].Should().Contain("wgpuDeviceCreateBuffer").And.Contain("BufferHostMappedPointer");
    }

    // The first page of memory belongs to nobody, and .NET answers a read there with an exception, but only when C# reads. The
    // library reads the submission index itself only for a device on Vulkan. For any other (Direct3D 12 on Windows, Metal on
    // macOS) the address goes to the engine, where the read would end the process, so that call is not made there.
    [Fact]
    public void a_failed_call_also_says_so_where_the_caller_looks()
    {
        //Arrange
        RequireGpu();
        bool readsTheIndex = GpuSession.ExpectedBackendType == BackendType.Vulkan;
        CodebrixPollResult result = CodebrixPollResult.WaitSucceeded;
        Status status = Status.Success;
        Request request = default;
        nint requestAddress = (nint)(&request);
        nint resultAddress = (nint)(&result);

        //Act
        string[] logged = Log(CodeBrixWebGpuNative.GetProcTable(), () =>
        {
            CodebrixProcTable* t = CodeBrixWebGpuNative.GetProcTable();
            if (readsTheIndex) status = t->CodebrixDevicePoll(gpu.Device, 1, 0, (ulong*)8, (CodebrixPollResult*)resultAddress);
            DeviceDescriptor nothing = new DeviceDescriptor { RequiredFeatureCount = 1, RequiredFeatures = null };
            t->AdapterRequestDevice(gpu.Adapter, &nothing, new RequestDeviceCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnDevice, Userdata1 = (void*)requestAddress, Userdata2 = (void*)7 });
            t->AdapterGetFeatures(gpu.Adapter, null);
            t->DeviceGetFeatures(gpu.Device, null);
        });

        //Assert
        if (readsTheIndex)
        {
            status.Should().Be(Status.Error);
            result.Should().Be(CodebrixPollResult.Error);
            logged.Should().Contain(line => line.Contains("wgpuCodebrixDevicePoll"));
        }

        (request.Calls, request.Status, request.Second).Should().Be((1, RequestDeviceStatus.Error, (nint)7));
        logged.Should().Contain(line => line.Contains("wgpuAdapterRequestDevice"))
            .And.Contain(line => line.Contains("wgpuAdapterGetFeatures")).And.Contain(line => line.Contains("wgpuDeviceGetFeatures"));
    }

    // The callbacks of the device go to the functions the module gave, with what the module gave, once each.
    [Fact]
    public void a_device_of_the_module_calls_the_callbacks_it_was_made_with()
    {
        //Arrange
        RequireGpu();
        CodebrixProcTable* table = CodeBrixWebGpuNative.GetProcTable();
        Request request = default;
        Request loss = default;
        int errors = 0;
        DeviceDescriptor descriptor = default;
        descriptor.DeviceLostCallbackInfo = new DeviceLostCallbackInfo { Mode = CallbackMode.AllowSpontaneous, Callback = &OnLost, Userdata1 = &loss, Userdata2 = (void*)9 };
        descriptor.UncapturedErrorCallbackInfo = new UncapturedErrorCallbackInfo { Callback = &OnError, Userdata1 = &errors };
        BufferDescriptor invalid = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.MapWrite, Size = 16 };
        int done = 0;

        //Act
        table->AdapterRequestDevice(gpu.Adapter, &descriptor, new RequestDeviceCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnDevice, Userdata1 = &request });
        for (int attempt = 0; attempt < 1000 && request.Calls == 0; attempt++) table->InstanceProcessEvents(gpu.Instance);
        GC.Collect();
        Device device = request.Device;
        Queue queue = table->DeviceGetQueue(device);
        table->BufferRelease(table->DeviceCreateBuffer(device, &invalid));
        table->QueueSubmit(queue, 0, null);
        table->QueueOnSubmittedWorkDone(queue, new QueueWorkDoneCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnDone, Userdata1 = &done });
        for (int attempt = 0; attempt < 1000 && Volatile.Read(ref done) == 0; attempt++) table->DevicePoll(device, 1, null);
        table->DeviceDestroy(device);
        for (int attempt = 0; attempt < 1000 && loss.Calls == 0; attempt++) table->DevicePoll(device, 0, null);
        table->QueueRelease(queue);
        table->DeviceRelease(device);

        //Assert
        (request.Calls, request.Status).Should().Be((1, RequestDeviceStatus.Success));
        errors.Should().Be(1);
        done.Should().Be(1);
        (loss.Calls, loss.Reason, loss.Second).Should().Be((1, DeviceLostReason.Destroyed, (nint)9));
    }

    private static nint EngineFunction(string symbol) => ((nint*)((byte*)Engine.CodeBrixWebGpuNative.GetProcTable() + Engine.CodebrixProcTable.HeaderSize))[Engine.CodeBrixWebGpuNative.ProcOrdinal(symbol)];

    private static nint Address(string symbol)
    {
        using WgpuUtf8String name = new WgpuUtf8String(symbol);
        return (nint)Gpu.GetProcAddress(name.View);
    }

    private static bool OnlyCasts(MethodInfo method)
    {
        MethodBase[] callees = Calls.Of(method).Where(callee => callee.DeclaringType != typeof(Unsafe)).ToArray();
        return callees.Length == 1 && !Calls.Decides(method) && callees[0].DeclaringType == typeof(Engine.WebGpu) && callees[0].Name == method.Name;
    }

    // Everything but the return behind it is in one try block, whose handler takes every exception.
    private static bool CatchesEverything(MethodInfo method)
    {
        MethodBody body = method.GetMethodBody();
        ExceptionHandlingClause[] clauses = body.ExceptionHandlingClauses.ToArray();
        return clauses.Length == 1 && clauses[0].Flags == ExceptionHandlingClauseOptions.Clause && clauses[0].CatchType == typeof(Exception)
            && clauses[0].TryOffset <= 1 && body.GetILAsByteArray().Length - (clauses[0].HandlerOffset + clauses[0].HandlerLength) <= 3;
    }

    private static string[] Log(CodebrixProcTable* table, Action action)
    {
        lock (Logged) Logged.Clear();
        int mark = 0;
        table->SetLogLevel(LogLevel.Error);
        table->SetLogCallback(&OnLog, &mark);
        try
        {
            action();
        }
        finally
        {
            table->SetLogCallback(null, null);
            table->SetLogLevel(LogLevel.Warn);
        }

        mark.Should().BeGreaterThan(0, "the callback gets the pointer it was given with");
        lock (Logged) return Logged.ToArray();
    }

    private void RequireGpu() => Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnLog(LogLevel level, StringView message, void* mark)
    {
        Interlocked.Increment(ref *(int*)mark);
        lock (Logged) Logged.Add(WgpuString.ToManaged(message));
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDevice(RequestDeviceStatus status, Device device, StringView message, void* request, void* second)
    {
        Request* target = (Request*)request;
        target->Calls++;
        target->Status = status;
        target->Device = device;
        target->Second = (nint)second;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnLost(Device* device, DeviceLostReason reason, StringView message, void* request, void* second)
    {
        Request* target = (Request*)request;
        target->Calls++;
        target->Reason = reason;
        target->Second = (nint)second;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnError(Device* device, ErrorType type, StringView message, void* count, void* unused) => Interlocked.Increment(ref *(int*)count);

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDone(QueueWorkDoneStatus status, StringView message, void* done, void* unused) => Volatile.Write(ref *(int*)done, status == QueueWorkDoneStatus.Success ? 1 : -1);

    private struct Request
    {
        public int Calls;
        public RequestDeviceStatus Status;
        public DeviceLostReason Reason;
        public Device Device;
        public nint Second;
    }
}
