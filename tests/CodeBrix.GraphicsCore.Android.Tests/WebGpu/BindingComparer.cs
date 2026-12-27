using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android.Tests.WebGpuBindings;

/// <summary>
/// Compares the WebGPU binding of the main library with the one of CodeBrix.WebGpu.Native, both read from the compiled
/// assemblies. The question is always whether a call written for the first one may be passed on to the second: every
/// operation, every struct, handle and enum an operation can touch, and the constants.
/// </summary>
internal sealed class BindingComparer
{
    private const BindingFlags StaticPublic = BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly;

    private static readonly string MainNamespace = typeof(Device).Namespace;
    private static readonly string EngineNamespace = typeof(Engine.Device).Namespace;

    private readonly Type[] mainTypes = TypesOf(typeof(Device).Assembly, MainNamespace);
    private readonly Dictionary<string, Type> engineTypes = TypesOf(typeof(Engine.Device).Assembly, EngineNamespace).ToDictionary(type => type.Name, StringComparer.Ordinal);
    private readonly HashSet<Type> boundary = new HashSet<Type>();
    private readonly List<string> lines = new List<string>();

    private BindingComparer()
    {
    }

    /// <summary>The operations of the main library.</summary>
    public static MethodInfo[] Operations { get; } = typeof(NativeWebGpu)
        .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).Where(method => method.IsVirtual).OrderBy(method => method.Name, StringComparer.Ordinal).ToArray();

    /// <summary>The native functions of the engine's binding, by name.</summary>
    public static IReadOnlyDictionary<string, MethodInfo> Functions { get; } = typeof(Engine.WebGpu).GetMethods(StaticPublic)
        .Where(method => method.GetCustomAttribute<DllImportAttribute>() != null).ToDictionary(method => method.Name, StringComparer.Ordinal);

    /// <summary>The status the engine's own table gives a function; "Implemented" for one that is not in the table.</summary>
    /// <param name="name">The function's name.</param>
    /// <returns>The status.</returns>
    public static string StatusOf(string name)
    {
        int position = Engine.CodeBrixWebGpuNative.ProcOrdinal("wgpu" + name);
        return position < 0 ? "not in the table" : Engine.CodebrixProcTable.Statuses[position].ToString();
    }

    /// <summary>Compares the bindings.</summary>
    /// <returns>How much was compared, and one line for each thing that is not the same.</returns>
    public static string[] Compare()
    {
        BindingComparer comparer = new BindingComparer();
        foreach (MethodInfo operation in Operations) comparer.CompareFunction(operation);
        comparer.CollectBoundaryTypes();
        Type[] types = comparer.boundary.OrderBy(type => type.Name, StringComparer.Ordinal).ToArray();
        foreach (Type type in types.Where(type => !type.IsEnum)) comparer.CompareStruct(type);
        foreach (Type type in types.Where(type => type.IsEnum)) comparer.CompareEnum(type);
        comparer.CompareConstants();
        foreach (MethodInfo operation in Operations)
        {
            string status = StatusOf(operation.Name);
            if (status != nameof(CodebrixProcStatus.Implemented)) comparer.Add("status", operation.Name, status);
        }

        return new[] { "compared | " + Operations.Length + " functions, " + types.Count(type => !type.IsEnum) + " structs and handles, " + types.Count(type => type.IsEnum) + " enums" }.Concat(comparer.lines).ToArray();
    }

    private static Type[] TypesOf(Assembly assembly, string namespaceName) => assembly.GetTypes().Where(type => type.Namespace == namespaceName && !type.IsNested && type.IsPublic).ToArray();

    private void Add(string kind, string name, string difference) => lines.Add(kind + " | " + name + " | " + difference);

    private void CompareFunction(MethodInfo operation)
    {
        if (!Functions.TryGetValue(operation.Name, out MethodInfo function))
        {
            Add("function", operation.Name, "missing");
            return;
        }

        string signature = Signature(operation, MainNamespace);
        string engineSignature = Signature(function, EngineNamespace);
        if (signature != engineSignature) Add("function", operation.Name, signature + " / " + engineSignature);
        DllImportAttribute import = function.GetCustomAttribute<DllImportAttribute>();
        if (import.EntryPoint != "wgpu" + operation.Name) Add("function", operation.Name, "native export " + import.EntryPoint);
        if (import.CallingConvention != CallingConvention.Winapi || import.SetLastError) Add("function", operation.Name, "import settings");
    }

    private static string Signature(MethodInfo method, string namespaceName) =>
        "(" + string.Join(", ", method.GetParameters().Select(parameter => TypeText.Of(parameter.GetModifiedParameterType(), namespaceName))) + ") -> " + TypeText.Of(method.ReturnParameter.GetModifiedParameterType(), namespaceName);

    // Everything an operation can read or write: the types of the signatures and, through them, of their fields; the
    // structs reached only through a chain or a void pointer, which have a StructType; and the enums of values that
    // widen another enum, such as NativeFeature.
    private void CollectBoundaryTypes()
    {
        Queue<Type> queue = new Queue<Type>();
        void Collect(Type type)
        {
            foreach (Type mentioned in TypeText.Mentioned(type))
            {
                if (mentioned.Namespace == MainNamespace && boundary.Add(mentioned)) queue.Enqueue(mentioned);
            }
        }

        foreach (MethodInfo operation in Operations)
        {
            Collect(operation.ReturnType);
            foreach (ParameterInfo parameter in operation.GetParameters()) Collect(parameter.ParameterType);
        }

        foreach (Type type in mainTypes.Where(type => type.IsEnum ? engineTypes.ContainsKey(type.Name) : type.IsValueType && type.GetField("StructType", StaticPublic) != null)) Collect(type);
        while (queue.Count > 0)
        {
            Type type = queue.Dequeue();
            if (type.IsEnum) continue;
            foreach (FieldInfo field in TypeText.Fields(type)) Collect(field.FieldType);
        }
    }

    private void CompareStruct(Type type)
    {
        if (!engineTypes.TryGetValue(type.Name, out Type other))
        {
            Add("struct", type.Name, "missing");
            return;
        }

        string layout = Layout(type, MainNamespace);
        string engineLayout = Layout(other, EngineNamespace);
        if (layout != engineLayout) Add("struct", type.Name, layout + " / " + engineLayout);
    }

    // Size, alignment, offset, name and type of every field, and the value that identifies the struct in a chain.
    private static string Layout(Type type, string namespaceName)
    {
        IEnumerable<string> fields = TypeText.Fields(type).Select(field => TypeText.OffsetOf(type, field).ToString(CultureInfo.InvariantCulture) + " " + field.Name + ": " + TypeText.Of(field.GetModifiedFieldType(), namespaceName));
        object chained = type.GetField("StructType", StaticPublic)?.GetRawConstantValue();
        return TypeText.SizeOf(type) + " bytes, alignment " + TypeText.AlignmentOf(type) + "; " + string.Join(", ", fields) + (chained == null ? string.Empty : "; SType " + Text(chained));
    }

    private void CompareEnum(Type type)
    {
        if (!engineTypes.TryGetValue(type.Name, out Type other))
        {
            Add("enum", type.Name, "missing");
            return;
        }

        if (Enum.GetUnderlyingType(type) != Enum.GetUnderlyingType(other)) Add("enum", type.Name, Enum.GetUnderlyingType(type).Name + " / " + Enum.GetUnderlyingType(other).Name);
        Dictionary<string, string> members = Values(type);
        Dictionary<string, string> engineMembers = Values(other);
        foreach ((string name, string value) in members)
        {
            if (!engineMembers.TryGetValue(name, out string engineValue)) Add("enum", type.Name, name + " = " + value + " / missing");
            else if (engineValue != value) Add("enum", type.Name, name + " = " + value + " / " + engineValue);
        }

        string[] more = engineMembers.Where(member => !members.ContainsKey(member.Key)).Select(member => member.Key + " = " + member.Value).ToArray();
        if (more.Length > 0) Add("enum", type.Name, "only in the engine: " + string.Join(", ", more));
    }

    private void CompareConstants()
    {
        Dictionary<string, string> engineConstants = Values(typeof(Engine.Constants));
        foreach ((string name, string value) in Values(typeof(Constants)))
        {
            if (!engineConstants.TryGetValue(name, out string engineValue)) Add("constant", name, value + " / missing");
            else if (engineValue != value) Add("constant", name, value + " / " + engineValue);
        }

        // Values outside their enum: the engine has none of them, or the platform library has to translate it differently.
        string[] features = typeof(Engine.FeatureName).GetFields(StaticPublic).Concat(typeof(Engine.NativeFeature).GetFields(StaticPublic)).Select(field => Text(field.GetRawConstantValue())).ToArray();
        foreach ((string name, string value) in Values(typeof(WebGpuExtendedFeatures)))
        {
            Add("extended feature", name, value + (features.Contains(value) ? " / known to the engine" : " / missing"));
        }
    }

    private static Dictionary<string, string> Values(Type type) => type.GetFields(StaticPublic)
        .ToDictionary(field => field.Name, field => Text(field.IsLiteral ? field.GetRawConstantValue() : field.GetValue(null)), StringComparer.Ordinal);

    private static string Text(object value) => value switch
    {
        float number => "0x" + BitConverter.SingleToUInt32Bits(number).ToString("X8", CultureInfo.InvariantCulture) + " as a float",
        UIntPtr number => "0x" + ((ulong)number).ToString("X", CultureInfo.InvariantCulture),
        IFormattable number => "0x" + number.ToString("X", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };
}
