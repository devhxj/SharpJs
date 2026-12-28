namespace SharpJs.Web.CSS;

/// <summary>WebIDL 联合值：AnimationEffect、AnimationEffect[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheCollectionBuilder), nameof(StructuralCacheCollectionBuilder.Create))]
public readonly struct StructuralCache : System.Runtime.CompilerServices.IUnion, IEnumerable<AnimationEffect>
{
    /// <summary>将 AnimationEffect 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCache(AnimationEffect value);
    /// <summary>按 JS 可观察的值域读取 AnimationEffect。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AnimationEffect? AsAnimationEffect { [ESInline("typeof AnimationEffect === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AnimationEffect ? __arg1 : null")] get; }
    /// <summary>将 AnimationEffect 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCache(AnimationEffect value);

    /// <summary>将 AnimationEffect[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCache(AnimationEffect[] value);
    /// <summary>按 JS 可观察的值域读取 AnimationEffect[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AnimationEffect[]? AsAnimationEffectArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AnimationEffect[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCache(AnimationEffect[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<AnimationEffect> IEnumerable<AnimationEffect>.GetEnumerator()
        => ((IEnumerable<AnimationEffect>)(AsAnimationEffectArray ?? Array.Empty<AnimationEffect>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<AnimationEffect>)this).GetEnumerator();
}

/// <summary>为 StructuralCache 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCache Create(ReadOnlySpan<AnimationEffect> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：AnimationEffect、AnimationEffect[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WorkletAnimationEffectsCollectionBuilder), nameof(WorkletAnimationEffectsCollectionBuilder.Create))]
public readonly struct WorkletAnimationEffects : System.Runtime.CompilerServices.IUnion, IEnumerable<AnimationEffect>
{
    /// <summary>将 AnimationEffect 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkletAnimationEffects(AnimationEffect value);
    /// <summary>按 JS 可观察的值域读取 AnimationEffect。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AnimationEffect? AsAnimationEffect { [ESInline("typeof AnimationEffect === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AnimationEffect ? __arg1 : null")] get; }
    /// <summary>将 AnimationEffect 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkletAnimationEffects(AnimationEffect value);

    /// <summary>将 AnimationEffect[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkletAnimationEffects(AnimationEffect[] value);
    /// <summary>按 JS 可观察的值域读取 AnimationEffect[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AnimationEffect[]? AsAnimationEffectArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AnimationEffect[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkletAnimationEffects(AnimationEffect[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<AnimationEffect> IEnumerable<AnimationEffect>.GetEnumerator()
        => ((IEnumerable<AnimationEffect>)(AsAnimationEffectArray ?? Array.Empty<AnimationEffect>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<AnimationEffect>)this).GetEnumerator();
}

