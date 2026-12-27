using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text;

namespace ApiDump;

/// <summary>
/// Writes the API of compiled .NET assemblies to a text file, one type or member per line, sorted. Reads metadata only
/// (System.Reflection.Metadata, part of the .NET runtime), so nothing is loaded or run.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        string output = null;
        bool all = false, names = false;
        var assemblies = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-o" && i + 1 < args.Length) output = args[++i];
            else if (args[i] == "--all") all = true;
            else if (args[i] == "--names") names = true;
            else assemblies.Add(args[i]);
        }
        if (output == null || assemblies.Count == 0)
        {
            Console.Error.WriteLine("usage: ApiDump [--all] [--names] -o <output.txt> <assembly.dll>...\n" +
                "  default   every type and member visible outside the assembly (public, protected, protected internal),\n" +
                "            with its full signature; format: <assembly> TAB T|M TAB <type> TAB <text>\n" +
                "  --all     internal and private ones too\n" +
                "  --names   names only: <assembly> TAB <kind> TAB <visible|hidden> TAB <type> TAB <name>");
            return 2;
        }

        var lines = new List<string>();
        foreach (string path in assemblies)
        {
            using var stream = File.OpenRead(path);
            using var pe = new PEReader(stream);
            new Dumper(pe.GetMetadataReader(), all, names, lines).Run();
        }
        lines.Sort(StringComparer.Ordinal);
        File.WriteAllText(output, string.Join("\n", lines.Distinct()) + "\n", new UTF8Encoding(false));
        Console.WriteLine($"{lines.Count} lines from {assemblies.Count} assemblies -> {output}");
        return 0;
    }
}

internal sealed class Dumper
{
    private readonly MetadataReader reader;
    private readonly bool all;
    private readonly bool names;
    private readonly List<string> lines;
    private readonly string assembly;
    private readonly TypeNames types;

    public Dumper(MetadataReader reader, bool all, bool names, List<string> lines)
    {
        this.reader = reader;
        this.all = all;
        this.names = names;
        this.lines = lines;
        assembly = reader.GetString(reader.GetAssemblyDefinition().Name);
        types = new TypeNames(reader);
    }

    public void Run()
    {
        foreach (TypeDefinitionHandle handle in reader.TypeDefinitions)
        {
            TypeDefinition type = reader.GetTypeDefinition(handle);
            string name = reader.GetString(type.Name);
            if (name.Contains('<')) continue; // compiler generated, and <Module>
            bool visible = IsVisible(handle);
            if (!visible && !all) continue;
            DumpType(handle, type, visible);
        }
    }

    private bool IsVisible(TypeDefinitionHandle handle)
    {
        while (true)
        {
            TypeDefinition type = reader.GetTypeDefinition(handle);
            TypeAttributes visibility = type.Attributes & TypeAttributes.VisibilityMask;
            if (visibility == TypeAttributes.Public) return true;
            if (visibility is not (TypeAttributes.NestedPublic or TypeAttributes.NestedFamily or TypeAttributes.NestedFamORAssem)) return false;
            handle = type.GetDeclaringType();
        }
    }

    private void Name(string kind, bool visible, string type, string name)
    {
        if (!name.Contains('<')) lines.Add($"{assembly}\t{kind}\t{(visible ? "visible" : "hidden")}\t{type}\t{name}");
    }

