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

    private static readonly string[] CompilerPrefixes = ["__set_", "$pc", "$type"];

    /// <summary>Escapes one CLR identifier. The enclosing scope checks for collisions.</summary>
    internal static string Escape(string name)
    {
        if (string.IsNullOrEmpty(name)) return "$empty";
        var encoded = EncodeCharacters(name);
        if (encoded[0] is >= '0' and <= '9') return "$" + encoded;
        if (ReservedWords.Contains(encoded)) return "$" + encoded;
        foreach (var prefix in CompilerPrefixes)
            if (encoded.StartsWith(prefix, StringComparison.Ordinal)) return "$" + encoded;
        return encoded;
    }

    internal static string ModuleMember(string rawName)
    {
        var name = Escape(rawName);
        return IsEmitterName(name) ? "$" + name : name;
    }

    internal static bool IsEmitterName(string name)
    {
        if (name is "NaN" or "Infinity" or "undefined" or "Boolean" ||
            Compiler.Metadata.WebPlatform.Globals.Contains(name) || Compiler.Bindings.WhiteList.Globals.Contains(name))
            return true;
        if (name.Length < 2 || name[0] is not ('s' or 'l')) return false;
        for (var i = 1; i < name.Length; i++)
            if (name[i] is < '0' or > '9') return false;
        return true;
    }

    // 属性访问只需要 IdentifierName。关键字和已占用的全局名也能用作属性，不需要做变量转义。
    internal static bool IsIdentifierName(string name) =>
        name.Length > 0 && name[0] is not (>= '0' and <= '9') &&
        name.All(static c => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '_' or '$');

    // Generated setters are legal imports even though user declarations cannot use their prefix.
    internal static bool CanBindImport(string name) =>
        IsIdentifierName(name) && !ReservedWords.Contains(name) && !IsEmitterName(name);

    internal static string EncodeCharacters(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var c in value)
        {
            if (c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z') or (>= '0' and <= '9') or '_' or '$') builder.Append(c);
            else builder.Append('_').Append(((int)c).ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return builder.ToString();
    }
}
