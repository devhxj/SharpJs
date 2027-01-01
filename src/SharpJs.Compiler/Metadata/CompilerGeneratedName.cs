using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace SharpJs.Compiler.Metadata;

/// <summary>Roslyn 编译器生成类型的名称分类。只描述名称约定，不证明类型语义。</summary>
internal enum CompilerGeneratedTypeKind
{
    None,
    ClosureFrame,
    LambdaCache,
    DelegateCache,
    StateMachine,
    AnonymousType,
}

/// <summary>从类型全名解码出的词法归属、成员名和判别后缀。</summary>
internal readonly record struct CompilerGeneratedType(
    CompilerGeneratedTypeKind Kind,
    string OwnerName,
    string Name,
    string Discriminator);

/// <summary>Roslyn 编译器生成方法的名称分类。</summary>
internal enum CompilerGeneratedMethodKind
{
    None,
    LocalFunction,
    Lambda,
    TransparentGetter,
}

/// <summary>从方法名解码出的外层方法、局部名称和判别后缀。</summary>
internal readonly record struct CompilerGeneratedMethod(
    CompilerGeneratedMethodKind Kind,
    string OwnerName,
    string Name,
    string Discriminator);

/// <summary>Roslyn 编译器生成字段的名称分类。</summary>
internal enum CompilerGeneratedFieldKind
{
    None,
    State,
    Current,
    Builder,
    Receiver,
    InitialThreadId,
    Singleton,
    Awaiter,
    Callback,
    BackingField,
    PrimaryParameter,
    AnonymousField,
    HoistedLocal,
    CachedDelegate,
}

/// <summary>从字段名解码出的成员名称和判别后缀。</summary>
internal readonly record struct CompilerGeneratedField(
    CompilerGeneratedFieldKind Kind,
    string Name,
    string Discriminator);

/// <summary>解析 Roslyn 的私有名称约定，供局部函数发现、捕获验证和 JS 命名共用。</summary>
/// <remarks>
/// 名称只能筛选候选项。局部函数仍须验证声明位置、CompilerGenerated 特性、
/// 调用关系和捕获用途。生成目标名称时必须保留区分同名局部函数的后缀。
/// </remarks>
internal static class CompilerGeneratedName
{
    internal const string DisplayClassPrefix = "<>c__DisplayClass";

    /// <summary>状态机恢复时忽略 Roslyn 保留的临时名，避免覆盖已有的可读局部名。</summary>
    internal static bool IsTemporary(string name) => name.StartsWith("CS$", StringComparison.Ordinal);

    // 查询的透明标识符同时出现在形参、匿名类型字段和取值器中。只用于命名，
    // 不从生成名推断字段布局、读写副作用或匿名对象是否逃逸。
    internal static bool IsTransparentIdentifier(ReadOnlySpan<char> name) =>
        Numbered(name, "<>h__TransparentIdentifier");

    private static bool Numbered(ReadOnlySpan<char> name, ReadOnlySpan<char> prefix) =>
        name.Length > prefix.Length && name.StartsWith(prefix, StringComparison.Ordinal) &&
        !name[prefix.Length..].ContainsAnyExceptInRange('0', '9');

    internal static bool IsDisplayClass(TypeInfo type) => TryGetDisplayClassFrame(type, out _);

    /// <summary>核对不带泛型上下文的生成类型。缓存和捕获恢复还须分别检查布局与读写点。</summary>
    internal static bool IsGenerated(LoadedAssembly image, TypeDefinitionHandle type, CompilerGeneratedTypeKind kind)
    {
        if (!TryDecodeType(image.TypeName(type), out var generated) || generated.Kind != kind) return false;
        var reader = image.Metadata;
        var definition = reader.GetTypeDefinition(type);
        return definition.GetGenericParameters().Count == 0 &&
            definition.GetCustomAttributes().Any(a => image.AttributeTypeName(reader.GetCustomAttribute(a).Constructor) ==
                typeof(CompilerGeneratedAttribute).FullName);
    }

    /// <summary>取出 byref 或值类型形式的闭包帧，并确认它属于 Roslyn 的 DisplayClass。</summary>
    internal static bool TryGetDisplayClassFrame(TypeInfo type, out TypeInfo frame)
    {
        frame = UnwrapByRef(type);
        return TryDecodeType(frame.DefinitionName, out var generated) &&
            generated.Kind == CompilerGeneratedTypeKind.ClosureFrame;
    }

    /// <summary>比较同一方法组中捕获参数与局部帧的签名，避免混用同名帧或不同的闭合实例。</summary>
    internal static bool IsSameDisplayClass(TypeInfo left, TypeInfo right)
    {
        if (!TryGetDisplayClassFrame(left, out var a) || !TryGetDisplayClassFrame(right, out var b))
            return false;
        return TypeShapeInfo.SameSignature(a, b);
    }

