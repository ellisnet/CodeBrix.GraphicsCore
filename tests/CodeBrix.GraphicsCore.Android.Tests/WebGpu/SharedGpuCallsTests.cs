using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using CodeBrix.GraphicsCore.Android.Tests.WebGpuBindings;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>Where the WebGPU operations go: to the engine's function of the same name, some of them through <see cref="SharedGpuCalls" />.</summary>
public unsafe class SharedGpuCallsTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly MethodInfo[] Shared = typeof(SharedGpuCalls).GetMethods(Declared);

    [Fact]
    public void shared_calls_can_be_overridden_and_pass_everything_on()
    {
        //Assert
        Shared.Should().NotBeEmpty();
        Shared.Should().OnlyContain(method => method.IsVirtual && !method.IsFinal);
        foreach (MethodInfo method in Shared)
        {
            MethodInfo function = BindingComparer.Functions[method.Name];
            method.ReturnType.Should().Be(function.ReturnType);
            method.GetParameters().Select(parameter => parameter.ParameterType).Should().Equal(function.GetParameters().Select(parameter => parameter.ParameterType));
            Callees(method).Should().Contain(function);
        }
    }

    [Fact]
    public void no_operation_goes_around_the_shared_calls()
    {
        //Arrange
        HashSet<string> shared = Shared.Select(method => method.Name).ToHashSet();
        Type[] library = typeof(AndroidWebGpu).Assembly.GetTypes()
            .Where(type => type == typeof(AndroidWebGpu) || type.DeclaringType == typeof(AndroidWebGpu)).ToArray();

        //Act
        string[] around = library.SelectMany(type => type.GetMethods(Declared))
            .SelectMany(method => Callees(method).Where(callee => callee.DeclaringType == typeof(Engine.WebGpu) && shared.Contains(callee.Name)).Select(callee => method.Name + " calls " + callee.Name)).ToArray();

        //Assert
        around.Should().BeEmpty();
    }

    [Fact]
    public void every_operation_written_by_the_script_calls_the_engines_function_of_its_name()
    {
        //Arrange
        Dictionary<string, MethodInfo> overrides = typeof(AndroidWebGpu).GetMethods(Declared).Where(method => method.IsVirtual).ToDictionary(method => method.Name);
        HashSet<string> byHand = new HashSet<string>
        {
            // Carried out by another function of the engine, or without it. Everything else calls the one of its name.
            "CodebrixGetApiVersion", "CodebrixGetProcStatus", "DeviceCreateShaderModuleSpirV", "AdapterHasFeature", "DeviceHasFeature", "SupportedFeaturesFreeMembers",
        };

        //Act
        string[] wrong = BindingComparer.Operations.Select(operation => overrides[operation.Name])
            .Where(method => method.GetCustomAttribute<NotOnAndroidAttribute>() == null && !byHand.Contains(method.Name))
            .Where(method => !Callees(method).Any(callee => callee.Name == method.Name && (callee.DeclaringType == typeof(Engine.WebGpu) || callee.DeclaringType == typeof(SharedGpuCalls))))
            .Select(method => method.Name).ToArray();

        //Assert
        wrong.Should().BeEmpty();
    }

    [Theory]
    [InlineData("0001-wgpu-core-one,0031-wgpu-native-zero-sizes")]
    [InlineData("0032-wgpu-hal-vulkan-color-target-input-attachment,0042-wgpu-native-late-bundle-finish")]
    [InlineData("")]
    public void an_engine_whose_textures_Skia_cannot_use_is_refused(string patches)
    {
        //Arrange
        using Engine.WgpuUtf8String text = new Engine.WgpuUtf8String(patches);
        AndroidWebGpu older = new AndroidWebGpu(new OlderEngine(text));

        //Act
        Action create = () => older.CreateInstance(null);
        Action ensure = AndroidWebGpu.EnsureLoaded;

        //Assert
        create.Should().Throw<WgpuException>().Which.Message.Should().Contain("Update the package CodeBrix.WebGpu.Native.MitLicenseForever");
        ensure.Should().NotThrow();
    }

    private sealed class OlderEngine(Engine.WgpuUtf8String patches) : SharedGpuCalls
    {
        public override void CodebrixGetBuildInfo(Engine.CodebrixBuildInfo* info)
        {
            base.CodebrixGetBuildInfo(info);
            info->Patches = patches.View;
        }
    }

    // The methods a method's instructions call. Looks for the call instructions byte by byte, so it can find something
    // that is no call in other data, but never misses one.
    private static IEnumerable<MethodBase> Callees(MethodInfo method)
    {
        byte[] body = method.GetMethodBody()?.GetILAsByteArray() ?? Array.Empty<byte>();
        for (int index = 0; index + 4 < body.Length; index++)
        {
            if (body[index] != OpCodes.Call.Value && body[index] != OpCodes.Callvirt.Value) continue;
            MethodBase callee = null;
            try
            {
                callee = method.Module.ResolveMethod(BitConverter.ToInt32(body, index + 1));
            }
            catch (ArgumentException)
            {
                // Not a call after all.
            }

            if (callee != null) yield return callee;
        }
    }
}
