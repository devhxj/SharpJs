using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

public static partial class BindingManifestGenerator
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

    private static string ToCSharpType(TypeInfo type)
    {
        if (type.IsGenericParameter || type.Display == "string[]")
            return type.Display;
        // 骨架只暴露可独立编译的类型。具名 TypeRef 除两个指针宽度整数外仍降为 object，
        // 即使 System.Int32 和 int32 的运行时表示相同，绑定特性也必须保留原始签名。
        var code = TypeShapeInfo.PrimitiveCode(type);
        if (code is not (PrimitiveTypeCode.IntPtr or PrimitiveTypeCode.UIntPtr) && !PrimitiveSignature.IsKeyword(type.Display))
            return "object";
        return code switch
        {
            PrimitiveTypeCode.Void or PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Char or
                PrimitiveTypeCode.String or PrimitiveTypeCode.Object => type.Display,
            PrimitiveTypeCode.SByte => "sbyte",
            PrimitiveTypeCode.Byte => "byte",
            PrimitiveTypeCode.Int16 => "short",
            PrimitiveTypeCode.UInt16 => "ushort",
            PrimitiveTypeCode.Int32 => "int",
            PrimitiveTypeCode.UInt32 => "uint",
            PrimitiveTypeCode.Int64 => "long",
            PrimitiveTypeCode.UInt64 => "ulong",
            PrimitiveTypeCode.Single => "float",
            PrimitiveTypeCode.Double => "double",
            PrimitiveTypeCode.IntPtr => "nint",
            PrimitiveTypeCode.UIntPtr => "nuint",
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