    private void DumpType(TypeDefinitionHandle handle, TypeDefinition type, bool visible)
    {
        string fullName = types.GetTypeFromDefinition(reader, handle, 0);
        var context = new Context(GenericNames(type.GetGenericParameters()), []);
        string baseName = type.BaseType.IsNil ? "" : types.Resolve(type.BaseType, context);
        bool isInterface = (type.Attributes & TypeAttributes.Interface) != 0;
        string kind = isInterface ? "interface" : baseName switch
        {
            "System.Enum" => "enum",
            "System.ValueType" => "struct",
            "System.MulticastDelegate" => "delegate",
            _ => "class",
        };

        if (names)
        {
            Name(kind, visible, fullName, reader.GetString(type.Name));
        }
        else
        {
            var text = new StringBuilder();
            text.Append((type.Attributes & TypeAttributes.VisibilityMask).ToString());
            if (kind == "class")
            {
                if ((type.Attributes & TypeAttributes.Abstract) != 0) text.Append(" abstract");
                if ((type.Attributes & TypeAttributes.Sealed) != 0) text.Append(" sealed");
            }
            text.Append(' ').Append(kind).Append(' ').Append(fullName).Append(GenericSuffix(type.GetGenericParameters(), context));
            text.Append(" : ").Append(baseName);
            foreach (string item in type.GetInterfaceImplementations()
                .Select(i => types.Resolve(reader.GetInterfaceImplementation(i).Interface, context)).Order(StringComparer.Ordinal))
                text.Append(", ").Append(item);
            text.Append(Constraints(type.GetGenericParameters(), context));
            if (kind == "struct")
            {
                TypeLayout layout = type.GetLayout();
                text.Append($" layout={type.Attributes & TypeAttributes.LayoutMask}/{layout.Size}/{layout.PackingSize}");
            }
            text.Append(Attributes(type.GetCustomAttributes()));
            lines.Add($"{assembly}\tT\t{fullName}\t{text}");
        }

        var accessors = new HashSet<MethodDefinitionHandle>();
        foreach (PropertyDefinitionHandle h in type.GetProperties())
        {
            PropertyDefinition property = reader.GetPropertyDefinition(h);
            PropertyAccessors pair = property.GetAccessors();
            accessors.Add(pair.Getter);
            accessors.Add(pair.Setter);
            string getter = pair.Getter.IsNil ? null : Access(reader.GetMethodDefinition(pair.Getter));
            string setter = pair.Setter.IsNil ? null : Access(reader.GetMethodDefinition(pair.Setter));
            bool shown = visible && (IsOutside(getter) || IsOutside(setter));
            if (!shown && !all) continue;
            string name = reader.GetString(property.Name);
            if (names) { Name("property", shown, fullName, name); continue; }
            if (!all && !IsOutside(getter)) getter = null;
            if (!all && !IsOutside(setter)) setter = null;
            MethodSignature<string> signature = property.DecodeSignature(types, context);
            MethodDefinitionHandle any = pair.Getter.IsNil ? pair.Setter : pair.Getter;
            string parameters = signature.ParameterTypes.Length == 0 ? "" : "[" + string.Join(", ", signature.ParameterTypes) + "]";
            lines.Add($"{assembly}\tM\t{fullName}\tproperty {Modifiers(reader.GetMethodDefinition(any))}{signature.ReturnType} {name}{parameters} {{ get={getter ?? "-"}; set={setter ?? "-"} }}{Attributes(property.GetCustomAttributes())}");
        }

        foreach (EventDefinitionHandle h in type.GetEvents())
        {
            EventDefinition item = reader.GetEventDefinition(h);
            EventAccessors pair = item.GetAccessors();
            accessors.Add(pair.Adder);
            accessors.Add(pair.Remover);
            MethodDefinition adder = reader.GetMethodDefinition(pair.Adder);
            bool shown = visible && IsOutside(Access(adder));
            if (!shown && !all) continue;
            string name = reader.GetString(item.Name);
            if (names) { Name("event", shown, fullName, name); continue; }
            lines.Add($"{assembly}\tM\t{fullName}\tevent {Access(adder)} {Modifiers(adder)}{types.Resolve(item.Type, context)} {name}{Attributes(item.GetCustomAttributes())}");
        }

        foreach (FieldDefinitionHandle h in type.GetFields())
        {
            FieldDefinition field = reader.GetFieldDefinition(h);
            string access = Access(field.Attributes);
            bool shown = visible && IsOutside(access);
            if (!shown && !all) continue;
            string name = reader.GetString(field.Name);
            if (names) { Name("field", shown, fullName, name); continue; }
            if (name.StartsWith('<')) continue;
            string modifiers = ((field.Attributes & FieldAttributes.Literal) != 0 ? "const " : (field.Attributes & FieldAttributes.Static) != 0 ? "static " : "")
                + ((field.Attributes & FieldAttributes.InitOnly) != 0 ? "readonly " : "");
            string value = field.GetDefaultValue().IsNil ? "" : " = " + Constant(field.GetDefaultValue());
            string offset = field.GetOffset() >= 0 ? $" @{field.GetOffset()}" : "";
            lines.Add($"{assembly}\tM\t{fullName}\tfield {access} {modifiers}{field.DecodeSignature(types, context)} {name}{value}{offset}{Attributes(field.GetCustomAttributes())}");
        }

        foreach (MethodDefinitionHandle h in type.GetMethods())
        {
            if (accessors.Contains(h)) continue;
            MethodDefinition method = reader.GetMethodDefinition(h);
            string access = Access(method);
            bool shown = visible && IsOutside(access);
            if (!shown && !all) continue;
            string name = reader.GetString(method.Name);
            if (names)
            {
                Name("method", shown, fullName, name);
                foreach (ParameterHandle p in method.GetParameters())
                {
                    string parameter = reader.GetString(reader.GetParameter(p).Name);
                    if (parameter.Length > 0) Name("parameter", shown, fullName + "::" + name, parameter);
                }
                continue;
            }
            if (name.Contains('<')) continue;
            var methodContext = new Context(context.TypeParameters, GenericNames(method.GetGenericParameters()));
            MethodSignature<string> signature = method.DecodeSignature(types, methodContext);
            var infos = new Parameter?[signature.ParameterTypes.Length];
            foreach (ParameterHandle p in method.GetParameters())
            {
                Parameter parameter = reader.GetParameter(p);
                if (parameter.SequenceNumber > 0) infos[parameter.SequenceNumber - 1] = parameter;
            }
            var parameters = new List<string>();
            for (int i = 0; i < infos.Length; i++)
            {
                string text = signature.ParameterTypes[i];
                if (infos[i] is { } info)
                {
                    ParameterAttributes flags = info.Attributes;
                    if ((flags & ParameterAttributes.Out) != 0) text = "[out] " + text;
                    if ((flags & ParameterAttributes.In) != 0) text = "[in] " + text;
                    text = Attributes(info.GetCustomAttributes()).TrimStart() + (HasAttributes(info) ? " " : "") + text + " " + reader.GetString(info.Name);
                    if ((flags & ParameterAttributes.Optional) != 0)
                        text += " = " + (info.GetDefaultValue().IsNil ? "default" : Constant(info.GetDefaultValue()));
                }
                parameters.Add(text);
            }
            lines.Add($"{assembly}\tM\t{fullName}\tmethod {access} {Modifiers(method)}{signature.ReturnType} {name}{GenericSuffix(method.GetGenericParameters(), methodContext)}({string.Join(", ", parameters)}){Constraints(method.GetGenericParameters(), methodContext)}{Attributes(method.GetCustomAttributes())}");
        }
    }

