using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using CodeBrix.GraphicsCore.Desktop;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

public class NativeBackendTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // Each class of operations has a method on NativeBackend that creates it, so a new one is covered without a change here.
    private static IEnumerable<MethodInfo> CreateMethods =>
        typeof(NativeBackend).GetMethods(Declared).Where(method => method.IsAbstract && method.ReturnType.IsAbstract);

    public static TheoryData<string> CreateMethodNames() => new TheoryData<string>(CreateMethods.Select(method => method.Name));

    private static MethodInfo[] OperationsOf(string createMethod) =>
        CreateMethods.Single(method => method.Name == createMethod).ReturnType.GetMethods(Declared).Where(method => method.IsVirtual).ToArray();

    private static Type DesktopTypeOf(string createMethod) =>
        CreateMethods.Single(method => method.Name == createMethod).Invoke(NativeBackend.Current, null).GetType();

    [Fact]
    public void Current_is_the_desktop_backend()
        => NativeBackend.Current.Should().BeOfType<DesktopBackend>();

    [Theory]
    [MemberData(nameof(CreateMethodNames))]
    public void every_operation_is_overridden_by_the_desktop_library(string createMethod)
    {
        //Arrange
        MethodInfo[] operations = OperationsOf(createMethod);

        //Act
        HashSet<MethodInfo> overridden = DesktopTypeOf(createMethod).GetMethods(Declared).Select(method => method.GetBaseDefinition()).ToHashSet();

        //Assert
        operations.Should().NotBeEmpty();
        operations.Where(operation => !overridden.Contains(operation)).Select(operation => operation.Name).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(CreateMethodNames))]
    public void every_import_of_the_desktop_library_is_exported_by_the_native_library(string createMethod)
    {
        //Arrange
        LibraryImportAttribute[] imports = DesktopTypeOf(createMethod).GetNestedType("Native", BindingFlags.NonPublic).GetMethods(Declared)
            .Select(method => method.GetCustomAttribute<LibraryImportAttribute>()).Where(import => import != null).ToArray();

        //Act
        IEnumerable<string> missing = imports
            .Where(import => !NativeLibrary.TryGetExport(WgpuLibrary.ResolveForCheck(import.LibraryName), import.EntryPoint, out _))
            .Select(import => import.EntryPoint);

        //Assert
        imports.Length.Should().Be(OperationsOf(createMethod).Length);
        missing.Should().BeEmpty();
    }

    [Fact]
    public void the_main_library_imports_only_from_the_operating_system()
    {
        //Act
        IEnumerable<string> libraries = typeof(NativeBackend).Assembly.GetTypes().SelectMany(type => type.GetMethods(Declared))
            .Select(method => method.GetCustomAttribute<DllImportAttribute>()?.Value ?? method.GetCustomAttribute<LibraryImportAttribute>()?.LibraryName)
            .Where(library => library != null).Distinct();

        //Assert
        libraries.Should().NotContain(library => library.Contains("codebrix", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void an_operation_without_an_override_throws_and_names_itself()
    {
        //Arrange
        Action action = () => new EmptySkiaApi().sk_canvas_clear(IntPtr.Zero, 0);

        //Act + Assert
        action.Should().Throw<PlatformNotSupportedException>().Which.Message.Should().Contain("sk_canvas_clear");
    }

    [Theory]
    [InlineData(-1, 0, false)]
    [InlineData(0, 0, true)]
    [InlineData(0, 1, true)]
    [InlineData(1, 0, false)]
    public void the_desktop_library_accepts_one_renderer_milestone(int milestonesNewer, int increment, bool expected)
    {
        //Arrange
        Version version = new Version(GfxSkiaVersion.NativeMinimum.Major + milestonesNewer, increment);
        Action action = () => NativeBackend.Current.CheckSkiaVersion(version, throwIfIncompatible: true);

        //Act
        bool compatible = NativeBackend.Current.CheckSkiaVersion(version, throwIfIncompatible: false);

        //Assert
        compatible.Should().Be(expected);
        if (expected) action.Should().NotThrow();
        else action.Should().ThrowExactly<InvalidOperationException>();
    }

    [Fact]
    public void the_desktop_library_has_the_contract_of_the_main_library()
        => NativeBackend.VersionMismatch.Should().BeNull();

    [Fact]
    public void a_platform_library_with_another_contract_hash_is_refused_and_both_versions_are_named()
    {
        //Arrange
        using OtherPlatformLibrary other = new OtherPlatformLibrary(NativeLayerContract.Hash + 1);

        //Act
        Exception exception = other.EnsureAvailable();

        //Assert
        exception.GetType().Name.Should().Be(nameof(GraphicsCoreNativeLibraryException));
        exception.Message.Should().Contain("of different versions");
        exception.Message.Should().Contain("CodeBrix.GraphicsCore.Desktop.dll is version " + OtherPlatformLibrary.AssemblyVersion);
        exception.Message.Should().Contain("CodeBrix.GraphicsCore.dll is version " + typeof(NativeBackend).Assembly.GetName().Version);
        exception.Message.Should().Contain("Use the same version of all CodeBrix.GraphicsCore packages");
        other.IsAvailable().Should().BeFalse();
    }

    [Fact]
    public void a_platform_library_that_lacks_a_member_is_refused_with_the_same_message()
    {
        //Arrange
        using OtherPlatformLibrary other = new OtherPlatformLibrary(contractHash: null);

        //Act
        Exception exception = other.EnsureAvailable();

        //Assert
        exception.GetType().Name.Should().Be(nameof(GraphicsCoreNativeLibraryException));
        exception.Message.Should().Contain("CodeBrix.GraphicsCore.Desktop.dll is version " + OtherPlatformLibrary.AssemblyVersion);
    }

    [Fact]
    public void an_application_without_a_platform_library_is_told_which_package_to_add()
    {
        //Arrange
        using OtherPlatformLibrary none = new OtherPlatformLibrary();

        //Act
        Exception exception = none.EnsureAvailable();

        //Assert
        exception.GetType().Name.Should().Be(nameof(GraphicsCoreNativeLibraryException));
        exception.Message.Should().Contain("Add the platform package");
    }

    /// <summary>
    /// A second copy of the main library, together with a platform library made here or with none at all.
    /// </summary>
    private sealed class OtherPlatformLibrary : AssemblyLoadContext, IDisposable
    {
        public const string AssemblyVersion = "1.0.2.3";

        private const string PlatformLibrary = "CodeBrix.GraphicsCore.Desktop";
        private readonly Assembly main;
        private readonly byte[] platformLibrary;

        /// <summary>No platform library.</summary>
        public OtherPlatformLibrary()
            : base(isCollectible: true)
            => main = LoadFromAssemblyPath(typeof(NativeBackend).Assembly.Location);

        /// <summary>A platform library that reports a hash, or that lacks every member when the hash is null.</summary>
        public OtherPlatformLibrary(ulong? contractHash)
            : this()
            => platformLibrary = Build(contractHash);

        public void Dispose() => Unload();

        public bool IsAvailable() => (bool)Libraries.GetProperty(nameof(GraphicsCoreNativeLibraries.IsAvailable)).GetValue(null);

        public Exception EnsureAvailable()
        {
            try
            {
                Libraries.GetMethod(nameof(GraphicsCoreNativeLibraries.EnsureAvailable)).Invoke(null, null);
                return null;
            }
            catch (TargetInvocationException exception)
            {
                return exception.InnerException;
            }
        }

        private Type Libraries => main.GetType(typeof(GraphicsCoreNativeLibraries).FullName);

        protected override Assembly Load(AssemblyName assemblyName)
        {
            if (assemblyName.Name == main?.GetName().Name) return main;
            if (assemblyName.Name != PlatformLibrary) return null;
            // Returning null would find the real one, beside the tests.
            return platformLibrary != null
                ? LoadFromStream(new MemoryStream(platformLibrary))
                : throw new FileNotFoundException("Not there.", assemblyName.FullName);
        }

        private byte[] Build(ulong? contractHash)
        {
            PersistedAssemblyBuilder assembly = new PersistedAssemblyBuilder(
                new AssemblyName(PlatformLibrary) { Version = new Version(AssemblyVersion) }, typeof(object).Assembly);
            Type backend = main.GetType(typeof(NativeBackend).FullName);
            TypeBuilder type = assembly.DefineDynamicModule(PlatformLibrary)
                .DefineType(PlatformLibrary + ".DesktopBackend", TypeAttributes.Public | TypeAttributes.Sealed, backend);
            type.DefineDefaultConstructor(MethodAttributes.Public);
            if (contractHash != null)
            {
                foreach (MethodInfo method in backend.GetMethods(Declared).Where(method => method.IsAbstract))
                {
                    ILGenerator code = type.DefineMethod(
                        method.Name, method.Attributes & ~(MethodAttributes.Abstract | MethodAttributes.NewSlot), method.ReturnType,
                        method.GetParameters().Select(parameter => parameter.ParameterType).ToArray()).GetILGenerator();
                    if (method.Name == "get_" + nameof(NativeBackend.ContractHash))
                    {
                        code.Emit(OpCodes.Ldc_I8, unchecked((long)contractHash.Value));
                        code.Emit(OpCodes.Ret);
                    }
                    else
                    {
                        code.ThrowException(typeof(NotSupportedException));
                    }
                }
            }

            type.CreateType();
            using MemoryStream stream = new MemoryStream();
            assembly.Save(stream);
            return stream.ToArray();
        }
    }

    private sealed class EmptySkiaApi : NativeSkiaApi
    {
    }
}
