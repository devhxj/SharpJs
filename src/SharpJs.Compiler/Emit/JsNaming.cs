using System.Security.Cryptography;
using System.Text;

namespace SharpJs.Compiler.Emit;

/// <summary>
/// Deterministic JavaScript identifier escaping and relative module specifier computation (GOAL §4.2, §5.4).
/// </summary>
public static class JsNaming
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

    /// <summary>Escapes a CLR identifier into a valid, collision-free JS identifier.</summary>
    public static string EscapeIdentifier(string name)
    {
        if (string.IsNullOrEmpty(name)) return "$empty";
        var encoded = EncodeCharacters(name);
        if (char.IsAsciiDigit(encoded[0])) return "$" + encoded;
        if (ReservedWords.Contains(encoded)) return "$" + encoded;
        foreach (var prefix in CompilerPrefixes)
            if (encoded.StartsWith(prefix, StringComparison.Ordinal)) return "$" + encoded;
        return encoded;
    }

    /// <summary>Escapes a compiler-generated cross-module setter name for a field.</summary>
    public static string SetterName(string fieldName) => "__set_" + EncodeCharacters(fieldName);

    /// <summary>
    /// Generates a deterministic short JS export name (<c>_</c> + first 8 bytes / 16 lowercase hex chars of SHA-256)
    /// from a canonical signature, matching Jazor's <c>Format.HashName</c> convention.
    /// </summary>
    public static string HashName(string canonicalSignature)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalSignature));
        return "_" + Convert.ToHexStringLower(hash.AsSpan(0, 8));
    }

    /// <summary>Returns a POSIX relative ES module specifier from <paramref name="fromModulePath"/> to <paramref name="toModulePath"/>.</summary>
    public static string RelativeSpecifier(string fromModulePath, string toModulePath)
    {
        var fromDir = PosixDirectory(fromModulePath);
        var toNormalized = NormalizePosix(toModulePath);
        var fromParts = fromDir.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var toParts = toNormalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var common = 0;
        while (common < fromParts.Length && common < toParts.Length - 1 && string.Equals(fromParts[common], toParts[common], StringComparison.Ordinal))
            common++;

        var builder = new StringBuilder();
        var up = fromParts.Length - common;
        if (up == 0) builder.Append("./");
        else
            for (var i = 0; i < up; i++)
                builder.Append("../");

        for (var i = common; i < toParts.Length; i++)
        {
            if (i > common) builder.Append('/');
            // ESM resolves specifiers as URLs. Preserve literal '#', '?' and '%' in filenames.
            builder.Append(Uri.EscapeDataString(toParts[i]));
        }
        return builder.ToString();
    }

    /// <summary>Validates and normalizes an <c>[ESModule]</c> relative output path.</summary>
    public static bool TryValidateModulePath(string? rawPath, out string normalizedPath, out string? reason)
        => ModuleOutputPath.TryNormalize(rawPath, out normalizedPath, out reason);

    /// <summary>Normalizes a module output path to forward slashes without a leading <c>./</c>.</summary>
    public static string NormalizePosix(string path)
    {
        var normalized = path.Replace('\\', '/').Trim();
        while (normalized.StartsWith("./", StringComparison.Ordinal))
            normalized = normalized[2..];
        return normalized.TrimStart('/');
    }

    private static string PosixDirectory(string path)
    {
        var normalized = NormalizePosix(path);
        var slash = normalized.LastIndexOf('/');
        return slash < 0 ? string.Empty : normalized[..slash];
    }

    private static string EncodeCharacters(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var c in value)
        {
            if (char.IsAsciiLetterOrDigit(c) || c == '_' || c == '$') builder.Append(c);
            else builder.Append('_').Append(((int)c).ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return builder.ToString();
    }
}