    private bool HasAttributes(Parameter parameter) => Attributes(parameter.GetCustomAttributes()).Length > 0;

    private static bool IsOutside(string access) => access is "public" or "protected" or "protected-internal";

    private static string Access(MethodDefinition method) => (method.Attributes & MethodAttributes.MemberAccessMask) switch
    {
        MethodAttributes.Public => "public",
        MethodAttributes.Family => "protected",
        MethodAttributes.FamORAssem => "protected-internal",
        MethodAttributes.Assembly => "internal",
        MethodAttributes.FamANDAssem => "private-protected",
        _ => "private",
    };

    private static string Access(FieldAttributes attributes) => (attributes & FieldAttributes.FieldAccessMask) switch
    {
        FieldAttributes.Public => "public",
        FieldAttributes.Family => "protected",
        FieldAttributes.FamORAssem => "protected-internal",
        FieldAttributes.Assembly => "internal",
        FieldAttributes.FamANDAssem => "private-protected",
        _ => "private",
    };

    private static string Modifiers(MethodDefinition method)
    {
        MethodAttributes a = method.Attributes;
        string text = "";
        if ((a & MethodAttributes.Static) != 0) text += "static ";
        if ((a & MethodAttributes.Abstract) != 0) text += "abstract ";
        else if ((a & MethodAttributes.Virtual) != 0)
            text += (a & MethodAttributes.Final) != 0 ? "sealed-virtual " : (a & MethodAttributes.NewSlot) != 0 ? "virtual " : "override ";
        return text;
    }

