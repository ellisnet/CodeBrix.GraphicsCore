using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Surfaces on a WinUI SwapChainPanel, from the engine's own struct and from the one of wgpu-native: both have to do the
/// same. The panel is one that is missing, or a COM object that is no panel.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed unsafe class SwapChainPanelTests : IClassFixture<GpuFixture>
{
    private static readonly List<string> Logged = new List<string>();

    private readonly GpuSession gpu;

    public SwapChainPanelTests(GpuFixture fixture) => gpu = fixture.Session;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void a_missing_panel_is_refused(bool wgpuStruct)
    {
        //Arrange
        RequireGpu();
        PanelSource source = new PanelSource(wgpuStruct, null);

        //Act
        string error = CreateSurface(&source.Chain, out _);

        //Assert
        error.Should().Contain(OperatingSystem.IsWindows() ? "SwapChainPanel is nullptr" : "Unsupported sType (SType::SurfaceDescriptorFromWindowsWinUISwapChainPanel)");
    }

    // Color management is a struct the engine knows and refuses, so its error shows that it saw the whole chain.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void the_rest_of_the_chain_stays(bool panelFirst)
    {
        //Arrange
        RequireGpu();
        PanelSource source = new PanelSource(true, (void*)16);
        SurfaceColorManagement color = default;
        color.Chain.SType = SurfaceColorManagement.StructType;
        ChainedStruct* first = panelFirst ? &source.Chain : &color.Chain;
        ChainedStruct* second = panelFirst ? &color.Chain : &source.Chain;
        first->Next = second;

        //Act
        string error = CreateSurface(first, out ChainedStruct* headAfterwards);

        //Assert
        error.Should().Contain("SurfaceColorManagement unsupported");
        (headAfterwards == first, first->Next == second, second->Next == null).Should().Be((true, true, true), "the caller's chain is his own");
        (source.Chain.SType, source.Panel == (void*)16).Should().Be((SurfaceSourceSwapChainPanel.StructType, true));
    }

    // What an application gets that passes a wrong pointer. The object has to be a COM object: any interface of the panel is one.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void an_object_that_is_no_panel_is_asked_for_its_interface_and_refused(bool wgpuStruct)
    {
        //Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has WinUI.");
        using GpuSession session = GpuSession.CreateForThisPlatform(); // its device may be lost by the error
        Assert.SkipWhen(session.SkipReason != null, session.SkipReason ?? string.Empty);
        using ComObject panel = new ComObject();
        PanelSource source = new PanelSource(wgpuStruct, panel.Pointer);
        SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &source.Chain };
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = session.Device, Format = TextureFormat.BGRA8Unorm, Usage = TextureUsage.RenderAttachment, Width = 64, Height = 64,
            PresentMode = PresentMode.Fifo, AlphaMode = CompositeAlphaMode.Opaque,
        };

        //Act
        Surface surface = WebGpu.InstanceCreateSurface(session.Instance, &descriptor);
        int references = panel.References;
        WebGpu.SurfaceConfigure(surface, &configuration);
        WebGpu.InstanceProcessEvents(session.Instance);

        //Assert
        surface.IsNull.Should().BeFalse();
        references.Should().BeGreaterThan(1, "the surface keeps the panel");
        panel.Asked.Should().Contain(new Guid("63aad0b8-7c24-40ff-85a8-640d944cc325"), "that is ISwapChainPanelNative of WinUI");
        (session.UncapturedErrors.Count + session.DeviceLostCount).Should().BeGreaterThan(0);
        WebGpu.SurfaceRelease(surface);
    }

    private void RequireGpu()
    {
        Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);
        Assert.SkipWhen(NativeBackend.Current.GetType().Name == "AndroidBackend", "Android has no WinUI.");
    }

    // The engine reports the errors of an instance to its log.
    private string CreateSurface(ChainedStruct* chain, out ChainedStruct* chainAfterwards)
    {
        lock (Logged) Logged.Clear();
        SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = chain };
        WebGpu.SetLogCallback(&OnLog, null);
        try
        {
            Surface surface = WebGpu.InstanceCreateSurface(gpu.Instance, &descriptor);
            surface.IsNull.Should().BeFalse("it is a surface in error");
            WebGpu.SurfaceRelease(surface);
        }
        finally
        {
            WebGpu.SetLogCallback(null, null);
        }

        chainAfterwards = descriptor.NextInChain;
        lock (Logged) return string.Join("\n", Logged);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnLog(LogLevel level, StringView message, void* userdata)
    {
        lock (Logged) Logged.Add(WgpuString.ToManaged(message));
    }

    // Both structs have the same layout: a header and a pointer.
    private struct PanelSource
    {
        public ChainedStruct Chain;
        public void* Panel;

        public PanelSource(bool wgpuStruct, void* panel)
        {
            Chain = new ChainedStruct { SType = wgpuStruct ? SurfaceSourceSwapChainPanel.StructType : SurfaceDescriptorFromWindowsWinUISwapChainPanel.StructType };
            Panel = panel;
        }
    }

    /// <summary>A COM object with no interface but IUnknown, which remembers what it was asked for.</summary>
    private sealed class ComObject : IDisposable
    {
        private static readonly List<Guid> AskedFor = new List<Guid>();
        private static int references;

        public ComObject()
        {
            references = 1;
            lock (AskedFor) AskedFor.Clear();
            void** memory = (void**)NativeMemory.Alloc(4, (nuint)sizeof(void*));
            memory[0] = memory + 1; // the object: a pointer to its functions
            memory[1] = (delegate* unmanaged[Stdcall]<void*, Guid*, void**, int>)&QueryInterface;
            memory[2] = (delegate* unmanaged[Stdcall]<void*, uint>)&AddReference;
            memory[3] = (delegate* unmanaged[Stdcall]<void*, uint>)&Release;
            Pointer = memory;
        }

        public void* Pointer { get; }

        public int References => references;

        public Guid[] Asked
        {
            get
            {
                lock (AskedFor) return AskedFor.ToArray();
            }
        }

        // Its memory stays: whoever still has a reference may release it later.
        public void Dispose() => references--;

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
        private static int QueryInterface(void* self, Guid* id, void** result)
        {
            lock (AskedFor) AskedFor.Add(*id);
            *result = null;
            return unchecked((int)0x80004002); // E_NOINTERFACE
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
        private static uint AddReference(void* self) => (uint)System.Threading.Interlocked.Increment(ref references);

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
        private static uint Release(void* self) => (uint)System.Threading.Interlocked.Decrement(ref references);
    }
}
