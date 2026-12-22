namespace SharpJs.Web.GPUBufferUsage;

/// <summary>
/// WebIDL namespace GPUBufferUsage。定义于 WebGPU。该 API 仅暴露于安全上下文。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#namespacedef-gpubufferusage">WebGPU: 5.1.2 Buffer Usages</see>
/// </remarks>
[ESHost]
public static class GPUBufferUsage
{
    /// <summary>
    /// GPUBufferUsage 的规范常量 MAP_READ，WebIDL 类型为 GPUFlagsConstant，值为 0x0001。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-map_read">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant MAP_READ = 0x0001;

    /// <summary>
    /// GPUBufferUsage 的规范常量 MAP_WRITE，WebIDL 类型为 GPUFlagsConstant，值为 0x0002。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-map_write">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant MAP_WRITE = 0x0002;

    /// <summary>
    /// GPUBufferUsage 的规范常量 COPY_SRC，WebIDL 类型为 GPUFlagsConstant，值为 0x0004。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-copy_src">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant COPY_SRC = 0x0004;

    /// <summary>
    /// GPUBufferUsage 的规范常量 COPY_DST，WebIDL 类型为 GPUFlagsConstant，值为 0x0008。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-copy_dst">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant COPY_DST = 0x0008;

    /// <summary>
    /// GPUBufferUsage 的规范常量 INDEX，WebIDL 类型为 GPUFlagsConstant，值为 0x0010。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-index">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant INDEX = 0x0010;

    /// <summary>
    /// GPUBufferUsage 的规范常量 VERTEX，WebIDL 类型为 GPUFlagsConstant，值为 0x0020。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-vertex">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant VERTEX = 0x0020;

    /// <summary>
    /// GPUBufferUsage 的规范常量 UNIFORM，WebIDL 类型为 GPUFlagsConstant，值为 0x0040。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-uniform">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant UNIFORM = 0x0040;

    /// <summary>
    /// GPUBufferUsage 的规范常量 STORAGE，WebIDL 类型为 GPUFlagsConstant，值为 0x0080。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-storage">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant STORAGE = 0x0080;

    /// <summary>
    /// GPUBufferUsage 的规范常量 INDIRECT，WebIDL 类型为 GPUFlagsConstant，值为 0x0100。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-indirect">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant INDIRECT = 0x0100;

    /// <summary>
    /// GPUBufferUsage 的规范常量 QUERY_RESOLVE，WebIDL 类型为 GPUFlagsConstant，值为 0x0200。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferusage-query_resolve">WebGPU: 5.1.2 Buffer Usages</see>
    /// </remarks>
    public const GPUFlagsConstant QUERY_RESOLVE = 0x0200;
}

/// <summary>
/// WebIDL namespace GPUColorWrite。定义于 WebGPU。该 API 仅暴露于安全上下文。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#namespacedef-gpucolorwrite">WebGPU: 10.3.5 Color Target State</see>
/// </remarks>
[ESHost]
public static class GPUColorWrite
{
    /// <summary>
    /// GPUColorWrite 的规范常量 RED，WebIDL 类型为 GPUFlagsConstant，值为 0x1。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolorwrite-red">WebGPU: 10.3.5 Color Target State</see>
    /// </remarks>
    public const GPUFlagsConstant RED = 0x1;

    /// <summary>
    /// GPUColorWrite 的规范常量 GREEN，WebIDL 类型为 GPUFlagsConstant，值为 0x2。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolorwrite-green">WebGPU: 10.3.5 Color Target State</see>
    /// </remarks>
    public const GPUFlagsConstant GREEN = 0x2;

    /// <summary>
    /// GPUColorWrite 的规范常量 BLUE，WebIDL 类型为 GPUFlagsConstant，值为 0x4。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolorwrite-blue">WebGPU: 10.3.5 Color Target State</see>
    /// </remarks>
    public const GPUFlagsConstant BLUE = 0x4;

    /// <summary>
    /// GPUColorWrite 的规范常量 ALPHA，WebIDL 类型为 GPUFlagsConstant，值为 0x8。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolorwrite-alpha">WebGPU: 10.3.5 Color Target State</see>
    /// </remarks>
    public const GPUFlagsConstant ALPHA = 0x8;

