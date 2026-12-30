namespace SharpJs.Web.GPUBufferUsage;

/// <summary>WebIDL 联合值：double[]、GPUColorDict。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(GPUColorCollectionBuilder), nameof(GPUColorCollectionBuilder.Create))]
public readonly struct GPUColor : System.Runtime.CompilerServices.IUnion, IEnumerable<double>
{
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUColor(double[] value);
    /// <summary>按 JS 可观察的值域读取 double[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern double[]? AsDoubleArray { [Snippet("(Array.isArray(__arg1) || (typeof Float64Array === \u0027function\u0027 \u0026\u0026 __arg1 instanceof Float64Array)) ? __arg1 : null")] get; }
    /// <summary>将 double[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUColor(double[] value);

    /// <summary>将 GPUColorDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUColor(GPUColorDict value);
    /// <summary>按 JS 可观察的值域读取 GPUColorDict。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUColorDict? AsGPUColorDict { [Snippet("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) \u0026\u0026 !(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 GPUColorDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUColor(GPUColorDict value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }

    IEnumerator<double> IEnumerable<double>.GetEnumerator()
        => ((IEnumerable<double>)(AsDoubleArray ?? Array.Empty<double>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<double>)this).GetEnumerator();
}

/// <summary>为 GPUColor 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class GPUColorCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static GPUColor Create(ReadOnlySpan<double> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：GPUIntegerCoordinate[]、GPUExtent3DDict。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(GPUExtent3DCollectionBuilder), nameof(GPUExtent3DCollectionBuilder.Create))]
public readonly struct GPUExtent3D : System.Runtime.CompilerServices.IUnion, IEnumerable<GPUIntegerCoordinate>
{
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUExtent3D(GPUIntegerCoordinate[] value);
    /// <summary>按 JS 可观察的值域读取 GPUIntegerCoordinate[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUIntegerCoordinate[]? AsGPUIntegerCoordinateArray { [Snippet("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUExtent3D(GPUIntegerCoordinate[] value);

    /// <summary>将 GPUExtent3DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUExtent3D(GPUExtent3DDict value);
    /// <summary>按 JS 可观察的值域读取 GPUExtent3DDict。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUExtent3DDict? AsGPUExtent3DDict { [Snippet("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) \u0026\u0026 !(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 GPUExtent3DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUExtent3D(GPUExtent3DDict value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }

    IEnumerator<GPUIntegerCoordinate> IEnumerable<GPUIntegerCoordinate>.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)(AsGPUIntegerCoordinateArray ?? Array.Empty<GPUIntegerCoordinate>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)this).GetEnumerator();
}

/// <summary>为 GPUExtent3D 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class GPUExtent3DCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static GPUExtent3D Create(ReadOnlySpan<GPUIntegerCoordinate> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：GPUIntegerCoordinate[]、GPUOrigin2DDict。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(GPUOrigin2DCollectionBuilder), nameof(GPUOrigin2DCollectionBuilder.Create))]
public readonly struct GPUOrigin2D : System.Runtime.CompilerServices.IUnion, IEnumerable<GPUIntegerCoordinate>
{
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUOrigin2D(GPUIntegerCoordinate[] value);
    /// <summary>按 JS 可观察的值域读取 GPUIntegerCoordinate[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUIntegerCoordinate[]? AsGPUIntegerCoordinateArray { [Snippet("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUOrigin2D(GPUIntegerCoordinate[] value);

    /// <summary>将 GPUOrigin2DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUOrigin2D(GPUOrigin2DDict value);
    /// <summary>按 JS 可观察的值域读取 GPUOrigin2DDict。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUOrigin2DDict? AsGPUOrigin2DDict { [Snippet("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) \u0026\u0026 !(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 GPUOrigin2DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUOrigin2D(GPUOrigin2DDict value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }

    IEnumerator<GPUIntegerCoordinate> IEnumerable<GPUIntegerCoordinate>.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)(AsGPUIntegerCoordinateArray ?? Array.Empty<GPUIntegerCoordinate>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)this).GetEnumerator();
}

