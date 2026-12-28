namespace SharpJs.Web;

/// <summary>WebIDL 联合值：RouterRule、RouterRule[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(AddRoutesRulesCollectionBuilder), nameof(AddRoutesRulesCollectionBuilder.Create))]
public readonly struct AddRoutesRules : System.Runtime.CompilerServices.IUnion, IEnumerable<RouterRule>
{
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddRoutesRules(RouterRule value);
    /// <summary>按 JS 可观察的值域读取 RouterRule。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule? AsRouterRule { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddRoutesRules(RouterRule value);

    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddRoutesRules(RouterRule[] value);
    /// <summary>按 JS 可观察的值域读取 RouterRule[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule[]? AsRouterRuleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddRoutesRules(RouterRule[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RouterRule> IEnumerable<RouterRule>.GetEnumerator()
        => ((IEnumerable<RouterRule>)(AsRouterRuleArray ?? Array.Empty<RouterRule>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RouterRule>)this).GetEnumerator();
}

/// <summary>为 AddRoutesRules 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class AddRoutesRulesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static AddRoutesRules Create(ReadOnlySpan<RouterRule> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、UUID[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(AllowedBluetoothDeviceAllowedServicesCollectionBuilder), nameof(AllowedBluetoothDeviceAllowedServicesCollectionBuilder.Create))]
public readonly struct AllowedBluetoothDeviceAllowedServices : System.Runtime.CompilerServices.IUnion, IEnumerable<UUID>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AllowedBluetoothDeviceAllowedServices(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowedBluetoothDeviceAllowedServices(string value);

    /// <summary>将 UUID[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AllowedBluetoothDeviceAllowedServices(UUID[] value);
    /// <summary>按 JS 可观察的值域读取 UUID[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern UUID[]? AsUUIDArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 UUID[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowedBluetoothDeviceAllowedServices(UUID[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<UUID> IEnumerable<UUID>.GetEnumerator()
        => ((IEnumerable<UUID>)(AsUUIDArray ?? Array.Empty<UUID>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<UUID>)this).GetEnumerator();
}

/// <summary>为 AllowedBluetoothDeviceAllowedServices 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class AllowedBluetoothDeviceAllowedServicesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static AllowedBluetoothDeviceAllowedServices Create(ReadOnlySpan<UUID> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：RequestInfo、RequestInfo[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(BackgroundFetchManagerFetchRequestsCollectionBuilder), nameof(BackgroundFetchManagerFetchRequestsCollectionBuilder.Create))]
public readonly struct BackgroundFetchManagerFetchRequests : System.Runtime.CompilerServices.IUnion, IEnumerable<RequestInfo>
{
    /// <summary>将 RequestInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BackgroundFetchManagerFetchRequests(RequestInfo value);
    /// <summary>按 JS 可观察的值域读取 RequestInfo。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RequestInfo? AsRequestInfo { [ESInline("(typeof Request === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Request || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 RequestInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BackgroundFetchManagerFetchRequests(RequestInfo value);
    /// <summary>将 Request 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BackgroundFetchManagerFetchRequests(Request value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BackgroundFetchManagerFetchRequests(string value);

    /// <summary>将 RequestInfo[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BackgroundFetchManagerFetchRequests(RequestInfo[] value);
    /// <summary>按 JS 可观察的值域读取 RequestInfo[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RequestInfo[]? AsRequestInfoArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RequestInfo[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BackgroundFetchManagerFetchRequests(RequestInfo[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RequestInfo> IEnumerable<RequestInfo>.GetEnumerator()
        => ((IEnumerable<RequestInfo>)(AsRequestInfoArray ?? Array.Empty<RequestInfo>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RequestInfo>)this).GetEnumerator();
}

/// <summary>为 BackgroundFetchManagerFetchRequests 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class BackgroundFetchManagerFetchRequestsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static BackgroundFetchManagerFetchRequests Create(ReadOnlySpan<RequestInfo> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：CompositeOperationOrAuto、CompositeOperationOrAuto[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(BasePropertyIndexedKeyframeCompositeCollectionBuilder), nameof(BasePropertyIndexedKeyframeCompositeCollectionBuilder.Create))]
public readonly struct BasePropertyIndexedKeyframeComposite : System.Runtime.CompilerServices.IUnion, IEnumerable<CompositeOperationOrAuto>
{
    /// <summary>将 CompositeOperationOrAuto 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeComposite(CompositeOperationOrAuto value);
    /// <summary>按 JS 可观察的值域读取 CompositeOperationOrAuto。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CompositeOperationOrAuto? AsCompositeOperationOrAuto { [ESInline("[\u0022replace\u0022,\u0022add\u0022,\u0022accumulate\u0022,\u0022auto\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CompositeOperationOrAuto 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeComposite(CompositeOperationOrAuto value);

    /// <summary>将 CompositeOperationOrAuto[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeComposite(CompositeOperationOrAuto[] value);
    /// <summary>按 JS 可观察的值域读取 CompositeOperationOrAuto[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CompositeOperationOrAuto[]? AsCompositeOperationOrAutoArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CompositeOperationOrAuto[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeComposite(CompositeOperationOrAuto[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<CompositeOperationOrAuto> IEnumerable<CompositeOperationOrAuto>.GetEnumerator()
        => ((IEnumerable<CompositeOperationOrAuto>)(AsCompositeOperationOrAutoArray ?? Array.Empty<CompositeOperationOrAuto>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<CompositeOperationOrAuto>)this).GetEnumerator();
}

