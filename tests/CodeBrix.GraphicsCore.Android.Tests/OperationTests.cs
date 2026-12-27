using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>Every operation of the main library is implemented or on the list of those that are not supported on Android.</summary>
public class OperationTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly object[] Libraries = new object[] { new AndroidSkiaApi(), new AndroidHarfBuzzApi(), new AndroidSkottieApi(), new AndroidSceneGraphApi(), new AndroidResourcesApi(), new AndroidWebGpu(new DeviceSharing()) };

    public static TheoryData<string> ApiNames() => new TheoryData<string>(Libraries.Select(library => library.GetType().Name));

    private static object LibraryOf(string api) => Libraries.Single(library => library.GetType().Name == api);

    private static MethodInfo[] OperationsOf(string api) => LibraryOf(api).GetType().BaseType.GetMethods(Declared).Where(method => method.IsVirtual).ToArray();

    private static Dictionary<string, MethodInfo> OverridesOf(string api) =>
        LibraryOf(api).GetType().GetMethods(Declared).Where(method => method.IsVirtual).ToDictionary(method => method.Name);

    [Theory]
    [MemberData(nameof(ApiNames))]
    public void every_operation_is_implemented_or_marked_as_not_supported(string api)
    {
        //Arrange
        MethodInfo[] operations = OperationsOf(api);
        Dictionary<string, MethodInfo> overrides = OverridesOf(api);

        //Act
        string[] missing = operations.Select(operation => operation.Name).Where(name => !overrides.ContainsKey(name)).ToArray();
        int notSupported = overrides.Values.Count(method => method.GetCustomAttribute<NotOnAndroidAttribute>() != null);

        //Assert
        TestContext.Current.SendDiagnosticMessage(
            "{0}: {1} operations, {2} implemented, {3} not supported, {4} to do", api, operations.Length, overrides.Count - notSupported, notSupported, missing.Length);
        operations.Should().NotBeEmpty();
        missing.Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(ApiNames))]
    public void an_operation_that_is_not_supported_says_so_by_its_name(string api)
    {
        //Arrange
        IEnumerable<MethodInfo> marked = OverridesOf(api).Values.Where(method => method.GetCustomAttribute<NotOnAndroidAttribute>() != null);

        //Act
        string[] wrong = marked.Where(method => MessageOf(method, LibraryOf(api))?.Contains("operation " + method.Name + " is not supported on Android") != true)
            .Select(method => method.Name).ToArray();

        //Assert
        wrong.Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(ApiNames))]
    public void an_operation_marked_as_never_called_is_not_called_by_the_main_library(string api)
    {
        //Arrange
        HashSet<string> called = Called.Value;

        //Act
        string[] wrong = OverridesOf(api).Values.Where(method => method.GetCustomAttribute<NotOnAndroidAttribute>()?.Reason == NotOnAndroid.NeverCalled)
            .Select(method => method.Name).Where(called.Contains).ToArray();

        //Assert
        wrong.Should().BeEmpty();
    }

    private static string MessageOf(MethodInfo method, object library)
    {
        try
        {
            method.Invoke(library, method.GetParameters().Select(parameter => parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null).ToArray());
            return null;
        }
        catch (TargetInvocationException exception) when (exception.InnerException is PlatformNotSupportedException inner)
        {
            return inner.Message;
        }
    }

    // The names of the operations that code of the main library calls, read from its instructions.
    private static readonly Lazy<HashSet<string>> Called = new Lazy<HashSet<string>>(() =>
    {
        Dictionary<short, OpCode> codes = typeof(OpCodes).GetFields().Select(field => (OpCode)field.GetValue(null)).ToDictionary(code => code.Value);
        Type[] apis = Libraries.Select(library => typeof(NativeBackend).Assembly.GetTypes().Single(type => type.Name == library.GetType().Name["Android".Length..])).ToArray();
        HashSet<string> called = new HashSet<string>();
        foreach (Type type in typeof(NativeBackend).Assembly.GetTypes().Except(apis))
        {
            foreach (MethodBase method in type.GetMethods(Declared).Concat<MethodBase>(type.GetConstructors(Declared)))
            {
                byte[] body = method.GetMethodBody()?.GetILAsByteArray() ?? Array.Empty<byte>();
                for (int i = 0; i < body.Length;)
                {
                    short value = body[i++];
                    if (value == 0xFE) value = unchecked((short)(0xFE00 | body[i++]));
                    OpCode code = codes[value];
                    if (code.OperandType == OperandType.InlineMethod)
                    {
                        MethodBase callee = method.Module.ResolveMethod(
                            BitConverter.ToInt32(body, i), type.IsGenericType ? type.GetGenericArguments() : null, method.IsGenericMethod ? method.GetGenericArguments() : null);
                        if (apis.Contains(callee.DeclaringType)) called.Add(callee.Name);
                    }

                    i += code.OperandType switch
                    {
                        OperandType.InlineNone => 0,
                        OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                        OperandType.InlineVar => 2,
                        OperandType.InlineI8 or OperandType.InlineR => 8,
                        OperandType.InlineSwitch => 4 + (4 * BitConverter.ToInt32(body, i)),
                        _ => 4,
                    };
                }
            }
        }

        return called;
    });
}