/// <summary>为 GPUOrigin2D 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class GPUOrigin2DCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static GPUOrigin2D Create(ReadOnlySpan<GPUIntegerCoordinate> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：GPUIntegerCoordinate[]、GPUOrigin3DDict。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
[System.Runtime.CompilerServices.CollectionBuilder(typeof(GPUOrigin3DCollectionBuilder), nameof(GPUOrigin3DCollectionBuilder.Create))]
public readonly struct GPUOrigin3D : System.Runtime.CompilerServices.IUnion, IEnumerable<GPUIntegerCoordinate>
{
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUOrigin3D(GPUIntegerCoordinate[] value);
    /// <summary>按 JS 可观察的值域读取 GPUIntegerCoordinate[]。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUIntegerCoordinate[]? AsGPUIntegerCoordinateArray { [Snippet("Array.isArray(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GPUIntegerCoordinate[] 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUOrigin3D(GPUIntegerCoordinate[] value);

    /// <summary>将 GPUOrigin3DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUOrigin3D(GPUOrigin3DDict value);
    /// <summary>按 JS 可观察的值域读取 GPUOrigin3DDict。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUOrigin3DDict? AsGPUOrigin3DDict { [Snippet("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) \u0026\u0026 !(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 GPUOrigin3DDict 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUOrigin3D(GPUOrigin3DDict value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }

    IEnumerator<GPUIntegerCoordinate> IEnumerable<GPUIntegerCoordinate>.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)(AsGPUIntegerCoordinateArray ?? Array.Empty<GPUIntegerCoordinate>())).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => ((IEnumerable<GPUIntegerCoordinate>)this).GetEnumerator();
}

/// <summary>为 GPUOrigin3D 的数组分支提供 C# 集合表达式支持；应用可使用 [item1, item2] 构造该联合值。</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class GPUOrigin3DCollectionBuilder
{
    /// <summary>按传入顺序复制元素到新数组，并保存为联合值的数组分支。</summary>
    /// <param name="items">要复制的有序元素；方法不保留临时 Span。</param>
    /// <returns>包含新数组的联合值。</returns>
    public static GPUOrigin3D Create(ReadOnlySpan<GPUIntegerCoordinate> items)
        => items.ToArray();
}

