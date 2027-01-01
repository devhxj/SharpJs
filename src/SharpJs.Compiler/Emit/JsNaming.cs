using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using SharpJs.Compiler.Dispatching;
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

    private static string ParameterName(string raw) =>
        CompilerGeneratedName.IsTransparentIdentifier(raw) ? "row" : raw;

    /// <summary>把已解码的 Roslyn 类型名映射为 JS 类名片段；非生成类型返回 null。</summary>
    internal static string? GeneratedTypeName(CompilerGeneratedType generated) => generated.Kind switch
    {
        CompilerGeneratedTypeKind.ClosureFrame => generated.OwnerName + ClosureTypeSuffix + generated.Name,
        CompilerGeneratedTypeKind.LambdaCache => generated.OwnerName + LambdaCacheSuffix,
        CompilerGeneratedTypeKind.DelegateCache => generated.OwnerName + DelegateCacheSuffix,
        CompilerGeneratedTypeKind.AnonymousType => "AnonymousType" + generated.Discriminator,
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
        CompilerGeneratedMethodKind.TransparentGetter => "get_" + ParameterName(generated.Name),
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
        CompilerGeneratedFieldKind.PrimaryParameter => generated.Name,
        CompilerGeneratedFieldKind.AnonymousField => ParameterName(generated.Name),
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

    /// <summary>将元数据名称转为可在 JS 局部作用域中使用的标识符。</summary>
    public static string EscapeIdentifier(string name) => JsIdentifier.Escape(name);

    /// <summary>接口可由互相不可见的模块分别使用，合成槽的限定名必须能独立还原出程序集、类型和实参边界。</summary>
    internal static string SlotOwner(MethodDispatch.Owner owner)
    {
        var type = SlotPart(owner.Assembly.TypeName(owner.Type));
        // 若类型以两个十六进制数码开头，单个下划线会与程序集名的末尾转义混淆。
        var separator = type.Length >= 2 && char.IsAsciiHexDigit(type[0]) && char.IsAsciiHexDigit(type[1]) ? "$" : "_";
        var name = "$" + SlotPart(owner.Assembly.Name) + separator + type;
        return owner.Inst.TypeArgs.IsDefaultOrEmpty ? name : name + "__" + SlotArguments(owner.Inst.TypeArgs);
    }

    internal static string SlotArguments(ImmutableArray<TypeInfo> arguments) =>
        string.Join("__", arguments.Select(static argument => SlotPart(argument.SignatureIdentity)));

    // 每个非字母数字字节（包括原始下划线）固定占 _XX，双下划线只会出现在实参之间。
    private static string SlotPart(string value)
    {
        if (value.All(char.IsAsciiLetterOrDigit)) return value;
        var result = new StringBuilder(value.Length);
        foreach (var b in Encoding.UTF8.GetBytes(value))
        {
            if (char.IsAsciiLetterOrDigit((char)b)) result.Append((char)b);
            else result.Append('_').Append(b.ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return result.ToString();
    }

    /// <summary>签名顺序固定实参位置。先保留原名，避免前一个参数的后缀抢占后一个参数。</summary>
    internal static string[] AllocateParameters(string[] names, JsNameScope scope)
    {
        if (names.Length == 0) return names;
        var result = new string[names.Length];
        // 先分配源参数，确保透明标识符的可读名不会挤占用户声明的同名参数。
        IEnumerable<int> order = Enumerable.Range(0, names.Length);
        if (names.Length > 1 && Array.Exists(names, static name => CompilerGeneratedName.IsTransparentIdentifier(name)))
            order = order.OrderBy(i => CompilerGeneratedName.IsTransparentIdentifier(names[i]));
        foreach (var (index, name) in scope.DeclareNumbered(order, i => EscapeIdentifier(ParameterName(names[i]))))
            result[index] = name;
        return result;
    }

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

    /// <summary>Validates and normalizes an <c>[Chunk]</c> relative output path.</summary>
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