/// <summary>为 WorkletAnimationEffects 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WorkletAnimationEffectsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WorkletAnimationEffects Create(ReadOnlySpan<AnimationEffect> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：CSSStyleValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AppendValues : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendValues(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendValues(CSSStyleValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendValues(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendValues(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumberish、CSSKeywordish。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSColorAngle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorAngle(CSSNumberish value);
    /// <summary>按 JS 可观察的值域读取 CSSNumberish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumberish? AsCSSNumberish { [ESInline("(typeof __arg1 === \u0027number\u0027 || typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(CSSNumberish value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(double value);
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(CSSNumericValue value);

    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorAngle(CSSKeywordish value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordish? AsCSSKeywordish { [ESInline("(typeof __arg1 === \u0027string\u0027 || typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(CSSKeywordish value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(string value);
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorAngle(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumberish、CSSKeywordish。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSColorNumber : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorNumber(CSSNumberish value);
    /// <summary>按 JS 可观察的值域读取 CSSNumberish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumberish? AsCSSNumberish { [ESInline("(typeof __arg1 === \u0027number\u0027 || typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(CSSNumberish value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(double value);
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(CSSNumericValue value);

    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorNumber(CSSKeywordish value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordish? AsCSSKeywordish { [ESInline("(typeof __arg1 === \u0027string\u0027 || typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(CSSKeywordish value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(string value);
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorNumber(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumberish、CSSKeywordish。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSColorPercent : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorPercent(CSSNumberish value);
    /// <summary>按 JS 可观察的值域读取 CSSNumberish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumberish? AsCSSNumberish { [ESInline("(typeof __arg1 === \u0027number\u0027 || typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(CSSNumberish value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(double value);
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(CSSNumericValue value);

    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorPercent(CSSKeywordish value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordish? AsCSSKeywordish { [ESInline("(typeof __arg1 === \u0027string\u0027 || typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(CSSKeywordish value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(string value);
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorPercent(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumberish、CSSKeywordish。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSColorRGBComp : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorRGBComp(CSSNumberish value);
    /// <summary>按 JS 可观察的值域读取 CSSNumberish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumberish? AsCSSNumberish { [ESInline("(typeof __arg1 === \u0027number\u0027 || typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSNumberish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(CSSNumberish value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(double value);
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(CSSNumericValue value);

    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorRGBComp(CSSKeywordish value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordish? AsCSSKeywordish { [ESInline("(typeof __arg1 === \u0027string\u0027 || typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(CSSKeywordish value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(string value);
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorRGBComp(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSColorValue、CSSStyleValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSColorValueParseResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSColorValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorValueParseResult(CSSColorValue value);
    /// <summary>按 JS 可观察的值域读取 CSSColorValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSColorValue? AsCSSColorValue { [ESInline("typeof CSSColorValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSColorValue ? __arg1 : null")] get; }
    /// <summary>将 CSSColorValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorValueParseResult(CSSColorValue value);

    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSColorValueParseResult(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSColorValueParseResult(CSSStyleValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CSSKeywordValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSKeywordish : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSKeywordish(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSKeywordish(string value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSKeywordish(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSKeywordish(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、CSSNumericValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSNumberish : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSNumberish(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSNumberish(double value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSNumberish(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSNumberish(CSSNumericValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumericValue、CSSKeywordish。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSPerspectiveValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSPerspectiveValue(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPerspectiveValue(CSSNumericValue value);

    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSPerspectiveValue(CSSKeywordish value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordish。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordish? AsCSSKeywordish { [ESInline("(typeof __arg1 === \u0027string\u0027 || typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue) ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordish 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPerspectiveValue(CSSKeywordish value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPerspectiveValue(string value);
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPerspectiveValue(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ReadableStream。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSStringSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSStringSource(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSStringSource(string value);

    /// <summary>将 ReadableStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSStringSource(ReadableStream value);
    /// <summary>按 JS 可观察的值域读取 ReadableStream。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStream? AsReadableStream { [ESInline("typeof ReadableStream === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStream ? __arg1 : null")] get; }
    /// <summary>将 ReadableStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSStringSource(ReadableStream value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaList、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSStyleSheetInitMedia : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSStyleSheetInitMedia(MediaList value);
    /// <summary>按 JS 可观察的值域读取 MediaList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaList? AsMediaList { [ESInline("typeof MediaList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaList ? __arg1 : null")] get; }
    /// <summary>将 MediaList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSStyleSheetInitMedia(MediaList value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSStyleSheetInitMedia(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSStyleSheetInitMedia(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CSSStyleValue、CSSParserValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSToken : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSToken(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSToken(string value);

    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSToken(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSToken(CSSStyleValue value);

    /// <summary>将 CSSParserValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSToken(CSSParserValue value);
    /// <summary>按 JS 可观察的值域读取 CSSParserValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSParserValue? AsCSSParserValue { [ESInline("typeof CSSParserValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSParserValue ? __arg1 : null")] get; }
    /// <summary>将 CSSParserValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSToken(CSSParserValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CSSVariableReferenceValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSUnparsedSegment : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSUnparsedSegment(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSUnparsedSegment(string value);

    /// <summary>将 CSSVariableReferenceValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSUnparsedSegment(CSSVariableReferenceValue value);
    /// <summary>按 JS 可观察的值域读取 CSSVariableReferenceValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSVariableReferenceValue? AsCSSVariableReferenceValue { [ESInline("typeof CSSVariableReferenceValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSVariableReferenceValue ? __arg1 : null")] get; }
    /// <summary>将 CSSVariableReferenceValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSUnparsedSegment(CSSVariableReferenceValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSStyleValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetValues : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetValues(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetValues(CSSStyleValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetValues(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetValues(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSStyleValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue(CSSStyleValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSColorValue、CSSStyleValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue2 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSColorValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue2(CSSColorValue value);
    /// <summary>按 JS 可观察的值域读取 CSSColorValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSColorValue? AsCSSColorValue { [ESInline("typeof CSSColorValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSColorValue ? __arg1 : null")] get; }
    /// <summary>将 CSSColorValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue2(CSSColorValue value);

    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue2(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue2(CSSStyleValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、ProcessingInstruction。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue3 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue3(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue3(Element value);

    /// <summary>将 ProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue3(ProcessingInstruction value);
    /// <summary>按 JS 可观察的值域读取 ProcessingInstruction。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ProcessingInstruction? AsProcessingInstruction { [ESInline("typeof ProcessingInstruction === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ProcessingInstruction ? __arg1 : null")] get; }
    /// <summary>将 ProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue3(ProcessingInstruction value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSStyleValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StylePropertyMapAppendValues : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StylePropertyMapAppendValues(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StylePropertyMapAppendValues(CSSStyleValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StylePropertyMapAppendValues(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StylePropertyMapAppendValues(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSStyleValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StylePropertyMapSetValues : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StylePropertyMapSetValues(CSSStyleValue value);
    /// <summary>按 JS 可观察的值域读取 CSSStyleValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSStyleValue? AsCSSStyleValue { [ESInline("typeof CSSStyleValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSStyleValue ? __arg1 : null")] get; }
    /// <summary>将 CSSStyleValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StylePropertyMapSetValues(CSSStyleValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StylePropertyMapSetValues(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StylePropertyMapSetValues(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、ProcessingInstruction。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StyleSheetOwnerNode : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StyleSheetOwnerNode(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StyleSheetOwnerNode(Element value);

    /// <summary>将 ProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StyleSheetOwnerNode(ProcessingInstruction value);
    /// <summary>按 JS 可观察的值域读取 ProcessingInstruction。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ProcessingInstruction? AsProcessingInstruction { [ESInline("typeof ProcessingInstruction === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ProcessingInstruction ? __arg1 : null")] get; }
    /// <summary>将 ProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StyleSheetOwnerNode(ProcessingInstruction value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}
