using System.Text;

namespace SharpJs;

// The compiler and the netstandard2.0 analyzer must agree on the final export spelling.
internal static class JsIdentifier
{
    private static readonly HashSet<string> ReservedWords = new(StringComparer.Ordinal)
    {
        // ECMAScript keywords, literals, and strict-mode reserved words.
        "break", "case", "catch", "class", "const", "continue", "debugger", "default",
        "delete", "do", "else", "enum", "export", "extends", "false", "finally", "for",
        "function", "if", "import", "in", "instanceof", "new", "null", "return", "super",
        "switch", "this", "throw", "true", "try", "typeof", "var", "void", "while", "with",
        "yield", "let", "static", "implements", "interface", "package", "private",
        "protected", "public", "await",
        // Restricted identifiers in strict mode / ESM.
        "arguments", "eval",
    };

    /// <summary>Escapes one CLR identifier. The enclosing scope checks for collisions.</summary>
    internal static string Escape(string name)
    {
        var encoded = EncodeCharacters(name);
        if (ReservedWords.Contains(encoded)) return "$" + encoded;
        return encoded;
    }

    // 属性访问只需要 IdentifierName。关键字也能用作属性，不需要做变量转义。
    internal static bool IsIdentifierName(string name)
    {
        if (name.Length == 0 || name[0] is >= '0' and <= '9') return false;
        foreach (var c in name)
        {
            if (c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '_' or '$') continue;
            if (c <= 127) return false;
            // Unicode 的 ID_Start/ID_Continue 以目标解析器为准。属性位置允许关键字，
            // 完整比对排除注释、转义和后续表达式，不能把合法的 Σ 先编码成 _3A3。
            try
            {
                return new Acornima.Parser().ParseExpression("$." + name) is Acornima.Ast.MemberExpression
                    { Computed: false, Property: Acornima.Ast.Identifier id } && id.Name == name;
            }
            catch (Acornima.SyntaxErrorException) { return false; }
        }
        return true;
    }

    internal static bool CanBind(string name) =>
        IsIdentifierName(name) && !ReservedWords.Contains(name);

    internal static string EncodeCharacters(string value)
    {
        if (string.IsNullOrEmpty(value)) return "$empty";
        if (IsIdentifierName(value)) return value;
        var builder = new StringBuilder(value.Length);
        // 类字段和方法允许关键字，但和词法绑定一样不能以数字开头。
        // RVA 数据的元数据名可能是十六进制摘要，转义后仍需由所属作用域消解重名。
        if (value[0] is >= '0' and <= '9') builder.Append('$');
        foreach (var c in value)
        {
            if (c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9') or '_' or '$') builder.Append(c);
            else builder.Append('_').Append(((int)c).ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return builder.ToString();
    }
}
