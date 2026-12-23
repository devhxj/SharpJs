using System.Security.Cryptography;
using System.Text;

namespace SharpJs.Compiler.Emit;

/// <summary>
/// Deterministic JavaScript identifier escaping and relative module specifier computation (GOAL §4.2, §5.4).
/// </summary>
public static class JsNaming
{
    public static string EscapeIdentifier(string name) => JsIdentifier.Escape(name);

    public static string EscapeModuleMember(string name) => JsIdentifier.ModuleMember(name);

    internal static string AllocateParameter(string rawName, HashSet<string> used, IReadOnlySet<string>? moduleNames)
    {
        var stem = EscapeIdentifier(rawName);
        if (JsIdentifier.IsEmitterName(stem) || rawName.StartsWith('$'))
            stem = "$arg_" + stem;

        var name = stem;
        for (var suffix = 1; moduleNames?.Contains(name) == true || !used.Add(name); suffix++)
            name = stem + "$" + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return name;
    }

    /// <summary>Escapes a compiler-generated cross-module setter name for a field.</summary>
    public static string SetterName(string fieldName) => "__set_" + JsIdentifier.EncodeCharacters(fieldName);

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
}