/// <summary>WebIDL 联合值：GPUSampler、GPUTexture、GPUTextureView、GPUBuffer、GPUBufferBinding、GPUExternalTexture。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUBindingResource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUSampler 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUSampler value);
    /// <summary>按 JS 可观察的值域读取 GPUSampler。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUSampler? AsGPUSampler { [Snippet("typeof GPUSampler === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUSampler ? __arg1 : null")] get; }
    /// <summary>将 GPUSampler 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUSampler value);

    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUTexture value);
    /// <summary>按 JS 可观察的值域读取 GPUTexture。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTexture? AsGPUTexture { [Snippet("typeof GPUTexture === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTexture ? __arg1 : null")] get; }
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUTexture value);

    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUTextureView value);
    /// <summary>按 JS 可观察的值域读取 GPUTextureView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTextureView? AsGPUTextureView { [Snippet("typeof GPUTextureView === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTextureView ? __arg1 : null")] get; }
    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUTextureView value);

    /// <summary>将 GPUBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUBuffer value);
    /// <summary>按 JS 可观察的值域读取 GPUBuffer。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUBuffer? AsGPUBuffer { [Snippet("typeof GPUBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUBuffer ? __arg1 : null")] get; }
    /// <summary>将 GPUBuffer 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUBuffer value);

    /// <summary>将 GPUBufferBinding 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUBufferBinding value);
    /// <summary>按 JS 可观察的值域读取 GPUBufferBinding。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUBufferBinding? AsGPUBufferBinding { [Snippet("__arg1 != null \u0026\u0026 typeof __arg1 === \u0027object\u0027 \u0026\u0026 !Array.isArray(__arg1) \u0026\u0026 !(ArrayBuffer.isView(__arg1) || (typeof ArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ArrayBuffer) || (typeof SharedArrayBuffer === \u0027function\u0027 \u0026\u0026 __arg1 instanceof SharedArrayBuffer)) ? __arg1 : null")] get; }
    /// <summary>将 GPUBufferBinding 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUBufferBinding value);

    /// <summary>将 GPUExternalTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUBindingResource(GPUExternalTexture value);
    /// <summary>按 JS 可观察的值域读取 GPUExternalTexture。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUExternalTexture? AsGPUExternalTexture { [Snippet("typeof GPUExternalTexture === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUExternalTexture ? __arg1 : null")] get; }
    /// <summary>将 GPUExternalTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUBindingResource(GPUExternalTexture value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUCanvasContextCanvas : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCanvasContextCanvas(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [Snippet("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCanvasContextCanvas(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCanvasContextCanvas(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [Snippet("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCanvasContextCanvas(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：ImageBitmap、ImageData、HTMLImageElement、HTMLVideoElement、VideoFrame、HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUCopyExternalImageSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(ImageBitmap value);
    /// <summary>按 JS 可观察的值域读取 ImageBitmap。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageBitmap? AsImageBitmap { [Snippet("typeof ImageBitmap === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageBitmap ? __arg1 : null")] get; }
    /// <summary>将 ImageBitmap 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(ImageBitmap value);

    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(ImageData value);
    /// <summary>按 JS 可观察的值域读取 ImageData。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern ImageData? AsImageData { [Snippet("typeof ImageData === \u0027function\u0027 \u0026\u0026 __arg1 instanceof ImageData ? __arg1 : null")] get; }
    /// <summary>将 ImageData 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(ImageData value);

    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(HTMLImageElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLImageElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLImageElement? AsHTMLImageElement { [Snippet("typeof HTMLImageElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLImageElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLImageElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(HTMLImageElement value);

    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(HTMLVideoElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLVideoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLVideoElement? AsHTMLVideoElement { [Snippet("typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(HTMLVideoElement value);

    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(VideoFrame value);
    /// <summary>按 JS 可观察的值域读取 VideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoFrame? AsVideoFrame { [Snippet("typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame ? __arg1 : null")] get; }
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(VideoFrame value);

    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [Snippet("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUCopyExternalImageSource(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [Snippet("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUCopyExternalImageSource(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLVideoElement、VideoFrame。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUExternalTextureDescriptorSource : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUExternalTextureDescriptorSource(HTMLVideoElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLVideoElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLVideoElement? AsHTMLVideoElement { [Snippet("typeof HTMLVideoElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLVideoElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLVideoElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUExternalTextureDescriptorSource(HTMLVideoElement value);

    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUExternalTextureDescriptorSource(VideoFrame value);
    /// <summary>按 JS 可观察的值域读取 VideoFrame。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern VideoFrame? AsVideoFrame { [Snippet("typeof VideoFrame === \u0027function\u0027 \u0026\u0026 __arg1 instanceof VideoFrame ? __arg1 : null")] get; }
    /// <summary>将 VideoFrame 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUExternalTextureDescriptorSource(VideoFrame value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：GPUPipelineLayout、GPUAutoLayoutMode。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUPipelineDescriptorBaseLayout : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUPipelineLayout 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUPipelineDescriptorBaseLayout(GPUPipelineLayout value);
    /// <summary>按 JS 可观察的值域读取 GPUPipelineLayout。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUPipelineLayout? AsGPUPipelineLayout { [Snippet("typeof GPUPipelineLayout === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUPipelineLayout ? __arg1 : null")] get; }
    /// <summary>将 GPUPipelineLayout 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUPipelineDescriptorBaseLayout(GPUPipelineLayout value);

    /// <summary>将 GPUAutoLayoutMode 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUPipelineDescriptorBaseLayout(GPUAutoLayoutMode value);
    /// <summary>按 JS 可观察的值域读取 GPUAutoLayoutMode。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUAutoLayoutMode? AsGPUAutoLayoutMode { [Snippet("[\u0022auto\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GPUAutoLayoutMode 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUPipelineDescriptorBaseLayout(GPUAutoLayoutMode value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：GPUTexture、GPUTextureView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPURenderPassColorAttachmentResolveTarget : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassColorAttachmentResolveTarget(GPUTexture value);
    /// <summary>按 JS 可观察的值域读取 GPUTexture。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTexture? AsGPUTexture { [Snippet("typeof GPUTexture === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTexture ? __arg1 : null")] get; }
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassColorAttachmentResolveTarget(GPUTexture value);

    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassColorAttachmentResolveTarget(GPUTextureView value);
    /// <summary>按 JS 可观察的值域读取 GPUTextureView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTextureView? AsGPUTextureView { [Snippet("typeof GPUTextureView === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTextureView ? __arg1 : null")] get; }
    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassColorAttachmentResolveTarget(GPUTextureView value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：GPUTexture、GPUTextureView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPURenderPassColorAttachmentView : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassColorAttachmentView(GPUTexture value);
    /// <summary>按 JS 可观察的值域读取 GPUTexture。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTexture? AsGPUTexture { [Snippet("typeof GPUTexture === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTexture ? __arg1 : null")] get; }
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassColorAttachmentView(GPUTexture value);

    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassColorAttachmentView(GPUTextureView value);
    /// <summary>按 JS 可观察的值域读取 GPUTextureView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTextureView? AsGPUTextureView { [Snippet("typeof GPUTextureView === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTextureView ? __arg1 : null")] get; }
    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassColorAttachmentView(GPUTextureView value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：GPUTexture、GPUTextureView。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPURenderPassDepthStencilAttachmentView : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassDepthStencilAttachmentView(GPUTexture value);
    /// <summary>按 JS 可观察的值域读取 GPUTexture。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTexture? AsGPUTexture { [Snippet("typeof GPUTexture === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTexture ? __arg1 : null")] get; }
    /// <summary>将 GPUTexture 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassDepthStencilAttachmentView(GPUTexture value);

    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPURenderPassDepthStencilAttachmentView(GPUTextureView value);
    /// <summary>按 JS 可观察的值域读取 GPUTextureView。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUTextureView? AsGPUTextureView { [Snippet("typeof GPUTextureView === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUTextureView ? __arg1 : null")] get; }
    /// <summary>将 GPUTextureView 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPURenderPassDepthStencilAttachmentView(GPUTextureView value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：GPUPipelineLayout、GPUAutoLayoutMode。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct GPUShaderModuleCompilationHintLayout : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 GPUPipelineLayout 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUShaderModuleCompilationHintLayout(GPUPipelineLayout value);
    /// <summary>按 JS 可观察的值域读取 GPUPipelineLayout。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUPipelineLayout? AsGPUPipelineLayout { [Snippet("typeof GPUPipelineLayout === \u0027function\u0027 \u0026\u0026 __arg1 instanceof GPUPipelineLayout ? __arg1 : null")] get; }
    /// <summary>将 GPUPipelineLayout 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUShaderModuleCompilationHintLayout(GPUPipelineLayout value);

    /// <summary>将 GPUAutoLayoutMode 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern GPUShaderModuleCompilationHintLayout(GPUAutoLayoutMode value);
    /// <summary>按 JS 可观察的值域读取 GPUAutoLayoutMode。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern GPUAutoLayoutMode? AsGPUAutoLayoutMode { [Snippet("[\u0022auto\u0022].includes(__arg1) ? __arg1 : null")] get; }
    /// <summary>将 GPUAutoLayoutMode 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator GPUShaderModuleCompilationHintLayout(GPUAutoLayoutMode value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}

/// <summary>WebIDL 联合值：HTMLCanvasElement、OffscreenCanvas。传给 JavaScript 时使用所选分支的原始值；As* 属性用于读取对应分支。</summary>
[Realm]
[System.Runtime.CompilerServices.Union]
public readonly struct StructuralCache : System.Runtime.CompilerServices.IUnion
{
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern StructuralCache(HTMLCanvasElement value);
    /// <summary>按 JS 可观察的值域读取 HTMLCanvasElement。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern HTMLCanvasElement? AsHTMLCanvasElement { [Snippet("typeof HTMLCanvasElement === \u0027function\u0027 \u0026\u0026 __arg1 instanceof HTMLCanvasElement ? __arg1 : null")] get; }
    /// <summary>将 HTMLCanvasElement 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator StructuralCache(HTMLCanvasElement value);

    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    [Snippet("__arg1")]
    public extern StructuralCache(OffscreenCanvas value);
    /// <summary>按 JS 可观察的值域读取 OffscreenCanvas。不匹配时返回 null，结构相同的分支可能同时匹配。</summary>
    public extern OffscreenCanvas? AsOffscreenCanvas { [Snippet("typeof OffscreenCanvas === \u0027function\u0027 \u0026\u0026 __arg1 instanceof OffscreenCanvas ? __arg1 : null")] get; }
    /// <summary>将 OffscreenCanvas 保存为联合值的对应分支，保留输入值。</summary>
    /// <param name="value">要保存到该分支的值。</param>
    /// <returns>保存该分支值的联合值。</returns>
    [Snippet("__arg1")]
    public static extern implicit operator StructuralCache(OffscreenCanvas value);

    /// <summary>读取传给 JS 的原始值。</summary>
    public extern object? Value { [Snippet("__arg1")] get; }
}
