using System.Security.Cryptography;
using System.Text;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>
/// Deterministic JavaScript identifier escaping and relative module specifier computation (GOAL §4.2, §5.4).
/// </summary>
public static class JsNaming
{
    internal const string LocalNamePrefix = "$local$";
    internal const string LambdaNamePrefix = "$lambda$";
    internal const string BackingFieldPrefix = "$backing$";
    internal const string CachedDelegatePrefix = "$cached$";
    internal const string StaticFieldPrefix = "$s_";
    internal const string ClosureTypeSuffix = "$Closure";
    internal const string LambdaCacheSuffix = "$Lambdas";
    internal const string DelegateCacheSuffix = "$Delegates";
    internal const string StateTypeSuffix = "$State";
    internal const string StateFieldName = "$state";
    internal const string CurrentFieldName = "$current";
    internal const string BuilderFieldName = "$builder";
    internal const string ReceiverFieldName = "$receiver";
    internal const string InitialThreadIdFieldName = "$initialThreadId";
    internal const string SingletonFieldName = "$singleton";
    internal const string AwaiterFieldPrefix = "$awaiter";
    internal const string CallbackFieldPrefix = "$callback";

    /// <summary>把已解码的 Roslyn 类型名映射为 JS 类名片段；非生成类型返回 null。</summary>
    internal static string? GeneratedTypeName(CompilerGeneratedType generated) => generated.Kind switch
    {
        CompilerGeneratedTypeKind.ClosureFrame => generated.OwnerName + ClosureTypeSuffix + generated.Name,
        CompilerGeneratedTypeKind.LambdaCache => generated.OwnerName + LambdaCacheSuffix,
        CompilerGeneratedTypeKind.DelegateCache => generated.OwnerName + DelegateCacheSuffix,
        CompilerGeneratedTypeKind.StateMachine =>
            generated.OwnerName + "$" + generated.Name + StateTypeSuffix + generated.Discriminator,
        _ => null,
    };

    /// <summary>把已解码的 Roslyn 方法名映射为 JS 函数名片段；普通方法返回 null。</summary>
    internal static string? GeneratedMethodName(CompilerGeneratedMethod generated) => generated.Kind switch
    {
        CompilerGeneratedMethodKind.LocalFunction =>
            LocalNamePrefix + generated.OwnerName + "$" + generated.Name + "$" + generated.Discriminator,
        CompilerGeneratedMethodKind.Lambda =>
            LambdaNamePrefix + generated.OwnerName + "$" + generated.Name,
        _ => null,
    };

    /// <summary>把已解码的 Roslyn 字段名映射为 JS 属性名；普通字段返回 null。</summary>
    internal static string? GeneratedFieldName(CompilerGeneratedField generated) => generated.Kind switch
    {
        CompilerGeneratedFieldKind.State => StateFieldName,
        CompilerGeneratedFieldKind.Current => CurrentFieldName,
        CompilerGeneratedFieldKind.Builder => BuilderFieldName,
        CompilerGeneratedFieldKind.Receiver => ReceiverFieldName,
        CompilerGeneratedFieldKind.InitialThreadId => InitialThreadIdFieldName,
        CompilerGeneratedFieldKind.Singleton => SingletonFieldName,
        CompilerGeneratedFieldKind.Awaiter => AwaiterFieldPrefix + generated.Name,
        CompilerGeneratedFieldKind.Callback => CallbackFieldPrefix + generated.Name,
        CompilerGeneratedFieldKind.BackingField => BackingFieldPrefix + generated.Name,
        CompilerGeneratedFieldKind.HoistedLocal =>
            LocalNamePrefix + generated.Name + "$" + generated.Discriminator,
        CompilerGeneratedFieldKind.CachedDelegate =>
            CachedDelegatePrefix + generated.Name + "$" + generated.Discriminator,
        _ => null,
    };

    /// <summary>从发射后的名称中恢复局部变量命名所用的可读词干；无法识别时返回 null。</summary>
    internal static string? ReadableStem(string generatedName)
    {
        var text = generatedName;
        if (text.StartsWith(BackingFieldPrefix, StringComparison.Ordinal))
            text = text[BackingFieldPrefix.Length..];
        var end = text.LastIndexOf('$');
        if (text.StartsWith(LocalNamePrefix, StringComparison.Ordinal) && end > LocalNamePrefix.Length)
            text = text[LocalNamePrefix.Length..end];
        var name = text.Split("__", 2, StringSplitOptions.None)[0].TrimStart('_');
        if (name.Length == 0 || !char.IsAsciiLetter(name[0]) || !name.All(char.IsAsciiLetterOrDigit)) return null;
        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    /// <summary>内部类型名形如 <c>$Assembly_Type</c>；按最后一个下划线取类型段，保持既有变量命名结果。</summary>
    internal static string TypeStem(string generatedTypeName)
    {
        var separator = generatedTypeName.LastIndexOf('_');
        return separator < 0 ? generatedTypeName : generatedTypeName[(separator + 1)..];
    }

    /// <summary>将元数据名称转为可在 JS 局部作用域中使用的标识符。</summary>
    public static string EscapeIdentifier(string name) => JsIdentifier.Escape(name);

    /// <summary>转义模块成员名，避开编译器生成的绑定名称。</summary>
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
        => ModuleOutputPath.TryNormalize(rawPath, out normalizedPath, out reason, [Bindings.WhiteList.RuntimePath]);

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
