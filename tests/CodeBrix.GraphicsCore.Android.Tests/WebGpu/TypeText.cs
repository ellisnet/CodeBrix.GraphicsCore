using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Android.Tests.WebGpuBindings;

/// <summary>Writes the types of both bindings the same way, so that they can be compared as text.</summary>
internal static class TypeText
{
    /// <summary>The name of a type with both bindings' namespaces removed; function pointers with their calling convention.</summary>
    /// <param name="type">The type; a "modified" type (GetModifiedParameterType, ...) for function pointers.</param>
    /// <param name="namespaceName">The namespace of the binding the type comes from.</param>
    /// <returns>The text.</returns>
    public static string Of(Type type, string namespaceName)
    {
        if (type.IsFunctionPointer)
        {
            string conventions = !type.IsUnmanagedFunctionPointer
                ? "managed"
                : "unmanaged[" + string.Join(",", type.GetFunctionPointerCallingConventions().Select(c => c.Name.Replace("CallConv", string.Empty)).OrderBy(n => n, StringComparer.Ordinal)) + "]";
            IEnumerable<string> parts = type.GetFunctionPointerParameterTypes().Append(type.GetFunctionPointerReturnType()).Select(t => Of(t, namespaceName));
            return "delegate* " + conventions + "<" + string.Join(", ", parts) + ">";
        }

        if (type.IsPointer) return Of(type.GetElementType(), namespaceName) + "*";
        if (type.IsByRef) return "ref " + Of(type.GetElementType(), namespaceName);
        if (type.IsGenericType) return type.Name[..type.Name.IndexOf('`')] + "<" + string.Join(", ", type.GetGenericArguments().Select(t => Of(t, namespaceName))) + ">";
        if (type.Namespace == namespaceName) return type.Name;
        return type.Namespace == "System" ? type.Name : type.FullName ?? type.Name;
    }

    /// <summary>The struct and enum types of a binding that a type mentions: itself, a pointer's target, a function pointer's types.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The value types.</returns>
    public static IEnumerable<Type> Mentioned(Type type)
    {
        if (type.IsFunctionPointer) return type.GetFunctionPointerParameterTypes().Append(type.GetFunctionPointerReturnType()).SelectMany(Mentioned);
        if (type.HasElementType) return Mentioned(type.GetElementType());
        return type.IsValueType ? new[] { type.UnderlyingSystemType } : Array.Empty<Type>();
    }

    /// <summary>The managed size of a struct in this process.</summary>
    public static int SizeOf(Type type) =>
        (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf)).MakeGenericMethod(type).Invoke(null, null);

    /// <summary>The real byte offset of a field in this process (from the address, not from a marshalling rule).</summary>
    public static int OffsetOf(Type type, FieldInfo field)
    {
        DynamicMethod method = new DynamicMethod("offset", typeof(int), Type.EmptyTypes, typeof(TypeText).Module, true);
        ILGenerator il = method.GetILGenerator();
        LocalBuilder local = il.DeclareLocal(type);
        il.Emit(OpCodes.Ldloca, local);
        il.Emit(OpCodes.Ldflda, field);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Ldloca, local);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Sub);
        il.Emit(OpCodes.Conv_I4);
        il.Emit(OpCodes.Ret);
        return ((Func<int>)method.CreateDelegate(typeof(Func<int>)))();
    }

    /// <summary>The largest alignment of the primitives a struct contains, all of which align to their size on x64 and ARM64.</summary>
    public static int AlignmentOf(Type type)
    {
        type = type.UnderlyingSystemType;
        if (type.IsPointer || type.IsFunctionPointer || type == typeof(IntPtr) || type == typeof(UIntPtr)) return 8;
        if (type.IsEnum) type = Enum.GetUnderlyingType(type);
        if (type.IsPrimitive) return Marshal.SizeOf(type);
        return Fields(type).Select(f => AlignmentOf(f.FieldType)).DefaultIfEmpty(1).Max();
    }

    /// <summary>The instance fields in declaration order.</summary>
    public static FieldInfo[] Fields(Type type) =>
        type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).OrderBy(f => f.MetadataToken).ToArray();
}