/// <summary>为 BasePropertyIndexedKeyframeComposite 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class BasePropertyIndexedKeyframeCompositeCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static BasePropertyIndexedKeyframeComposite Create(ReadOnlySpan<CompositeOperationOrAuto> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(BasePropertyIndexedKeyframeEasingCollectionBuilder), nameof(BasePropertyIndexedKeyframeEasingCollectionBuilder.Create))]
public readonly struct BasePropertyIndexedKeyframeEasing : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeEasing(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeEasing(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeEasing(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeEasing(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 BasePropertyIndexedKeyframeEasing 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class BasePropertyIndexedKeyframeEasingCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static BasePropertyIndexedKeyframeEasing Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double?、double?[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(BasePropertyIndexedKeyframeOffsetCollectionBuilder), nameof(BasePropertyIndexedKeyframeOffsetCollectionBuilder.Create))]
public readonly struct BasePropertyIndexedKeyframeOffset : System.Runtime.CompilerServices.IUnion, IEnumerable<double?>
{
    /// <summary>将 double? 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeOffset(double? value);
    /// <summary>按 JS 可观察的值域读取 double?。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double? 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeOffset(double? value);

    /// <summary>将 double?[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BasePropertyIndexedKeyframeOffset(double?[] value);
    /// <summary>按 JS 可观察的值域读取 double?[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double?[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double?[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BasePropertyIndexedKeyframeOffset(double?[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double?> IEnumerable<double?>.GetEnumerator()
        => ((IEnumerable<double?>)(AsDoubleArray ?? Array.Empty<double?>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double?>)this).GetEnumerator();
}

/// <summary>为 BasePropertyIndexedKeyframeOffset 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class BasePropertyIndexedKeyframeOffsetCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static BasePropertyIndexedKeyframeOffset Create(ReadOnlySpan<double?> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(CSSFontFeatureValuesMapSetValuesCollectionBuilder), nameof(CSSFontFeatureValuesMapSetValuesCollectionBuilder.Create))]
public readonly struct CSSFontFeatureValuesMapSetValues : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSFontFeatureValuesMapSetValues(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSFontFeatureValuesMapSetValues(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSFontFeatureValuesMapSetValues(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSFontFeatureValuesMapSetValues(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 CSSFontFeatureValuesMapSetValues 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class CSSFontFeatureValuesMapSetValuesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static CSSFontFeatureValuesMapSetValues Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、DOMPointInit、CanvasRenderingContext2DRoundRectRadii[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(CanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder), nameof(CanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder.Create))]
public readonly struct CanvasRenderingContext2DRoundRectRadiiValue : System.Runtime.CompilerServices.IUnion, IEnumerable<CanvasRenderingContext2DRoundRectRadii>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DRoundRectRadiiValue(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DRoundRectRadiiValue(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DRoundRectRadiiValue(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DRoundRectRadiiValue(DOMPointInit value);

    /// <summary>将 CanvasRenderingContext2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DRoundRectRadiiValue(CanvasRenderingContext2DRoundRectRadii[] value);
    /// <summary>按 JS 可观察的值域读取 CanvasRenderingContext2DRoundRectRadii[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasRenderingContext2DRoundRectRadii[]? AsCanvasRenderingContext2DRoundRectRadiiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CanvasRenderingContext2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DRoundRectRadiiValue(CanvasRenderingContext2DRoundRectRadii[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<CanvasRenderingContext2DRoundRectRadii> IEnumerable<CanvasRenderingContext2DRoundRectRadii>.GetEnumerator()
        => ((IEnumerable<CanvasRenderingContext2DRoundRectRadii>)(AsCanvasRenderingContext2DRoundRectRadiiArray ?? Array.Empty<CanvasRenderingContext2DRoundRectRadii>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<CanvasRenderingContext2DRoundRectRadii>)this).GetEnumerator();
}

/// <summary>为 CanvasRenderingContext2DRoundRectRadiiValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class CanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static CanvasRenderingContext2DRoundRectRadiiValue Create(ReadOnlySpan<CanvasRenderingContext2DRoundRectRadii> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]、ConstrainDOMStringParameters。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ConstrainDOMStringCollectionBuilder), nameof(ConstrainDOMStringCollectionBuilder.Create))]
public readonly struct ConstrainDOMString : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMString(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMString(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMString(string[] value);

    /// <summary>将 ConstrainDOMStringParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMString(ConstrainDOMStringParameters value);
    /// <summary>按 JS 可观察的值域读取 ConstrainDOMStringParameters。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainDOMStringParameters? AsConstrainDOMStringParameters { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainDOMStringParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMString(ConstrainDOMStringParameters value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 ConstrainDOMString 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ConstrainDOMStringCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static ConstrainDOMString Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ConstrainDOMStringParametersExactCollectionBuilder), nameof(ConstrainDOMStringParametersExactCollectionBuilder.Create))]
public readonly struct ConstrainDOMStringParametersExact : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMStringParametersExact(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMStringParametersExact(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMStringParametersExact(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMStringParametersExact(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 ConstrainDOMStringParametersExact 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ConstrainDOMStringParametersExactCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static ConstrainDOMStringParametersExact Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ConstrainDOMStringParametersIdealCollectionBuilder), nameof(ConstrainDOMStringParametersIdealCollectionBuilder.Create))]
public readonly struct ConstrainDOMStringParametersIdeal : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMStringParametersIdeal(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMStringParametersIdeal(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDOMStringParametersIdeal(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDOMStringParametersIdeal(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 ConstrainDOMStringParametersIdeal 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ConstrainDOMStringParametersIdealCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static ConstrainDOMStringParametersIdeal Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Point2D[]、ConstrainPoint2DParameters。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ConstrainPoint2DCollectionBuilder), nameof(ConstrainPoint2DCollectionBuilder.Create))]
public readonly struct ConstrainPoint2D : System.Runtime.CompilerServices.IUnion, IEnumerable<Point2D>
{
    /// <summary>将 Point2D[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainPoint2D(Point2D[] value);
    /// <summary>按 JS 可观察的值域读取 Point2D[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Point2D[]? AsPoint2DArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Point2D[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainPoint2D(Point2D[] value);

    /// <summary>将 ConstrainPoint2DParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainPoint2D(ConstrainPoint2DParameters value);
    /// <summary>按 JS 可观察的值域读取 ConstrainPoint2DParameters。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainPoint2DParameters? AsConstrainPoint2DParameters { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainPoint2DParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainPoint2D(ConstrainPoint2DParameters value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<Point2D> IEnumerable<Point2D>.GetEnumerator()
        => ((IEnumerable<Point2D>)(AsPoint2DArray ?? Array.Empty<Point2D>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<Point2D>)this).GetEnumerator();
}

/// <summary>为 ConstrainPoint2D 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ConstrainPoint2DCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static ConstrainPoint2D Create(ReadOnlySpan<Point2D> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(CrossOriginStorageGetFileHandleOptionsOriginsCollectionBuilder), nameof(CrossOriginStorageGetFileHandleOptionsOriginsCollectionBuilder.Create))]
public readonly struct CrossOriginStorageGetFileHandleOptionsOrigins : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CrossOriginStorageGetFileHandleOptionsOrigins(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CrossOriginStorageGetFileHandleOptionsOrigins(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CrossOriginStorageGetFileHandleOptionsOrigins(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CrossOriginStorageGetFileHandleOptionsOrigins(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 CrossOriginStorageGetFileHandleOptionsOrigins 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class CrossOriginStorageGetFileHandleOptionsOriginsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static CrossOriginStorageGetFileHandleOptionsOrigins Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、double[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DOMMatrixInitValueCollectionBuilder), nameof(DOMMatrixInitValueCollectionBuilder.Create))]
public readonly struct DOMMatrixInitValue : System.Runtime.CompilerServices.IUnion, IEnumerable<double>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMMatrixInitValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMMatrixInitValue(string value);

    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMMatrixInitValue(double[] value);
    /// <summary>按 JS 可观察的值域读取 double[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMMatrixInitValue(double[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double> IEnumerable<double>.GetEnumerator()
        => ((IEnumerable<double>)(AsDoubleArray ?? Array.Empty<double>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double>)this).GetEnumerator();
}

/// <summary>为 DOMMatrixInitValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DOMMatrixInitValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DOMMatrixInitValue Create(ReadOnlySpan<double> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、double[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DOMMatrixReadOnlyInitCollectionBuilder), nameof(DOMMatrixReadOnlyInitCollectionBuilder.Create))]
public readonly struct DOMMatrixReadOnlyInit : System.Runtime.CompilerServices.IUnion, IEnumerable<double>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMMatrixReadOnlyInit(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMMatrixReadOnlyInit(string value);

    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMMatrixReadOnlyInit(double[] value);
    /// <summary>按 JS 可观察的值域读取 double[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMMatrixReadOnlyInit(double[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double> IEnumerable<double>.GetEnumerator()
        => ((IEnumerable<double>)(AsDoubleArray ?? Array.Empty<double>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double>)this).GetEnumerator();
}

/// <summary>为 DOMMatrixReadOnlyInit 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DOMMatrixReadOnlyInitCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DOMMatrixReadOnlyInit Create(ReadOnlySpan<double> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double?、double?[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DefaultValueCollectionBuilder), nameof(DefaultValueCollectionBuilder.Create))]
public readonly struct DefaultValue : System.Runtime.CompilerServices.IUnion, IEnumerable<double?>
{
    /// <summary>将 double? 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValue(double? value);
    /// <summary>按 JS 可观察的值域读取 double?。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double? 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValue(double? value);

    /// <summary>将 double?[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValue(double?[] value);
    /// <summary>按 JS 可观察的值域读取 double?[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double?[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double?[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValue(double?[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double?> IEnumerable<double?>.GetEnumerator()
        => ((IEnumerable<double?>)(AsDoubleArray ?? Array.Empty<double?>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double?>)this).GetEnumerator();
}

/// <summary>为 DefaultValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DefaultValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DefaultValue Create(ReadOnlySpan<double?> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：CompositeOperationOrAuto、CompositeOperationOrAuto[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DefaultValueValue2CollectionBuilder), nameof(DefaultValueValue2CollectionBuilder.Create))]
public readonly struct DefaultValueValue2 : System.Runtime.CompilerServices.IUnion, IEnumerable<CompositeOperationOrAuto>
{
    /// <summary>将 CompositeOperationOrAuto 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue2(CompositeOperationOrAuto value);
    /// <summary>按 JS 可观察的值域读取 CompositeOperationOrAuto。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CompositeOperationOrAuto? AsCompositeOperationOrAuto { [ESInline("[\u0022replace\u0022,\u0022add\u0022,\u0022accumulate\u0022,\u0022auto\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CompositeOperationOrAuto 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue2(CompositeOperationOrAuto value);

    /// <summary>将 CompositeOperationOrAuto[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue2(CompositeOperationOrAuto[] value);
    /// <summary>按 JS 可观察的值域读取 CompositeOperationOrAuto[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CompositeOperationOrAuto[]? AsCompositeOperationOrAutoArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CompositeOperationOrAuto[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue2(CompositeOperationOrAuto[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<CompositeOperationOrAuto> IEnumerable<CompositeOperationOrAuto>.GetEnumerator()
        => ((IEnumerable<CompositeOperationOrAuto>)(AsCompositeOperationOrAutoArray ?? Array.Empty<CompositeOperationOrAuto>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<CompositeOperationOrAuto>)this).GetEnumerator();
}

/// <summary>为 DefaultValueValue2 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DefaultValueValue2CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DefaultValueValue2 Create(ReadOnlySpan<CompositeOperationOrAuto> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DefaultValueValue3CollectionBuilder), nameof(DefaultValueValue3CollectionBuilder.Create))]
public readonly struct DefaultValueValue3 : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue3(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue3(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue3(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue3(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 DefaultValueValue3 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DefaultValueValue3CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DefaultValueValue3 Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(DefaultValueValueCollectionBuilder), nameof(DefaultValueValueCollectionBuilder.Create))]
public readonly struct DefaultValueValue : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DefaultValueValue(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DefaultValueValue(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 DefaultValueValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class DefaultValueValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static DefaultValueValue Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(FilePickerAcceptTypeAcceptValueCollectionBuilder), nameof(FilePickerAcceptTypeAcceptValueCollectionBuilder.Create))]
public readonly struct FilePickerAcceptTypeAcceptValue : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FilePickerAcceptTypeAcceptValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FilePickerAcceptTypeAcceptValue(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FilePickerAcceptTypeAcceptValue(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FilePickerAcceptTypeAcceptValue(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 FilePickerAcceptTypeAcceptValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class FilePickerAcceptTypeAcceptValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static FilePickerAcceptTypeAcceptValue Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Float32Array、GLfloat[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(Float32ListCollectionBuilder), nameof(Float32ListCollectionBuilder.Create))]
public readonly struct Float32List : System.Runtime.CompilerServices.IUnion, IEnumerable<GLfloat>
{
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Float32List(Float32Array value);
    /// <summary>按 JS 可观察的值域读取 Float32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float32Array? AsFloat32Array { [ESInline("typeof Float32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float32Array ? __arg1 : null")] get; }
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Float32List(Float32Array value);

    /// <summary>将 GLfloat[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Float32List(GLfloat[] value);
    /// <summary>按 JS 可观察的值域读取 GLfloat[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLfloat[]? AsGLfloatArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLfloat[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Float32List(GLfloat[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLfloat> IEnumerable<GLfloat>.GetEnumerator()
        => ((IEnumerable<GLfloat>)(AsGLfloatArray ?? Array.Empty<GLfloat>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLfloat>)this).GetEnumerator();
}

/// <summary>为 Float32List 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class Float32ListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static Float32List Create(ReadOnlySpan<GLfloat> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string[][]、Dictionary&lt;string, string&gt;。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(HeadersInitCollectionBuilder), nameof(HeadersInitCollectionBuilder.Create))]
public readonly struct HeadersInit : System.Runtime.CompilerServices.IUnion, IEnumerable<string[]>
{
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HeadersInit(string[][] value);
    /// <summary>按 JS 可观察的值域读取 string[][]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[][]? AsStringArrayArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HeadersInit(string[][] value);

    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HeadersInit(Dictionary<string, string> value);
    /// <summary>按 JS 可观察的值域读取 Dictionary&lt;string, string&gt;。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Dictionary<string, string>? AsDictionaryStringString { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HeadersInit(Dictionary<string, string> value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string[]> IEnumerable<string[]>.GetEnumerator()
        => ((IEnumerable<string[]>)(AsStringArrayArray ?? Array.Empty<string[]>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string[]>)this).GetEnumerator();
}

/// <summary>为 HeadersInit 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class HeadersInitCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static HeadersInit Create(ReadOnlySpan<string[]> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(IDBDatabaseTransactionStoreNamesCollectionBuilder), nameof(IDBDatabaseTransactionStoreNamesCollectionBuilder.Create))]
public readonly struct IDBDatabaseTransactionStoreNames : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBDatabaseTransactionStoreNames(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBDatabaseTransactionStoreNames(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBDatabaseTransactionStoreNames(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBDatabaseTransactionStoreNames(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 IDBDatabaseTransactionStoreNames 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class IDBDatabaseTransactionStoreNamesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static IDBDatabaseTransactionStoreNames Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(IDBObjectStoreCreateIndexKeyPathCollectionBuilder), nameof(IDBObjectStoreCreateIndexKeyPathCollectionBuilder.Create))]
public readonly struct IDBObjectStoreCreateIndexKeyPath : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBObjectStoreCreateIndexKeyPath(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBObjectStoreCreateIndexKeyPath(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBObjectStoreCreateIndexKeyPath(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBObjectStoreCreateIndexKeyPath(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 IDBObjectStoreCreateIndexKeyPath 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class IDBObjectStoreCreateIndexKeyPathCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static IDBObjectStoreCreateIndexKeyPath Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(IDBObjectStoreParametersKeyPathCollectionBuilder), nameof(IDBObjectStoreParametersKeyPathCollectionBuilder.Create))]
public readonly struct IDBObjectStoreParametersKeyPath : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBObjectStoreParametersKeyPath(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBObjectStoreParametersKeyPath(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IDBObjectStoreParametersKeyPath(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IDBObjectStoreParametersKeyPath(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 IDBObjectStoreParametersKeyPath 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class IDBObjectStoreParametersKeyPathCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static IDBObjectStoreParametersKeyPath Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：RouterRule、RouterRule[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(InstallEventAddRoutesRulesCollectionBuilder), nameof(InstallEventAddRoutesRulesCollectionBuilder.Create))]
public readonly struct InstallEventAddRoutesRules : System.Runtime.CompilerServices.IUnion, IEnumerable<RouterRule>
{
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern InstallEventAddRoutesRules(RouterRule value);
    /// <summary>按 JS 可观察的值域读取 RouterRule。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule? AsRouterRule { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator InstallEventAddRoutesRules(RouterRule value);

    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern InstallEventAddRoutesRules(RouterRule[] value);
    /// <summary>按 JS 可观察的值域读取 RouterRule[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule[]? AsRouterRuleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator InstallEventAddRoutesRules(RouterRule[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RouterRule> IEnumerable<RouterRule>.GetEnumerator()
        => ((IEnumerable<RouterRule>)(AsRouterRuleArray ?? Array.Empty<RouterRule>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RouterRule>)this).GetEnumerator();
}

/// <summary>为 InstallEventAddRoutesRules 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class InstallEventAddRoutesRulesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static InstallEventAddRoutesRules Create(ReadOnlySpan<RouterRule> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(Int32ListCollectionBuilder), nameof(Int32ListCollectionBuilder.Create))]
public readonly struct Int32List : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Int32List(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Int32List(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Int32List(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Int32List(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 Int32List 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class Int32ListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static Int32List Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、double[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(IntersectionObserverInitThresholdCollectionBuilder), nameof(IntersectionObserverInitThresholdCollectionBuilder.Create))]
public readonly struct IntersectionObserverInitThreshold : System.Runtime.CompilerServices.IUnion, IEnumerable<double>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverInitThreshold(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverInitThreshold(double value);

    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverInitThreshold(double[] value);
    /// <summary>按 JS 可观察的值域读取 double[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverInitThreshold(double[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double> IEnumerable<double>.GetEnumerator()
        => ((IEnumerable<double>)(AsDoubleArray ?? Array.Empty<double>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double>)this).GetEnumerator();
}

/// <summary>为 IntersectionObserverInitThreshold 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class IntersectionObserverInitThresholdCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static IntersectionObserverInitThreshold Create(ReadOnlySpan<double> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、LanguageModelMessageContent[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(LanguageModelMessageContentValueCollectionBuilder), nameof(LanguageModelMessageContentValueCollectionBuilder.Create))]
public readonly struct LanguageModelMessageContentValue : System.Runtime.CompilerServices.IUnion, IEnumerable<LanguageModelMessageContent>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelMessageContentValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageContentValue(string value);

    /// <summary>将 LanguageModelMessageContent[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelMessageContentValue(LanguageModelMessageContent[] value);
    /// <summary>按 JS 可观察的值域读取 LanguageModelMessageContent[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelMessageContent[]? AsLanguageModelMessageContentArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelMessageContent[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageContentValue(LanguageModelMessageContent[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<LanguageModelMessageContent> IEnumerable<LanguageModelMessageContent>.GetEnumerator()
        => ((IEnumerable<LanguageModelMessageContent>)(AsLanguageModelMessageContentArray ?? Array.Empty<LanguageModelMessageContent>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<LanguageModelMessageContent>)this).GetEnumerator();
}

/// <summary>为 LanguageModelMessageContentValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class LanguageModelMessageContentValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static LanguageModelMessageContentValue Create(ReadOnlySpan<LanguageModelMessageContent> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：LanguageModelMessage[]、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(LanguageModelPromptCollectionBuilder), nameof(LanguageModelPromptCollectionBuilder.Create))]
public readonly struct LanguageModelPrompt : System.Runtime.CompilerServices.IUnion, IEnumerable<LanguageModelMessage>
{
    /// <summary>将 LanguageModelMessage[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelPrompt(LanguageModelMessage[] value);
    /// <summary>按 JS 可观察的值域读取 LanguageModelMessage[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelMessage[]? AsLanguageModelMessageArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelMessage[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelPrompt(LanguageModelMessage[] value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelPrompt(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelPrompt(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<LanguageModelMessage> IEnumerable<LanguageModelMessage>.GetEnumerator()
        => ((IEnumerable<LanguageModelMessage>)(AsLanguageModelMessageArray ?? Array.Empty<LanguageModelMessage>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<LanguageModelMessage>)this).GetEnumerator();
}

/// <summary>为 LanguageModelPrompt 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class LanguageModelPromptCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static LanguageModelPrompt Create(ReadOnlySpan<LanguageModelMessage> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、LanguageModelMessageContent[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(LanguageModelPromptResultCollectionBuilder), nameof(LanguageModelPromptResultCollectionBuilder.Create))]
public readonly struct LanguageModelPromptResult : System.Runtime.CompilerServices.IUnion, IEnumerable<LanguageModelMessageContent>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelPromptResult(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelPromptResult(string value);

    /// <summary>将 LanguageModelMessageContent[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelPromptResult(LanguageModelMessageContent[] value);
    /// <summary>按 JS 可观察的值域读取 LanguageModelMessageContent[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelMessageContent[]? AsLanguageModelMessageContentArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelMessageContent[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelPromptResult(LanguageModelMessageContent[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<LanguageModelMessageContent> IEnumerable<LanguageModelMessageContent>.GetEnumerator()
        => ((IEnumerable<LanguageModelMessageContent>)(AsLanguageModelMessageContentArray ?? Array.Empty<LanguageModelMessageContent>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<LanguageModelMessageContent>)this).GetEnumerator();
}

/// <summary>为 LanguageModelPromptResult 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class LanguageModelPromptResultCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static LanguageModelPromptResult Create(ReadOnlySpan<LanguageModelMessageContent> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(MLGraphBuilderSplitSplitsCollectionBuilder), nameof(MLGraphBuilderSplitSplitsCollectionBuilder.Create))]
public readonly struct MLGraphBuilderSplitSplits : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MLGraphBuilderSplitSplits(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MLGraphBuilderSplitSplits(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MLGraphBuilderSplitSplits(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MLGraphBuilderSplitSplits(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 MLGraphBuilderSplitSplits 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class MLGraphBuilderSplitSplitsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static MLGraphBuilderSplitSplits Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、DOMPointInit、OffscreenCanvasRenderingContext2DRoundRectRadii[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(OffscreenCanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder), nameof(OffscreenCanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder.Create))]
public readonly struct OffscreenCanvasRenderingContext2DRoundRectRadiiValue : System.Runtime.CompilerServices.IUnion, IEnumerable<OffscreenCanvasRenderingContext2DRoundRectRadii>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DRoundRectRadiiValue(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DRoundRectRadiiValue(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DRoundRectRadiiValue(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DRoundRectRadiiValue(DOMPointInit value);

    /// <summary>将 OffscreenCanvasRenderingContext2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DRoundRectRadiiValue(OffscreenCanvasRenderingContext2DRoundRectRadii[] value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvasRenderingContext2DRoundRectRadii[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvasRenderingContext2DRoundRectRadii[]? AsOffscreenCanvasRenderingContext2DRoundRectRadiiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvasRenderingContext2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DRoundRectRadiiValue(OffscreenCanvasRenderingContext2DRoundRectRadii[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<OffscreenCanvasRenderingContext2DRoundRectRadii> IEnumerable<OffscreenCanvasRenderingContext2DRoundRectRadii>.GetEnumerator()
        => ((IEnumerable<OffscreenCanvasRenderingContext2DRoundRectRadii>)(AsOffscreenCanvasRenderingContext2DRoundRectRadiiArray ?? Array.Empty<OffscreenCanvasRenderingContext2DRoundRectRadii>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<OffscreenCanvasRenderingContext2DRoundRectRadii>)this).GetEnumerator();
}

/// <summary>为 OffscreenCanvasRenderingContext2DRoundRectRadiiValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class OffscreenCanvasRenderingContext2DRoundRectRadiiValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static OffscreenCanvasRenderingContext2DRoundRectRadiiValue Create(ReadOnlySpan<OffscreenCanvasRenderingContext2DRoundRectRadii> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、DOMPointInit、Path2DRoundRectRadii[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(Path2DRoundRectRadiiValueCollectionBuilder), nameof(Path2DRoundRectRadiiValueCollectionBuilder.Create))]
public readonly struct Path2DRoundRectRadiiValue : System.Runtime.CompilerServices.IUnion, IEnumerable<Path2DRoundRectRadii>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DRoundRectRadiiValue(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DRoundRectRadiiValue(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DRoundRectRadiiValue(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DRoundRectRadiiValue(DOMPointInit value);

    /// <summary>将 Path2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DRoundRectRadiiValue(Path2DRoundRectRadii[] value);
    /// <summary>按 JS 可观察的值域读取 Path2DRoundRectRadii[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Path2DRoundRectRadii[]? AsPath2DRoundRectRadiiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Path2DRoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DRoundRectRadiiValue(Path2DRoundRectRadii[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<Path2DRoundRectRadii> IEnumerable<Path2DRoundRectRadii>.GetEnumerator()
        => ((IEnumerable<Path2DRoundRectRadii>)(AsPath2DRoundRectRadiiArray ?? Array.Empty<Path2DRoundRectRadii>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<Path2DRoundRectRadii>)this).GetEnumerator();
}

/// <summary>为 Path2DRoundRectRadiiValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class Path2DRoundRectRadiiValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static Path2DRoundRectRadiiValue Create(ReadOnlySpan<Path2DRoundRectRadii> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(RTCIceServerUrlsCollectionBuilder), nameof(RTCIceServerUrlsCollectionBuilder.Create))]
public readonly struct RTCIceServerUrls : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCIceServerUrls(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCIceServerUrls(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCIceServerUrls(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCIceServerUrls(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 RTCIceServerUrls 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class RTCIceServerUrlsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static RTCIceServerUrls Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、DOMPointInit、RoundRectRadii[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(RoundRectRadiiValueCollectionBuilder), nameof(RoundRectRadiiValueCollectionBuilder.Create))]
public readonly struct RoundRectRadiiValue : System.Runtime.CompilerServices.IUnion, IEnumerable<RoundRectRadii>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RoundRectRadiiValue(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RoundRectRadiiValue(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RoundRectRadiiValue(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RoundRectRadiiValue(DOMPointInit value);

    /// <summary>将 RoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RoundRectRadiiValue(RoundRectRadii[] value);
    /// <summary>按 JS 可观察的值域读取 RoundRectRadii[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RoundRectRadii[]? AsRoundRectRadiiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RoundRectRadii[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RoundRectRadiiValue(RoundRectRadii[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RoundRectRadii> IEnumerable<RoundRectRadii>.GetEnumerator()
        => ((IEnumerable<RoundRectRadii>)(AsRoundRectRadiiArray ?? Array.Empty<RoundRectRadii>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RoundRectRadii>)this).GetEnumerator();
}

/// <summary>为 RoundRectRadiiValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class RoundRectRadiiValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static RoundRectRadiiValue Create(ReadOnlySpan<RoundRectRadii> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(SetValuesCollectionBuilder), nameof(SetValuesCollectionBuilder.Create))]
public readonly struct SetValues : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetValues(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetValues(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetValues(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetValues(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 SetValues 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class SetValuesCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static SetValues Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue20CollectionBuilder), nameof(StructuralCacheValue20CollectionBuilder.Create))]
public readonly struct StructuralCacheValue20 : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue20(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue20(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue20(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue20(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue20 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue20CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue20 Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、double[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue29CollectionBuilder), nameof(StructuralCacheValue29CollectionBuilder.Create))]
public readonly struct StructuralCacheValue29 : System.Runtime.CompilerServices.IUnion, IEnumerable<double>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue29(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue29(string value);

    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue29(double[] value);
    /// <summary>按 JS 可观察的值域读取 double[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double[]? AsDoubleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue29(double[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<double> IEnumerable<double>.GetEnumerator()
        => ((IEnumerable<double>)(AsDoubleArray ?? Array.Empty<double>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue29 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue29CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue29 Create(ReadOnlySpan<double> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue47CollectionBuilder), nameof(StructuralCacheValue47CollectionBuilder.Create))]
public readonly struct StructuralCacheValue47 : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue47(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue47(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue47(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue47(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue47 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue47CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue47 Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：RouterRule、RouterRule[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue50CollectionBuilder), nameof(StructuralCacheValue50CollectionBuilder.Create))]
public readonly struct StructuralCacheValue50 : System.Runtime.CompilerServices.IUnion, IEnumerable<RouterRule>
{
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue50(RouterRule value);
    /// <summary>按 JS 可观察的值域读取 RouterRule。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule? AsRouterRule { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue50(RouterRule value);

    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue50(RouterRule[] value);
    /// <summary>按 JS 可观察的值域读取 RouterRule[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterRule[]? AsRouterRuleArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterRule[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue50(RouterRule[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RouterRule> IEnumerable<RouterRule>.GetEnumerator()
        => ((IEnumerable<RouterRule>)(AsRouterRuleArray ?? Array.Empty<RouterRule>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RouterRule>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue50 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue50CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue50 Create(ReadOnlySpan<RouterRule> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string[][]、Dictionary&lt;string, string&gt;、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue55CollectionBuilder), nameof(StructuralCacheValue55CollectionBuilder.Create))]
public readonly struct StructuralCacheValue55 : System.Runtime.CompilerServices.IUnion, IEnumerable<string[]>
{
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue55(string[][] value);
    /// <summary>按 JS 可观察的值域读取 string[][]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[][]? AsStringArrayArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue55(string[][] value);

    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue55(Dictionary<string, string> value);
    /// <summary>按 JS 可观察的值域读取 Dictionary&lt;string, string&gt;。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Dictionary<string, string>? AsDictionaryStringString { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue55(Dictionary<string, string> value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue55(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue55(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string[]> IEnumerable<string[]>.GetEnumerator()
        => ((IEnumerable<string[]>)(AsStringArrayArray ?? Array.Empty<string[]>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string[]>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue55 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue55CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue55 Create(ReadOnlySpan<string[]> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：double、DOMPointInit、StructuralCacheValue4[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue5CollectionBuilder), nameof(StructuralCacheValue5CollectionBuilder.Create))]
public readonly struct StructuralCacheValue5 : System.Runtime.CompilerServices.IUnion, IEnumerable<StructuralCacheValue4>
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue5(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue5(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue5(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue5(DOMPointInit value);

    /// <summary>将 StructuralCacheValue4[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue5(StructuralCacheValue4[] value);
    /// <summary>按 JS 可观察的值域读取 StructuralCacheValue4[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern StructuralCacheValue4[]? AsStructuralCacheValue4Array { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 StructuralCacheValue4[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue5(StructuralCacheValue4[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<StructuralCacheValue4> IEnumerable<StructuralCacheValue4>.GetEnumerator()
        => ((IEnumerable<StructuralCacheValue4>)(AsStructuralCacheValue4Array ?? Array.Empty<StructuralCacheValue4>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<StructuralCacheValue4>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue5 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue5CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue5 Create(ReadOnlySpan<StructuralCacheValue4> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue61CollectionBuilder), nameof(StructuralCacheValue61CollectionBuilder.Create))]
public readonly struct StructuralCacheValue61 : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue61(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue61(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue61(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue61(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue61 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue61CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue61 Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue62CollectionBuilder), nameof(StructuralCacheValue62CollectionBuilder.Create))]
public readonly struct StructuralCacheValue62 : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue62(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue62(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue62(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue62(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue62 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue62CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue62 Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Uint32Array、GLuint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue63CollectionBuilder), nameof(StructuralCacheValue63CollectionBuilder.Create))]
public readonly struct StructuralCacheValue63 : System.Runtime.CompilerServices.IUnion, IEnumerable<GLuint>
{
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue63(Uint32Array value);
    /// <summary>按 JS 可观察的值域读取 Uint32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint32Array? AsUint32Array { [ESInline("typeof Uint32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint32Array ? __arg1 : null")] get; }
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue63(Uint32Array value);

    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue63(GLuint[] value);
    /// <summary>按 JS 可观察的值域读取 GLuint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLuint[]? AsGLuintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue63(GLuint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLuint> IEnumerable<GLuint>.GetEnumerator()
        => ((IEnumerable<GLuint>)(AsGLuintArray ?? Array.Empty<GLuint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLuint>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue63 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue63CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue63 Create(ReadOnlySpan<GLuint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue64CollectionBuilder), nameof(StructuralCacheValue64CollectionBuilder.Create))]
public readonly struct StructuralCacheValue64 : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue64(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue64(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue64(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue64(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue64 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue64CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue64 Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：RequestInfo、RequestInfo[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(StructuralCacheValue9CollectionBuilder), nameof(StructuralCacheValue9CollectionBuilder.Create))]
public readonly struct StructuralCacheValue9 : System.Runtime.CompilerServices.IUnion, IEnumerable<RequestInfo>
{
    /// <summary>将 RequestInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue9(RequestInfo value);
    /// <summary>按 JS 可观察的值域读取 RequestInfo。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RequestInfo? AsRequestInfo { [ESInline("(typeof Request === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Request || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 RequestInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue9(RequestInfo value);
    /// <summary>将 Request 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue9(Request value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue9(string value);

    /// <summary>将 RequestInfo[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue9(RequestInfo[] value);
    /// <summary>按 JS 可观察的值域读取 RequestInfo[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RequestInfo[]? AsRequestInfoArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RequestInfo[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue9(RequestInfo[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<RequestInfo> IEnumerable<RequestInfo>.GetEnumerator()
        => ((IEnumerable<RequestInfo>)(AsRequestInfoArray ?? Array.Empty<RequestInfo>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<RequestInfo>)this).GetEnumerator();
}

/// <summary>为 StructuralCacheValue9 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StructuralCacheValue9CollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static StructuralCacheValue9 Create(ReadOnlySpan<RequestInfo> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string[][]、Dictionary&lt;string, string&gt;、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(URLSearchParamsInitCollectionBuilder), nameof(URLSearchParamsInitCollectionBuilder.Create))]
public readonly struct URLSearchParamsInit : System.Runtime.CompilerServices.IUnion, IEnumerable<string[]>
{
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLSearchParamsInit(string[][] value);
    /// <summary>按 JS 可观察的值域读取 string[][]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[][]? AsStringArrayArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[][] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLSearchParamsInit(string[][] value);

    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLSearchParamsInit(Dictionary<string, string> value);
    /// <summary>按 JS 可观察的值域读取 Dictionary&lt;string, string&gt;。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Dictionary<string, string>? AsDictionaryStringString { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Dictionary&lt;string, string&gt; 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLSearchParamsInit(Dictionary<string, string> value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLSearchParamsInit(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLSearchParamsInit(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string[]> IEnumerable<string[]>.GetEnumerator()
        => ((IEnumerable<string[]>)(AsStringArrayArray ?? Array.Empty<string[]>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string[]>)this).GetEnumerator();
}

/// <summary>为 URLSearchParamsInit 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class URLSearchParamsInitCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static URLSearchParamsInit Create(ReadOnlySpan<string[]> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Uint32Array、GLuint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(Uint32ListCollectionBuilder), nameof(Uint32ListCollectionBuilder.Create))]
public readonly struct Uint32List : System.Runtime.CompilerServices.IUnion, IEnumerable<GLuint>
{
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Uint32List(Uint32Array value);
    /// <summary>按 JS 可观察的值域读取 Uint32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint32Array? AsUint32Array { [ESInline("typeof Uint32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint32Array ? __arg1 : null")] get; }
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Uint32List(Uint32Array value);

    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Uint32List(GLuint[] value);
    /// <summary>按 JS 可观察的值域读取 GLuint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLuint[]? AsGLuintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Uint32List(GLuint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLuint> IEnumerable<GLuint>.GetEnumerator()
        => ((IEnumerable<GLuint>)(AsGLuintArray ?? Array.Empty<GLuint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLuint>)this).GetEnumerator();
}

/// <summary>为 Uint32List 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class Uint32ListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static Uint32List Create(ReadOnlySpan<GLuint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：uint、uint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(VibratePatternCollectionBuilder), nameof(VibratePatternCollectionBuilder.Create))]
public readonly struct VibratePattern : System.Runtime.CompilerServices.IUnion, IEnumerable<uint>
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern VibratePattern(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator VibratePattern(uint value);

    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern VibratePattern(uint[] value);
    /// <summary>按 JS 可观察的值域读取 uint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint[]? AsUintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 uint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator VibratePattern(uint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<uint> IEnumerable<uint>.GetEnumerator()
        => ((IEnumerable<uint>)(AsUintArray ?? Array.Empty<uint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<uint>)this).GetEnumerator();
}

/// <summary>为 VibratePattern 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class VibratePatternCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static VibratePattern Create(ReadOnlySpan<uint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、ViewTimelineOptionsInset[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ViewTimelineOptionsInsetValueCollectionBuilder), nameof(ViewTimelineOptionsInsetValueCollectionBuilder.Create))]
public readonly struct ViewTimelineOptionsInsetValue : System.Runtime.CompilerServices.IUnion, IEnumerable<ViewTimelineOptionsInset>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ViewTimelineOptionsInsetValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ViewTimelineOptionsInsetValue(string value);

    /// <summary>将 ViewTimelineOptionsInset[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ViewTimelineOptionsInsetValue(ViewTimelineOptionsInset[] value);
    /// <summary>按 JS 可观察的值域读取 ViewTimelineOptionsInset[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ViewTimelineOptionsInset[]? AsViewTimelineOptionsInsetArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ViewTimelineOptionsInset[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ViewTimelineOptionsInsetValue(ViewTimelineOptionsInset[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<ViewTimelineOptionsInset> IEnumerable<ViewTimelineOptionsInset>.GetEnumerator()
        => ((IEnumerable<ViewTimelineOptionsInset>)(AsViewTimelineOptionsInsetArray ?? Array.Empty<ViewTimelineOptionsInset>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<ViewTimelineOptionsInset>)this).GetEnumerator();
}

/// <summary>为 ViewTimelineOptionsInsetValue 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ViewTimelineOptionsInsetValueCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static ViewTimelineOptionsInsetValue Create(ReadOnlySpan<ViewTimelineOptionsInset> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Uint32Array、GLuint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLuint>
{
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList(Uint32Array value);
    /// <summary>按 JS 可观察的值域读取 Uint32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint32Array? AsUint32Array { [ESInline("typeof Uint32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint32Array ? __arg1 : null")] get; }
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList(Uint32Array value);

    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList(GLuint[] value);
    /// <summary>按 JS 可观察的值域读取 GLuint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLuint[]? AsGLuintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList(GLuint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLuint> IEnumerable<GLuint>.GetEnumerator()
        => ((IEnumerable<GLuint>)(AsGLuintArray ?? Array.Empty<GLuint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLuint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLBaseInstancesList Create(ReadOnlySpan<GLuint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLFirstsList Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawArraysInstancedBaseInstanceWEBGLInstanceCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Uint32Array、GLuint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLuint>
{
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList(Uint32Array value);
    /// <summary>按 JS 可观察的值域读取 Uint32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint32Array? AsUint32Array { [ESInline("typeof Uint32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint32Array ? __arg1 : null")] get; }
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList(Uint32Array value);

    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList(GLuint[] value);
    /// <summary>按 JS 可观察的值域读取 GLuint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLuint[]? AsGLuintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLuint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList(GLuint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLuint> IEnumerable<GLuint>.GetEnumerator()
        => ((IEnumerable<GLuint>)(AsGLuintArray ?? Array.Empty<GLuint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLuint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseInstancesList Create(ReadOnlySpan<GLuint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLBaseVerticesList Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLInstanceCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsListCollectionBuilder), nameof(WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawInstancedBaseVertexBaseInstanceMultiDrawElementsInstancedBaseVertexBaseInstanceWEBGLOffsetsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawArraysInstancedWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawArraysInstancedWEBGLFirstsList Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawArraysInstancedWEBGLInstanceCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawArraysWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawArraysWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawArraysWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawArraysWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawArraysWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawArraysWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLint[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawArraysWEBGLFirstsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawArraysWEBGLFirstsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLint>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList(Int32Array value);

    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList(GLint[] value);
    /// <summary>按 JS 可观察的值域读取 GLint[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLint[]? AsGLintArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLint[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList(GLint[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLint> IEnumerable<GLint>.GetEnumerator()
        => ((IEnumerable<GLint>)(AsGLintArray ?? Array.Empty<GLint>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLint>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawArraysWEBGLFirstsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawArraysWEBGLFirstsList Create(ReadOnlySpan<GLint> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawElementsInstancedWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawElementsInstancedWEBGLInstanceCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawElementsInstancedWEBGLOffsetsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawElementsWEBGLCountsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawElementsWEBGLCountsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawElementsWEBGLCountsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsWEBGLCountsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsWEBGLCountsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsWEBGLCountsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsWEBGLCountsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawElementsWEBGLCountsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawElementsWEBGLCountsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawElementsWEBGLCountsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：Int32Array、GLsizei[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsListCollectionBuilder), nameof(WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsListCollectionBuilder.Create))]
public readonly struct WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList : System.Runtime.CompilerServices.IUnion, IEnumerable<GLsizei>
{
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList(Int32Array value);

    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList(GLsizei[] value);
    /// <summary>按 JS 可观察的值域读取 GLsizei[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GLsizei[]? AsGLsizeiArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GLsizei[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList(GLsizei[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<GLsizei> IEnumerable<GLsizei>.GetEnumerator()
        => ((IEnumerable<GLsizei>)(AsGLsizeiArray ?? Array.Empty<GLsizei>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GLsizei>)this).GetEnumerator();
}

/// <summary>为 WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsListCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WEBGLMultiDrawMultiDrawElementsWEBGLOffsetsList Create(ReadOnlySpan<GLsizei> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：string、string[]。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(WebSocketProtocolsCollectionBuilder), nameof(WebSocketProtocolsCollectionBuilder.Create))]
public readonly struct WebSocketProtocols : System.Runtime.CompilerServices.IUnion, IEnumerable<string>
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebSocketProtocols(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketProtocols(string value);

    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebSocketProtocols(string[] value);
    /// <summary>按 JS 可观察的值域读取 string[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string[]? AsStringArray { [ESInline("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 string[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketProtocols(string[] value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
        => ((IEnumerable<string>)(AsStringArray ?? Array.Empty<string>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<string>)this).GetEnumerator();
}

/// <summary>为 WebSocketProtocols 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WebSocketProtocolsCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static WebSocketProtocols Create(ReadOnlySpan<string> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：HTMLElement、int。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AddBefore : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddBefore(HTMLElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLElement? AsHTMLElement { [ESInline("typeof HTMLElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddBefore(HTMLElement value);

    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddBefore(int value);
    /// <summary>按 JS 可观察的值域读取 int。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern int? AsInt { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddBefore(int value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AddEventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AddEventListenerOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddEventListenerOptionsValue(AddEventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 AddEventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AddEventListenerOptions? AsAddEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddEventListenerOptionsValue(AddEventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AddEventListenerOptionsValue(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AddEventListenerOptionsValue(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AfterNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AfterNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AfterNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AfterNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AfterNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、KeyframeAnimationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AnimateOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimateOptions(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimateOptions(double value);

    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimateOptions(KeyframeAnimationOptions value);
    /// <summary>按 JS 可观察的值域读取 KeyframeAnimationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern KeyframeAnimationOptions? AsKeyframeAnimationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimateOptions(KeyframeAnimationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AnimationTriggerOptionsActivationRangeEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeEnd(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeEnd(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeEnd(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeEnd(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeEnd(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeEnd(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeEnd(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AnimationTriggerOptionsActivationRangeStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeStart(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeStart(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeStart(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeStart(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeStart(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeStart(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActivationRangeStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActivationRangeStart(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AnimationTriggerOptionsActiveRangeEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeEnd(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeEnd(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeEnd(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeEnd(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeEnd(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeEnd(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeEnd(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AnimationTriggerOptionsActiveRangeStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeStart(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeStart(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeStart(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeStart(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeStart(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeStart(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AnimationTriggerOptionsActiveRangeStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AnimationTriggerOptionsActiveRangeStart(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AppendNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AppendNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AppendNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Int8Array、Int16Array、Int32Array、Uint8Array、Uint16Array、Uint32Array、Uint8ClampedArray、BigInt64Array、BigUint64Array、Float16Array、Float32Array、Float64Array、DataView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ArrayBufferView : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Int8Array value);
    /// <summary>按 JS 可观察的值域读取 Int8Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int8Array? AsInt8Array { [ESInline("typeof Int8Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int8Array ? __arg1 : null")] get; }
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Int8Array value);

    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Int16Array value);
    /// <summary>按 JS 可观察的值域读取 Int16Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int16Array? AsInt16Array { [ESInline("typeof Int16Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int16Array ? __arg1 : null")] get; }
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Int16Array value);

    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Int32Array value);
    /// <summary>按 JS 可观察的值域读取 Int32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Int32Array? AsInt32Array { [ESInline("typeof Int32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Int32Array ? __arg1 : null")] get; }
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Int32Array value);

    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Uint8Array value);
    /// <summary>按 JS 可观察的值域读取 Uint8Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint8Array? AsUint8Array { [ESInline("typeof Uint8Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint8Array ? __arg1 : null")] get; }
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Uint8Array value);

    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Uint16Array value);
    /// <summary>按 JS 可观察的值域读取 Uint16Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint16Array? AsUint16Array { [ESInline("typeof Uint16Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint16Array ? __arg1 : null")] get; }
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Uint16Array value);

    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Uint32Array value);
    /// <summary>按 JS 可观察的值域读取 Uint32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint32Array? AsUint32Array { [ESInline("typeof Uint32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint32Array ? __arg1 : null")] get; }
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Uint32Array value);

    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Uint8ClampedArray value);
    /// <summary>按 JS 可观察的值域读取 Uint8ClampedArray。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint8ClampedArray? AsUint8ClampedArray { [ESInline("typeof Uint8ClampedArray === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint8ClampedArray ? __arg1 : null")] get; }
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Uint8ClampedArray value);

    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(BigInt64Array value);
    /// <summary>按 JS 可观察的值域读取 BigInt64Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern BigInt64Array? AsBigInt64Array { [ESInline("typeof BigInt64Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof BigInt64Array ? __arg1 : null")] get; }
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(BigInt64Array value);

    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(BigUint64Array value);
    /// <summary>按 JS 可观察的值域读取 BigUint64Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern BigUint64Array? AsBigUint64Array { [ESInline("typeof BigUint64Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof BigUint64Array ? __arg1 : null")] get; }
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(BigUint64Array value);

    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Float16Array value);
    /// <summary>按 JS 可观察的值域读取 Float16Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float16Array? AsFloat16Array { [ESInline("typeof Float16Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float16Array ? __arg1 : null")] get; }
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Float16Array value);

    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Float32Array value);
    /// <summary>按 JS 可观察的值域读取 Float32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float32Array? AsFloat32Array { [ESInline("typeof Float32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float32Array ? __arg1 : null")] get; }
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Float32Array value);

    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(Float64Array value);
    /// <summary>按 JS 可观察的值域读取 Float64Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float64Array? AsFloat64Array { [ESInline("typeof Float64Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float64Array ? __arg1 : null")] get; }
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(Float64Array value);

    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ArrayBufferView(DataView value);
    /// <summary>按 JS 可观察的值域读取 DataView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DataView? AsDataView { [ESInline("typeof DataView === \u0027function\u0027 \u0026\u0026 __arg1 instanceof DataView ? __arg1 : null")] get; }
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ArrayBufferView(DataView value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、Text。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AssignNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AssignNodes(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AssignNodes(Element value);

    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AssignNodes(Text value);
    /// <summary>按 JS 可观察的值域读取 Text。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Text? AsText { [ESInline("typeof Text === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Text ? __arg1 : null")] get; }
    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AssignNodes(Text value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AudioContextLatencyCategory、double。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AudioContextOptionsLatencyHint : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AudioContextLatencyCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsLatencyHint(AudioContextLatencyCategory value);
    /// <summary>按 JS 可观察的值域读取 AudioContextLatencyCategory。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioContextLatencyCategory? AsAudioContextLatencyCategory { [ESInline("[\u0022balanced\u0022,\u0022interactive\u0022,\u0022playback\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioContextLatencyCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsLatencyHint(AudioContextLatencyCategory value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsLatencyHint(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsLatencyHint(double value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AudioContextRenderSizeCategory、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AudioContextOptionsRenderSizeHint : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AudioContextRenderSizeCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsRenderSizeHint(AudioContextRenderSizeCategory value);
    /// <summary>按 JS 可观察的值域读取 AudioContextRenderSizeCategory。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioContextRenderSizeCategory? AsAudioContextRenderSizeCategory { [ESInline("[\u0022default\u0022,\u0022hardware\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioContextRenderSizeCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsRenderSizeHint(AudioContextRenderSizeCategory value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsRenderSizeHint(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsRenderSizeHint(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AudioContextOptionsSinkId : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsSinkId(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsSinkId(string value);

    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextOptionsSinkId(AudioSinkOptions value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkOptions? AsAudioSinkOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextOptionsSinkId(AudioSinkOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AudioContextSetSinkId : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextSetSinkId(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextSetSinkId(string value);

    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextSetSinkId(AudioSinkOptions value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkOptions? AsAudioSinkOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextSetSinkId(AudioSinkOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkInfo。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct AudioContextSinkId : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextSinkId(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextSinkId(string value);

    /// <summary>将 AudioSinkInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern AudioContextSinkId(AudioSinkInfo value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkInfo。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkInfo? AsAudioSinkInfo { [ESInline("typeof AudioSinkInfo === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioSinkInfo ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AudioContextSinkId(AudioSinkInfo value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BeforeNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BeforeNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BeforeNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BeforeNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BeforeNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothAdvertisingEventInitUUIDs : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothAdvertisingEventInitUUIDs(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothAdvertisingEventInitUUIDs(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothAdvertisingEventInitUUIDs(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothAdvertisingEventInitUUIDs(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothCharacteristicUUID : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothCharacteristicUUID(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothCharacteristicUUID(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothCharacteristicUUID(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothCharacteristicUUID(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothDescriptorUUID : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothDescriptorUUID(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothDescriptorUUID(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothDescriptorUUID(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothDescriptorUUID(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothServiceUUID : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothServiceUUID(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothServiceUUID(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothServiceUUID(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothServiceUUID(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothUUIDGetCharacteristicName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetCharacteristicName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetCharacteristicName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetCharacteristicName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetCharacteristicName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothUUIDGetDescriptorName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetDescriptorName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetDescriptorName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetDescriptorName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetDescriptorName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BluetoothUUIDGetServiceName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetServiceName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetServiceName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BluetoothUUIDGetServiceName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BluetoothUUIDGetServiceName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ReadableStream、XMLHttpRequestBodyInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct BodyInit : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ReadableStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BodyInit(ReadableStream value);
    /// <summary>按 JS 可观察的值域读取 ReadableStream。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStream? AsReadableStream { [ESInline("typeof ReadableStream === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStream ? __arg1 : null")] get; }
    /// <summary>将 ReadableStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(ReadableStream value);

    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern BodyInit(XMLHttpRequestBodyInit value);
    /// <summary>按 JS 可观察的值域读取 XMLHttpRequestBodyInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern XMLHttpRequestBodyInit? AsXMLHttpRequestBodyInit { [ESInline("(typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob || (ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) || typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData || typeof URLSearchParams === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLSearchParams || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(XMLHttpRequestBodyInit value);
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Blob value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(BigUint64Array value);
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(FormData value);
    /// <summary>将 URLSearchParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(URLSearchParams value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BodyInit(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、CSSPseudoElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CSSPseudoElementParent : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSPseudoElementParent(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPseudoElementParent(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CSSPseudoElementParent(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CSSPseudoElementParent(CSSPseudoElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLOrSVGImageElement、HTMLVideoElement、HTMLCanvasElement、ImageBitmap、OffscreenCanvas、VideoFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CanvasImageSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLOrSVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(HTMLOrSVGImageElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOrSVGImageElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOrSVGImageElement? AsHTMLOrSVGImageElement { [ESInline("(typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement || typeof SVGImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SVGImageElement) ? __arg1 : null")] get; }
    /// <summary>将 HTMLOrSVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(HTMLOrSVGImageElement value);
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(HTMLImageElement value);
    /// <summary>将 SVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(SVGImageElement value);

    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(HTMLVideoElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLVideoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLVideoElement? AsHTMLVideoElement { [ESInline("typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(HTMLVideoElement value);

    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(HTMLCanvasElement value);

    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(ImageBitmap value);
    /// <summary>按 JS 可观察的值域读取 ImageBitmap。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmap? AsImageBitmap { [ESInline("typeof ImageBitmap === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmap ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(ImageBitmap value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(OffscreenCanvas value);

    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasImageSource(VideoFrame value);
    /// <summary>按 JS 可观察的值域读取 VideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoFrame? AsVideoFrame { [ESInline("typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame ? __arg1 : null")] get; }
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasImageSource(VideoFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CanvasGradient、CanvasPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CanvasRenderingContext2DFillStyle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DFillStyle(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DFillStyle(string value);

    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DFillStyle(CanvasGradient value);
    /// <summary>按 JS 可观察的值域读取 CanvasGradient。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasGradient? AsCanvasGradient { [ESInline("typeof CanvasGradient === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasGradient ? __arg1 : null")] get; }
    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DFillStyle(CanvasGradient value);

    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DFillStyle(CanvasPattern value);
    /// <summary>按 JS 可观察的值域读取 CanvasPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasPattern? AsCanvasPattern { [ESInline("typeof CanvasPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasPattern ? __arg1 : null")] get; }
    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DFillStyle(CanvasPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、DOMPointInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CanvasRenderingContext2DRoundRectRadii : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DRoundRectRadii(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DRoundRectRadii(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DRoundRectRadii(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DRoundRectRadii(DOMPointInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CanvasGradient、CanvasPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CanvasRenderingContext2DStrokeStyle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DStrokeStyle(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DStrokeStyle(string value);

    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DStrokeStyle(CanvasGradient value);
    /// <summary>按 JS 可观察的值域读取 CanvasGradient。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasGradient? AsCanvasGradient { [ESInline("typeof CanvasGradient === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasGradient ? __arg1 : null")] get; }
    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DStrokeStyle(CanvasGradient value);

    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CanvasRenderingContext2DStrokeStyle(CanvasPattern value);
    /// <summary>按 JS 可观察的值域读取 CanvasPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasPattern? AsCanvasPattern { [ESInline("typeof CanvasPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasPattern ? __arg1 : null")] get; }
    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CanvasRenderingContext2DStrokeStyle(CanvasPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataAfterHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataAfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataAfterNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataAfterNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataAfterNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataBeforeHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataBeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataBeforeNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataBeforeNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataBeforeNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataReplaceWithHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataReplaceWithNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataReplaceWithNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataReplaceWithNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataStreamAfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataStreamBeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CharacterDataStreamReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CharacterDataStreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CharacterDataStreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、Blob。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ClipboardItemDataValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ClipboardItemDataValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ClipboardItemDataValue(string value);

    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ClipboardItemDataValue(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ClipboardItemDataValue(Blob value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CollectedClientAdditionalPaymentData、CollectedClientAdditionalPaymentRegistrationData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CollectedClientPaymentDataPayment : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CollectedClientAdditionalPaymentData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CollectedClientPaymentDataPayment(CollectedClientAdditionalPaymentData value);
    /// <summary>按 JS 可观察的值域读取 CollectedClientAdditionalPaymentData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CollectedClientAdditionalPaymentData? AsCollectedClientAdditionalPaymentData { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CollectedClientAdditionalPaymentData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CollectedClientPaymentDataPayment(CollectedClientAdditionalPaymentData value);

    /// <summary>将 CollectedClientAdditionalPaymentRegistrationData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CollectedClientPaymentDataPayment(CollectedClientAdditionalPaymentRegistrationData value);
    /// <summary>按 JS 可观察的值域读取 CollectedClientAdditionalPaymentRegistrationData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CollectedClientAdditionalPaymentRegistrationData? AsCollectedClientAdditionalPaymentRegistrationData { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CollectedClientAdditionalPaymentRegistrationData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CollectedClientPaymentDataPayment(CollectedClientAdditionalPaymentRegistrationData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ConstrainBooleanParameters。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainBoolean : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBoolean(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBoolean(bool value);

    /// <summary>将 ConstrainBooleanParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBoolean(ConstrainBooleanParameters value);
    /// <summary>按 JS 可观察的值域读取 ConstrainBooleanParameters。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainBooleanParameters? AsConstrainBooleanParameters { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainBooleanParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBoolean(ConstrainBooleanParameters value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、string、ConstrainBooleanOrDOMStringParameters。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainBooleanOrDOMString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMString(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMString(bool value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMString(string value);

    /// <summary>将 ConstrainBooleanOrDOMStringParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMString(ConstrainBooleanOrDOMStringParameters value);
    /// <summary>按 JS 可观察的值域读取 ConstrainBooleanOrDOMStringParameters。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainBooleanOrDOMStringParameters? AsConstrainBooleanOrDOMStringParameters { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainBooleanOrDOMStringParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMString(ConstrainBooleanOrDOMStringParameters value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainBooleanOrDOMStringParametersExact : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMStringParametersExact(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMStringParametersExact(bool value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMStringParametersExact(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMStringParametersExact(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainBooleanOrDOMStringParametersIdeal : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMStringParametersIdeal(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMStringParametersIdeal(bool value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainBooleanOrDOMStringParametersIdeal(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainBooleanOrDOMStringParametersIdeal(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、ConstrainDoubleRange。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainDouble : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDouble(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDouble(double value);

    /// <summary>将 ConstrainDoubleRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainDouble(ConstrainDoubleRange value);
    /// <summary>按 JS 可观察的值域读取 ConstrainDoubleRange。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainDoubleRange? AsConstrainDoubleRange { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainDoubleRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainDouble(ConstrainDoubleRange value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：uint、ConstrainULongRange。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ConstrainULong : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainULong(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainULong(uint value);

    /// <summary>将 ConstrainULongRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ConstrainULong(ConstrainULongRange value);
    /// <summary>按 JS 可观察的值域读取 ConstrainULongRange。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainULongRange? AsConstrainULongRange { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainULongRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ConstrainULong(ConstrainULongRange value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CreateContextualFragmentString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateContextualFragmentString(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateContextualFragmentString(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateContextualFragmentString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateContextualFragmentString(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ElementCreationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CreateElementNSOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateElementNSOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateElementNSOptions(string value);

    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateElementNSOptions(ElementCreationOptions value);
    /// <summary>按 JS 可观察的值域读取 ElementCreationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ElementCreationOptions? AsElementCreationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateElementNSOptions(ElementCreationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ElementCreationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CreateElementOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateElementOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateElementOptions(string value);

    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateElementOptions(ElementCreationOptions value);
    /// <summary>按 JS 可观察的值域读取 ElementCreationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ElementCreationOptions? AsElementCreationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateElementOptions(ElementCreationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Blob、MediaSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CreateObjectURLObj : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateObjectURLObj(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateObjectURLObj(Blob value);

    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CreateObjectURLObj(MediaSource value);
    /// <summary>按 JS 可观察的值域读取 MediaSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaSource? AsMediaSource { [ESInline("typeof MediaSource === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaSource ? __arg1 : null")] get; }
    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CreateObjectURLObj(MediaSource value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SmallCryptoKeyID、BigInt。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CryptoKeyID : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SmallCryptoKeyID 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CryptoKeyID(SmallCryptoKeyID value);
    /// <summary>按 JS 可观察的值域读取 SmallCryptoKeyID。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SmallCryptoKeyID? AsSmallCryptoKeyID { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SmallCryptoKeyID 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CryptoKeyID(SmallCryptoKeyID value);

    /// <summary>将 BigInt 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CryptoKeyID(BigInt value);
    /// <summary>按 JS 可观察的值域读取 BigInt。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern BigInt? AsBigInt { [ESInline("typeof __arg1 === \u0027bigint\u0027 ? __arg1 : null")] get; }
    /// <summary>将 BigInt 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CryptoKeyID(BigInt value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaList、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct CustomMediaQuery : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CustomMediaQuery(MediaList value);
    /// <summary>按 JS 可观察的值域读取 MediaList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaList? AsMediaList { [ESInline("typeof MediaList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaList ? __arg1 : null")] get; }
    /// <summary>将 MediaList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CustomMediaQuery(MediaList value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern CustomMediaQuery(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator CustomMediaQuery(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DOMParserParseFromString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMParserParseFromString(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMParserParseFromString(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DOMParserParseFromString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DOMParserParseFromString(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：DigitalCredentialPresentationProtocol、DigitalCredentialIssuanceProtocol。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DigitalCredentialProtocol : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 DigitalCredentialPresentationProtocol 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DigitalCredentialProtocol(DigitalCredentialPresentationProtocol value);
    /// <summary>按 JS 可观察的值域读取 DigitalCredentialPresentationProtocol。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DigitalCredentialPresentationProtocol? AsDigitalCredentialPresentationProtocol { [ESInline("[\u0022openid4vp-v1-unsigned\u0022,\u0022openid4vp-v1-signed\u0022,\u0022openid4vp-v1-multisigned\u0022,\u0022org-iso-mdoc\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DigitalCredentialPresentationProtocol 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DigitalCredentialProtocol(DigitalCredentialPresentationProtocol value);

    /// <summary>将 DigitalCredentialIssuanceProtocol 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DigitalCredentialProtocol(DigitalCredentialIssuanceProtocol value);
    /// <summary>按 JS 可观察的值域读取 DigitalCredentialIssuanceProtocol。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DigitalCredentialIssuanceProtocol? AsDigitalCredentialIssuanceProtocol { [ESInline("[\u0022openid4vci-v1\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DigitalCredentialIssuanceProtocol 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DigitalCredentialProtocol(DigitalCredentialIssuanceProtocol value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、MediaTrackConstraints。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DisplayMediaStreamOptionsAudio : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DisplayMediaStreamOptionsAudio(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DisplayMediaStreamOptionsAudio(bool value);

    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DisplayMediaStreamOptionsAudio(MediaTrackConstraints value);
    /// <summary>按 JS 可观察的值域读取 MediaTrackConstraints。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaTrackConstraints? AsMediaTrackConstraints { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DisplayMediaStreamOptionsAudio(MediaTrackConstraints value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、MediaTrackConstraints。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DisplayMediaStreamOptionsVideo : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DisplayMediaStreamOptionsVideo(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DisplayMediaStreamOptionsVideo(bool value);

    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DisplayMediaStreamOptionsVideo(MediaTrackConstraints value);
    /// <summary>按 JS 可观察的值域读取 MediaTrackConstraints。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaTrackConstraints? AsMediaTrackConstraints { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DisplayMediaStreamOptionsVideo(MediaTrackConstraints value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentAppendNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentAppendNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentAppendNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentAppendNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentAppendNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ElementCreationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentCreateElementNSOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentCreateElementNSOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentCreateElementNSOptions(string value);

    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentCreateElementNSOptions(ElementCreationOptions value);
    /// <summary>按 JS 可观察的值域读取 ElementCreationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ElementCreationOptions? AsElementCreationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentCreateElementNSOptions(ElementCreationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ElementCreationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentCreateElementOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentCreateElementOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentCreateElementOptions(string value);

    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentCreateElementOptions(ElementCreationOptions value);
    /// <summary>按 JS 可观察的值域读取 ElementCreationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ElementCreationOptions? AsElementCreationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentCreateElementOptions(ElementCreationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentFragmentAppendNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentAppendNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentAppendNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentAppendNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentAppendNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentFragmentPrependNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentPrependNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentPrependNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentPrependNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentPrependNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentFragmentReplaceChildrenNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentReplaceChildrenNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentReplaceChildrenNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentFragmentReplaceChildrenNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentFragmentReplaceChildrenNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ImportNodeOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentImportNodeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentImportNodeOptions(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentImportNodeOptions(bool value);

    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentImportNodeOptions(ImportNodeOptions value);
    /// <summary>按 JS 可观察的值域读取 ImportNodeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImportNodeOptions? AsImportNodeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentImportNodeOptions(ImportNodeOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentParseHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentParseHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentParseHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentParseHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentParseHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ParseHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentParseHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentParseHTMLUnsafeOptions(ParseHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 ParseHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ParseHTMLUnsafeOptions? AsParseHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentParseHTMLUnsafeOptions(ParseHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentParseHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentParseHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentPrependNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentPrependNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentPrependNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentPrependNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentPrependNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentReplaceChildrenNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentReplaceChildrenNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentReplaceChildrenNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentReplaceChildrenNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentReplaceChildrenNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ViewTransitionUpdateCallback、StartViewTransitionOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentStartViewTransitionCallbackOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentStartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);
    /// <summary>按 JS 可观察的值域读取 ViewTransitionUpdateCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ViewTransitionUpdateCallback? AsViewTransitionUpdateCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentStartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);

    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentStartViewTransitionCallbackOptions(StartViewTransitionOptions value);
    /// <summary>按 JS 可观察的值域读取 StartViewTransitionOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern StartViewTransitionOptions? AsStartViewTransitionOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentStartViewTransitionCallbackOptions(StartViewTransitionOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentTypeAfterNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeAfterNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeAfterNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeAfterNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeAfterNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentTypeBeforeNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeBeforeNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeBeforeNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeBeforeNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeBeforeNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentTypeReplaceWithNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeReplaceWithNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeReplaceWithNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentTypeReplaceWithNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentTypeReplaceWithNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentWriteText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentWriteText(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentWriteText(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentWriteText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentWriteText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DocumentWritelnText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentWritelnText(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentWritelnText(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DocumentWritelnText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DocumentWritelnText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：float、MakeupGainOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct DynamicsCompressorOptionsMakeupGain : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 float 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DynamicsCompressorOptionsMakeupGain(float value);
    /// <summary>按 JS 可观察的值域读取 float。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern float? AsFloat { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 float 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DynamicsCompressorOptionsMakeupGain(float value);

    /// <summary>将 MakeupGainOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern DynamicsCompressorOptionsMakeupGain(MakeupGainOptions value);
    /// <summary>按 JS 可观察的值域读取 MakeupGainOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MakeupGainOptions? AsMakeupGainOptions { [ESInline("[\u0022automatic\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 MakeupGainOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator DynamicsCompressorOptionsMakeupGain(MakeupGainOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、CSSNumericValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct EffectTimingDuration : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EffectTimingDuration(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EffectTimingDuration(double value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EffectTimingDuration(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EffectTimingDuration(CSSNumericValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EffectTimingDuration(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EffectTimingDuration(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAfterHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAfterNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAfterNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAfterNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、KeyframeAnimationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAnimateOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAnimateOptions(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAnimateOptions(double value);

    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAnimateOptions(KeyframeAnimationOptions value);
    /// <summary>按 JS 可观察的值域读取 KeyframeAnimationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern KeyframeAnimationOptions? AsKeyframeAnimationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAnimateOptions(KeyframeAnimationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAppendHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementAppendNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementAppendNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementAppendNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementBeforeHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementBeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementBeforeNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementBeforeNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementBeforeNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementInnerHTML : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInnerHTML(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInnerHTML(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInnerHTML(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInnerHTML(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementInsertAdjacentHTMLString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInsertAdjacentHTMLString(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInsertAdjacentHTMLString(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInsertAdjacentHTMLString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInsertAdjacentHTMLString(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FileRef、string、FormData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementInternalsSetFormValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValue(FileRef value);
    /// <summary>按 JS 可观察的值域读取 FileRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileRef? AsFile { [ESInline("typeof File === \u0027function\u0027 \u0026\u0026 __arg1 instanceof File ? __arg1 : null")] get; }
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValue(FileRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValue(string value);

    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValue(FormData value);
    /// <summary>按 JS 可观察的值域读取 FormData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FormData? AsFormData { [ESInline("typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData ? __arg1 : null")] get; }
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValue(FormData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FileRef、string、FormData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementInternalsSetFormValueState : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValueState(FileRef value);
    /// <summary>按 JS 可观察的值域读取 FileRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileRef? AsFile { [ESInline("typeof File === \u0027function\u0027 \u0026\u0026 __arg1 instanceof File ? __arg1 : null")] get; }
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValueState(FileRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValueState(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValueState(string value);

    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementInternalsSetFormValueState(FormData value);
    /// <summary>按 JS 可观察的值域读取 FormData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FormData? AsFormData { [ESInline("typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData ? __arg1 : null")] get; }
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementInternalsSetFormValueState(FormData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementOuterHTML : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementOuterHTML(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementOuterHTML(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementOuterHTML(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementOuterHTML(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementPrependHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementPrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementPrependNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementPrependNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementPrependNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementReplaceChildrenNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceChildrenNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceChildrenNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceChildrenNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceChildrenNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementReplaceWithHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementReplaceWithNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementReplaceWithNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementReplaceWithNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ScrollIntoViewOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementScrollIntoViewArg : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementScrollIntoViewArg(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementScrollIntoViewArg(bool value);

    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementScrollIntoViewArg(ScrollIntoViewOptions value);
    /// <summary>按 JS 可观察的值域读取 ScrollIntoViewOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ScrollIntoViewOptions? AsScrollIntoViewOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementScrollIntoViewArg(ScrollIntoViewOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedType、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementSetAttributeNSValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetAttributeNSValue(TrustedType value);
    /// <summary>按 JS 可观察的值域读取 TrustedType。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedType? AsTrustedType { [ESInline("(typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML || typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript || typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL) ? __arg1 : null")] get; }
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeNSValue(TrustedType value);
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeNSValue(TrustedHTML value);
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeNSValue(TrustedScript value);
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeNSValue(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetAttributeNSValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeNSValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedType、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementSetAttributeValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetAttributeValue(TrustedType value);
    /// <summary>按 JS 可观察的值域读取 TrustedType。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedType? AsTrustedType { [ESInline("(typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML || typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript || typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL) ? __arg1 : null")] get; }
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeValue(TrustedType value);
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeValue(TrustedHTML value);
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeValue(TrustedScript value);
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeValue(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetAttributeValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetAttributeValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementSetHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementSetHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementSetHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementSetHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ViewTransitionUpdateCallback、StartViewTransitionOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStartViewTransitionCallbackOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);
    /// <summary>按 JS 可观察的值域读取 ViewTransitionUpdateCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ViewTransitionUpdateCallback? AsViewTransitionUpdateCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);

    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStartViewTransitionCallbackOptions(StartViewTransitionOptions value);
    /// <summary>按 JS 可观察的值域读取 StartViewTransitionOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern StartViewTransitionOptions? AsStartViewTransitionOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStartViewTransitionCallbackOptions(StartViewTransitionOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamAfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamAppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamBeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamPrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ElementStreamReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ElementStreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ElementStreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：EventListenerLiteral、HandleEventCallback。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct EventListenerValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 EventListenerLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventListenerValue(EventListenerLiteral value);
    /// <summary>按 JS 可观察的值域读取 EventListenerLiteral。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EventListenerLiteral? AsEventListenerLiteral { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EventListenerLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventListenerValue(EventListenerLiteral value);

    /// <summary>将 HandleEventCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventListenerValue(HandleEventCallback value);
    /// <summary>按 JS 可观察的值域读取 HandleEventCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HandleEventCallback? AsHandleEventCallback { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 HandleEventCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventListenerValue(HandleEventCallback value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AddEventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct EventTargetAddEventListenerOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventTargetAddEventListenerOptions(AddEventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 AddEventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AddEventListenerOptions? AsAddEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventTargetAddEventListenerOptions(AddEventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventTargetAddEventListenerOptions(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventTargetAddEventListenerOptions(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：EventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct EventTargetRemoveEventListenerOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventTargetRemoveEventListenerOptions(EventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 EventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EventListenerOptions? AsEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventTargetRemoveEventListenerOptions(EventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern EventTargetRemoveEventListenerOptions(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator EventTargetRemoveEventListenerOptions(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Client、ServiceWorker、MessagePort。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ExtendableMessageEventInitSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventInitSource(Client value);
    /// <summary>按 JS 可观察的值域读取 Client。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Client? AsClient { [ESInline("typeof Client === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Client ? __arg1 : null")] get; }
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventInitSource(Client value);

    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventInitSource(ServiceWorker value);
    /// <summary>按 JS 可观察的值域读取 ServiceWorker。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ServiceWorker? AsServiceWorker { [ESInline("typeof ServiceWorker === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ServiceWorker ? __arg1 : null")] get; }
    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventInitSource(ServiceWorker value);

    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventInitSource(MessagePort value);
    /// <summary>按 JS 可观察的值域读取 MessagePort。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MessagePort? AsMessagePort { [ESInline("typeof MessagePort === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MessagePort ? __arg1 : null")] get; }
    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventInitSource(MessagePort value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Client、ServiceWorker、MessagePort。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ExtendableMessageEventSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventSource(Client value);
    /// <summary>按 JS 可观察的值域读取 Client。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Client? AsClient { [ESInline("typeof Client === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Client ? __arg1 : null")] get; }
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventSource(Client value);

    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventSource(ServiceWorker value);
    /// <summary>按 JS 可观察的值域读取 ServiceWorker。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ServiceWorker? AsServiceWorker { [ESInline("typeof ServiceWorker === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ServiceWorker ? __arg1 : null")] get; }
    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventSource(ServiceWorker value);

    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ExtendableMessageEventSource(MessagePort value);
    /// <summary>按 JS 可观察的值域读取 MessagePort。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MessagePort? AsMessagePort { [ESInline("typeof MessagePort === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MessagePort ? __arg1 : null")] get; }
    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ExtendableMessageEventSource(MessagePort value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ArrayBuffer。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct FileReaderResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FileReaderResult(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileReaderResult(string value);

    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FileReaderResult(ArrayBuffer value);
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileReaderResult(ArrayBuffer value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FileRef、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct FormDataEntryValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FormDataEntryValue(FileRef value);
    /// <summary>按 JS 可观察的值域读取 FileRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileRef? AsFile { [ESInline("typeof File === \u0027function\u0027 \u0026\u0026 __arg1 instanceof File ? __arg1 : null")] get; }
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FormDataEntryValue(FileRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern FormDataEntryValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FormDataEntryValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Text、Element、CSSPseudoElement、DocumentRef。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct GeometryNode : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GeometryNode(Text value);
    /// <summary>按 JS 可观察的值域读取 Text。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Text? AsText { [ESInline("typeof Text === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Text ? __arg1 : null")] get; }
    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GeometryNode(Text value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GeometryNode(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GeometryNode(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GeometryNode(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GeometryNode(CSSPseudoElement value);

    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GeometryNode(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GeometryNode(DocumentRef value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct GetCharacteristicName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetCharacteristicName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetCharacteristicName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetCharacteristicName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetCharacteristicName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct GetDescriptorName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetDescriptorName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetDescriptorName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetDescriptorName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetDescriptorName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct GetServiceName : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetServiceName(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetServiceName(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GetServiceName(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GetServiceName(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、EffectTiming。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct GroupEffectTiming : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GroupEffectTiming(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GroupEffectTiming(double value);

    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern GroupEffectTiming(EffectTiming value);
    /// <summary>按 JS 可观察的值域读取 EffectTiming。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EffectTiming? AsEffectTiming { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator GroupEffectTiming(EffectTiming value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCollection、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLAllCollectionItemResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLAllCollectionItemResult(HTMLCollection value);
    /// <summary>按 JS 可观察的值域读取 HTMLCollection。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCollection? AsHTMLCollection { [ESInline("typeof HTMLCollection === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCollection ? __arg1 : null")] get; }
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLAllCollectionItemResult(HTMLCollection value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLAllCollectionItemResult(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLAllCollectionItemResult(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCollection、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLAllCollectionNamedItemResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLAllCollectionNamedItemResult(HTMLCollection value);
    /// <summary>按 JS 可观察的值域读取 HTMLCollection。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCollection? AsHTMLCollection { [ESInline("typeof HTMLCollection === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCollection ? __arg1 : null")] get; }
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLAllCollectionNamedItemResult(HTMLCollection value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLAllCollectionNamedItemResult(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLAllCollectionNamedItemResult(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、double、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLElementHidden : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLElementHidden(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLElementHidden(bool value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLElementHidden(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLElementHidden(double value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLElementHidden(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLElementHidden(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TogglePopoverOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLElementTogglePopoverOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLElementTogglePopoverOptions(TogglePopoverOptions value);
    /// <summary>按 JS 可观察的值域读取 TogglePopoverOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TogglePopoverOptions? AsTogglePopoverOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLElementTogglePopoverOptions(TogglePopoverOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLElementTogglePopoverOptions(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLElementTogglePopoverOptions(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RadioNodeList、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLFormControlsCollectionNamedItemResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLFormControlsCollectionNamedItemResult(RadioNodeList value);
    /// <summary>按 JS 可观察的值域读取 RadioNodeList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RadioNodeList? AsRadioNodeList { [ESInline("typeof RadioNodeList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RadioNodeList ? __arg1 : null")] get; }
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLFormControlsCollectionNamedItemResult(RadioNodeList value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLFormControlsCollectionNamedItemResult(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLFormControlsCollectionNamedItemResult(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RadioNodeList、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLFormElementResult : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLFormElementResult(RadioNodeList value);
    /// <summary>按 JS 可观察的值域读取 RadioNodeList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RadioNodeList? AsRadioNodeList { [ESInline("typeof RadioNodeList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RadioNodeList ? __arg1 : null")] get; }
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLFormElementResult(RadioNodeList value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLFormElementResult(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLFormElementResult(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLIFrameElementSrcdoc : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLIFrameElementSrcdoc(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLIFrameElementSrcdoc(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLIFrameElementSrcdoc(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLIFrameElementSrcdoc(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLElement、int。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLOptionsCollectionAddBefore : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOptionsCollectionAddBefore(HTMLElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLElement? AsHTMLElement { [ESInline("typeof HTMLElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOptionsCollectionAddBefore(HTMLElement value);

    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOptionsCollectionAddBefore(int value);
    /// <summary>按 JS 可观察的值域读取 int。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern int? AsInt { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOptionsCollectionAddBefore(int value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLOptionElement、HTMLOptGroupElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLOptionsCollectionAddElement : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOptionsCollectionAddElement(HTMLOptionElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptionElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptionElement? AsHTMLOptionElement { [ESInline("typeof HTMLOptionElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptionElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOptionsCollectionAddElement(HTMLOptionElement value);

    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOptionsCollectionAddElement(HTMLOptGroupElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptGroupElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptGroupElement? AsHTMLOptGroupElement { [ESInline("typeof HTMLOptGroupElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptGroupElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOptionsCollectionAddElement(HTMLOptGroupElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLImageElement、SVGImageElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLOrSVGImageElement : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOrSVGImageElement(HTMLImageElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLImageElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLImageElement? AsHTMLImageElement { [ESInline("typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOrSVGImageElement(HTMLImageElement value);

    /// <summary>将 SVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOrSVGImageElement(SVGImageElement value);
    /// <summary>按 JS 可观察的值域读取 SVGImageElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SVGImageElement? AsSVGImageElement { [ESInline("typeof SVGImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SVGImageElement ? __arg1 : null")] get; }
    /// <summary>将 SVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOrSVGImageElement(SVGImageElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLScriptElement、SVGScriptElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLOrSVGScriptElement : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLScriptElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOrSVGScriptElement(HTMLScriptElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLScriptElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLScriptElement? AsHTMLScriptElement { [ESInline("typeof HTMLScriptElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLScriptElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLScriptElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOrSVGScriptElement(HTMLScriptElement value);

    /// <summary>将 SVGScriptElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLOrSVGScriptElement(SVGScriptElement value);
    /// <summary>按 JS 可观察的值域读取 SVGScriptElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SVGScriptElement? AsSVGScriptElement { [ESInline("typeof SVGScriptElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SVGScriptElement ? __arg1 : null")] get; }
    /// <summary>将 SVGScriptElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLOrSVGScriptElement(SVGScriptElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLScriptElementInnerText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementInnerText(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementInnerText(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementInnerText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementInnerText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLScriptElementSrc : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementSrc(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementSrc(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementSrc(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementSrc(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLScriptElementText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementText(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementText(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLScriptElementTextContent : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementTextContent(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementTextContent(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLScriptElementTextContent(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLScriptElementTextContent(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLElement、int。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLSelectElementAddBefore : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSelectElementAddBefore(HTMLElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLElement? AsHTMLElement { [ESInline("typeof HTMLElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSelectElementAddBefore(HTMLElement value);

    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSelectElementAddBefore(int value);
    /// <summary>按 JS 可观察的值域读取 int。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern int? AsInt { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSelectElementAddBefore(int value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLOptionElement、HTMLOptGroupElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLSelectElementAddElement : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSelectElementAddElement(HTMLOptionElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptionElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptionElement? AsHTMLOptionElement { [ESInline("typeof HTMLOptionElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptionElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSelectElementAddElement(HTMLOptionElement value);

    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSelectElementAddElement(HTMLOptGroupElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptGroupElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptGroupElement? AsHTMLOptGroupElement { [ESInline("typeof HTMLOptGroupElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptGroupElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSelectElementAddElement(HTMLOptGroupElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、Text。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct HTMLSlotElementAssignNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSlotElementAssignNodes(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSlotElementAssignNodes(Element value);

    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern HTMLSlotElementAssignNodes(Text value);
    /// <summary>按 JS 可观察的值域读取 Text。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Text? AsText { [ESInline("typeof Text === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Text ? __arg1 : null")] get; }
    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator HTMLSlotElementAssignNodes(Text value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ImageBitmapRenderingContextCanvas : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageBitmapRenderingContextCanvas(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapRenderingContextCanvas(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageBitmapRenderingContextCanvas(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapRenderingContextCanvas(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CanvasImageSource、Blob、ImageData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ImageBitmapSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CanvasImageSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageBitmapSource(CanvasImageSource value);
    /// <summary>按 JS 可观察的值域读取 CanvasImageSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasImageSource? AsCanvasImageSource { [ESInline("((typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement || typeof SVGImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SVGImageElement) || typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement || typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement || typeof ImageBitmap === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmap || typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas || typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame) ? __arg1 : null")] get; }
    /// <summary>将 CanvasImageSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(CanvasImageSource value);
    /// <summary>将 HTMLOrSVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(HTMLOrSVGImageElement value);
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(HTMLImageElement value);
    /// <summary>将 SVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(SVGImageElement value);
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(HTMLVideoElement value);
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(HTMLCanvasElement value);
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(ImageBitmap value);
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(OffscreenCanvas value);
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(VideoFrame value);

    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageBitmapSource(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(Blob value);

    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageBitmapSource(ImageData value);
    /// <summary>按 JS 可观察的值域读取 ImageData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageData? AsImageData { [ESInline("typeof ImageData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageData ? __arg1 : null")] get; }
    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBitmapSource(ImageData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Uint8ClampedArray、Float16Array。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ImageDataArray : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageDataArray(Uint8ClampedArray value);
    /// <summary>按 JS 可观察的值域读取 Uint8ClampedArray。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Uint8ClampedArray? AsUint8ClampedArray { [ESInline("typeof Uint8ClampedArray === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Uint8ClampedArray ? __arg1 : null")] get; }
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageDataArray(Uint8ClampedArray value);

    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImageDataArray(Float16Array value);
    /// <summary>按 JS 可观察的值域读取 Float16Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float16Array? AsFloat16Array { [ESInline("typeof Float16Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float16Array ? __arg1 : null")] get; }
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageDataArray(Float16Array value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ImportNodeOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ImportNodeOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImportNodeOptionsValue(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImportNodeOptionsValue(bool value);

    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImportNodeOptionsValue(ImportNodeOptions value);
    /// <summary>按 JS 可观察的值域读取 ImportNodeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImportNodeOptions? AsImportNodeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImportNodeOptionsValue(ImportNodeOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ImportScriptsUrls : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImportScriptsUrls(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImportScriptsUrls(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ImportScriptsUrls(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImportScriptsUrls(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct InsertAdjacentHTMLString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern InsertAdjacentHTMLString(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator InsertAdjacentHTMLString(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern InsertAdjacentHTMLString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator InsertAdjacentHTMLString(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、DocumentRef。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct IntersectionObserverInitRoot : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverInitRoot(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverInitRoot(Element value);

    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverInitRoot(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverInitRoot(DocumentRef value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、DocumentRef。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct IntersectionObserverRoot : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverRoot(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverRoot(Element value);

    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern IntersectionObserverRoot(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator IntersectionObserverRoot(DocumentRef value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct KeyframeAnimationOptionsRangeEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeEnd(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeEnd(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeEnd(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeEnd(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeEnd(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeEnd(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeEnd(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TimelineRangeOffset、CSSNumericValue、CSSKeywordValue、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct KeyframeAnimationOptionsRangeStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeStart(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeStart(TimelineRangeOffset value);

    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeStart(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeStart(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeStart(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeStart(CSSKeywordValue value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeAnimationOptionsRangeStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeAnimationOptionsRangeStart(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、KeyframeEffectOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct KeyframeEffectOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeEffectOptionsValue(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeEffectOptionsValue(double value);

    /// <summary>将 KeyframeEffectOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern KeyframeEffectOptionsValue(KeyframeEffectOptions value);
    /// <summary>按 JS 可观察的值域读取 KeyframeEffectOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern KeyframeEffectOptions? AsKeyframeEffectOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 KeyframeEffectOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator KeyframeEffectOptionsValue(KeyframeEffectOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：LanguageModelToolSuccess、LanguageModelToolError。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct LanguageModelToolResponse : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 LanguageModelToolSuccess 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelToolResponse(LanguageModelToolSuccess value);
    /// <summary>按 JS 可观察的值域读取 LanguageModelToolSuccess。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelToolSuccess? AsLanguageModelToolSuccess { [ESInline("typeof LanguageModelToolSuccess === \u0027function\u0027 \u0026\u0026 __arg1 instanceof LanguageModelToolSuccess ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelToolSuccess 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelToolResponse(LanguageModelToolSuccess value);

    /// <summary>将 LanguageModelToolError 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LanguageModelToolResponse(LanguageModelToolError value);
    /// <summary>按 JS 可观察的值域读取 LanguageModelToolError。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelToolError? AsLanguageModelToolError { [ESInline("typeof LanguageModelToolError === \u0027function\u0027 \u0026\u0026 __arg1 instanceof LanguageModelToolError ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelToolError 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelToolResponse(LanguageModelToolError value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、AutoKeyword。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct LineAndPositionSetting : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LineAndPositionSetting(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LineAndPositionSetting(double value);

    /// <summary>将 AutoKeyword 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern LineAndPositionSetting(AutoKeyword value);
    /// <summary>按 JS 可观察的值域读取 AutoKeyword。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AutoKeyword? AsAutoKeyword { [ESInline("[\u0022auto\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AutoKeyword 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LineAndPositionSetting(AutoKeyword value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：BigInt、double。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MLNumber : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 BigInt 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MLNumber(BigInt value);
    /// <summary>按 JS 可观察的值域读取 BigInt。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern BigInt? AsBigInt { [ESInline("typeof __arg1 === \u0027bigint\u0027 ? __arg1 : null")] get; }
    /// <summary>将 BigInt 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MLNumber(BigInt value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MLNumber(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MLNumber(double value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStream、MediaSource、Blob。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaProvider : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaProvider(MediaStream value);
    /// <summary>按 JS 可观察的值域读取 MediaStream。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStream? AsMediaStream { [ESInline("typeof MediaStream === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStream ? __arg1 : null")] get; }
    /// <summary>将 MediaStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaProvider(MediaStream value);

    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaProvider(MediaSource value);
    /// <summary>按 JS 可观察的值域读取 MediaSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaSource? AsMediaSource { [ESInline("typeof MediaSource === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaSource ? __arg1 : null")] get; }
    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaProvider(MediaSource value);

    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaProvider(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaProvider(Blob value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、MediaTrackConstraints。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaStreamConstraintsAudio : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamConstraintsAudio(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamConstraintsAudio(bool value);

    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamConstraintsAudio(MediaTrackConstraints value);
    /// <summary>按 JS 可观察的值域读取 MediaTrackConstraints。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaTrackConstraints? AsMediaTrackConstraints { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamConstraintsAudio(MediaTrackConstraints value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、MediaTrackConstraints。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaStreamConstraintsVideo : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamConstraintsVideo(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamConstraintsVideo(bool value);

    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamConstraintsVideo(MediaTrackConstraints value);
    /// <summary>按 JS 可观察的值域读取 MediaTrackConstraints。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaTrackConstraints? AsMediaTrackConstraints { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 MediaTrackConstraints 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamConstraintsVideo(MediaTrackConstraints value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStreamTrack、MediaStreamTrackHandle。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaStreamTrackOrHandle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamTrackOrHandle(MediaStreamTrack value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrack? AsMediaStreamTrack { [ESInline("typeof MediaStreamTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrack ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamTrackOrHandle(MediaStreamTrack value);

    /// <summary>将 MediaStreamTrackHandle 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamTrackOrHandle(MediaStreamTrackHandle value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrackHandle。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrackHandle? AsMediaStreamTrackHandle { [ESInline("typeof MediaStreamTrackHandle === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrackHandle ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrackHandle 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamTrackOrHandle(MediaStreamTrackHandle value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStreamTrackAudioStats、MediaStreamTrackVideoStats。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaStreamTrackStats : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStreamTrackAudioStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamTrackStats(MediaStreamTrackAudioStats value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrackAudioStats。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrackAudioStats? AsMediaStreamTrackAudioStats { [ESInline("typeof MediaStreamTrackAudioStats === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrackAudioStats ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrackAudioStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamTrackStats(MediaStreamTrackAudioStats value);

    /// <summary>将 MediaStreamTrackVideoStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaStreamTrackStats(MediaStreamTrackVideoStats value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrackVideoStats。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrackVideoStats? AsMediaStreamTrackVideoStats { [ESInline("typeof MediaStreamTrackVideoStats === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrackVideoStats ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrackVideoStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaStreamTrackStats(MediaStreamTrackVideoStats value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaTrackCapabilitiesEchoCancellation : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackCapabilitiesEchoCancellation(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackCapabilitiesEchoCancellation(bool value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackCapabilitiesEchoCancellation(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackCapabilitiesEchoCancellation(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ConstrainDouble。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaTrackConstraintSetPan : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetPan(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetPan(bool value);

    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetPan(ConstrainDouble value);
    /// <summary>按 JS 可观察的值域读取 ConstrainDouble。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainDouble? AsConstrainDouble { [ESInline("(typeof __arg1 === \u0027number\u0027 || __arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1)) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetPan(ConstrainDouble value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetPan(double value);
    /// <summary>将 ConstrainDoubleRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetPan(ConstrainDoubleRange value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ConstrainDouble。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaTrackConstraintSetTilt : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetTilt(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetTilt(bool value);

    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetTilt(ConstrainDouble value);
    /// <summary>按 JS 可观察的值域读取 ConstrainDouble。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainDouble? AsConstrainDouble { [ESInline("(typeof __arg1 === \u0027number\u0027 || __arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1)) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetTilt(ConstrainDouble value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetTilt(double value);
    /// <summary>将 ConstrainDoubleRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetTilt(ConstrainDoubleRange value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ConstrainDouble。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaTrackConstraintSetZoom : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetZoom(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetZoom(bool value);

    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackConstraintSetZoom(ConstrainDouble value);
    /// <summary>按 JS 可观察的值域读取 ConstrainDouble。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ConstrainDouble? AsConstrainDouble { [ESInline("(typeof __arg1 === \u0027number\u0027 || __arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1)) ? __arg1 : null")] get; }
    /// <summary>将 ConstrainDouble 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetZoom(ConstrainDouble value);
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetZoom(double value);
    /// <summary>将 ConstrainDoubleRange 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackConstraintSetZoom(ConstrainDoubleRange value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MediaTrackSettingsEchoCancellation : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackSettingsEchoCancellation(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackSettingsEchoCancellation(bool value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MediaTrackSettingsEchoCancellation(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MediaTrackSettingsEchoCancellation(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：WindowProxy、MessagePort、ServiceWorker。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct MessageEventSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 WindowProxy 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MessageEventSource(WindowProxy value);
    /// <summary>按 JS 可观察的值域读取 WindowProxy。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WindowProxy? AsWindowProxy { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 WindowProxy 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MessageEventSource(WindowProxy value);

    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MessageEventSource(MessagePort value);
    /// <summary>按 JS 可观察的值域读取 MessagePort。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MessagePort? AsMessagePort { [ESInline("typeof MessagePort === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MessagePort ? __arg1 : null")] get; }
    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MessageEventSource(MessagePort value);

    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern MessageEventSource(ServiceWorker value);
    /// <summary>按 JS 可观察的值域读取 ServiceWorker。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ServiceWorker? AsServiceWorker { [ESInline("typeof ServiceWorker === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ServiceWorker ? __arg1 : null")] get; }
    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator MessageEventSource(ServiceWorker value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：NodeFilterLiteral、AcceptNodeCallback。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct NodeFilterValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 NodeFilterLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern NodeFilterValue(NodeFilterLiteral value);
    /// <summary>按 JS 可观察的值域读取 NodeFilterLiteral。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern NodeFilterLiteral? AsNodeFilterLiteral { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 NodeFilterLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NodeFilterValue(NodeFilterLiteral value);

    /// <summary>将 AcceptNodeCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern NodeFilterValue(AcceptNodeCallback value);
    /// <summary>按 JS 可观察的值域读取 AcceptNodeCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AcceptNodeCallback? AsAcceptNodeCallback { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AcceptNodeCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NodeFilterValue(AcceptNodeCallback value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ObservableSubscriptionCallback、ObservableInspector。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ObservableInspectorUnion : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ObservableSubscriptionCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ObservableInspectorUnion(ObservableSubscriptionCallback value);
    /// <summary>按 JS 可观察的值域读取 ObservableSubscriptionCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ObservableSubscriptionCallback? AsObservableSubscriptionCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ObservableSubscriptionCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ObservableInspectorUnion(ObservableSubscriptionCallback value);

    /// <summary>将 ObservableInspector 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ObservableInspectorUnion(ObservableInspector value);
    /// <summary>按 JS 可观察的值域读取 ObservableInspector。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ObservableInspector? AsObservableInspector { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ObservableInspector 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ObservableInspectorUnion(ObservableInspector value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ObservableSubscriptionCallback、SubscriptionObserver。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ObserverUnion : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ObservableSubscriptionCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ObserverUnion(ObservableSubscriptionCallback value);
    /// <summary>按 JS 可观察的值域读取 ObservableSubscriptionCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ObservableSubscriptionCallback? AsObservableSubscriptionCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ObservableSubscriptionCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ObserverUnion(ObservableSubscriptionCallback value);

    /// <summary>将 SubscriptionObserver 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ObserverUnion(SubscriptionObserver value);
    /// <summary>按 JS 可观察的值域读取 SubscriptionObserver。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SubscriptionObserver? AsSubscriptionObserver { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SubscriptionObserver 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ObserverUnion(SubscriptionObserver value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AudioContextRenderSizeCategory、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OfflineAudioContextOptionsRenderSizeHint : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AudioContextRenderSizeCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OfflineAudioContextOptionsRenderSizeHint(AudioContextRenderSizeCategory value);
    /// <summary>按 JS 可观察的值域读取 AudioContextRenderSizeCategory。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioContextRenderSizeCategory? AsAudioContextRenderSizeCategory { [ESInline("[\u0022default\u0022,\u0022hardware\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioContextRenderSizeCategory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OfflineAudioContextOptionsRenderSizeHint(AudioContextRenderSizeCategory value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OfflineAudioContextOptionsRenderSizeHint(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OfflineAudioContextOptionsRenderSizeHint(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CanvasGradient、CanvasPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OffscreenCanvasRenderingContext2DFillStyle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DFillStyle(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DFillStyle(string value);

    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DFillStyle(CanvasGradient value);
    /// <summary>按 JS 可观察的值域读取 CanvasGradient。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasGradient? AsCanvasGradient { [ESInline("typeof CanvasGradient === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasGradient ? __arg1 : null")] get; }
    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DFillStyle(CanvasGradient value);

    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DFillStyle(CanvasPattern value);
    /// <summary>按 JS 可观察的值域读取 CanvasPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasPattern? AsCanvasPattern { [ESInline("typeof CanvasPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasPattern ? __arg1 : null")] get; }
    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DFillStyle(CanvasPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、DOMPointInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OffscreenCanvasRenderingContext2DRoundRectRadii : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DRoundRectRadii(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DRoundRectRadii(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DRoundRectRadii(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DRoundRectRadii(DOMPointInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CanvasGradient、CanvasPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OffscreenCanvasRenderingContext2DStrokeStyle : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DStrokeStyle(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DStrokeStyle(string value);

    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DStrokeStyle(CanvasGradient value);
    /// <summary>按 JS 可观察的值域读取 CanvasGradient。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasGradient? AsCanvasGradient { [ESInline("typeof CanvasGradient === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasGradient ? __arg1 : null")] get; }
    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DStrokeStyle(CanvasGradient value);

    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenCanvasRenderingContext2DStrokeStyle(CanvasPattern value);
    /// <summary>按 JS 可观察的值域读取 CanvasPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasPattern? AsCanvasPattern { [ESInline("typeof CanvasPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasPattern ? __arg1 : null")] get; }
    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenCanvasRenderingContext2DStrokeStyle(CanvasPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：OffscreenCanvasRenderingContext2D、ImageBitmapRenderingContext、WebGLRenderingContext、WebGL2RenderingContext、GPUCanvasContext。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OffscreenRenderingContext : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 OffscreenCanvasRenderingContext2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenRenderingContext(OffscreenCanvasRenderingContext2D value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvasRenderingContext2D。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvasRenderingContext2D? AsOffscreenCanvasRenderingContext2D { [ESInline("typeof OffscreenCanvasRenderingContext2D === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvasRenderingContext2D ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvasRenderingContext2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenRenderingContext(OffscreenCanvasRenderingContext2D value);

    /// <summary>将 ImageBitmapRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenRenderingContext(ImageBitmapRenderingContext value);
    /// <summary>按 JS 可观察的值域读取 ImageBitmapRenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmapRenderingContext? AsImageBitmapRenderingContext { [ESInline("typeof ImageBitmapRenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmapRenderingContext ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmapRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenRenderingContext(ImageBitmapRenderingContext value);

    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenRenderingContext(WebGLRenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGLRenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGLRenderingContext? AsWebGLRenderingContext { [ESInline("typeof WebGLRenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGLRenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenRenderingContext(WebGLRenderingContext value);

    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenRenderingContext(WebGL2RenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGL2RenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGL2RenderingContext? AsWebGL2RenderingContext { [ESInline("typeof WebGL2RenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGL2RenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenRenderingContext(WebGL2RenderingContext value);

    /// <summary>将 GPUCanvasContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OffscreenRenderingContext(GPUCanvasContext value);
    /// <summary>按 JS 可观察的值域读取 GPUCanvasContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUCanvasContext? AsGPUCanvasContext { [ESInline("typeof GPUCanvasContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUCanvasContext ? __arg1 : null")] get; }
    /// <summary>将 GPUCanvasContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OffscreenRenderingContext(GPUCanvasContext value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct OptionalEffectTimingDuration : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OptionalEffectTimingDuration(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OptionalEffectTimingDuration(double value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern OptionalEffectTimingDuration(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator OptionalEffectTimingDuration(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、CSSPseudoElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ParameterCurrentTarget : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParameterCurrentTarget(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParameterCurrentTarget(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParameterCurrentTarget(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParameterCurrentTarget(CSSPseudoElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：EventRef、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ParameterEvent : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 EventRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParameterEvent(EventRef value);
    /// <summary>按 JS 可观察的值域读取 EventRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EventRef? AsEventRef { [ESInline("typeof Event === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Event ? __arg1 : null")] get; }
    /// <summary>将 EventRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParameterEvent(EventRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParameterEvent(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParameterEvent(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Sanitizer、SanitizerConfig、SanitizerPresets。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ParseHTMLUnsafeOptionsSanitizer : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParseHTMLUnsafeOptionsSanitizer(Sanitizer value);
    /// <summary>按 JS 可观察的值域读取 Sanitizer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Sanitizer? AsSanitizer { [ESInline("typeof Sanitizer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Sanitizer ? __arg1 : null")] get; }
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParseHTMLUnsafeOptionsSanitizer(Sanitizer value);

    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParseHTMLUnsafeOptionsSanitizer(SanitizerConfig value);
    /// <summary>按 JS 可观察的值域读取 SanitizerConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerConfig? AsSanitizerConfig { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParseHTMLUnsafeOptionsSanitizer(SanitizerConfig value);

    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParseHTMLUnsafeOptionsSanitizer(SanitizerPresets value);
    /// <summary>按 JS 可观察的值域读取 SanitizerPresets。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerPresets? AsSanitizerPresets { [ESInline("[\u0022default\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParseHTMLUnsafeOptionsSanitizer(SanitizerPresets value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ParseHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ParseHTMLUnsafeOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParseHTMLUnsafeOptionsValue(ParseHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 ParseHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ParseHTMLUnsafeOptions? AsParseHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParseHTMLUnsafeOptionsValue(ParseHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ParseHTMLUnsafeOptionsValue(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ParseHTMLUnsafeOptionsValue(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：PasswordCredentialData、HTMLFormElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PasswordCredentialInit : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 PasswordCredentialData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PasswordCredentialInit(PasswordCredentialData value);
    /// <summary>按 JS 可观察的值域读取 PasswordCredentialData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern PasswordCredentialData? AsPasswordCredentialData { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 PasswordCredentialData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PasswordCredentialInit(PasswordCredentialData value);

    /// <summary>将 HTMLFormElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PasswordCredentialInit(HTMLFormElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLFormElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLFormElement? AsHTMLFormElement { [ESInline("typeof HTMLFormElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLFormElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLFormElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PasswordCredentialInit(HTMLFormElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Path2D、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct Path2DPath : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Path2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DPath(Path2D value);
    /// <summary>按 JS 可观察的值域读取 Path2D。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Path2D? AsPath2D { [ESInline("typeof Path2D === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Path2D ? __arg1 : null")] get; }
    /// <summary>将 Path2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DPath(Path2D value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DPath(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DPath(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、DOMPointInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct Path2DRoundRectRadii : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DRoundRectRadii(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DRoundRectRadii(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern Path2DRoundRectRadii(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator Path2DRoundRectRadii(DOMPointInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、double。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PerformanceMeasureOptionsEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureOptionsEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureOptionsEnd(string value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureOptionsEnd(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureOptionsEnd(double value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、double。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PerformanceMeasureOptionsStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureOptionsStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureOptionsStart(string value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureOptionsStart(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureOptionsStart(double value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、PerformanceMeasureOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PerformanceMeasureStartOrMeasureOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureStartOrMeasureOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureStartOrMeasureOptions(string value);

    /// <summary>将 PerformanceMeasureOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PerformanceMeasureStartOrMeasureOptions(PerformanceMeasureOptions value);
    /// <summary>按 JS 可观察的值域读取 PerformanceMeasureOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern PerformanceMeasureOptions? AsPerformanceMeasureOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 PerformanceMeasureOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PerformanceMeasureStartOrMeasureOptions(PerformanceMeasureOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct PrependNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PrependNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PrependNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern PrependNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PrependNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStreamTrack、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RTCPeerConnectionAddTransceiverTrackOrKind : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCPeerConnectionAddTransceiverTrackOrKind(MediaStreamTrack value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrack? AsMediaStreamTrack { [ESInline("typeof MediaStreamTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrack ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCPeerConnectionAddTransceiverTrackOrKind(MediaStreamTrack value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCPeerConnectionAddTransceiverTrackOrKind(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCPeerConnectionAddTransceiverTrackOrKind(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RTCRtpSFrameDecryptor、RTCRtpScriptTransform。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RTCRtpReceiverTransform : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RTCRtpSFrameDecryptor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCRtpReceiverTransform(RTCRtpSFrameDecryptor value);
    /// <summary>按 JS 可观察的值域读取 RTCRtpSFrameDecryptor。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCRtpSFrameDecryptor? AsRTCRtpSFrameDecryptor { [ESInline("typeof RTCRtpSFrameDecryptor === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCRtpSFrameDecryptor ? __arg1 : null")] get; }
    /// <summary>将 RTCRtpSFrameDecryptor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCRtpReceiverTransform(RTCRtpSFrameDecryptor value);

    /// <summary>将 RTCRtpScriptTransform 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCRtpReceiverTransform(RTCRtpScriptTransform value);
    /// <summary>按 JS 可观察的值域读取 RTCRtpScriptTransform。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCRtpScriptTransform? AsRTCRtpScriptTransform { [ESInline("typeof RTCRtpScriptTransform === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCRtpScriptTransform ? __arg1 : null")] get; }
    /// <summary>将 RTCRtpScriptTransform 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCRtpReceiverTransform(RTCRtpScriptTransform value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RTCRtpSFrameEncryptor、RTCRtpScriptTransform。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RTCRtpSenderTransform : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RTCRtpSFrameEncryptor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCRtpSenderTransform(RTCRtpSFrameEncryptor value);
    /// <summary>按 JS 可观察的值域读取 RTCRtpSFrameEncryptor。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCRtpSFrameEncryptor? AsRTCRtpSFrameEncryptor { [ESInline("typeof RTCRtpSFrameEncryptor === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCRtpSFrameEncryptor ? __arg1 : null")] get; }
    /// <summary>将 RTCRtpSFrameEncryptor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCRtpSenderTransform(RTCRtpSFrameEncryptor value);

    /// <summary>将 RTCRtpScriptTransform 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RTCRtpSenderTransform(RTCRtpScriptTransform value);
    /// <summary>按 JS 可观察的值域读取 RTCRtpScriptTransform。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCRtpScriptTransform? AsRTCRtpScriptTransform { [ESInline("typeof RTCRtpScriptTransform === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCRtpScriptTransform ? __arg1 : null")] get; }
    /// <summary>将 RTCRtpScriptTransform 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RTCRtpSenderTransform(RTCRtpScriptTransform value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RangeCreateContextualFragmentString : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RangeCreateContextualFragmentString(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RangeCreateContextualFragmentString(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RangeCreateContextualFragmentString(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RangeCreateContextualFragmentString(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ReadableStreamDefaultController、ReadableByteStreamController。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReadableStreamController : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ReadableStreamDefaultController 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReadableStreamController(ReadableStreamDefaultController value);
    /// <summary>按 JS 可观察的值域读取 ReadableStreamDefaultController。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStreamDefaultController? AsReadableStreamDefaultController { [ESInline("typeof ReadableStreamDefaultController === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStreamDefaultController ? __arg1 : null")] get; }
    /// <summary>将 ReadableStreamDefaultController 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReadableStreamController(ReadableStreamDefaultController value);

    /// <summary>将 ReadableByteStreamController 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReadableStreamController(ReadableByteStreamController value);
    /// <summary>按 JS 可观察的值域读取 ReadableByteStreamController。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableByteStreamController? AsReadableByteStreamController { [ESInline("typeof ReadableByteStreamController === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableByteStreamController ? __arg1 : null")] get; }
    /// <summary>将 ReadableByteStreamController 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReadableStreamController(ReadableByteStreamController value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ReadableStreamDefaultReader、ReadableStreamBYOBReader。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReadableStreamReader : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ReadableStreamDefaultReader 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReadableStreamReader(ReadableStreamDefaultReader value);
    /// <summary>按 JS 可观察的值域读取 ReadableStreamDefaultReader。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStreamDefaultReader? AsReadableStreamDefaultReader { [ESInline("typeof ReadableStreamDefaultReader === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStreamDefaultReader ? __arg1 : null")] get; }
    /// <summary>将 ReadableStreamDefaultReader 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReadableStreamReader(ReadableStreamDefaultReader value);

    /// <summary>将 ReadableStreamBYOBReader 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReadableStreamReader(ReadableStreamBYOBReader value);
    /// <summary>按 JS 可观察的值域读取 ReadableStreamBYOBReader。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStreamBYOBReader? AsReadableStreamBYOBReader { [ESInline("typeof ReadableStreamBYOBReader === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStreamBYOBReader ? __arg1 : null")] get; }
    /// <summary>将 ReadableStreamBYOBReader 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReadableStreamReader(ReadableStreamBYOBReader value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：EventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RemoveEventListenerOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RemoveEventListenerOptions(EventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 EventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EventListenerOptions? AsEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RemoveEventListenerOptions(EventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RemoveEventListenerOptions(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RemoveEventListenerOptions(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CanvasRenderingContext2D、ImageBitmapRenderingContext、WebGLRenderingContext、WebGL2RenderingContext、GPUCanvasContext。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RenderingContext : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CanvasRenderingContext2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RenderingContext(CanvasRenderingContext2D value);
    /// <summary>按 JS 可观察的值域读取 CanvasRenderingContext2D。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasRenderingContext2D? AsCanvasRenderingContext2D { [ESInline("typeof CanvasRenderingContext2D === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasRenderingContext2D ? __arg1 : null")] get; }
    /// <summary>将 CanvasRenderingContext2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RenderingContext(CanvasRenderingContext2D value);

    /// <summary>将 ImageBitmapRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RenderingContext(ImageBitmapRenderingContext value);
    /// <summary>按 JS 可观察的值域读取 ImageBitmapRenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmapRenderingContext? AsImageBitmapRenderingContext { [ESInline("typeof ImageBitmapRenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmapRenderingContext ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmapRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RenderingContext(ImageBitmapRenderingContext value);

    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RenderingContext(WebGLRenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGLRenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGLRenderingContext? AsWebGLRenderingContext { [ESInline("typeof WebGLRenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGLRenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RenderingContext(WebGLRenderingContext value);

    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RenderingContext(WebGL2RenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGL2RenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGL2RenderingContext? AsWebGL2RenderingContext { [ESInline("typeof WebGL2RenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGL2RenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RenderingContext(WebGL2RenderingContext value);

    /// <summary>将 GPUCanvasContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RenderingContext(GPUCanvasContext value);
    /// <summary>按 JS 可观察的值域读取 GPUCanvasContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUCanvasContext? AsGPUCanvasContext { [ESInline("typeof GPUCanvasContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUCanvasContext ? __arg1 : null")] get; }
    /// <summary>将 GPUCanvasContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RenderingContext(GPUCanvasContext value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReplaceChildrenNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceChildrenNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceChildrenNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceChildrenNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceChildrenNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReplaceWithNodes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceWithNodes(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceWithNodes(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReplaceWithNodes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReplaceWithNodes(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FenceEvent、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ReportEventType : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FenceEvent 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReportEventType(FenceEvent value);
    /// <summary>按 JS 可观察的值域读取 FenceEvent。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FenceEvent? AsFenceEvent { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 FenceEvent 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReportEventType(FenceEvent value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ReportEventType(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ReportEventType(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Request、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RequestInfo : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Request 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RequestInfo(Request value);
    /// <summary>按 JS 可观察的值域读取 Request。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Request? AsRequest { [ESInline("typeof Request === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Request ? __arg1 : null")] get; }
    /// <summary>将 Request 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RequestInfo(Request value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RequestInfo(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RequestInfo(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Float32Array、Float64Array、DOMMatrix。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RotationMatrixType : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RotationMatrixType(Float32Array value);
    /// <summary>按 JS 可观察的值域读取 Float32Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float32Array? AsFloat32Array { [ESInline("typeof Float32Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float32Array ? __arg1 : null")] get; }
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RotationMatrixType(Float32Array value);

    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RotationMatrixType(Float64Array value);
    /// <summary>按 JS 可观察的值域读取 Float64Array。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Float64Array? AsFloat64Array { [ESInline("typeof Float64Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float64Array ? __arg1 : null")] get; }
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RotationMatrixType(Float64Array value);

    /// <summary>将 DOMMatrix 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RotationMatrixType(DOMMatrix value);
    /// <summary>按 JS 可观察的值域读取 DOMMatrix。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMMatrix? AsDOMMatrix { [ESInline("typeof DOMMatrix === \u0027function\u0027 \u0026\u0026 __arg1 instanceof DOMMatrix ? __arg1 : null")] get; }
    /// <summary>将 DOMMatrix 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RotationMatrixType(DOMMatrix value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、DOMPointInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RoundRectRadii : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RoundRectRadii(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RoundRectRadii(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RoundRectRadii(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RoundRectRadii(DOMPointInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RouterSourceDict、RouterSourceEnum。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct RouterSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RouterSourceDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RouterSource(RouterSourceDict value);
    /// <summary>按 JS 可观察的值域读取 RouterSourceDict。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterSourceDict? AsRouterSourceDict { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterSourceDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RouterSource(RouterSourceDict value);

    /// <summary>将 RouterSourceEnum 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern RouterSource(RouterSourceEnum value);
    /// <summary>按 JS 可观察的值域读取 RouterSourceEnum。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RouterSourceEnum? AsRouterSourceEnum { [ESInline("[\u0022cache\u0022,\u0022fetch-event\u0022,\u0022network\u0022,\u0022race-network-and-fetch-handler\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 RouterSourceEnum 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator RouterSource(RouterSourceEnum value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RTCEncodedVideoFrame、RTCEncodedAudioFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SFrameTransformErrorEventFrame : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SFrameTransformErrorEventFrame(RTCEncodedVideoFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedVideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedVideoFrame? AsRTCEncodedVideoFrame { [ESInline("typeof RTCEncodedVideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedVideoFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SFrameTransformErrorEventFrame(RTCEncodedVideoFrame value);

    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SFrameTransformErrorEventFrame(RTCEncodedAudioFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedAudioFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedAudioFrame? AsRTCEncodedAudioFrame { [ESInline("typeof RTCEncodedAudioFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedAudioFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SFrameTransformErrorEventFrame(RTCEncodedAudioFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RTCEncodedVideoFrame、RTCEncodedAudioFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SFrameTransformErrorEventInitFrame : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SFrameTransformErrorEventInitFrame(RTCEncodedVideoFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedVideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedVideoFrame? AsRTCEncodedVideoFrame { [ESInline("typeof RTCEncodedVideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedVideoFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SFrameTransformErrorEventInitFrame(RTCEncodedVideoFrame value);

    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SFrameTransformErrorEventInitFrame(RTCEncodedAudioFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedAudioFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedAudioFrame? AsRTCEncodedAudioFrame { [ESInline("typeof RTCEncodedAudioFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedAudioFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SFrameTransformErrorEventInitFrame(RTCEncodedAudioFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TrustedScriptURL。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SVGAnimatedStringBaseVal : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SVGAnimatedStringBaseVal(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SVGAnimatedStringBaseVal(string value);

    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SVGAnimatedStringBaseVal(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SVGAnimatedStringBaseVal(TrustedScriptURL value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SanitizerAttributeNamespace。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SanitizerAttribute : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerAttribute(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerAttribute(string value);

    /// <summary>将 SanitizerAttributeNamespace 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerAttribute(SanitizerAttributeNamespace value);
    /// <summary>按 JS 可观察的值域读取 SanitizerAttributeNamespace。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerAttributeNamespace? AsSanitizerAttributeNamespace { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerAttributeNamespace 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerAttribute(SanitizerAttributeNamespace value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SanitizerConfig、SanitizerPresets。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SanitizerConfiguration : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerConfiguration(SanitizerConfig value);
    /// <summary>按 JS 可观察的值域读取 SanitizerConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerConfig? AsSanitizerConfig { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerConfiguration(SanitizerConfig value);

    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerConfiguration(SanitizerPresets value);
    /// <summary>按 JS 可观察的值域读取 SanitizerPresets。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerPresets? AsSanitizerPresets { [ESInline("[\u0022default\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerConfiguration(SanitizerPresets value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SanitizerElementNamespace。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SanitizerElement : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerElement(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerElement(string value);

    /// <summary>将 SanitizerElementNamespace 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerElement(SanitizerElementNamespace value);
    /// <summary>按 JS 可观察的值域读取 SanitizerElementNamespace。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerElementNamespace? AsSanitizerElementNamespace { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerElementNamespace 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerElement(SanitizerElementNamespace value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SanitizerElementNamespaceWithAttributes。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SanitizerElementWithAttributes : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerElementWithAttributes(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerElementWithAttributes(string value);

    /// <summary>将 SanitizerElementNamespaceWithAttributes 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerElementWithAttributes(SanitizerElementNamespaceWithAttributes value);
    /// <summary>按 JS 可观察的值域读取 SanitizerElementNamespaceWithAttributes。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerElementNamespaceWithAttributes? AsSanitizerElementNamespaceWithAttributes { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerElementNamespaceWithAttributes 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerElementWithAttributes(SanitizerElementNamespaceWithAttributes value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SanitizerProcessingInstruction。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SanitizerPI : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerPI(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerPI(string value);

    /// <summary>将 SanitizerProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SanitizerPI(SanitizerProcessingInstruction value);
    /// <summary>按 JS 可观察的值域读取 SanitizerProcessingInstruction。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerProcessingInstruction? AsSanitizerProcessingInstruction { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerProcessingInstruction 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SanitizerPI(SanitizerProcessingInstruction value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ScrollIntoViewOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ScrollIntoViewArg : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ScrollIntoViewArg(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ScrollIntoViewArg(bool value);

    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ScrollIntoViewArg(ScrollIntoViewOptions value);
    /// <summary>按 JS 可观察的值域读取 ScrollIntoViewOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ScrollIntoViewOptions? AsScrollIntoViewOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ScrollIntoViewArg(ScrollIntoViewOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：DocumentRef、XMLHttpRequestBodyInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SendBody : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SendBody(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(DocumentRef value);

    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SendBody(XMLHttpRequestBodyInit value);
    /// <summary>按 JS 可观察的值域读取 XMLHttpRequestBodyInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern XMLHttpRequestBodyInit? AsXMLHttpRequestBodyInit { [ESInline("(typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob || (ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) || typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData || typeof URLSearchParams === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLSearchParams || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(XMLHttpRequestBodyInit value);
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Blob value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(BigUint64Array value);
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(FormData value);
    /// <summary>将 URLSearchParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(URLSearchParams value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendBody(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、EffectTiming。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SequenceEffectTiming : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SequenceEffectTiming(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SequenceEffectTiming(double value);

    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SequenceEffectTiming(EffectTiming value);
    /// <summary>按 JS 可观察的值域读取 EffectTiming。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EffectTiming? AsEffectTiming { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SequenceEffectTiming(EffectTiming value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ServiceWorkerContainerRegisterScriptURL : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ServiceWorkerContainerRegisterScriptURL(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ServiceWorkerContainerRegisterScriptURL(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ServiceWorkerContainerRegisterScriptURL(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ServiceWorkerContainerRegisterScriptURL(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedType、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetAttributeNSValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetAttributeNSValue(TrustedType value);
    /// <summary>按 JS 可观察的值域读取 TrustedType。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedType? AsTrustedType { [ESInline("(typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML || typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript || typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL) ? __arg1 : null")] get; }
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeNSValue(TrustedType value);
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeNSValue(TrustedHTML value);
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeNSValue(TrustedScript value);
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeNSValue(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetAttributeNSValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeNSValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedType、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetAttributeValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetAttributeValue(TrustedType value);
    /// <summary>按 JS 可观察的值域读取 TrustedType。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedType? AsTrustedType { [ESInline("(typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML || typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript || typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL) ? __arg1 : null")] get; }
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeValue(TrustedType value);
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeValue(TrustedHTML value);
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeValue(TrustedScript value);
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeValue(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetAttributeValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetAttributeValue(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FileRef、string、FormData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetFormValueState : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetFormValueState(FileRef value);
    /// <summary>按 JS 可观察的值域读取 FileRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileRef? AsFile { [ESInline("typeof File === \u0027function\u0027 \u0026\u0026 __arg1 instanceof File ? __arg1 : null")] get; }
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetFormValueState(FileRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetFormValueState(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetFormValueState(string value);

    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetFormValueState(FormData value);
    /// <summary>按 JS 可观察的值域读取 FormData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FormData? AsFormData { [ESInline("typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData ? __arg1 : null")] get; }
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetFormValueState(FormData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Sanitizer、SanitizerConfig、SanitizerPresets。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetHTMLOptionsSanitizer : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLOptionsSanitizer(Sanitizer value);
    /// <summary>按 JS 可观察的值域读取 Sanitizer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Sanitizer? AsSanitizer { [ESInline("typeof Sanitizer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Sanitizer ? __arg1 : null")] get; }
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLOptionsSanitizer(Sanitizer value);

    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLOptionsSanitizer(SanitizerConfig value);
    /// <summary>按 JS 可观察的值域读取 SanitizerConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerConfig? AsSanitizerConfig { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLOptionsSanitizer(SanitizerConfig value);

    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLOptionsSanitizer(SanitizerPresets value);
    /// <summary>按 JS 可观察的值域读取 SanitizerPresets。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerPresets? AsSanitizerPresets { [ESInline("[\u0022default\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLOptionsSanitizer(SanitizerPresets value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Sanitizer、SanitizerConfig、SanitizerPresets。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetHTMLUnsafeOptionsSanitizer : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLUnsafeOptionsSanitizer(Sanitizer value);
    /// <summary>按 JS 可观察的值域读取 Sanitizer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Sanitizer? AsSanitizer { [ESInline("typeof Sanitizer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Sanitizer ? __arg1 : null")] get; }
    /// <summary>将 Sanitizer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLUnsafeOptionsSanitizer(Sanitizer value);

    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLUnsafeOptionsSanitizer(SanitizerConfig value);
    /// <summary>按 JS 可观察的值域读取 SanitizerConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerConfig? AsSanitizerConfig { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLUnsafeOptionsSanitizer(SanitizerConfig value);

    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLUnsafeOptionsSanitizer(SanitizerPresets value);
    /// <summary>按 JS 可观察的值域读取 SanitizerPresets。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerPresets? AsSanitizerPresets { [ESInline("[\u0022default\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLUnsafeOptionsSanitizer(SanitizerPresets value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetHTMLUnsafeOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLUnsafeOptionsValue(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLUnsafeOptionsValue(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetHTMLUnsafeOptionsValue(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetHTMLUnsafeOptionsValue(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SetSinkId : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetSinkId(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetSinkId(string value);

    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SetSinkId(AudioSinkOptions value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkOptions? AsAudioSinkOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SetSinkId(AudioSinkOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、CSSPseudoElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowAnimationNewTarget : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowAnimationNewTarget(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowAnimationNewTarget(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowAnimationNewTarget(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowAnimationNewTarget(CSSPseudoElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootAppendHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootAppendHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootAppendHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootAppendHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootAppendHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootAppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootInnerHTML : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootInnerHTML(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootInnerHTML(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootInnerHTML(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootInnerHTML(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootPrependHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootPrependHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootPrependHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootPrependHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootPrependHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootPrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootSetHTMLUnsafeHtml : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootSetHTMLUnsafeHtml(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootSetHTMLUnsafeHtml(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootSetHTMLUnsafeHtml(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootSetHTMLUnsafeHtml(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootSetHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootSetHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootSetHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootSetHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootSetHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootStreamAppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootStreamHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ShadowRootStreamPrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ShadowRootStreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ShadowRootStreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SharedWorkerOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SharedWorkerOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SharedWorkerOptionsValue(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SharedWorkerOptionsValue(string value);

    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SharedWorkerOptionsValue(SharedWorkerOptions value);
    /// <summary>按 JS 可观察的值域读取 SharedWorkerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SharedWorkerOptions? AsSharedWorkerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SharedWorkerOptionsValue(SharedWorkerOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SharedWorkerScriptURL : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SharedWorkerScriptURL(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SharedWorkerScriptURL(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SharedWorkerScriptURL(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SharedWorkerScriptURL(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：WellKnownDirectory、FileSystemHandle。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StartInDirectory : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 WellKnownDirectory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StartInDirectory(WellKnownDirectory value);
    /// <summary>按 JS 可观察的值域读取 WellKnownDirectory。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WellKnownDirectory? AsWellKnownDirectory { [ESInline("[\u0022desktop\u0022,\u0022documents\u0022,\u0022downloads\u0022,\u0022music\u0022,\u0022pictures\u0022,\u0022videos\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 WellKnownDirectory 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StartInDirectory(WellKnownDirectory value);

    /// <summary>将 FileSystemHandle 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StartInDirectory(FileSystemHandle value);
    /// <summary>按 JS 可观察的值域读取 FileSystemHandle。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileSystemHandle? AsFileSystemHandle { [ESInline("typeof FileSystemHandle === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FileSystemHandle ? __arg1 : null")] get; }
    /// <summary>将 FileSystemHandle 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StartInDirectory(FileSystemHandle value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ViewTransitionUpdateCallback、StartViewTransitionOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StartViewTransitionCallbackOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);
    /// <summary>按 JS 可观察的值域读取 ViewTransitionUpdateCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ViewTransitionUpdateCallback? AsViewTransitionUpdateCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StartViewTransitionCallbackOptions(ViewTransitionUpdateCallback value);

    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StartViewTransitionCallbackOptions(StartViewTransitionOptions value);
    /// <summary>按 JS 可观察的值域读取 StartViewTransitionOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern StartViewTransitionOptions? AsStartViewTransitionOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StartViewTransitionCallbackOptions(StartViewTransitionOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Blob、MediaSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StorageAccessHandleCreateObjectURLObj : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StorageAccessHandleCreateObjectURLObj(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StorageAccessHandleCreateObjectURLObj(Blob value);

    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StorageAccessHandleCreateObjectURLObj(MediaSource value);
    /// <summary>按 JS 可观察的值域读取 MediaSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaSource? AsMediaSource { [ESInline("typeof MediaSource === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaSource ? __arg1 : null")] get; }
    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StorageAccessHandleCreateObjectURLObj(MediaSource value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SharedWorkerOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StorageAccessHandleSharedWorkerOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StorageAccessHandleSharedWorkerOptions(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StorageAccessHandleSharedWorkerOptions(string value);

    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StorageAccessHandleSharedWorkerOptions(SharedWorkerOptions value);
    /// <summary>按 JS 可观察的值域读取 SharedWorkerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SharedWorkerOptions? AsSharedWorkerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StorageAccessHandleSharedWorkerOptions(SharedWorkerOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamAfterHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamAfterHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamAfterHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamAppendHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamAppendHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamAppendHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamBeforeHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamBeforeHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamBeforeHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamPrependHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamPrependHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamPrependHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StreamReplaceWithHTMLUnsafeOptions : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamReplaceWithHTMLUnsafeOptions(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StreamReplaceWithHTMLUnsafeOptions(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Node、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCache : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCache(Node value);
    /// <summary>按 JS 可观察的值域读取 Node。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Node? AsNode { [ESInline("typeof Node === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Node ? __arg1 : null")] get; }
    /// <summary>将 Node 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCache(Node value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCache(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCache(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue(TrustedHTML value);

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

/// <summary>WebIDL 联合值：string、uint。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue10 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue10(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue10(string value);

    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue10(uint value);
    /// <summary>按 JS 可观察的值域读取 uint。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern uint? AsUint { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 uint 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue10(uint value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStreamTrackAudioStats、MediaStreamTrackVideoStats。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue11 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStreamTrackAudioStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue11(MediaStreamTrackAudioStats value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrackAudioStats。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrackAudioStats? AsMediaStreamTrackAudioStats { [ESInline("typeof MediaStreamTrackAudioStats === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrackAudioStats ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrackAudioStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue11(MediaStreamTrackAudioStats value);

    /// <summary>将 MediaStreamTrackVideoStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue11(MediaStreamTrackVideoStats value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrackVideoStats。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrackVideoStats? AsMediaStreamTrackVideoStats { [ESInline("typeof MediaStreamTrackVideoStats === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrackVideoStats ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrackVideoStats 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue11(MediaStreamTrackVideoStats value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、double、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue12 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue12(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue12(bool value);

    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue12(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue12(double value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue12(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue12(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TogglePopoverOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue13 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue13(TogglePopoverOptions value);
    /// <summary>按 JS 可观察的值域读取 TogglePopoverOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TogglePopoverOptions? AsTogglePopoverOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue13(TogglePopoverOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue13(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue13(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、PerformanceMeasureOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue14 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue14(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue14(string value);

    /// <summary>将 PerformanceMeasureOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue14(PerformanceMeasureOptions value);
    /// <summary>按 JS 可观察的值域读取 PerformanceMeasureOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern PerformanceMeasureOptions? AsPerformanceMeasureOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 PerformanceMeasureOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue14(PerformanceMeasureOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ViewTransitionUpdateCallback、StartViewTransitionOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue15 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue15(ViewTransitionUpdateCallback value);
    /// <summary>按 JS 可观察的值域读取 ViewTransitionUpdateCallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ViewTransitionUpdateCallback? AsViewTransitionUpdateCallback { [ESInline("typeof __arg1 === \u0027function\u0027 ? __arg1 : null")] get; }
    /// <summary>将 ViewTransitionUpdateCallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue15(ViewTransitionUpdateCallback value);

    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue15(StartViewTransitionOptions value);
    /// <summary>按 JS 可观察的值域读取 StartViewTransitionOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern StartViewTransitionOptions? AsStartViewTransitionOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 StartViewTransitionOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue15(StartViewTransitionOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ScrollIntoViewOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue16 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue16(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue16(bool value);

    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue16(ScrollIntoViewOptions value);
    /// <summary>按 JS 可观察的值域读取 ScrollIntoViewOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ScrollIntoViewOptions? AsScrollIntoViewOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ScrollIntoViewOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue16(ScrollIntoViewOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedType、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue17 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue17(TrustedType value);
    /// <summary>按 JS 可观察的值域读取 TrustedType。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedType? AsTrustedType { [ESInline("(typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML || typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript || typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL) ? __arg1 : null")] get; }
    /// <summary>将 TrustedType 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue17(TrustedType value);
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue17(TrustedHTML value);
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue17(TrustedScript value);
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue17(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue17(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue17(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue18 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue18(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue18(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue18(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue18(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SetHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue2 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue2(SetHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 SetHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SetHTMLUnsafeOptions? AsSetHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SetHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue2(SetHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue2(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue2(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、CSSPseudoElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue21 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue21(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue21(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue21(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue21(CSSPseudoElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ElementCreationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue22 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue22(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue22(string value);

    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue22(ElementCreationOptions value);
    /// <summary>按 JS 可观察的值域读取 ElementCreationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ElementCreationOptions? AsElementCreationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ElementCreationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue22(ElementCreationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：bool、ImportNodeOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue23 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue23(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue23(bool value);

    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue23(ImportNodeOptions value);
    /// <summary>按 JS 可观察的值域读取 ImportNodeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImportNodeOptions? AsImportNodeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ImportNodeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue23(ImportNodeOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ParseHTMLUnsafeOptions、TrustedHTMLParserOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue24 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue24(ParseHTMLUnsafeOptions value);
    /// <summary>按 JS 可观察的值域读取 ParseHTMLUnsafeOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ParseHTMLUnsafeOptions? AsParseHTMLUnsafeOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 ParseHTMLUnsafeOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue24(ParseHTMLUnsafeOptions value);

    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue24(TrustedHTMLParserOptions value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTMLParserOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTMLParserOptions? AsTrustedHTMLParserOptions { [ESInline("typeof TrustedHTMLParserOptions === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTMLParserOptions ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTMLParserOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue24(TrustedHTMLParserOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：AddEventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue25 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue25(AddEventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 AddEventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AddEventListenerOptions? AsAddEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AddEventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue25(AddEventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue25(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue25(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：EventListenerOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue26 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue26(EventListenerOptions value);
    /// <summary>按 JS 可观察的值域读取 EventListenerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EventListenerOptions? AsEventListenerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EventListenerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue26(EventListenerOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue26(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue26(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、ArrayBuffer。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue27 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue27(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue27(string value);

    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue27(ArrayBuffer value);
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue27(ArrayBuffer value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Blob、MediaSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue28 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue28(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue28(Blob value);

    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue28(MediaSource value);
    /// <summary>按 JS 可观察的值域读取 MediaSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaSource? AsMediaSource { [ESInline("typeof MediaSource === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaSource ? __arg1 : null")] get; }
    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue28(MediaSource value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、CanvasGradient、CanvasPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue3 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue3(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue3(string value);

    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue3(CanvasGradient value);
    /// <summary>按 JS 可观察的值域读取 CanvasGradient。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasGradient? AsCanvasGradient { [ESInline("typeof CanvasGradient === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasGradient ? __arg1 : null")] get; }
    /// <summary>将 CanvasGradient 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue3(CanvasGradient value);

    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue3(CanvasPattern value);
    /// <summary>按 JS 可观察的值域读取 CanvasPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CanvasPattern? AsCanvasPattern { [ESInline("typeof CanvasPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CanvasPattern ? __arg1 : null")] get; }
    /// <summary>将 CanvasPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue3(CanvasPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCollection、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue30 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue30(HTMLCollection value);
    /// <summary>按 JS 可观察的值域读取 HTMLCollection。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCollection? AsHTMLCollection { [ESInline("typeof HTMLCollection === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCollection ? __arg1 : null")] get; }
    /// <summary>将 HTMLCollection 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue30(HTMLCollection value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue30(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue30(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RadioNodeList、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue31 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue31(RadioNodeList value);
    /// <summary>按 JS 可观察的值域读取 RadioNodeList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RadioNodeList? AsRadioNodeList { [ESInline("typeof RadioNodeList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RadioNodeList ? __arg1 : null")] get; }
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue31(RadioNodeList value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue31(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue31(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLOptionElement、HTMLOptGroupElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue32 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue32(HTMLOptionElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptionElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptionElement? AsHTMLOptionElement { [ESInline("typeof HTMLOptionElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptionElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptionElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue32(HTMLOptionElement value);

    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue32(HTMLOptGroupElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLOptGroupElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLOptGroupElement? AsHTMLOptGroupElement { [ESInline("typeof HTMLOptGroupElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLOptGroupElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLOptGroupElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue32(HTMLOptGroupElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLElement、int。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue33 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue33(HTMLElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLElement? AsHTMLElement { [ESInline("typeof HTMLElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue33(HTMLElement value);

    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue33(int value);
    /// <summary>按 JS 可观察的值域读取 int。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern int? AsInt { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 int 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue33(int value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：VideoTrack、AudioTrack、TextTrack。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue34 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue34(VideoTrack value);
    /// <summary>按 JS 可观察的值域读取 VideoTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoTrack? AsVideoTrack { [ESInline("typeof VideoTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoTrack ? __arg1 : null")] get; }
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue34(VideoTrack value);

    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue34(AudioTrack value);
    /// <summary>按 JS 可观察的值域读取 AudioTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioTrack? AsAudioTrack { [ESInline("typeof AudioTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioTrack ? __arg1 : null")] get; }
    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue34(AudioTrack value);

    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue34(TextTrack value);
    /// <summary>按 JS 可观察的值域读取 TextTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TextTrack? AsTextTrack { [ESInline("typeof TextTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TextTrack ? __arg1 : null")] get; }
    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue34(TextTrack value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RadioNodeList、Element。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue35 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue35(RadioNodeList value);
    /// <summary>按 JS 可观察的值域读取 RadioNodeList。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RadioNodeList? AsRadioNodeList { [ESInline("typeof RadioNodeList === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RadioNodeList ? __arg1 : null")] get; }
    /// <summary>将 RadioNodeList 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue35(RadioNodeList value);

    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue35(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue35(Element value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue36 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue36(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue36(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue36(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue36(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue37 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue37(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue37(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue37(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue37(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue38 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue38(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue38(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue38(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue38(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScript、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue39 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue39(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue39(TrustedScript value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue39(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue39(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、DOMPointInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue4 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue4(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue4(double value);

    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue4(DOMPointInit value);
    /// <summary>按 JS 可观察的值域读取 DOMPointInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DOMPointInit? AsDOMPointInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 DOMPointInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue4(DOMPointInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、Text。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue40 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue40(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue40(Element value);

    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue40(Text value);
    /// <summary>按 JS 可观察的值域读取 Text。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Text? AsText { [ESInline("typeof Text === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Text ? __arg1 : null")] get; }
    /// <summary>将 Text 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue40(Text value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Path2D、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue41 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Path2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue41(Path2D value);
    /// <summary>按 JS 可观察的值域读取 Path2D。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Path2D? AsPath2D { [ESInline("typeof Path2D === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Path2D ? __arg1 : null")] get; }
    /// <summary>将 Path2D 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue41(Path2D value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue41(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue41(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：FileRef、string、FormData。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue42 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue42(FileRef value);
    /// <summary>按 JS 可观察的值域读取 FileRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FileRef? AsFile { [ESInline("typeof File === \u0027function\u0027 \u0026\u0026 __arg1 instanceof File ? __arg1 : null")] get; }
    /// <summary>将 FileRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue42(FileRef value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue42(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue42(string value);

    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue42(FormData value);
    /// <summary>按 JS 可观察的值域读取 FormData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FormData? AsFormData { [ESInline("typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData ? __arg1 : null")] get; }
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue42(FormData value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：SanitizerConfig、SanitizerPresets。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue43 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue43(SanitizerConfig value);
    /// <summary>按 JS 可观察的值域读取 SanitizerConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerConfig? AsSanitizerConfig { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue43(SanitizerConfig value);

    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue43(SanitizerPresets value);
    /// <summary>按 JS 可观察的值域读取 SanitizerPresets。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SanitizerPresets? AsSanitizerPresets { [ESInline("[\u0022default\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SanitizerPresets 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue43(SanitizerPresets value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue44 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue44(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue44(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue44(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue44(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、SharedWorkerOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue45 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue45(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue45(string value);

    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue45(SharedWorkerOptions value);
    /// <summary>按 JS 可观察的值域读取 SharedWorkerOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SharedWorkerOptions? AsSharedWorkerOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 SharedWorkerOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue45(SharedWorkerOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、DocumentRef。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue49 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue49(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue49(Element value);

    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue49(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue49(DocumentRef value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Client、ServiceWorker、MessagePort。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue51 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue51(Client value);
    /// <summary>按 JS 可观察的值域读取 Client。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Client? AsClient { [ESInline("typeof Client === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Client ? __arg1 : null")] get; }
    /// <summary>将 Client 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue51(Client value);

    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue51(ServiceWorker value);
    /// <summary>按 JS 可观察的值域读取 ServiceWorker。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ServiceWorker? AsServiceWorker { [ESInline("typeof ServiceWorker === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ServiceWorker ? __arg1 : null")] get; }
    /// <summary>将 ServiceWorker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue51(ServiceWorker value);

    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue51(MessagePort value);
    /// <summary>按 JS 可观察的值域读取 MessagePort。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MessagePort? AsMessagePort { [ESInline("typeof MessagePort === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MessagePort ? __arg1 : null")] get; }
    /// <summary>将 MessagePort 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue51(MessagePort value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TrustedScriptURL。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue52 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue52(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue52(string value);

    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue52(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue52(TrustedScriptURL value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Element、CSSPseudoElement。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue53 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue53(Element value);
    /// <summary>按 JS 可观察的值域读取 Element。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Element? AsElement { [ESInline("typeof Element === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Element ? __arg1 : null")] get; }
    /// <summary>将 Element 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue53(Element value);

    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue53(CSSPseudoElement value);
    /// <summary>按 JS 可观察的值域读取 CSSPseudoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSPseudoElement? AsCSSPseudoElement { [ESInline("typeof CSSPseudoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSPseudoElement ? __arg1 : null")] get; }
    /// <summary>将 CSSPseudoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue53(CSSPseudoElement value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：DocumentRef、XMLHttpRequestBodyInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue54 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue54(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(DocumentRef value);

    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue54(XMLHttpRequestBodyInit value);
    /// <summary>按 JS 可观察的值域读取 XMLHttpRequestBodyInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern XMLHttpRequestBodyInit? AsXMLHttpRequestBodyInit { [ESInline("(typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob || (ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) || typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData || typeof URLSearchParams === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLSearchParams || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(XMLHttpRequestBodyInit value);
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Blob value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(BigUint64Array value);
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(FormData value);
    /// <summary>将 URLSearchParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(URLSearchParams value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue54(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、KeyframeEffectOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue56 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue56(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue56(double value);

    /// <summary>将 KeyframeEffectOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue56(KeyframeEffectOptions value);
    /// <summary>按 JS 可观察的值域读取 KeyframeEffectOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern KeyframeEffectOptions? AsKeyframeEffectOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 KeyframeEffectOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue56(KeyframeEffectOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、EffectTiming。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue57 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue57(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue57(double value);

    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue57(EffectTiming value);
    /// <summary>按 JS 可观察的值域读取 EffectTiming。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern EffectTiming? AsEffectTiming { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 EffectTiming 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue57(EffectTiming value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkInfo。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue58 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue58(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue58(string value);

    /// <summary>将 AudioSinkInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue58(AudioSinkInfo value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkInfo。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkInfo? AsAudioSinkInfo { [ESInline("typeof AudioSinkInfo === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioSinkInfo ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkInfo 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue58(AudioSinkInfo value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、AudioSinkOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue59 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue59(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue59(string value);

    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue59(AudioSinkOptions value);
    /// <summary>按 JS 可观察的值域读取 AudioSinkOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioSinkOptions? AsAudioSinkOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 AudioSinkOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue59(AudioSinkOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：double、KeyframeAnimationOptions。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue6 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue6(double value);
    /// <summary>按 JS 可观察的值域读取 double。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double? AsDouble { [ESInline("typeof __arg1 === \u0027number\u0027 ? __arg1 : null")] get; }
    /// <summary>将 double 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue6(double value);

    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue6(KeyframeAnimationOptions value);
    /// <summary>按 JS 可观察的值域读取 KeyframeAnimationOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern KeyframeAnimationOptions? AsKeyframeAnimationOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 KeyframeAnimationOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue6(KeyframeAnimationOptions value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：MediaStreamTrack、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue65 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue65(MediaStreamTrack value);
    /// <summary>按 JS 可观察的值域读取 MediaStreamTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaStreamTrack? AsMediaStreamTrack { [ESInline("typeof MediaStreamTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaStreamTrack ? __arg1 : null")] get; }
    /// <summary>将 MediaStreamTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue65(MediaStreamTrack value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue65(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue65(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：RTCEncodedVideoFrame、RTCEncodedAudioFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue66 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue66(RTCEncodedVideoFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedVideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedVideoFrame? AsRTCEncodedVideoFrame { [ESInline("typeof RTCEncodedVideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedVideoFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedVideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue66(RTCEncodedVideoFrame value);

    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue66(RTCEncodedAudioFrame value);
    /// <summary>按 JS 可观察的值域读取 RTCEncodedAudioFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern RTCEncodedAudioFrame? AsRTCEncodedAudioFrame { [ESInline("typeof RTCEncodedAudioFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof RTCEncodedAudioFrame ? __arg1 : null")] get; }
    /// <summary>将 RTCEncodedAudioFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue66(RTCEncodedAudioFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue7 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue7(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue7(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue7(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue7(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValue8 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue8(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue8(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValue8(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue8(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CryptoKey、CryptoKeyPair。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValueValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CryptoKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValueValue(CryptoKey value);
    /// <summary>按 JS 可观察的值域读取 CryptoKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CryptoKey? AsCryptoKey { [ESInline("typeof CryptoKey === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CryptoKey ? __arg1 : null")] get; }
    /// <summary>将 CryptoKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValueValue(CryptoKey value);

    /// <summary>将 CryptoKeyPair 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValueValue(CryptoKeyPair value);
    /// <summary>按 JS 可观察的值域读取 CryptoKeyPair。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CryptoKeyPair? AsCryptoKeyPair { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CryptoKeyPair 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValueValue(CryptoKeyPair value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ArrayBuffer、JsonWebKey。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCacheValueValue2 : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValueValue2(ArrayBuffer value);
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValueValue2(ArrayBuffer value);

    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern StructuralCacheValueValue2(JsonWebKey value);
    /// <summary>按 JS 可观察的值域读取 JsonWebKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern JsonWebKey? AsJsonWebKey { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValueValue2(JsonWebKey value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ArrayBuffer、JsonWebKey。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SubtleCryptoExportKeyResultValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SubtleCryptoExportKeyResultValue(ArrayBuffer value);
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoExportKeyResultValue(ArrayBuffer value);

    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SubtleCryptoExportKeyResultValue(JsonWebKey value);
    /// <summary>按 JS 可观察的值域读取 JsonWebKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern JsonWebKey? AsJsonWebKey { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoExportKeyResultValue(JsonWebKey value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CryptoKey、CryptoKeyPair。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct SubtleCryptoGenerateKeyResultValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CryptoKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SubtleCryptoGenerateKeyResultValue(CryptoKey value);
    /// <summary>按 JS 可观察的值域读取 CryptoKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CryptoKey? AsCryptoKey { [ESInline("typeof CryptoKey === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CryptoKey ? __arg1 : null")] get; }
    /// <summary>将 CryptoKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoGenerateKeyResultValue(CryptoKey value);

    /// <summary>将 CryptoKeyPair 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern SubtleCryptoGenerateKeyResultValue(CryptoKeyPair value);
    /// <summary>按 JS 可观察的值域读取 CryptoKeyPair。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CryptoKeyPair? AsCryptoKeyPair { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 CryptoKeyPair 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoGenerateKeyResultValue(CryptoKeyPair value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TaskPriority、TaskSignal。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TaskSignalAnyInitPriority : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TaskPriority 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TaskSignalAnyInitPriority(TaskPriority value);
    /// <summary>按 JS 可观察的值域读取 TaskPriority。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TaskPriority? AsTaskPriority { [ESInline("[\u0022user-blocking\u0022,\u0022user-visible\u0022,\u0022background\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TaskPriority 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TaskSignalAnyInitPriority(TaskPriority value);

    /// <summary>将 TaskSignal 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TaskSignalAnyInitPriority(TaskSignal value);
    /// <summary>按 JS 可观察的值域读取 TaskSignal。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TaskSignal? AsTaskSignal { [ESInline("typeof TaskSignal === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TaskSignal ? __arg1 : null")] get; }
    /// <summary>将 TaskSignal 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TaskSignalAnyInitPriority(TaskSignal value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ImageBitmap、ImageData、HTMLImageElement、HTMLCanvasElement、HTMLVideoElement、OffscreenCanvas、VideoFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TexImageSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(ImageBitmap value);
    /// <summary>按 JS 可观察的值域读取 ImageBitmap。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmap? AsImageBitmap { [ESInline("typeof ImageBitmap === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmap ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(ImageBitmap value);

    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(ImageData value);
    /// <summary>按 JS 可观察的值域读取 ImageData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageData? AsImageData { [ESInline("typeof ImageData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageData ? __arg1 : null")] get; }
    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(ImageData value);

    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(HTMLImageElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLImageElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLImageElement? AsHTMLImageElement { [ESInline("typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(HTMLImageElement value);

    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(HTMLCanvasElement value);

    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(HTMLVideoElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLVideoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLVideoElement? AsHTMLVideoElement { [ESInline("typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(HTMLVideoElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(OffscreenCanvas value);

    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TexImageSource(VideoFrame value);
    /// <summary>按 JS 可观察的值域读取 VideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoFrame? AsVideoFrame { [ESInline("typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame ? __arg1 : null")] get; }
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TexImageSource(VideoFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TimelineRangeOffset。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TimelineTriggerRangeOptionsActivationRangeEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActivationRangeEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActivationRangeEnd(string value);

    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActivationRangeEnd(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActivationRangeEnd(TimelineRangeOffset value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TimelineRangeOffset。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TimelineTriggerRangeOptionsActivationRangeStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActivationRangeStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActivationRangeStart(string value);

    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActivationRangeStart(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActivationRangeStart(TimelineRangeOffset value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TimelineRangeOffset。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TimelineTriggerRangeOptionsActiveRangeEnd : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActiveRangeEnd(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActiveRangeEnd(string value);

    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActiveRangeEnd(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActiveRangeEnd(TimelineRangeOffset value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、TimelineRangeOffset。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TimelineTriggerRangeOptionsActiveRangeStart : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActiveRangeStart(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActiveRangeStart(string value);

    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimelineTriggerRangeOptionsActiveRangeStart(TimelineRangeOffset value);
    /// <summary>按 JS 可观察的值域读取 TimelineRangeOffset。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TimelineRangeOffset? AsTimelineRangeOffset { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TimelineRangeOffset 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimelineTriggerRangeOptionsActiveRangeStart(TimelineRangeOffset value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、Delegate、TrustedScript。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TimerHandler : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimerHandler(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimerHandler(string value);

    /// <summary>将 Delegate 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimerHandler(Delegate value);
    /// <summary>按 JS 可观察的值域读取 Delegate。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Delegate? AsDelegate { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 Delegate 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimerHandler(Delegate value);

    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TimerHandler(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TimerHandler(TrustedScript value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TogglePopoverOptions、bool。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TogglePopoverOptionsValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TogglePopoverOptionsValue(TogglePopoverOptions value);
    /// <summary>按 JS 可观察的值域读取 TogglePopoverOptions。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TogglePopoverOptions? AsTogglePopoverOptions { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 TogglePopoverOptions 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TogglePopoverOptionsValue(TogglePopoverOptions value);

    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TogglePopoverOptionsValue(bool value);
    /// <summary>按 JS 可观察的值域读取 bool。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === \u0027boolean\u0027 ? __arg1 : null")] get; }
    /// <summary>将 bool 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TogglePopoverOptionsValue(bool value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：VideoTrack、AudioTrack、TextTrack。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TrackEventInitTrack : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventInitTrack(VideoTrack value);
    /// <summary>按 JS 可观察的值域读取 VideoTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoTrack? AsVideoTrack { [ESInline("typeof VideoTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoTrack ? __arg1 : null")] get; }
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventInitTrack(VideoTrack value);

    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventInitTrack(AudioTrack value);
    /// <summary>按 JS 可观察的值域读取 AudioTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioTrack? AsAudioTrack { [ESInline("typeof AudioTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioTrack ? __arg1 : null")] get; }
    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventInitTrack(AudioTrack value);

    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventInitTrack(TextTrack value);
    /// <summary>按 JS 可观察的值域读取 TextTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TextTrack? AsTextTrack { [ESInline("typeof TextTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TextTrack ? __arg1 : null")] get; }
    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventInitTrack(TextTrack value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：VideoTrack、AudioTrack、TextTrack。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TrackEventTrack : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventTrack(VideoTrack value);
    /// <summary>按 JS 可观察的值域读取 VideoTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoTrack? AsVideoTrack { [ESInline("typeof VideoTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoTrack ? __arg1 : null")] get; }
    /// <summary>将 VideoTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventTrack(VideoTrack value);

    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventTrack(AudioTrack value);
    /// <summary>按 JS 可观察的值域读取 AudioTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioTrack? AsAudioTrack { [ESInline("typeof AudioTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioTrack ? __arg1 : null")] get; }
    /// <summary>将 AudioTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventTrack(AudioTrack value);

    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrackEventTrack(TextTrack value);
    /// <summary>按 JS 可观察的值域读取 TextTrack。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TextTrack? AsTextTrack { [ESInline("typeof TextTrack === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TextTrack ? __arg1 : null")] get; }
    /// <summary>将 TextTrack 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrackEventTrack(TextTrack value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、TrustedScript、TrustedScriptURL。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct TrustedType : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrustedType(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrustedType(TrustedHTML value);

    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrustedType(TrustedScript value);
    /// <summary>按 JS 可观察的值域读取 TrustedScript。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScript? AsTrustedScript { [ESInline("typeof TrustedScript === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScript ? __arg1 : null")] get; }
    /// <summary>将 TrustedScript 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrustedType(TrustedScript value);

    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern TrustedType(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator TrustedType(TrustedScriptURL value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Blob、MediaSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct URLCreateObjectURLObj : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLCreateObjectURLObj(Blob value);
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLCreateObjectURLObj(Blob value);

    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLCreateObjectURLObj(MediaSource value);
    /// <summary>按 JS 可观察的值域读取 MediaSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern MediaSource? AsMediaSource { [ESInline("typeof MediaSource === \u0027function\u0027 \u0026\u0026 __arg1 instanceof MediaSource ? __arg1 : null")] get; }
    /// <summary>将 MediaSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLCreateObjectURLObj(MediaSource value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、URLPatternInit、URLPattern。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct URLPatternCompatible : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLPatternCompatible(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLPatternCompatible(string value);

    /// <summary>将 URLPatternInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLPatternCompatible(URLPatternInit value);
    /// <summary>按 JS 可观察的值域读取 URLPatternInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern URLPatternInit? AsURLPatternInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 URLPatternInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLPatternCompatible(URLPatternInit value);

    /// <summary>将 URLPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLPatternCompatible(URLPattern value);
    /// <summary>按 JS 可观察的值域读取 URLPattern。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern URLPattern? AsURLPattern { [ESInline("typeof URLPattern === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLPattern ? __arg1 : null")] get; }
    /// <summary>将 URLPattern 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLPatternCompatible(URLPattern value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、URLPatternInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct URLPatternInput : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLPatternInput(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLPatternInput(string value);

    /// <summary>将 URLPatternInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern URLPatternInput(URLPatternInit value);
    /// <summary>按 JS 可观察的值域读取 URLPatternInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern URLPatternInit? AsURLPatternInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 URLPatternInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator URLPatternInput(URLPatternInit value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：string、FencedFrameConfig。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct UrnOrConfig : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern UrnOrConfig(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator UrnOrConfig(string value);

    /// <summary>将 FencedFrameConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern UrnOrConfig(FencedFrameConfig value);
    /// <summary>按 JS 可观察的值域读取 FencedFrameConfig。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FencedFrameConfig? AsFencedFrameConfig { [ESInline("typeof FencedFrameConfig === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FencedFrameConfig ? __arg1 : null")] get; }
    /// <summary>将 FencedFrameConfig 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator UrnOrConfig(FencedFrameConfig value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：CSSNumericValue、CSSKeywordValue。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct ViewTimelineOptionsInset : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ViewTimelineOptionsInset(CSSNumericValue value);
    /// <summary>按 JS 可观察的值域读取 CSSNumericValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSNumericValue? AsCSSNumericValue { [ESInline("typeof CSSNumericValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSNumericValue ? __arg1 : null")] get; }
    /// <summary>将 CSSNumericValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ViewTimelineOptionsInset(CSSNumericValue value);

    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern ViewTimelineOptionsInset(CSSKeywordValue value);
    /// <summary>按 JS 可观察的值域读取 CSSKeywordValue。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern CSSKeywordValue? AsCSSKeywordValue { [ESInline("typeof CSSKeywordValue === \u0027function\u0027 \u0026\u0026 __arg1 instanceof CSSKeywordValue ? __arg1 : null")] get; }
    /// <summary>将 CSSKeywordValue 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ViewTimelineOptionsInset(CSSKeywordValue value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WebGL2RenderingContextCanvas : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebGL2RenderingContextCanvas(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebGL2RenderingContextCanvas(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebGL2RenderingContextCanvas(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebGL2RenderingContextCanvas(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WebGLRenderingContextCanvas : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebGLRenderingContextCanvas(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [ESInline("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebGLRenderingContextCanvas(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WebGLRenderingContextCanvas(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [ESInline("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebGLRenderingContextCanvas(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WorkerGlobalScopeImportScriptsUrls : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerGlobalScopeImportScriptsUrls(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerGlobalScopeImportScriptsUrls(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerGlobalScopeImportScriptsUrls(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerGlobalScopeImportScriptsUrls(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：Worker、WorkerAndParameters。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WorkerOrWorkerAndParameters : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 Worker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerOrWorkerAndParameters(Worker value);
    /// <summary>按 JS 可观察的值域读取 Worker。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Worker? AsWorker { [ESInline("typeof Worker === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Worker ? __arg1 : null")] get; }
    /// <summary>将 Worker 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerOrWorkerAndParameters(Worker value);

    /// <summary>将 WorkerAndParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerOrWorkerAndParameters(WorkerAndParameters value);
    /// <summary>按 JS 可观察的值域读取 WorkerAndParameters。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WorkerAndParameters? AsWorkerAndParameters { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 WorkerAndParameters 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerOrWorkerAndParameters(WorkerAndParameters value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedScriptURL、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WorkerScriptURL : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerScriptURL(TrustedScriptURL value);
    /// <summary>按 JS 可观察的值域读取 TrustedScriptURL。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedScriptURL? AsTrustedScriptURL { [ESInline("typeof TrustedScriptURL === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedScriptURL ? __arg1 : null")] get; }
    /// <summary>将 TrustedScriptURL 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerScriptURL(TrustedScriptURL value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WorkerScriptURL(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WorkerScriptURL(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WriteText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WriteText(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteText(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WriteText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：TrustedHTML、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct WritelnText : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WritelnText(TrustedHTML value);
    /// <summary>按 JS 可观察的值域读取 TrustedHTML。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern TrustedHTML? AsTrustedHTML { [ESInline("typeof TrustedHTML === \u0027function\u0027 \u0026\u0026 __arg1 instanceof TrustedHTML ? __arg1 : null")] get; }
    /// <summary>将 TrustedHTML 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WritelnText(TrustedHTML value);

    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern WritelnText(string value);
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WritelnText(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：DocumentRef、XMLHttpRequestBodyInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct XMLHttpRequestSendBody : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XMLHttpRequestSendBody(DocumentRef value);
    /// <summary>按 JS 可观察的值域读取 DocumentRef。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern DocumentRef? AsDocumentRef { [ESInline("typeof Document === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Document ? __arg1 : null")] get; }
    /// <summary>将 DocumentRef 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(DocumentRef value);

    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XMLHttpRequestSendBody(XMLHttpRequestBodyInit value);
    /// <summary>按 JS 可观察的值域读取 XMLHttpRequestBodyInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern XMLHttpRequestBodyInit? AsXMLHttpRequestBodyInit { [ESInline("(typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob || (ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) || typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData || typeof URLSearchParams === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLSearchParams || typeof __arg1 === \u0027string\u0027) ? __arg1 : null")] get; }
    /// <summary>将 XMLHttpRequestBodyInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(XMLHttpRequestBodyInit value);
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Blob value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(BigUint64Array value);
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(FormData value);
    /// <summary>将 URLSearchParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(URLSearchParams value);
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestSendBody(string value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：XPathNSResolverLiteral、LookupNamespaceURICallback。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct XPathNSResolverValue : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 XPathNSResolverLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XPathNSResolverValue(XPathNSResolverLiteral value);
    /// <summary>按 JS 可观察的值域读取 XPathNSResolverLiteral。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern XPathNSResolverLiteral? AsXPathNSResolverLiteral { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 XPathNSResolverLiteral 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XPathNSResolverValue(XPathNSResolverLiteral value);

    /// <summary>将 LookupNamespaceURICallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XPathNSResolverValue(LookupNamespaceURICallback value);
    /// <summary>按 JS 可观察的值域读取 LookupNamespaceURICallback。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LookupNamespaceURICallback? AsLookupNamespaceURICallback { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 LookupNamespaceURICallback 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XPathNSResolverValue(LookupNamespaceURICallback value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：WebGLRenderingContext、WebGL2RenderingContext。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
[System.Runtime.CompilerServices.Union]
public readonly struct XRWebGLRenderingContext : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XRWebGLRenderingContext(WebGLRenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGLRenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGLRenderingContext? AsWebGLRenderingContext { [ESInline("typeof WebGLRenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGLRenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGLRenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XRWebGLRenderingContext(WebGLRenderingContext value);

    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [ESInline("__arg1")]
    public extern XRWebGLRenderingContext(WebGL2RenderingContext value);
    /// <summary>按 JS 可观察的值域读取 WebGL2RenderingContext。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WebGL2RenderingContext? AsWebGL2RenderingContext { [ESInline("typeof WebGL2RenderingContext === \u0027function\u0027 \u0026\u0026 __arg1 instanceof WebGL2RenderingContext ? __arg1 : null")] get; }
    /// <summary>将 WebGL2RenderingContext 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XRWebGLRenderingContext(WebGL2RenderingContext value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [ESInline("__arg1")] get; }
}

/// <summary>WebIDL 联合值：object、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct AlgorithmIdentifier
{
    /// <summary>按 JS 可观察的值域读取 object。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern object? AsObject { [ESInline("true ? __arg1 : null")] get; }
    /// <summary>将 object 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern AlgorithmIdentifier FromObject(object value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AlgorithmIdentifier(string value);

}

/// <summary>WebIDL 联合值：ArrayBuffer、SharedArrayBuffer、IArrayBufferView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct AllowSharedBufferSource
{
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(ArrayBuffer value);

    /// <summary>按 JS 可观察的值域读取 SharedArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern SharedArrayBuffer? AsSharedArrayBuffer { [ESInline("typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 SharedArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(SharedArrayBuffer value);

    /// <summary>按 JS 可观察的值域读取 IArrayBufferView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IArrayBufferView? AsIArrayBufferView { [ESInline("(ArrayBuffer.isView(__arg1)) ? __arg1 : null")] get; }
    /// <summary>将 IArrayBufferView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern AllowSharedBufferSource FromIArrayBufferView(IArrayBufferView value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator AllowSharedBufferSource(BigUint64Array value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct BlobPart
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern BlobPart FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BlobPart(string value);

}

/// <summary>WebIDL 联合值：ArrayBuffer、IArrayBufferView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct BufferSource
{
    /// <summary>按 JS 可观察的值域读取 ArrayBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ArrayBuffer? AsArrayBuffer { [ESInline("typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer ? __arg1 : null")] get; }
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(ArrayBuffer value);

    /// <summary>按 JS 可观察的值域读取 IArrayBufferView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IArrayBufferView? AsIArrayBufferView { [ESInline("(ArrayBuffer.isView(__arg1)) ? __arg1 : null")] get; }
    /// <summary>将 IArrayBufferView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern BufferSource FromIArrayBufferView(IArrayBufferView value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator BufferSource(BigUint64Array value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string、WriteParams。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct FileSystemWriteChunkType
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern FileSystemWriteChunkType FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(string value);

    /// <summary>按 JS 可观察的值域读取 WriteParams。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern WriteParams? AsWriteParams { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 WriteParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FileSystemWriteChunkType(WriteParams value);

}

/// <summary>WebIDL 联合值：string、IBufferSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct FontFaceSourceValue
{
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(string value);

    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern FontFaceSourceValue FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator FontFaceSourceValue(BigUint64Array value);

}

/// <summary>WebIDL 联合值：IDBObjectStore、IDBIndex。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct IDBCursorSource
{
    /// <summary>按 JS 可观察的值域读取 IDBObjectStore。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBObjectStore? AsIDBObjectStore { [ESInline("typeof IDBObjectStore === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBObjectStore ? __arg1 : null")] get; }
    /// <summary>将 IDBObjectStore 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern IDBCursorSource FromIDBObjectStore(IDBObjectStore value);

    /// <summary>按 JS 可观察的值域读取 IDBIndex。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBIndex? AsIDBIndex { [ESInline("typeof IDBIndex === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBIndex ? __arg1 : null")] get; }
    /// <summary>将 IDBIndex 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern IDBCursorSource FromIDBIndex(IDBIndex value);

}

/// <summary>WebIDL 联合值：IDBObjectStore、IDBIndex、IDBCursor。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct IDBRequestSource
{
    /// <summary>按 JS 可观察的值域读取 IDBObjectStore。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBObjectStore? AsIDBObjectStore { [ESInline("typeof IDBObjectStore === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBObjectStore ? __arg1 : null")] get; }
    /// <summary>将 IDBObjectStore 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern IDBRequestSource FromIDBObjectStore(IDBObjectStore value);

    /// <summary>按 JS 可观察的值域读取 IDBIndex。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBIndex? AsIDBIndex { [ESInline("typeof IDBIndex === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBIndex ? __arg1 : null")] get; }
    /// <summary>将 IDBIndex 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern IDBRequestSource FromIDBIndex(IDBIndex value);

    /// <summary>按 JS 可观察的值域读取 IDBCursor。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBCursor? AsIDBCursor { [ESInline("typeof IDBCursor === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBCursor ? __arg1 : null")] get; }
    /// <summary>将 IDBCursor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern IDBRequestSource FromIDBCursor(IDBCursor value);

}

/// <summary>WebIDL 联合值：IAllowSharedBufferSource、ReadableStream。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct ImageBufferSource
{
    /// <summary>按 JS 可观察的值域读取 IAllowSharedBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IAllowSharedBufferSource? AsIAllowSharedBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IAllowSharedBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern ImageBufferSource FromIAllowSharedBufferSource(IAllowSharedBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(ArrayBuffer value);
    /// <summary>将 SharedArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(SharedArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 ReadableStream。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ReadableStream? AsReadableStream { [ESInline("typeof ReadableStream === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ReadableStream ? __arg1 : null")] get; }
    /// <summary>将 ReadableStream 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator ImageBufferSource(ReadableStream value);

}

/// <summary>WebIDL 联合值：ImageBitmapSource、AudioBuffer、IBufferSource、string、LanguageModelToolCall、LanguageModelToolResponse。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct LanguageModelMessageValue
{
    /// <summary>按 JS 可观察的值域读取 ImageBitmapSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmapSource? AsImageBitmapSource { [ESInline("(((typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement || typeof SVGImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SVGImageElement) || typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement || typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement || typeof ImageBitmap === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmap || typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas || typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame) || typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob || typeof ImageData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageData) ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmapSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(ImageBitmapSource value);
    /// <summary>将 CanvasImageSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(CanvasImageSource value);
    /// <summary>将 HTMLOrSVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(HTMLOrSVGImageElement value);
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(HTMLImageElement value);
    /// <summary>将 SVGImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(SVGImageElement value);
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(HTMLVideoElement value);
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(HTMLCanvasElement value);
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(ImageBitmap value);
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(OffscreenCanvas value);
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(VideoFrame value);
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Blob value);
    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(ImageData value);

    /// <summary>按 JS 可观察的值域读取 AudioBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern AudioBuffer? AsAudioBuffer { [ESInline("typeof AudioBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof AudioBuffer ? __arg1 : null")] get; }
    /// <summary>将 AudioBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(AudioBuffer value);

    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern LanguageModelMessageValue FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(string value);

    /// <summary>按 JS 可观察的值域读取 LanguageModelToolCall。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelToolCall? AsLanguageModelToolCall { [ESInline("typeof LanguageModelToolCall === \u0027function\u0027 \u0026\u0026 __arg1 instanceof LanguageModelToolCall ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelToolCall 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(LanguageModelToolCall value);

    /// <summary>按 JS 可观察的值域读取 LanguageModelToolResponse。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern LanguageModelToolResponse? AsLanguageModelToolResponse { [ESInline("(typeof LanguageModelToolSuccess === \u0027function\u0027 \u0026\u0026 __arg1 instanceof LanguageModelToolSuccess || typeof LanguageModelToolError === \u0027function\u0027 \u0026\u0026 __arg1 instanceof LanguageModelToolError) ? __arg1 : null")] get; }
    /// <summary>将 LanguageModelToolResponse 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(LanguageModelToolResponse value);
    /// <summary>将 LanguageModelToolSuccess 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(LanguageModelToolSuccess value);
    /// <summary>将 LanguageModelToolError 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator LanguageModelMessageValue(LanguageModelToolError value);

}

/// <summary>WebIDL 联合值：string、IBufferSource、NDEFMessageInit。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct NDEFMessageSource
{
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(string value);

    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern NDEFMessageSource FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 NDEFMessageInit。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern NDEFMessageInit? AsNDEFMessageInit { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 NDEFMessageInit 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator NDEFMessageSource(NDEFMessageInit value);

}

/// <summary>WebIDL 联合值：IBufferSource、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct PushMessageDataInit
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern PushMessageDataInit FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushMessageDataInit(string value);

}

/// <summary>WebIDL 联合值：IBufferSource、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct PushSubscriptionOptionsInitApplicationServerKey
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern PushSubscriptionOptionsInitApplicationServerKey FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator PushSubscriptionOptionsInitApplicationServerKey(string value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct SendData
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern SendData FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SendData(string value);

}

/// <summary>WebIDL 联合值：string、IBufferSource。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct StructuralCacheValue19
{
    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(string value);

    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue19 FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue19(BigUint64Array value);

}

/// <summary>WebIDL 联合值：IDBObjectStore、IDBIndex、IDBCursor。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct StructuralCacheValue46
{
    /// <summary>按 JS 可观察的值域读取 IDBObjectStore。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBObjectStore? AsIDBObjectStore { [ESInline("typeof IDBObjectStore === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBObjectStore ? __arg1 : null")] get; }
    /// <summary>将 IDBObjectStore 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue46 FromIDBObjectStore(IDBObjectStore value);

    /// <summary>按 JS 可观察的值域读取 IDBIndex。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBIndex? AsIDBIndex { [ESInline("typeof IDBIndex === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBIndex ? __arg1 : null")] get; }
    /// <summary>将 IDBIndex 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue46 FromIDBIndex(IDBIndex value);

    /// <summary>按 JS 可观察的值域读取 IDBCursor。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBCursor? AsIDBCursor { [ESInline("typeof IDBCursor === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBCursor ? __arg1 : null")] get; }
    /// <summary>将 IDBCursor 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue46 FromIDBCursor(IDBCursor value);

}

/// <summary>WebIDL 联合值：IDBObjectStore、IDBIndex。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct StructuralCacheValue48
{
    /// <summary>按 JS 可观察的值域读取 IDBObjectStore。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBObjectStore? AsIDBObjectStore { [ESInline("typeof IDBObjectStore === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBObjectStore ? __arg1 : null")] get; }
    /// <summary>将 IDBObjectStore 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue48 FromIDBObjectStore(IDBObjectStore value);

    /// <summary>按 JS 可观察的值域读取 IDBIndex。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IDBIndex? AsIDBIndex { [ESInline("typeof IDBIndex === \u0027function\u0027 \u0026\u0026 __arg1 instanceof IDBIndex ? __arg1 : null")] get; }
    /// <summary>将 IDBIndex 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue48 FromIDBIndex(IDBIndex value);

}

/// <summary>WebIDL 联合值：IBufferSource、JsonWebKey。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct StructuralCacheValue60
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue60 FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 JsonWebKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern JsonWebKey? AsJsonWebKey { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue60(JsonWebKey value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct StructuralCacheValue67
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern StructuralCacheValue67 FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator StructuralCacheValue67(string value);

}

/// <summary>WebIDL 联合值：IBufferSource、JsonWebKey。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct SubtleCryptoImportKeyKeyData
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern SubtleCryptoImportKeyKeyData FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 JsonWebKey。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern JsonWebKey? AsJsonWebKey { [ESInline("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 JsonWebKey 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator SubtleCryptoImportKeyKeyData(JsonWebKey value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct WebSocketSendData
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern WebSocketSendData FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WebSocketSendData(string value);

}

/// <summary>WebIDL 联合值：IBufferSource、Blob、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct WriteParamsData
{
    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern WriteParamsData FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(Blob value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator WriteParamsData(string value);

}

/// <summary>WebIDL 联合值：Blob、IBufferSource、FormData、URLSearchParams、string。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[ESHost]
public readonly struct XMLHttpRequestBodyInit
{
    /// <summary>按 JS 可观察的值域读取 Blob。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern Blob? AsBlob { [ESInline("typeof Blob === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Blob ? __arg1 : null")] get; }
    /// <summary>将 Blob 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Blob value);

    /// <summary>按 JS 可观察的值域读取 IBufferSource。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern IBufferSource? AsIBufferSource { [ESInline("(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 IBufferSource 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern XMLHttpRequestBodyInit FromIBufferSource(IBufferSource value);
    /// <summary>将 ArrayBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(ArrayBuffer value);
    /// <summary>将 DataView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(DataView value);
    /// <summary>将 Uint8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Uint8Array value);
    /// <summary>将 Uint8ClampedArray 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Uint8ClampedArray value);
    /// <summary>将 Int8Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Int8Array value);
    /// <summary>将 Int16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Int16Array value);
    /// <summary>将 Uint16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Uint16Array value);
    /// <summary>将 Int32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Int32Array value);
    /// <summary>将 Uint32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Uint32Array value);
    /// <summary>将 Float16Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Float16Array value);
    /// <summary>将 Float32Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Float32Array value);
    /// <summary>将 Float64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(Float64Array value);
    /// <summary>将 BigInt64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(BigInt64Array value);
    /// <summary>将 BigUint64Array 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(BigUint64Array value);

    /// <summary>按 JS 可观察的值域读取 FormData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern FormData? AsFormData { [ESInline("typeof FormData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof FormData ? __arg1 : null")] get; }
    /// <summary>将 FormData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(FormData value);

    /// <summary>按 JS 可观察的值域读取 URLSearchParams。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern URLSearchParams? AsURLSearchParams { [ESInline("typeof URLSearchParams === \u0027function\u0027 \u0026\u0026 __arg1 instanceof URLSearchParams ? __arg1 : null")] get; }
    /// <summary>将 URLSearchParams 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(URLSearchParams value);

    /// <summary>按 JS 可观察的值域读取 string。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === \u0027string\u0027 ? __arg1 : null")] get; }
    /// <summary>将 string 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [ESInline("__arg1")]
    public static extern implicit operator XMLHttpRequestBodyInit(string value);

}
