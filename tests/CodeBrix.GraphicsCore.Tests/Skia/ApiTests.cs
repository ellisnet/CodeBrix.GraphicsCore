using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.Desktop;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using Xunit.Sdk;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class ApiTests : BaseTest
{
	private static IEnumerable<Type> InteropApiTypes => new[]
	{
		typeof(DesktopSkiaApi.Native),
		typeof(DesktopHarfBuzzApi.Native),
		typeof(DesktopSceneGraphApi.Native),
		typeof(DesktopSkottieApi.Native),
		typeof(DesktopResourcesApi.Native),
	};

	private static IEnumerable<Type> InteropApiDelegatesTypes => new[]
	{
		typeof(CodeBrix.GraphicsCore.Skia.SkiaApi).Assembly.GetType("CodeBrix.GraphicsCore.Skia.SkiaApi+Delegates"),
		typeof(CodeBrix.GraphicsCore.HarfBuzz.HarfBuzzApi).Assembly.GetType("CodeBrix.GraphicsCore.HarfBuzz.HarfBuzzApi+Delegates"),
		typeof(CodeBrix.GraphicsCore.Skia.SceneGraphApi).Assembly.GetType("CodeBrix.GraphicsCore.Skia.SceneGraphApi+Delegates"),
		typeof(CodeBrix.GraphicsCore.Skia.SkottieApi).Assembly.GetType("CodeBrix.GraphicsCore.Skia.SkottieApi+Delegates"),
	};

	private static IEnumerable<MethodInfo> InteropMembers =>
		InteropApiTypes
		.SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance))
		.Where(a => a.GetCustomAttribute<DllImportAttribute>() != null)
		.Distinct();

	private static IEnumerable<Type> InteropNestedDelegates =>
		InteropApiDelegatesTypes
		.Where(t => t != null) // may not be found in platforms other than net4x
		.SelectMany(t => t.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance))
		.Where(t => typeof(Delegate).IsAssignableFrom(t))
		.Distinct();

	private static IEnumerable<Type> InteropDelegates =>
		InteropMembers.SelectMany(m =>
			m.GetParameters()
			.Select(p => p.ParameterType)
			.Where(t => typeof(Delegate).IsAssignableFrom(t)))
		.Union(InteropNestedDelegates)
		.Distinct();

	public static IEnumerable<object[]> InteropMembersData =>
		Enumerable.Union(
			InteropMembers.Select(m => new object[] { m, null }),
			InteropDelegates.Select(t => new object[] { t.GetMethod("Invoke"), t.Name }));

	public static IEnumerable<object[]> InteropDelegatesData =>
		InteropDelegates.Select(m => new object[] { m });

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void delegate_types_are_valid()
	{
		//Act
		var del = InteropDelegatesData;
		//Assert
		// Targets using USE_LIBRARY_IMPORT don't have delegates generated as they are not used.
		del.Should().BeEmpty();
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void library_imports_use_cdecl_calling_convention()
	{
		foreach (var apiType in InteropApiTypes)
		{
			var methods = apiType.GetMethods(BindingFlags.NonPublic | BindingFlags.Static)
				.Where(m => m.GetCustomAttribute<LibraryImportAttribute>() != null)
				.ToArray();

			methods.Should().NotBeEmpty();
			foreach (var method in methods)
			{
				var callConvs = method.GetCustomAttribute<UnmanagedCallConvAttribute>()?.CallConvs;
				(callConvs?.SequenceEqual(new[] { typeof(CallConvCdecl) }) == true).Should().BeTrue($"{apiType.DeclaringType.Name}.{method.Name} must use the cdecl calling convention.");
			}
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void library_imports_use_the_codebrix_native_names()
	{
		foreach (var apiType in InteropApiTypes)
		{
			//Arrange
			var expectedLibrary = apiType == typeof(DesktopHarfBuzzApi.Native)
				? GraphicsCoreNativeLibraries.HarfBuzzLibraryName
				: GraphicsCoreNativeLibraries.SkiaLibraryName;

			//Act
			var imports = apiType.GetMethods(BindingFlags.NonPublic | BindingFlags.Static)
				.Select(m => (Method: m, Import: m.GetCustomAttribute<LibraryImportAttribute>()))
				.Where(x => x.Import != null)
				.ToArray();

			//Assert
			imports.Should().NotBeEmpty();
			foreach (var (method, import) in imports)
			{
				import.LibraryName.Should().Be(expectedLibrary, $"{apiType.DeclaringType.Name}.{method.Name} must load the CodeBrix native library");
				import.EntryPoint.Should().Be("codebrix_" + method.Name, $"{apiType.DeclaringType.Name}.{method.Name} must call the codebrix_-prefixed export");
			}
		}
	}

	// An exception that leaves a callback ends the process. So each of them either catches every exception or calls one of
	// the guards of the two DelegateProxies classes.
	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void callbacks_let_no_exception_into_native_code()
	{
		//Arrange
		string[] guards = ["CallObject", "DestroyObject", "CallDelegate", "CallDelegateOnce", "CallWithUserData", "CallFontFunction", "Release"];
		string[] withoutGuard =
		[
			"GfxImageRasterReleaseProxyImplementationForCoTaskMem", // frees memory, calls no code of the application
			"OnAdapter", // these two copy the answer to a request, and call no code of the application
			"OnDevice",
		];

		//Act
		var callbacks = typeof(SkiaApi).Assembly.GetTypes()
			.SelectMany(type => type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
			.Where(method => method.GetCustomAttribute<UnmanagedCallersOnlyAttribute>() != null)
			.ToList();
		var unguarded = callbacks.Where(method => !CatchesEverything(method) && !CalledMethods(method).Any(IsGuard));

		//Assert
		callbacks.Should().HaveCountGreaterThan(40);
		unguarded.Select(method => method.Name).Should().BeEquivalentTo(withoutGuard);

		bool IsGuard(MethodBase method) =>
			method.DeclaringType?.Name == "DelegateProxies" && guards.Contains(method.Name);
	}

	private static bool CatchesEverything(MethodBase method) =>
		method.GetMethodBody().ExceptionHandlingClauses.Any(clause => clause.Flags == ExceptionHandlingClauseOptions.Clause && clause.CatchType == typeof(Exception));

	private static IEnumerable<MethodBase> CalledMethods(MethodBase method)
	{
		var code = method.GetMethodBody().GetILAsByteArray();
		for (var i = 0; i + 4 < code.Length; i++)
		{
			if (code[i] != OpCodes.Call.Value)
				continue;
			MethodBase called = null;
			try
			{
				called = method.Module.ResolveMethod(BitConverter.ToInt32(code, i + 1));
			}
			catch (ArgumentException)
			{
				// The byte belongs to another instruction.
			}
			if (called != null)
				yield return called;
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void library_imports_have_no_ganesh_functions()
		=> InteropApiTypes
			.SelectMany(t => t.GetMethods(BindingFlags.NonPublic | BindingFlags.Static))
			.Where(m => m.GetCustomAttribute<LibraryImportAttribute>() != null)
			.Select(m => m.Name)
			.Should().NotContain(name => name.StartsWith("gr_") || name.EndsWith("_ganesh"));


	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Theory]
	[MemberData(nameof(InteropMembersData))]
	public void api_types_are_not_invalid(MethodInfo method, string delegateName)
	{
		//Act + Assert
		var del = string.IsNullOrEmpty(delegateName) ? "" : $" for delegate '{delegateName}'";

		var ass = typeof(SkiaApi).Assembly;

		foreach (var param in method.GetParameters())
		{
			// get the real parameter type
			var paramType = param.ParameterType;
			if (param.ParameterType.IsByRef || param.ParameterType.IsArray)
				paramType = param.ParameterType.GetElementType();

			// check to make sure that the "internal" versions are being used
			var internalType = ass.GetType(paramType.FullName + "Internal");
			var nativeType = ass.GetType(paramType.FullName + "Native");
			if (internalType != null || nativeType != null)
				throw new XunitException($"Using type {paramType.FullName}{del}, but type {(internalType ?? nativeType).FullName} exists.");
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Theory]
	[MemberData(nameof(InteropMembersData))]
	public void api_return_types_are_primitives(MethodInfo method, string delegateName)
	{
		//Act + Assert
		var del = string.IsNullOrEmpty(delegateName) ? "" : $" for delegate '{delegateName}'";

		var returnType = method.ReturnType;

		if (returnType == typeof(bool))
		{
			var marshal = method.ReturnParameter.GetCustomAttribute<MarshalAsAttribute>();
			if (marshal?.Value != UnmanagedType.I1)
				throw new XunitException($"Boolean return{del} does not have [MarshalAs(I1)] attribute.");
		}
		else
		{
			var prim = returnType.IsPrimitive;
			var enm = returnType.IsEnum;
			var ptr = returnType.IsPointer;
			var voidType = returnType == typeof(void);

			if (!prim && !enm && !ptr && !voidType)
				throw new XunitException($"Method return{del} is neither primitive, an enum, a pointer nor void.");
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Theory]
	// too old
	[InlineData("80.0", "0.0", "[80.0, 81.0)")]
	// same version
	[InlineData("68.0", "68.0")]
	// older C API
	[InlineData("68.3", "68.0", "[68.3, 69.0)")]
	[InlineData("68.3", "68.2", "[68.3, 69.0)")]
	[InlineData("80.2", "80.0", "[80.2, 81.0)")]
	// older skia milestone
	[InlineData("68.0", "60.0", "[68.0, 69.0)")]
	[InlineData("68.3", "60.0", "[68.3, 69.0)")]
	[InlineData("68.3", "60.3", "[68.3, 69.0)")]
	[InlineData("68.3", "60.9", "[68.3, 69.0)")]
	// newer skia milestone
	[InlineData("68.0", "80.0", "[68.0, 69.0)")]
	[InlineData("68.3", "80.0", "[68.3, 69.0)")]
	[InlineData("68.0", "80.3", "[68.0, 69.0)")]
	[InlineData("68.3", "80.3", "[68.3, 69.0)")]
	// newer C API
	[InlineData("80.0", "80.0")]
	[InlineData("80.0", "80.1")]
	[InlineData("80.0", "80.2")]
	[InlineData("80.0", "80.4")]
	[InlineData("80.0", "80.9")]
	// possibly bad compliations
	[InlineData("0.0", "80.0")]
	[InlineData("0.0", "0.0")]
	public void check_native_library_compatible(string minimum, string current, string exception = null)
	{
		//Arrange
		var m = new Version(minimum);
		var c = new Version(current);

		//Act
		var compatible = exception == null;

		//Assert
		GfxSkiaVersion.CheckNativeLibraryCompatible(m, c).Should().Be(compatible);
		if (!compatible)
		{
			var ex = FluentActions.Invoking(() => GfxSkiaVersion.CheckNativeLibraryCompatible(m, c, true)).Should().ThrowExactly<InvalidOperationException>().Which;
			ex.Message.Should().Contain(exception);
		}
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void test_library_versions()
		=> GfxSkiaVersion.CheckNativeLibraryCompatible().Should().BeTrue();

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void test_library_versions_does_not_throw()
		=> GfxSkiaVersion.CheckNativeLibraryCompatible(true);

	[Trait(Traits.Category.Key, Traits.Category.Values.Api)]
	[Fact]
	public void test_versions_string()
		=> GfxSkiaVersion.NativeString.Should().Be(GfxSkiaVersion.Native.ToString(2));
}