    internal static bool TryDecodeType(string raw, out CompilerGeneratedType generated)
    {
        generated = default;
        const string anonymous = "<>f__AnonymousType";
        if (raw.StartsWith(anonymous, StringComparison.Ordinal))
        {
            var simple = SignatureSyntax.StripArity(raw);
            if (!Numbered(simple, anonymous)) return false;
            generated = new(CompilerGeneratedTypeKind.AnonymousType, string.Empty, string.Empty, simple[anonymous.Length..]);
            return true;
        }
        int separator = raw.LastIndexOf('/');
        if (separator < 0) return false;
        var nested = raw[(separator + 1)..];
        var owner = raw[..separator];
        if (nested.StartsWith(DisplayClassPrefix, StringComparison.Ordinal))
        {
            generated = new(CompilerGeneratedTypeKind.ClosureFrame, owner, nested[DisplayClassPrefix.Length..], string.Empty);
            return true;
        }
        if (nested == "<>c")
        {
            generated = new(CompilerGeneratedTypeKind.LambdaCache, owner, string.Empty, string.Empty);
            return true;
        }
        if (nested == "<>O")
        {
            generated = new(CompilerGeneratedTypeKind.DelegateCache, owner, string.Empty, string.Empty);
            return true;
        }
        int end = nested.LastIndexOf(">d__", StringComparison.Ordinal);
        if (end > 1)
        {
            generated = new(CompilerGeneratedTypeKind.StateMachine, owner, nested[1..end], nested[(end + 4)..]);
            return true;
        }
        return false;
    }

    internal static bool TryDecodeMethod(string raw, out CompilerGeneratedMethod generated)
    {
        generated = default;
        if (raw.StartsWith("get_", StringComparison.Ordinal) && IsTransparentIdentifier(raw.AsSpan(4)))
        {
            generated = new(CompilerGeneratedMethodKind.TransparentGetter, string.Empty, raw[4..], string.Empty);
            return true;
        }
        if (!raw.StartsWith('<')) return false;
        const string localMarker = ">g__";
        int split = raw.IndexOf(localMarker, StringComparison.Ordinal);
        int end = raw.LastIndexOf('|');
        if (split >= 2 && end > split + localMarker.Length)
        {
            generated = new(CompilerGeneratedMethodKind.LocalFunction,
                raw[1..split], raw[(split + localMarker.Length)..end], raw[(end + 1)..]);
            return true;
        }
        int marker = raw.IndexOf(">b__", StringComparison.Ordinal);
        if (marker > 1)
        {
            generated = new(CompilerGeneratedMethodKind.Lambda, raw[1..marker], raw[(marker + 4)..], string.Empty);
            return true;
        }
        return false;
    }

    internal static bool TryDecodeField(string raw, out CompilerGeneratedField generated)
    {
        generated = default;
        if (!raw.StartsWith('<')) return false;
        switch (raw)
        {
            case "<>1__state": generated = new(CompilerGeneratedFieldKind.State, string.Empty, string.Empty); return true;
            case "<>2__current": generated = new(CompilerGeneratedFieldKind.Current, string.Empty, string.Empty); return true;
            case "<>t__builder": generated = new(CompilerGeneratedFieldKind.Builder, string.Empty, string.Empty); return true;
            case "<>4__this": generated = new(CompilerGeneratedFieldKind.Receiver, string.Empty, string.Empty); return true;
            case "<>l__initialThreadId": generated = new(CompilerGeneratedFieldKind.InitialThreadId, string.Empty, string.Empty); return true;
            case "<>9": generated = new(CompilerGeneratedFieldKind.Singleton, string.Empty, string.Empty); return true;
        }
        if (raw.StartsWith("<>u__", StringComparison.Ordinal))
        {
            generated = new(CompilerGeneratedFieldKind.Awaiter, raw[5..], string.Empty);
            return true;
        }
        if (raw.StartsWith("<>9__", StringComparison.Ordinal))
        {
            generated = new(CompilerGeneratedFieldKind.Callback, raw[5..], string.Empty);
            return true;
        }
        // 匿名字段的键可以嵌套透明标识符。缓存委托则相反，尖括号可能出现在
        // 字段序号之后的局部函数名中，不能用最后一个 '>' 分隔所有生成字段。
        const string anonymousSuffix = ">i__Field";
        if (raw.Length > anonymousSuffix.Length + 1 && raw.EndsWith(anonymousSuffix, StringComparison.Ordinal))
        {
            generated = new(CompilerGeneratedFieldKind.AnonymousField, raw[1..^anonymousSuffix.Length], string.Empty);
            return true;
        }
        int end = raw.IndexOf('>');
        if (end <= 1) return false;
        var tail = raw.AsSpan(end + 1);
        if (tail.SequenceEqual("k__BackingField"))
        {
            generated = new(CompilerGeneratedFieldKind.BackingField, raw[1..end], string.Empty);
            return true;
        }
        // Roslyn 将被实例成员捕获的主构造器参数存为 <name>P。它没有对应的属性，
        // 仅在分配 JS 字段名时恢复参数拼写，不参与自动属性和 Shape 的布局识别。
        if (tail.SequenceEqual("P"))
        {
            generated = new(CompilerGeneratedFieldKind.PrimaryParameter, raw[1..end], string.Empty);
            return true;
        }
        if (tail.StartsWith("5__", StringComparison.Ordinal))
        {
            generated = new(CompilerGeneratedFieldKind.HoistedLocal, raw[1..end], tail[3..].ToString());
            return true;
        }
        if (tail.StartsWith("__", StringComparison.Ordinal) && int.TryParse(raw.AsSpan(1, end - 1), out _))
        {
            generated = new(CompilerGeneratedFieldKind.CachedDelegate, tail[2..].ToString(), raw[1..end]);
            return true;
        }
        return false;
    }

    private static TypeInfo UnwrapByRef(TypeInfo type) =>
        TypeShapeInfo.IsByReference(type, out var element) ? element : type;
}