    /// <summary>
    /// GPUColorWrite 的规范常量 ALL，WebIDL 类型为 GPUFlagsConstant，值为 0xF。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolorwrite-all">WebGPU: 10.3.5 Color Target State</see>
    /// </remarks>
    public const GPUFlagsConstant ALL = 0xF;
}

/// <summary>
/// WebIDL namespace GPUMapMode。定义于 WebGPU。该 API 仅暴露于安全上下文。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#namespacedef-gpumapmode">WebGPU: 5.2 Buffer Mapping</see>
/// </remarks>
[ESHost]
public static class GPUMapMode
{
    /// <summary>
    /// GPUMapMode 的规范常量 READ，WebIDL 类型为 GPUFlagsConstant，值为 0x0001。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpumapmode-read">WebGPU: 5.2 Buffer Mapping</see>
    /// </remarks>
    public const GPUFlagsConstant READ = 0x0001;

    /// <summary>
    /// GPUMapMode 的规范常量 WRITE，WebIDL 类型为 GPUFlagsConstant，值为 0x0002。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpumapmode-write">WebGPU: 5.2 Buffer Mapping</see>
    /// </remarks>
    public const GPUFlagsConstant WRITE = 0x0002;
}

/// <summary>
/// WebIDL namespace GPUShaderStage。定义于 WebGPU。该 API 仅暴露于安全上下文。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#namespacedef-gpushaderstage">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
[ESHost]
public static class GPUShaderStage
{
    /// <summary>
    /// GPUShaderStage 的规范常量 VERTEX，WebIDL 类型为 GPUFlagsConstant，值为 0x1。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpushaderstage-vertex">WebGPU: 8.1.1 Bind Group Layout Creation</see>
    /// </remarks>
    public const GPUFlagsConstant VERTEX = 0x1;

    /// <summary>
    /// GPUShaderStage 的规范常量 FRAGMENT，WebIDL 类型为 GPUFlagsConstant，值为 0x2。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpushaderstage-fragment">WebGPU: 8.1.1 Bind Group Layout Creation</see>
    /// </remarks>
    public const GPUFlagsConstant FRAGMENT = 0x2;

    /// <summary>
    /// GPUShaderStage 的规范常量 COMPUTE，WebIDL 类型为 GPUFlagsConstant，值为 0x4。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gpushaderstage-compute">WebGPU: 8.1.1 Bind Group Layout Creation</see>
    /// </remarks>
    public const GPUFlagsConstant COMPUTE = 0x4;
}

/// <summary>
/// WebIDL namespace GPUTextureUsage。定义于 WebGPU。该 API 仅暴露于安全上下文。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#namespacedef-gputextureusage">WebGPU: 6.1.2 Texture Usages</see>
/// </remarks>
[ESHost]
public static class GPUTextureUsage
{
    /// <summary>
    /// GPUTextureUsage 的规范常量 COPY_SRC，WebIDL 类型为 GPUFlagsConstant，值为 0x01。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-copy_src">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant COPY_SRC = 0x01;

    /// <summary>
    /// GPUTextureUsage 的规范常量 COPY_DST，WebIDL 类型为 GPUFlagsConstant，值为 0x02。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-copy_dst">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant COPY_DST = 0x02;

    /// <summary>
    /// GPUTextureUsage 的规范常量 TEXTURE_BINDING，WebIDL 类型为 GPUFlagsConstant，值为 0x04。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-texture_binding">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant TEXTURE_BINDING = 0x04;

    /// <summary>
    /// GPUTextureUsage 的规范常量 STORAGE_BINDING，WebIDL 类型为 GPUFlagsConstant，值为 0x08。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-storage_binding">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant STORAGE_BINDING = 0x08;

    /// <summary>
    /// GPUTextureUsage 的规范常量 RENDER_ATTACHMENT，WebIDL 类型为 GPUFlagsConstant，值为 0x10。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-render_attachment">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant RENDER_ATTACHMENT = 0x10;

    /// <summary>
    /// GPUTextureUsage 的规范常量 TRANSIENT_ATTACHMENT，WebIDL 类型为 GPUFlagsConstant，值为 0x20。
    /// </summary>
    /// <remarks>
    /// <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureusage-transient_attachment">WebGPU: 6.1.2 Texture Usages</see>
    /// </remarks>
    public const GPUFlagsConstant TRANSIENT_ATTACHMENT = 0x20;
}
