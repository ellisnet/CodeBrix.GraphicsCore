using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Desktop;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// The entries of the native-module function table on the desktop: the exports of the library this binding loaded, each at
/// its slot and with the signature of its LibraryImport declaration.
/// </summary>
public sealed unsafe class CodebrixProcTableExportsTests
{
    [Fact]
    public void every_entry_is_the_export_of_the_loaded_library()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodebrixProcTable* table = CodeBrixWebGpuNative.GetProcTable();
        IntPtr library = WgpuLibrary.Handle;
        nint* entries = (nint*)((byte*)table + CodebrixProcTable.HeaderSize);
        List<string> wrong = new List<string>();

        //Act
        for (int index = 0; index < CodebrixProcTable.Symbols.Count; index++)
        {
            string export = CodeBrixWebGpuNative.ExportName(CodebrixProcTable.Symbols[index]);
            if (entries[index] == 0 || entries[index] != NativeLibrary.GetExport(library, export)) wrong.Add(CodebrixProcTable.Symbols[index]);
        }

        //Assert
        library.Should().NotBe(IntPtr.Zero);
        wrong.Should().BeEmpty();
        ((nint)table->GetVersion).Should().Be(NativeLibrary.GetExport(library, "wgpuGetVersion"));
    }

    [Fact]
    public void every_entry_sits_at_its_slot_with_the_signature_of_the_generated_import()
    {
        //Arrange
        Dictionary<string, MethodInfo> imports = typeof(DesktopWebGpu.Native).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(method => (Method: method, Import: method.GetCustomAttribute<LibraryImportAttribute>()))
            .Where(pair => pair.Import != null)
            .ToDictionary(pair => pair.Import.EntryPoint, pair => pair.Method, StringComparer.Ordinal);
        List<string> problems = new List<string>();

        //Act
        for (int index = 0; index < CodebrixProcTable.Symbols.Count; index++)
        {
            string symbol = CodebrixProcTable.Symbols[index];
            MethodInfo import = imports[CodeBrixWebGpuNative.ExportName(symbol)];
            FieldInfo field = typeof(CodebrixProcTable).GetField(import.Name, BindingFlags.Public | BindingFlags.Instance);
            if (field == null)
            {
                problems.Add(symbol + ": no field " + import.Name);
                continue;
            }

            int offset = (int)Marshal.OffsetOf<CodebrixProcTable>(field.Name);
            if (offset != CodebrixProcTable.HeaderSize + (index * IntPtr.Size)) problems.Add(symbol + ": offset " + offset);

            Type pointer = field.GetModifiedFieldType();
            Type[] parameters = pointer.GetFunctionPointerParameterTypes().Select(p => p.UnderlyingSystemType).ToArray();
            Type[] expected = import.GetParameters().Select(p => p.ParameterType).ToArray();
            if (!pointer.IsFunctionPointer || !pointer.IsUnmanagedFunctionPointer) problems.Add(symbol + ": not an unmanaged function pointer");
            if (pointer.GetFunctionPointerReturnType().UnderlyingSystemType != import.ReturnType) problems.Add(symbol + ": return type");
            if (parameters.Length != expected.Length) problems.Add(symbol + ": parameter count");
            else
            {
                for (int parameter = 0; parameter < parameters.Length; parameter++)
                {
                    if (!SameType(parameters[parameter], expected[parameter])) problems.Add(symbol + ": parameter " + parameter + " " + parameters[parameter] + " vs " + expected[parameter]);
                }
            }
        }

        //Assert
        imports.Count.Should().Be((int)CodebrixProcTable.EntryCount);
        problems.Should().BeEmpty();
    }

    // A function-pointer parameter of a function-pointer type and of an import compare structurally.
    private static bool SameType(Type a, Type b) =>
        a.IsFunctionPointer || b.IsFunctionPointer ? a.IsFunctionPointer && b.IsFunctionPointer : a == b;
}
