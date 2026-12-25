namespace SharpJs.Compiler.Metadata;

/// <summary>Roslyn 编译器生成类型的名称分类。只描述名称约定，不证明类型语义。</summary>
internal enum CompilerGeneratedTypeKind
{
    None,
    ClosureFrame,
    LambdaCache,
    DelegateCache,
    StateMachine,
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

    internal static bool IsDisplayClass(TypeInfo type)
    {
        var definition = UnwrapByRef(type);
        return TryDecodeType(definition.DefinitionName, out var generated) &&
            generated.Kind == CompilerGeneratedTypeKind.ClosureFrame;
    }

    /// <summary>取出 byref 或值类型形式的闭包帧，并确认它属于 Roslyn 的 DisplayClass。</summary>
    internal static bool TryGetDisplayClassFrame(TypeInfo type, out TypeInfo frame)
    {
        frame = UnwrapByRef(type);
        return TryDecodeType(frame.DefinitionName, out var generated) &&
            generated.Kind == CompilerGeneratedTypeKind.ClosureFrame;
    }

    /// <summary>按元数据身份比较两个闭包帧；缺少身份时退回完整显示名比较。</summary>
    internal static bool IsSameDisplayClass(TypeInfo left, TypeInfo right)
    {
        if (!IsDisplayClass(left) || !IsDisplayClass(right)) return false;
        if (left.Handle is not null && right.Handle is not null &&
            left.Handle == right.Handle && ReferenceEquals(left.Owner, right.Owner)) return true;
        return string.Equals(left.Display, right.Display, StringComparison.Ordinal);
    }

    internal static bool TryDecodeType(string raw, out CompilerGeneratedType generated)
    {
        generated = default;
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
        int end = raw.IndexOf('>');
        if (end <= 1) return false;
        var tail = raw.AsSpan(end + 1);
        if (tail.SequenceEqual("k__BackingField"))
        {
            generated = new(CompilerGeneratedFieldKind.BackingField, raw[1..end], string.Empty);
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

    internal static bool TryLocalFunction(string raw, out string ownerName, out string name, out string discriminator)
    {
        if (TryDecodeMethod(raw, out var generated) && generated.Kind == CompilerGeneratedMethodKind.LocalFunction)
        {
            ownerName = generated.OwnerName;
            name = generated.Name;
            discriminator = generated.Discriminator;
            return true;
        }
        ownerName = name = discriminator = string.Empty;
        return false;
    }

    private static TypeInfo UnwrapByRef(TypeInfo type) =>
        TypeShapeInfo.IsByReference(type, out var element) ? element : type;
}