    private string Constant(ConstantHandle handle)
    {
        Constant constant = reader.GetConstant(handle);
        object value = reader.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode);
        return value switch
        {
            null => "null",
            string s => "\"" + s.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t") + "\"",
            char c => $"'\\u{(int)c:x4}'",
            _ => string.Format(CultureInfo.InvariantCulture, "{0}", value),
        };
    }

    private ImmutableArray<string> GenericNames(GenericParameterHandleCollection handles)
        => [.. handles.Select(h => reader.GetString(reader.GetGenericParameter(h).Name))];

    private string GenericSuffix(GenericParameterHandleCollection handles, Context context)
        => handles.Count == 0 ? "" : "<" + string.Join(", ", GenericNames(handles)) + ">";

    private string Constraints(GenericParameterHandleCollection handles, Context context)
    {
        var text = new StringBuilder();
        foreach (GenericParameterHandle handle in handles)
        {
            GenericParameter parameter = reader.GetGenericParameter(handle);
            var items = new List<string>();
            if (parameter.Attributes != 0) items.Add(parameter.Attributes.ToString());
            items.AddRange(parameter.GetConstraints().Select(c => types.Resolve(reader.GetGenericParameterConstraint(c).Type, context)));
            if (items.Count > 0) text.Append(" where ").Append(reader.GetString(parameter.Name)).Append(": ").AppendJoin(", ", items);
        }
        return text.ToString();
    }

    // Attributes that belong to the contract; compiler bookkeeping (nullability and so on) is left out.
    private string Attributes(CustomAttributeHandleCollection handles)
    {
        var found = new List<string>();
        foreach (CustomAttributeHandle handle in handles)
        {
            CustomAttribute attribute = reader.GetCustomAttribute(handle);
            EntityHandle parent = attribute.Constructor.Kind == HandleKind.MemberReference
                ? reader.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent
                : reader.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor).GetDeclaringType();
            string name = types.Resolve(parent, new Context([], []));
            switch (name)
            {
                case "System.ObsoleteAttribute":
                case "System.ComponentModel.EditorBrowsableAttribute":
                    CustomAttributeValue<string> value = attribute.DecodeValue(new AttributeTypes());
                    found.Add(name + "(" + string.Join(", ", value.FixedArguments.Select(a => a.Value)) + ")");
                    break;
                case "System.FlagsAttribute":
                case "System.ParamArrayAttribute":
                case "System.Runtime.CompilerServices.ExtensionAttribute":
                case "System.Runtime.CompilerServices.IsReadOnlyAttribute":
                case "System.Runtime.CompilerServices.IsByRefLikeAttribute":
                case "System.Runtime.CompilerServices.RequiredMemberAttribute":
                case "System.Runtime.CompilerServices.InlineArrayAttribute":
                case "System.Runtime.InteropServices.UnmanagedFunctionPointerAttribute":
                    found.Add(name);
                    break;
            }
        }
        found.Sort(StringComparer.Ordinal);
        return found.Count == 0 ? "" : " [" + string.Join("; ", found) + "]";
    }
}

