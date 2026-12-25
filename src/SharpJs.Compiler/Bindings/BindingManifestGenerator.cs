using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Pure-metadata manifest and scaffold generator inspired by Jazor's <c>Jazor.CLR.Generator</c>
/// (<c>doc/&lt;Module&gt;.md</c> + <c>module/&lt;Module&gt;.cs</c>). Reads implementation assemblies through
/// <see cref="System.Reflection.Metadata"/> without loading assemblies or pulling in Roslyn.
/// Every consumer-accessible member gets a deterministic <c>_&lt;16-hex-sha256&gt;</c> identity via
/// <see cref="JsNaming.HashName"/>; unmapped entries default to <c>BindingOp.Discard</c> so authors
/// can implement and verify them one by one.
/// </summary>
public static class BindingManifestGenerator
{
    private static readonly HashSet<string> CSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while",
    };

    /// <summary>
    /// Computes the Jazor-aligned module name (<c>&lt;SimpleName&gt;Module</c> or
    /// <c>&lt;SimpleName&gt;T&lt;Arity&gt;Module</c> for generic types).
    /// </summary>
    public static string GetModuleName(string metadataFullTypeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(metadataFullTypeName);
        // A nested type can inherit its generic parameters from the enclosing
        // definition, with no arity suffix on its own metadata name.
        var path = metadataFullTypeName[(metadataFullTypeName.LastIndexOf('.') + 1)..];
        return string.Join("_", path.Split('/').Select(TypeSegment)) + "Module";
    }

    private static string TypeSegment(string leaf)
    {
        var tick = leaf.IndexOf('`');
        if (tick < 0 || tick == leaf.Length - 1)
            return leaf;
        var simple = leaf[..tick];
        var arityText = leaf[(tick + 1)..];
        return int.TryParse(arityText, NumberStyles.None, CultureInfo.InvariantCulture, out var arity) && arity > 0
            ? $"{simple}T{arity}"
            : leaf.Replace('`', '_');
    }

    public static ImmutableArray<EmittedFile> Generate(
        AssemblySet set,
        IReadOnlyList<string> typeNames,
        TypeNameFormatter formatter,
        BindingTable activeBindings,
        List<Diagnostic> diagnostics,
        string scaffoldNamespace = "SharpJs.Bindings.Core")
    {
        var files = new List<EmittedFile>();
        var usedModuleNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var rawTypeName in typeNames.Distinct(StringComparer.Ordinal).OrderBy(static n => n, StringComparer.Ordinal))
        {
            if (!set.TryFindType(rawTypeName, out var assembly, out var typeHandle))
            {
                diagnostics.Add(new Diagnostic(
                    DiagnosticIds.UnmappedApi,
                    DiagnosticSeverity.Error,
                    $"manifest 找不到类型定义：{rawTypeName}。"));
                continue;
            }

            var moduleName = GetModuleName(rawTypeName);
            if (!usedModuleNames.Add(moduleName))
            {
                diagnostics.Add(new Diagnostic(
                    DiagnosticIds.DuplicateModulePath,
                    DiagnosticSeverity.Error,
                    $"manifest 模块名冲突：{moduleName}（类型 {rawTypeName}）。"));
                continue;
            }

            var metadata = assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(typeHandle);
            var typeGenericParams = ReadGenericParameterNames(metadata, typeDef.GetGenericParameters());
            var typeArgs = typeGenericParams
                .Select(static (name, idx) => new TypeInfo(name, TypeSource.GenericParameter, GenericParameterIndex: idx))
                .ToImmutableArray();
            var displayTypeName = typeArgs.IsEmpty
                ? assembly.TypeName(typeHandle)
                : Naming.StripArity(assembly.TypeName(typeHandle)) + "<" + string.Join(", ", typeGenericParams) + ">";

            var rows = new List<ManifestRow>();
            foreach (var methodHandle in typeDef.GetMethods())
            {
                var method = metadata.GetMethodDefinition(methodHandle);
                if (!IsConsumerAccessible(method.Attributes)) continue;
                var methodName = metadata.GetString(method.Name);
                if (methodName is ".cctor" or "Finalize") continue;

                var methodGenericParams = ReadGenericParameterNames(metadata, method.GetGenericParameters());
                var methodArgs = methodGenericParams
                    .Select(static (name, idx) => new TypeInfo(name, TypeSource.GenericMethodParameter, GenericParameterIndex: idx))
                    .ToImmutableArray();
                var inst = new Instantiation(typeArgs, methodArgs);
                var sig = method.DecodeSignature(formatter, inst);
                if (ContainsUnsupportedPointer(sig)) continue;

                var fullSig = Naming.MethodSignatureText(sig, displayTypeName + "::" + methodName);
                var paramNames = ReadParameterNames(metadata, method, sig.ParameterTypes.Length);
                AddRow(fullSig, sig, methodName, methodGenericParams, paramNames);
            }

            foreach (var fieldHandle in typeDef.GetFields())
            {
                var field = metadata.GetFieldDefinition(fieldHandle);
                if ((field.Attributes & FieldAttributes.Literal) != 0 ||
                    (field.Attributes & FieldAttributes.FieldAccessMask) is not
                        (FieldAttributes.Public or FieldAttributes.Family or FieldAttributes.FamORAssem)) continue;
                var type = field.DecodeSignature(formatter, new Instantiation(typeArgs, []));
                if (IsPointerType(type)) continue;
                var name = metadata.GetString(field.Name);
                var isStatic = (field.Attributes & FieldAttributes.Static) != 0;
                var operation = isStatic ? "ldsfld" : "ldfld";
                var header = new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default,
                    isStatic ? SignatureAttributes.None : SignatureAttributes.Instance);
                var read = new MethodSignature<TypeInfo>(header, type, 0, 0, []);
                AddRow(FieldBindings.Signature(operation, type, displayTypeName, name), read, name, [], []);
            }

            void AddRow(string fullSig, MethodSignature<TypeInfo> sig, string methodName,
                ImmutableArray<string> methodGenericParams, string[] paramNames)
            {
                var hashName = JsNaming.HashName(fullSig);
                var isBound = activeBindings.TryGet(fullSig, out var existing);
                var status = !isBound
                    ? "Discard"
                    : existing.Status == BindingStatus.Refused
                        ? "Discard"
                        : existing.Kind.ToString();
                var note = isBound ? existing.FidelityNote : string.Empty;
                var diffCase = isBound ? existing.DifferentialCase : string.Empty;
                rows.Add(new ManifestRow(hashName, fullSig, status, isBound && existing.Status == BindingStatus.Bound, note, diffCase, sig, methodName, methodGenericParams, paramNames));
            }

            rows.Sort(static (l, r) =>
            {
                var c = string.CompareOrdinal(l.FullSignature, r.FullSignature);
                return c != 0 ? c : string.CompareOrdinal(l.HashName, r.HashName);
            });

            // Deduplicate identical signature rows (rare metadata anomalies) while keeping output deterministic.
            var uniqueRows = new List<ManifestRow>(rows.Count);
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in rows)
                if (seenKeys.Add(row.HashName + "|" + row.FullSignature))
                    uniqueRows.Add(row);

            files.Add(new EmittedFile($"doc/{moduleName}.md", RenderMarkdown(moduleName, displayTypeName, assembly.Name, uniqueRows)));
            files.Add(new EmittedFile($"module/{moduleName}.cs", RenderScaffold(scaffoldNamespace, moduleName, displayTypeName, typeGenericParams, uniqueRows)));
        }

        // A producer compiles this contract into its own assembly. Consumer projects
        // never need a reference to a public binding API or friend access to SharpJs.Web.
        if (files.Count > 0)
        {
            using var stream = typeof(BindingManifestGenerator).Assembly.GetManifestResourceStream("BindingContract.cs")!;
            using var reader = new StreamReader(stream);
            files.Add(new EmittedFile("BindingContract.cs", reader.ReadToEnd().ReplaceLineEndings("\n")));
        }
        return [.. files.OrderBy(static f => f.RelativePath, StringComparer.Ordinal)];
    }

    private static string RenderMarkdown(string moduleName, string displayTypeName, string assemblyName, List<ManifestRow> rows)
    {
        var boundCount = rows.Count(static r => r.IsActiveBound);
        var pendingCount = rows.Count - boundCount;
        var sb = new StringBuilder();
        sb.Append("# ").Append(moduleName).Append("\n\n");
        sb.Append("> 目标类型：`").Append(displayTypeName).Append("`（`").Append(assemblyName).Append("`）  \n");
        sb.Append("> 命名规则：`签名 = _ + SHA256(UTF8(规范签名))[0..8]`（16 位小写十六进制，对齐 Jazor `Format.HashName`）  \n");
        sb.Append("> 统计：共 ").Append(rows.Count.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · 已映射 ").Append(boundCount.ToString(CultureInfo.InvariantCulture))
          .Append(" 项 · 待实现/Discard ").Append(pendingCount.ToString(CultureInfo.InvariantCulture)).Append(" 项\n\n");
        sb.Append("| 签名 | 状态 | 规范签名 | 差分/注记 |\n");
        sb.Append("| --- | --- | --- | --- |\n");
        foreach (var row in rows)
        {
            var noteParts = new List<string>(2);
            if (!string.IsNullOrWhiteSpace(row.DifferentialCase)) noteParts.Add("`" + EscapeMd(row.DifferentialCase) + "`");
            if (!string.IsNullOrWhiteSpace(row.Note)) noteParts.Add(EscapeMd(row.Note));
            sb.Append("| `").Append(row.HashName).Append("` | `").Append(row.Status).Append("` | `")
              .Append(EscapeMd(row.FullSignature)).Append("` | ")
              .Append(string.Join(" — ", noteParts)).Append(" |\n");
        }
        return sb.ToString();
    }

    private static string RenderScaffold(
        string scaffoldNamespace,
        string moduleName,
        string displayTypeName,
        ImmutableArray<string> typeGenericParams,
        List<ManifestRow> rows)
    {
        var sb = new StringBuilder();
        sb.Append("using SharpJs.Web;\n\n");
        sb.Append("namespace ").Append(scaffoldNamespace).Append(";\n\n");
        sb.Append("/// <summary>\n");
        sb.Append("/// Generated binding scaffold for <c>").Append(EscapeXml(displayTypeName)).Append("</c>.\n");
        sb.Append("/// Replace <see cref=\"BindingOp.Discard\"/> with <c>Alias</c>, <c>Inline</c>, or <c>Import</c> one member at a time.\n");
        sb.Append("/// </summary>\n");
        sb.Append("internal static class ").Append(moduleName);
        if (!typeGenericParams.IsDefaultOrEmpty)
            sb.Append('<').Append(string.Join(", ", typeGenericParams)).Append('>');
        sb.Append("\n{\n");

        foreach (var row in rows)
        {
            if (row.IsActiveBound)
            {
                sb.Append("    // [").Append(row.Status).Append("] ").Append(row.HashName).Append(' ').Append(row.FullSignature).Append('\n');
                continue;
            }

            var returnType = row.MethodName == ".ctor" ? "object" : ToCSharpType(row.Signature.ReturnType);
            var paramsList = new List<string>(row.Signature.ParameterTypes.Length + 1);
            var usedNames = new HashSet<string>(StringComparer.Ordinal);
            if (row.Signature.Header.IsInstance && row.MethodName != ".ctor")
            {
                paramsList.Add("object instance");
                usedNames.Add("instance");
            }
            for (var i = 0; i < row.Signature.ParameterTypes.Length; i++)
            {
                var pType = row.Signature.ParameterTypes[i];
                var pName = EscapeCSharpParam(row.ParameterNames[i], i, usedNames);
                paramsList.Add(ToCSharpType(pType) + " " + pName);
            }

            var methodGenerics = row.MethodGenericParams.IsDefaultOrEmpty
                ? string.Empty
                : "<" + string.Join(", ", row.MethodGenericParams) + ">";

            sb.Append("    /// <summary>").Append(EscapeXml(row.FullSignature)).Append("</summary>\n");
            sb.Append("    [ESBinding(BindingOp.Discard, \"").Append(EscapeCSharpString(row.FullSignature)).Append("\")]\n");
            sb.Append("    public static extern ").Append(returnType).Append(' ').Append(row.HashName).Append(methodGenerics)
              .Append('(').Append(string.Join(", ", paramsList)).Append(");\n\n");
        }

        sb.Append("}\n");
        return sb.ToString();
    }

    private static bool IsConsumerAccessible(MethodAttributes attributes)
        => (attributes & MethodAttributes.MemberAccessMask) is MethodAttributes.Public or MethodAttributes.Family or MethodAttributes.FamORAssem;

    private static bool ContainsUnsupportedPointer(MethodSignature<TypeInfo> sig)
    {
        if (IsPointerType(sig.ReturnType)) return true;
        foreach (var param in sig.ParameterTypes)
            if (IsPointerType(param)) return true;
        return false;

    }

    private static bool IsPointerType(TypeInfo t)
        => t.Display.EndsWith('*') || t.Display.StartsWith("method ", StringComparison.Ordinal) || t.Display == "typedref";

    private static ImmutableArray<string> ReadGenericParameterNames(MetadataReader metadata, GenericParameterHandleCollection handles)
    {
        if (handles.Count == 0) return [];
        var builder = ImmutableArray.CreateBuilder<string>(handles.Count);
        foreach (var handle in handles)
            builder.Add(metadata.GetString(metadata.GetGenericParameter(handle).Name));
        return builder.MoveToImmutable();
    }

    private static string[] ReadParameterNames(MetadataReader metadata, MethodDefinition method, int expectedCount)
    {
        var names = new string[expectedCount];
        foreach (var handle in method.GetParameters())
        {
            var param = metadata.GetParameter(handle);
            var idx = param.SequenceNumber - 1;
            if (idx >= 0 && idx < expectedCount)
                names[idx] = metadata.GetString(param.Name);
        }
        return names;
    }

    private static string ToCSharpType(TypeInfo type)
    {
        if (type.Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter)
            return type.Display;
        return type.Display switch
        {
            "void" => "void",
            "bool" => "bool",
            "char" => "char",
            "int8" => "sbyte",
            "uint8" => "byte",
            "int16" => "short",
            "uint16" => "ushort",
            "int32" => "int",
            "uint32" => "uint",
            "int64" => "long",
            "uint64" => "ulong",
            "float32" => "float",
            "float64" => "double",
            "native int" or "System.IntPtr" => "nint",
            "native uint" or "System.UIntPtr" => "nuint",
            "string" => "string",
            "object" => "object",
            "string[]" => "string[]",
            _ => "object",
        };
    }

    private static string EscapeCSharpParam(string? raw, int index, HashSet<string> used)
    {
        var name = string.IsNullOrWhiteSpace(raw) ? "arg" + index.ToString(CultureInfo.InvariantCulture) : raw;
        var candidate = name;
        var suffix = 2;
        while (!used.Add(candidate))
            candidate = name + (suffix++).ToString(CultureInfo.InvariantCulture);
        return CSharpKeywords.Contains(candidate) ? "@" + candidate : candidate;
    }

    private static string EscapeCSharpString(string value)
        => value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal);

    private static string EscapeXml(string value)
        => value.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal);

    private static string EscapeMd(string value)
        => value.Replace("|", "\\|", StringComparison.Ordinal).Replace("\r\n", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);

    private sealed record ManifestRow(
        string HashName,
        string FullSignature,
        string Status,
        bool IsActiveBound,
        string Note,
        string DifferentialCase,
        MethodSignature<TypeInfo> Signature,
        string MethodName,
        ImmutableArray<string> MethodGenericParams,
        string[] ParameterNames);
}