internal sealed record Context(ImmutableArray<string> TypeParameters, ImmutableArray<string> MethodParameters);

internal sealed class TypeNames(MetadataReader reader) : ISignatureTypeProvider<string, Context>
{
    public string Resolve(EntityHandle handle, Context context) => handle.Kind switch
    {
        HandleKind.TypeDefinition => GetTypeFromDefinition(reader, (TypeDefinitionHandle)handle, 0),
        HandleKind.TypeReference => GetTypeFromReference(reader, (TypeReferenceHandle)handle, 0),
        _ => reader.GetTypeSpecification((TypeSpecificationHandle)handle).DecodeSignature(this, context),
    };

    public string GetTypeFromDefinition(MetadataReader r, TypeDefinitionHandle handle, byte rawTypeKind)
    {
        TypeDefinition type = r.GetTypeDefinition(handle);
        string name = r.GetString(type.Name);
        if (type.IsNested) return GetTypeFromDefinition(r, type.GetDeclaringType(), 0) + "+" + name;
        string ns = r.GetString(type.Namespace);
        return ns.Length == 0 ? name : ns + "." + name;
    }

    public string GetTypeFromReference(MetadataReader r, TypeReferenceHandle handle, byte rawTypeKind)
    {
        TypeReference type = r.GetTypeReference(handle);
        string name = r.GetString(type.Name);
        if (type.ResolutionScope.Kind == HandleKind.TypeReference)
            return GetTypeFromReference(r, (TypeReferenceHandle)type.ResolutionScope, 0) + "+" + name;
        string ns = r.GetString(type.Namespace);
        return ns.Length == 0 ? name : ns + "." + name;
    }

    public string GetTypeFromSpecification(MetadataReader r, Context context, TypeSpecificationHandle handle, byte rawTypeKind)
        => r.GetTypeSpecification(handle).DecodeSignature(this, context);

    public string GetPrimitiveType(PrimitiveTypeCode code) => "System." + code;
    public string GetSZArrayType(string element) => element + "[]";
    public string GetArrayType(string element, ArrayShape shape) => element + "[" + new string(',', shape.Rank - 1) + "]";
    public string GetByReferenceType(string element) => element + "&";
    public string GetPointerType(string element) => element + "*";
    public string GetPinnedType(string element) => element;
    public string GetGenericInstantiation(string type, ImmutableArray<string> arguments) => type + "<" + string.Join(", ", arguments) + ">";
    public string GetGenericTypeParameter(Context context, int index) => index < context.TypeParameters.Length ? context.TypeParameters[index] : "!" + index;
    public string GetGenericMethodParameter(Context context, int index) => index < context.MethodParameters.Length ? context.MethodParameters[index] : "!!" + index;
    public string GetModifiedType(string modifier, string unmodified, bool isRequired) => unmodified + (isRequired ? " modreq(" : " modopt(") + modifier + ")";
    public string GetFunctionPointerType(MethodSignature<string> signature)
        => $"delegate* {signature.Header.CallingConvention}<{string.Join(", ", signature.ParameterTypes.Append(signature.ReturnType))}>";
}

/// <summary>Enough of a type provider to decode the arguments of the few attributes that are written out.</summary>
internal sealed class AttributeTypes : ICustomAttributeTypeProvider<string>
{
    public string GetPrimitiveType(PrimitiveTypeCode code) => code.ToString();
    public string GetSystemType() => "Type";
    public string GetSZArrayType(string element) => element + "[]";
    public string GetTypeFromDefinition(MetadataReader r, TypeDefinitionHandle handle, byte kind) => "enum";
    public string GetTypeFromReference(MetadataReader r, TypeReferenceHandle handle, byte kind) => "enum";
    public string GetTypeFromSerializedName(string name) => name;
    public PrimitiveTypeCode GetUnderlyingEnumType(string type) => PrimitiveTypeCode.Int32;
    public bool IsSystemType(string type) => type == "Type";
}
