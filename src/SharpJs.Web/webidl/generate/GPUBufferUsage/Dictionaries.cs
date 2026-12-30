namespace SharpJs.Web.GPUBufferUsage;

/// <summary>
/// WebIDL dictionary GPUBindGroupDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubindgroupdescriptor">WebGPU: 8.2.1 Bind Group Creation</see>
/// </remarks>
/// <param name="Layout">GPUBindGroupDescriptor 字典中的 layout 成员，WebIDL 类型为 GPUBindGroupLayout。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgroupdescriptor-layout">WebGPU: 8.2.1 Bind Group Creation</see></param>
/// <param name="Entries">GPUBindGroupDescriptor 字典中的 entries 成员，WebIDL 类型为 sequence&lt;GPUBindGroupEntry&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgroupdescriptor-entries">WebGPU: 8.2.1 Bind Group Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUBindGroupDescriptor(
    GPUBindGroupLayout Layout,
    GPUBindGroupEntry[] Entries,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("layout")]
    public GPUBindGroupLayout Layout { get; init; } = Layout;
    [Wire("entries")]
    public GPUBindGroupEntry[] Entries { get; init; } = Entries;
}

/// <summary>
/// WebIDL dictionary GPUBindGroupEntry。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubindgroupentry">WebGPU: 8.2.1 Bind Group Creation</see>
/// </remarks>
/// <param name="Binding">GPUBindGroupEntry 字典中的 binding 成员，WebIDL 类型为 GPUIndex32。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgroupentry-binding">WebGPU: 8.2.1 Bind Group Creation</see></param>
/// <param name="Resource">GPUBindGroupEntry 字典中的 resource 成员，WebIDL 类型为 GPUBindingResource。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgroupentry-resource">WebGPU: 8.2.1 Bind Group Creation</see></param>
[Shape]
public class GPUBindGroupEntry(
    GPUIndex32 Binding,
    GPUBindingResource Resource)
{
    [Wire("binding")]
    public GPUIndex32 Binding { get; init; } = Binding;
    [Wire("resource")]
    public GPUBindingResource Resource { get; init; } = Resource;
}

/// <summary>
/// WebIDL dictionary GPUBindGroupLayoutDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubindgrouplayoutdescriptor">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="Entries">GPUBindGroupLayoutDescriptor 字典中的 entries 成员，WebIDL 类型为 sequence&lt;GPUBindGroupLayoutEntry&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutdescriptor-entries">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUBindGroupLayoutDescriptor(
    GPUBindGroupLayoutEntry[] Entries,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("entries")]
    public GPUBindGroupLayoutEntry[] Entries { get; init; } = Entries;
}

/// <summary>
/// WebIDL dictionary GPUBindGroupLayoutEntry。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubindgrouplayoutentry">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="Binding">GPUBindGroupLayoutEntry 字典中的 binding 成员，WebIDL 类型为 GPUIndex32。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-binding">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Visibility">GPUBindGroupLayoutEntry 字典中的 visibility 成员，WebIDL 类型为 GPUShaderStageFlags。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-visibility">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Buffer">GPUBindGroupLayoutEntry 字典中的 buffer 成员，WebIDL 类型为 GPUBufferBindingLayout。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-buffer">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Sampler">GPUBindGroupLayoutEntry 字典中的 sampler 成员，WebIDL 类型为 GPUSamplerBindingLayout。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-sampler">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Texture">GPUBindGroupLayoutEntry 字典中的 texture 成员，WebIDL 类型为 GPUTextureBindingLayout。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-texture">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="StorageTexture">GPUBindGroupLayoutEntry 字典中的 storageTexture 成员，WebIDL 类型为 GPUStorageTextureBindingLayout。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-storagetexture">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="ExternalTexture">GPUBindGroupLayoutEntry 字典中的 externalTexture 成员，WebIDL 类型为 GPUExternalTextureBindingLayout。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubindgrouplayoutentry-externaltexture">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
[Shape]
public class GPUBindGroupLayoutEntry(
    GPUIndex32 Binding,
    GPUShaderStageFlags Visibility,
    GPUBufferBindingLayout? Buffer = default,
    GPUSamplerBindingLayout? Sampler = default,
    GPUTextureBindingLayout? Texture = default,
    GPUStorageTextureBindingLayout? StorageTexture = default,
    GPUExternalTextureBindingLayout? ExternalTexture = default)
{
    [Wire("binding")]
    public GPUIndex32 Binding { get; init; } = Binding;
    [Wire("visibility")]
    public GPUShaderStageFlags Visibility { get; init; } = Visibility;
    [Wire("buffer")]
    public GPUBufferBindingLayout? Buffer { get; init; } = Buffer;
    [Wire("sampler")]
    public GPUSamplerBindingLayout? Sampler { get; init; } = Sampler;
    [Wire("texture")]
    public GPUTextureBindingLayout? Texture { get; init; } = Texture;
    [Wire("storageTexture")]
    public GPUStorageTextureBindingLayout? StorageTexture { get; init; } = StorageTexture;
    [Wire("externalTexture")]
    public GPUExternalTextureBindingLayout? ExternalTexture { get; init; } = ExternalTexture;
}

/// <summary>
/// WebIDL dictionary GPUBlendComponent。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpublendcomponent">WebGPU: 10.3.5.1 Blend State</see>
/// </remarks>
/// <param name="Operation">GPUBlendComponent 字典中的 operation 成员，WebIDL 类型为 GPUBlendOperation。可省略。WebIDL 默认值：add。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpublendcomponent-operation">WebGPU: 10.3.5.1 Blend State</see></param>
/// <param name="SrcFactor">GPUBlendComponent 字典中的 srcFactor 成员，WebIDL 类型为 GPUBlendFactor。可省略。WebIDL 默认值：one。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpublendcomponent-srcfactor">WebGPU: 10.3.5.1 Blend State</see></param>
/// <param name="DstFactor">GPUBlendComponent 字典中的 dstFactor 成员，WebIDL 类型为 GPUBlendFactor。可省略。WebIDL 默认值：zero。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpublendcomponent-dstfactor">WebGPU: 10.3.5.1 Blend State</see></param>
[Shape]
public class GPUBlendComponent(
    GPUBlendOperation Operation = GPUBlendOperation.Add,
    GPUBlendFactor SrcFactor = GPUBlendFactor.One,
    GPUBlendFactor DstFactor = GPUBlendFactor.Zero)
{
    [Wire("operation")]
    public GPUBlendOperation Operation { get; init; } = Operation;
    [Wire("srcFactor")]
    public GPUBlendFactor SrcFactor { get; init; } = SrcFactor;
    [Wire("dstFactor")]
    public GPUBlendFactor DstFactor { get; init; } = DstFactor;
}

/// <summary>
/// WebIDL dictionary GPUBlendState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpublendstate">WebGPU: 10.3.5 Color Target State</see>
/// </remarks>
/// <param name="Color">GPUBlendState 字典中的 color 成员，WebIDL 类型为 GPUBlendComponent。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpublendstate-color">WebGPU: 10.3.5 Color Target State</see></param>
/// <param name="Alpha">GPUBlendState 字典中的 alpha 成员，WebIDL 类型为 GPUBlendComponent。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpublendstate-alpha">WebGPU: 10.3.5 Color Target State</see></param>
[Shape]
public class GPUBlendState(
    GPUBlendComponent Color,
    GPUBlendComponent Alpha)
{
    [Wire("color")]
    public GPUBlendComponent Color { get; init; } = Color;
    [Wire("alpha")]
    public GPUBlendComponent Alpha { get; init; } = Alpha;
}

/// <summary>
/// WebIDL dictionary GPUBufferBinding。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubufferbinding">WebGPU: 8.2.1 Bind Group Creation</see>
/// </remarks>
/// <param name="Buffer">GPUBufferBinding 字典中的 buffer 成员，WebIDL 类型为 GPUBuffer。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbinding-buffer">WebGPU: 8.2.1 Bind Group Creation</see></param>
/// <param name="Offset">GPUBufferBinding 字典中的 offset 成员，WebIDL 类型为 GPUSize64。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbinding-offset">WebGPU: 8.2.1 Bind Group Creation</see></param>
/// <param name="Size">GPUBufferBinding 字典中的 size 成员，WebIDL 类型为 GPUSize64。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbinding-size">WebGPU: 8.2.1 Bind Group Creation</see></param>
[Shape]
public class GPUBufferBinding(
    GPUBuffer Buffer,
    GPUSize64? Offset = default,
    GPUSize64? Size = default)
{
    [Wire("buffer")]
    public GPUBuffer Buffer { get; init; } = Buffer;
    [Wire("offset")]
    public GPUSize64? Offset { get; init; } = Offset;
    [Wire("size")]
    public GPUSize64? Size { get; init; } = Size;
}

/// <summary>
/// WebIDL dictionary GPUBufferBindingLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpubufferbindinglayout">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="Type">GPUBufferBindingLayout 字典中的 type 成员，WebIDL 类型为 GPUBufferBindingType。可省略。WebIDL 默认值：uniform。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbindinglayout-type">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="HasDynamicOffset">GPUBufferBindingLayout 字典中的 hasDynamicOffset 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbindinglayout-hasdynamicoffset">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="MinBindingSize">GPUBufferBindingLayout 字典中的 minBindingSize 成员，WebIDL 类型为 GPUSize64。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferbindinglayout-minbindingsize">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
[Shape]
public class GPUBufferBindingLayout(
    GPUBufferBindingType Type = GPUBufferBindingType.Uniform,
    bool HasDynamicOffset = false,
    GPUSize64? MinBindingSize = default)
{
    [Wire("type")]
    public GPUBufferBindingType Type { get; init; } = Type;
    [Wire("hasDynamicOffset")]
    public bool HasDynamicOffset { get; init; } = HasDynamicOffset;
    [Wire("minBindingSize")]
    public GPUSize64? MinBindingSize { get; init; } = MinBindingSize;
}

/// <summary>
/// WebIDL dictionary GPUBufferDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpubufferdescriptor">WebGPU: 5.1.1 GPUBufferDescriptor</see>
/// </remarks>
/// <param name="Size">GPUBufferDescriptor 字典中的 size 成员，WebIDL 类型为 GPUSize64。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferdescriptor-size">WebGPU: 5.1.1 GPUBufferDescriptor</see></param>
/// <param name="Usage">GPUBufferDescriptor 字典中的 usage 成员，WebIDL 类型为 GPUBufferUsageFlags。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferdescriptor-usage">WebGPU: 5.1.1 GPUBufferDescriptor</see></param>
/// <param name="MappedAtCreation">GPUBufferDescriptor 字典中的 mappedAtCreation 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpubufferdescriptor-mappedatcreation">WebGPU: 5.1.1 GPUBufferDescriptor</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUBufferDescriptor(
    GPUSize64 Size,
    GPUBufferUsageFlags Usage,
    bool MappedAtCreation = false,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("size")]
    public GPUSize64 Size { get; init; } = Size;
    [Wire("usage")]
    public GPUBufferUsageFlags Usage { get; init; } = Usage;
    [Wire("mappedAtCreation")]
    public bool MappedAtCreation { get; init; } = MappedAtCreation;
}

/// <summary>
/// WebIDL dictionary GPUCanvasConfiguration。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucanvasconfiguration">WebGPU: 21.4 GPUCanvasConfiguration</see>
/// </remarks>
/// <param name="Device">GPUCanvasConfiguration 字典中的 device 成员，WebIDL 类型为 GPUDevice。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-device">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="Format">GPUCanvasConfiguration 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-format">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="Usage">GPUCanvasConfiguration 字典中的 usage 成员，WebIDL 类型为 GPUTextureUsageFlags。可省略。WebIDL 默认值：0x10。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-usage">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="ViewFormats">GPUCanvasConfiguration 字典中的 viewFormats 成员，WebIDL 类型为 sequence&lt;GPUTextureFormat&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-viewformats">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="ColorSpace">GPUCanvasConfiguration 字典中的 colorSpace 成员，WebIDL 类型为 PredefinedColorSpace。可省略。WebIDL 默认值：srgb。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-colorspace">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="ToneMapping">GPUCanvasConfiguration 字典中的 toneMapping 成员，WebIDL 类型为 CanvasToneMapping。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-tonemapping">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
/// <param name="AlphaMode">GPUCanvasConfiguration 字典中的 alphaMode 成员，WebIDL 类型为 GPUCanvasAlphaMode。可省略。WebIDL 默认值：opaque。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucanvasconfiguration-alphamode">WebGPU: 21.4 GPUCanvasConfiguration</see></param>
[Shape]
public class GPUCanvasConfiguration(
    GPUDevice Device,
    GPUTextureFormat Format,
    GPUTextureUsageFlags? Usage = default,
    GPUTextureFormat[]? ViewFormats = default,
    PredefinedColorSpace ColorSpace = PredefinedColorSpace.Srgb,
    CanvasToneMapping? ToneMapping = default,
    GPUCanvasAlphaMode AlphaMode = GPUCanvasAlphaMode.Opaque)
{
    [Wire("device")]
    public GPUDevice Device { get; init; } = Device;
    [Wire("format")]
    public GPUTextureFormat Format { get; init; } = Format;
    [Wire("usage")]
    public GPUTextureUsageFlags? Usage { get; init; } = Usage;
    [Wire("viewFormats")]
    public GPUTextureFormat[]? ViewFormats { get; init; } = ViewFormats;
    [Wire("colorSpace")]
    public PredefinedColorSpace ColorSpace { get; init; } = ColorSpace;
    [Wire("toneMapping")]
    public CanvasToneMapping? ToneMapping { get; init; } = ToneMapping;
    [Wire("alphaMode")]
    public GPUCanvasAlphaMode AlphaMode { get; init; } = AlphaMode;
}

/// <summary>
/// WebIDL dictionary GPUColorDict。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucolordict">WebGPU: 24.1 Colors &amp; Vectors</see>
/// </remarks>
/// <param name="R">GPUColorDict 字典中的 r 成员，WebIDL 类型为 double。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolordict-r">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="G">GPUColorDict 字典中的 g 成员，WebIDL 类型为 double。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolordict-g">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="B">GPUColorDict 字典中的 b 成员，WebIDL 类型为 double。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolordict-b">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="A">GPUColorDict 字典中的 a 成员，WebIDL 类型为 double。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolordict-a">WebGPU: 24.1 Colors &amp; Vectors</see></param>
[Shape]
public class GPUColorDict(
    double R,
    double G,
    double B,
    double A)
{
    [Wire("r")]
    public double R { get; init; } = R;
    [Wire("g")]
    public double G { get; init; } = G;
    [Wire("b")]
    public double B { get; init; } = B;
    [Wire("a")]
    public double A { get; init; } = A;
}

/// <summary>
/// WebIDL dictionary GPUColorTargetState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucolortargetstate">WebGPU: 10.3.5 Color Target State</see>
/// </remarks>
/// <param name="Format">GPUColorTargetState 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolortargetstate-format">WebGPU: 10.3.5 Color Target State</see></param>
/// <param name="Blend">GPUColorTargetState 字典中的 blend 成员，WebIDL 类型为 GPUBlendState。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolortargetstate-blend">WebGPU: 10.3.5 Color Target State</see></param>
/// <param name="WriteMask">GPUColorTargetState 字典中的 writeMask 成员，WebIDL 类型为 GPUColorWriteFlags。可省略。WebIDL 默认值：0xF。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucolortargetstate-writemask">WebGPU: 10.3.5 Color Target State</see></param>
[Shape]
public class GPUColorTargetState(
    GPUTextureFormat Format,
    GPUBlendState? Blend = default,
    GPUColorWriteFlags? WriteMask = default)
{
    [Wire("format")]
    public GPUTextureFormat Format { get; init; } = Format;
    [Wire("blend")]
    public GPUBlendState? Blend { get; init; } = Blend;
    [Wire("writeMask")]
    public GPUColorWriteFlags? WriteMask { get; init; } = WriteMask;
}

/// <summary>
/// WebIDL dictionary GPUCommandBufferDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucommandbufferdescriptor">WebGPU: 12.1.1 Command Buffer Creation</see>
/// </remarks>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUCommandBufferDescriptor(
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
}

/// <summary>
/// WebIDL dictionary GPUCommandEncoderDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucommandencoderdescriptor">WebGPU: 13.2.1 Command Encoder Creation</see>
/// </remarks>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUCommandEncoderDescriptor(
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
}

/// <summary>
/// WebIDL dictionary GPUComputePassDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucomputepassdescriptor">WebGPU: 16.1.1 Compute Pass Encoder Creation</see>
/// </remarks>
/// <param name="TimestampWrites">GPUComputePassDescriptor 字典中的 timestampWrites 成员，WebIDL 类型为 GPUComputePassTimestampWrites。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucomputepassdescriptor-timestampwrites">WebGPU: 16.1.1 Compute Pass Encoder Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUComputePassDescriptor(
    GPUComputePassTimestampWrites? TimestampWrites = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("timestampWrites")]
    public GPUComputePassTimestampWrites? TimestampWrites { get; init; } = TimestampWrites;
}

/// <summary>
/// WebIDL dictionary GPUComputePassTimestampWrites。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucomputepasstimestampwrites">WebGPU: 16.1.1 Compute Pass Encoder Creation</see>
/// </remarks>
/// <param name="QuerySet">GPUComputePassTimestampWrites 字典中的 querySet 成员，WebIDL 类型为 GPUQuerySet。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucomputepasstimestampwrites-queryset">WebGPU: 16.1.1 Compute Pass Encoder Creation</see></param>
/// <param name="BeginningOfPassWriteIndex">GPUComputePassTimestampWrites 字典中的 beginningOfPassWriteIndex 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucomputepasstimestampwrites-beginningofpasswriteindex">WebGPU: 16.1.1 Compute Pass Encoder Creation</see></param>
/// <param name="EndOfPassWriteIndex">GPUComputePassTimestampWrites 字典中的 endOfPassWriteIndex 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucomputepasstimestampwrites-endofpasswriteindex">WebGPU: 16.1.1 Compute Pass Encoder Creation</see></param>
[Shape]
public class GPUComputePassTimestampWrites(
    GPUQuerySet QuerySet,
    GPUSize32? BeginningOfPassWriteIndex = default,
    GPUSize32? EndOfPassWriteIndex = default)
{
    [Wire("querySet")]
    public GPUQuerySet QuerySet { get; init; } = QuerySet;
    [Wire("beginningOfPassWriteIndex")]
    public GPUSize32? BeginningOfPassWriteIndex { get; init; } = BeginningOfPassWriteIndex;
    [Wire("endOfPassWriteIndex")]
    public GPUSize32? EndOfPassWriteIndex { get; init; } = EndOfPassWriteIndex;
}

/// <summary>
/// WebIDL dictionary GPUComputePipelineDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpucomputepipelinedescriptor">WebGPU: 10.2.1 Compute Pipeline Creation</see>
/// </remarks>
/// <param name="Compute">GPUComputePipelineDescriptor 字典中的 compute 成员，WebIDL 类型为 GPUProgrammableStage。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucomputepipelinedescriptor-compute">WebGPU: 10.2.1 Compute Pipeline Creation</see></param>
/// <param name="Layout">GPUPipelineDescriptorBase 字典中的 layout 成员，WebIDL 类型为 GPUPipelineLayout, GPUAutoLayoutMode。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelinedescriptorbase-layout">WebGPU: 10.1 Base pipelines</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUComputePipelineDescriptor(
    GPUProgrammableStage Compute,
    GPUPipelineDescriptorBaseLayout Layout,
    string? Label = default) : GPUPipelineDescriptorBase(Layout, Label)
{
    [Wire("compute")]
    public GPUProgrammableStage Compute { get; init; } = Compute;
}

/// <summary>
/// WebIDL dictionary GPUCopyExternalImageDestInfo。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpucopyexternalimagedestinfo">WebGPU: 11.2.4 GPUCopyExternalImageDestInfo</see>
/// </remarks>
/// <param name="Texture">GPUTexelCopyTextureInfo 字典中的 texture 成员，WebIDL 类型为 GPUTexture。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-texture">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="ColorSpace">GPUCopyExternalImageDestInfo 字典中的 colorSpace 成员，WebIDL 类型为 PredefinedColorSpace。可省略。WebIDL 默认值：srgb。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucopyexternalimagedestinfo-colorspace">WebGPU: 11.2.4 GPUCopyExternalImageDestInfo</see></param>
/// <param name="PremultipliedAlpha">GPUCopyExternalImageDestInfo 字典中的 premultipliedAlpha 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucopyexternalimagedestinfo-premultipliedalpha">WebGPU: 11.2.4 GPUCopyExternalImageDestInfo</see></param>
/// <param name="MipLevel">GPUTexelCopyTextureInfo 字典中的 mipLevel 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-miplevel">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="Origin">GPUTexelCopyTextureInfo 字典中的 origin 成员，WebIDL 类型为 GPUOrigin3D。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-origin">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="Aspect">GPUTexelCopyTextureInfo 字典中的 aspect 成员，WebIDL 类型为 GPUTextureAspect。可省略。WebIDL 默认值：all。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-aspect">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
[Shape]
public class GPUCopyExternalImageDestInfo(
    GPUTexture Texture,
    PredefinedColorSpace ColorSpace = PredefinedColorSpace.Srgb,
    bool PremultipliedAlpha = false,
    GPUIntegerCoordinate? MipLevel = default,
    GPUOrigin3D? Origin = default,
    GPUTextureAspect Aspect = GPUTextureAspect.All) : GPUTexelCopyTextureInfo(Texture, MipLevel, Origin, Aspect)
{
    [Wire("colorSpace")]
    public PredefinedColorSpace ColorSpace { get; init; } = ColorSpace;
    [Wire("premultipliedAlpha")]
    public bool PremultipliedAlpha { get; init; } = PremultipliedAlpha;
}

/// <summary>
/// WebIDL dictionary GPUCopyExternalImageSourceInfo。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpucopyexternalimagesourceinfo">WebGPU: 11.2.5 GPUCopyExternalImageSourceInfo</see>
/// </remarks>
/// <param name="Source">GPUCopyExternalImageSourceInfo 字典中的 source 成员，WebIDL 类型为 GPUCopyExternalImageSource。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucopyexternalimagesourceinfo-source">WebGPU: 11.2.5 GPUCopyExternalImageSourceInfo</see></param>
/// <param name="Origin">GPUCopyExternalImageSourceInfo 字典中的 origin 成员，WebIDL 类型为 GPUOrigin2D。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucopyexternalimagesourceinfo-origin">WebGPU: 11.2.5 GPUCopyExternalImageSourceInfo</see></param>
/// <param name="FlipY">GPUCopyExternalImageSourceInfo 字典中的 flipY 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpucopyexternalimagesourceinfo-flipy">WebGPU: 11.2.5 GPUCopyExternalImageSourceInfo</see></param>
[Shape]
public class GPUCopyExternalImageSourceInfo(
    GPUCopyExternalImageSource Source,
    GPUOrigin2D? Origin = default,
    bool FlipY = false)
{
    [Wire("source")]
    public GPUCopyExternalImageSource Source { get; init; } = Source;
    [Wire("origin")]
    public GPUOrigin2D? Origin { get; init; } = Origin;
    [Wire("flipY")]
    public bool FlipY { get; init; } = FlipY;
}

/// <summary>
/// WebIDL dictionary GPUDepthStencilState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpudepthstencilstate">WebGPU: 10.3.6 Depth/Stencil State</see>
/// </remarks>
/// <param name="Format">GPUDepthStencilState 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-format">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthWriteEnabled">GPUDepthStencilState 字典中的 depthWriteEnabled 成员，WebIDL 类型为 boolean。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-depthwriteenabled">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthCompare">GPUDepthStencilState 字典中的 depthCompare 成员，WebIDL 类型为 GPUCompareFunction。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-depthcompare">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="StencilFront">GPUDepthStencilState 字典中的 stencilFront 成员，WebIDL 类型为 GPUStencilFaceState。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-stencilfront">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="StencilBack">GPUDepthStencilState 字典中的 stencilBack 成员，WebIDL 类型为 GPUStencilFaceState。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-stencilback">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="StencilReadMask">GPUDepthStencilState 字典中的 stencilReadMask 成员，WebIDL 类型为 GPUStencilValue。可省略。WebIDL 默认值：0xFFFFFFFF。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-stencilreadmask">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="StencilWriteMask">GPUDepthStencilState 字典中的 stencilWriteMask 成员，WebIDL 类型为 GPUStencilValue。可省略。WebIDL 默认值：0xFFFFFFFF。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-stencilwritemask">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthBias">GPUDepthStencilState 字典中的 depthBias 成员，WebIDL 类型为 GPUDepthBias。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-depthbias">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthBiasSlopeScale">GPUDepthStencilState 字典中的 depthBiasSlopeScale 成员，WebIDL 类型为 float。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-depthbiasslopescale">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthBiasClamp">GPUDepthStencilState 字典中的 depthBiasClamp 成员，WebIDL 类型为 float。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudepthstencilstate-depthbiasclamp">WebGPU: 10.3.6 Depth/Stencil State</see></param>
[Shape]
public class GPUDepthStencilState(
    GPUTextureFormat Format,
    bool? DepthWriteEnabled = default,
    GPUCompareFunction? DepthCompare = default,
    GPUStencilFaceState? StencilFront = default,
    GPUStencilFaceState? StencilBack = default,
    GPUStencilValue? StencilReadMask = default,
    GPUStencilValue? StencilWriteMask = default,
    GPUDepthBias? DepthBias = default,
    float DepthBiasSlopeScale = 0f,
    float DepthBiasClamp = 0f)
{
    [Wire("format")]
    public GPUTextureFormat Format { get; init; } = Format;
    [Wire("depthWriteEnabled")]
    public bool? DepthWriteEnabled { get; init; } = DepthWriteEnabled;
    [Wire("depthCompare")]
    public GPUCompareFunction? DepthCompare { get; init; } = DepthCompare;
    [Wire("stencilFront")]
    public GPUStencilFaceState? StencilFront { get; init; } = StencilFront;
    [Wire("stencilBack")]
    public GPUStencilFaceState? StencilBack { get; init; } = StencilBack;
    [Wire("stencilReadMask")]
    public GPUStencilValue? StencilReadMask { get; init; } = StencilReadMask;
    [Wire("stencilWriteMask")]
    public GPUStencilValue? StencilWriteMask { get; init; } = StencilWriteMask;
    [Wire("depthBias")]
    public GPUDepthBias? DepthBias { get; init; } = DepthBias;
    [Wire("depthBiasSlopeScale")]
    public float DepthBiasSlopeScale { get; init; } = DepthBiasSlopeScale;
    [Wire("depthBiasClamp")]
    public float DepthBiasClamp { get; init; } = DepthBiasClamp;
}

/// <summary>
/// WebIDL dictionary GPUDeviceDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpudevicedescriptor">WebGPU: 4.3.1 GPUDeviceDescriptor</see>
/// </remarks>
/// <param name="RequiredFeatures">GPUDeviceDescriptor 字典中的 requiredFeatures 成员，WebIDL 类型为 sequence&lt;GPUFeatureName&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudevicedescriptor-requiredfeatures">WebGPU: 4.3.1 GPUDeviceDescriptor</see></param>
/// <param name="RequiredLimits">GPUDeviceDescriptor 字典中的 requiredLimits 成员，WebIDL 类型为 record&lt;DOMString, GPUSize64, undefined&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudevicedescriptor-requiredlimits">WebGPU: 4.3.1 GPUDeviceDescriptor</see></param>
/// <param name="DefaultQueue">GPUDeviceDescriptor 字典中的 defaultQueue 成员，WebIDL 类型为 GPUQueueDescriptor。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpudevicedescriptor-defaultqueue">WebGPU: 4.3.1 GPUDeviceDescriptor</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUDeviceDescriptor(
    GPUFeatureName[]? RequiredFeatures = default,
    Dictionary<string, GPUSize64?>? RequiredLimits = default,
    GPUQueueDescriptor? DefaultQueue = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("requiredFeatures")]
    public GPUFeatureName[]? RequiredFeatures { get; init; } = RequiredFeatures;
    [Wire("requiredLimits")]
    public Dictionary<string, GPUSize64?>? RequiredLimits { get; init; } = RequiredLimits;
    [Wire("defaultQueue")]
    public GPUQueueDescriptor? DefaultQueue { get; init; } = DefaultQueue;
}

/// <summary>
/// WebIDL dictionary GPUExtent3DDict。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuextent3ddict">WebGPU: 24.1 Colors &amp; Vectors</see>
/// </remarks>
/// <param name="Width">GPUExtent3DDict 字典中的 width 成员，WebIDL 类型为 GPUIntegerCoordinate。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuextent3ddict-width">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="Height">GPUExtent3DDict 字典中的 height 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuextent3ddict-height">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="DepthOrArrayLayers">GPUExtent3DDict 字典中的 depthOrArrayLayers 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuextent3ddict-depthorarraylayers">WebGPU: 24.1 Colors &amp; Vectors</see></param>
[Shape]
public class GPUExtent3DDict(
    GPUIntegerCoordinate Width,
    GPUIntegerCoordinate? Height = default,
    GPUIntegerCoordinate? DepthOrArrayLayers = default)
{
    [Wire("width")]
    public GPUIntegerCoordinate Width { get; init; } = Width;
    [Wire("height")]
    public GPUIntegerCoordinate? Height { get; init; } = Height;
    [Wire("depthOrArrayLayers")]
    public GPUIntegerCoordinate? DepthOrArrayLayers { get; init; } = DepthOrArrayLayers;
}

/// <summary>
/// WebIDL dictionary GPUExternalTextureBindingLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuexternaltexturebindinglayout">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
[Shape]
public class GPUExternalTextureBindingLayout(
    )
{
}

/// <summary>
/// WebIDL dictionary GPUExternalTextureDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuexternaltexturedescriptor">WebGPU: 6.4.1 Importing External Textures</see>
/// </remarks>
/// <param name="Source">GPUExternalTextureDescriptor 字典中的 source 成员，WebIDL 类型为 HTMLVideoElement, VideoFrame。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuexternaltexturedescriptor-source">WebGPU: 6.4.1 Importing External Textures</see></param>
/// <param name="ColorSpace">GPUExternalTextureDescriptor 字典中的 colorSpace 成员，WebIDL 类型为 PredefinedColorSpace。可省略。WebIDL 默认值：srgb。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuexternaltexturedescriptor-colorspace">WebGPU: 6.4.1 Importing External Textures</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUExternalTextureDescriptor(
    GPUExternalTextureDescriptorSource Source,
    PredefinedColorSpace ColorSpace = PredefinedColorSpace.Srgb,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("source")]
    public GPUExternalTextureDescriptorSource Source { get; init; } = Source;
    [Wire("colorSpace")]
    public PredefinedColorSpace ColorSpace { get; init; } = ColorSpace;
}

/// <summary>
/// WebIDL dictionary GPUFragmentState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpufragmentstate">WebGPU: 10.3.4 Fragment State</see>
/// </remarks>
/// <param name="Targets">GPUFragmentState 字典中的 targets 成员，WebIDL 类型为 sequence&lt;GPUColorTargetState&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpufragmentstate-targets">WebGPU: 10.3.4 Fragment State</see></param>
/// <param name="Module">GPUProgrammableStage 字典中的 module 成员，WebIDL 类型为 GPUShaderModule。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-module">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="EntryPoint">GPUProgrammableStage 字典中的 entryPoint 成员，WebIDL 类型为 USVString。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-entrypoint">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="Constants">GPUProgrammableStage 字典中的 constants 成员，WebIDL 类型为 record&lt;USVString, GPUPipelineConstantValue&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-constants">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
[Shape]
public class GPUFragmentState(
    GPUColorTargetState?[] Targets,
    GPUShaderModule Module,
    string? EntryPoint = default,
    Dictionary<string, GPUPipelineConstantValue>? Constants = default) : GPUProgrammableStage(Module, EntryPoint, Constants)
{
    [Wire("targets")]
    public GPUColorTargetState?[] Targets { get; init; } = Targets;
}

/// <summary>
/// WebIDL dictionary GPUMultisampleState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpumultisamplestate">WebGPU: 10.3.3 Multisample State</see>
/// </remarks>
/// <param name="Count">GPUMultisampleState 字典中的 count 成员，WebIDL 类型为 GPUSize32。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpumultisamplestate-count">WebGPU: 10.3.3 Multisample State</see></param>
/// <param name="Mask">GPUMultisampleState 字典中的 mask 成员，WebIDL 类型为 GPUSampleMask。可省略。WebIDL 默认值：0xFFFFFFFF。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpumultisamplestate-mask">WebGPU: 10.3.3 Multisample State</see></param>
/// <param name="AlphaToCoverageEnabled">GPUMultisampleState 字典中的 alphaToCoverageEnabled 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpumultisamplestate-alphatocoverageenabled">WebGPU: 10.3.3 Multisample State</see></param>
[Shape]
public class GPUMultisampleState(
    GPUSize32? Count = default,
    GPUSampleMask? Mask = default,
    bool AlphaToCoverageEnabled = false)
{
    [Wire("count")]
    public GPUSize32? Count { get; init; } = Count;
    [Wire("mask")]
    public GPUSampleMask? Mask { get; init; } = Mask;
    [Wire("alphaToCoverageEnabled")]
    public bool AlphaToCoverageEnabled { get; init; } = AlphaToCoverageEnabled;
}

/// <summary>
/// WebIDL dictionary GPUObjectDescriptorBase。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuobjectdescriptorbase">WebGPU: 3.1.3 Object Descriptors</see>
/// </remarks>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUObjectDescriptorBase(
    string? Label = default)
{
    [Wire("label")]
    public string? Label { get; init; } = Label;
}

/// <summary>
/// WebIDL dictionary GPUOrigin2DDict。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuorigin2ddict">WebGPU: 24.1 Colors &amp; Vectors</see>
/// </remarks>
/// <param name="X">GPUOrigin2DDict 字典中的 x 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuorigin2ddict-x">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="Y">GPUOrigin2DDict 字典中的 y 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuorigin2ddict-y">WebGPU: 24.1 Colors &amp; Vectors</see></param>
[Shape]
public class GPUOrigin2DDict(
    GPUIntegerCoordinate? X = default,
    GPUIntegerCoordinate? Y = default)
{
    [Wire("x")]
    public GPUIntegerCoordinate? X { get; init; } = X;
    [Wire("y")]
    public GPUIntegerCoordinate? Y { get; init; } = Y;
}

/// <summary>
/// WebIDL dictionary GPUOrigin3DDict。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuorigin3ddict">WebGPU: 24.1 Colors &amp; Vectors</see>
/// </remarks>
/// <param name="X">GPUOrigin3DDict 字典中的 x 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuorigin3ddict-x">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="Y">GPUOrigin3DDict 字典中的 y 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuorigin3ddict-y">WebGPU: 24.1 Colors &amp; Vectors</see></param>
/// <param name="Z">GPUOrigin3DDict 字典中的 z 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuorigin3ddict-z">WebGPU: 24.1 Colors &amp; Vectors</see></param>
[Shape]
public class GPUOrigin3DDict(
    GPUIntegerCoordinate? X = default,
    GPUIntegerCoordinate? Y = default,
    GPUIntegerCoordinate? Z = default)
{
    [Wire("x")]
    public GPUIntegerCoordinate? X { get; init; } = X;
    [Wire("y")]
    public GPUIntegerCoordinate? Y { get; init; } = Y;
    [Wire("z")]
    public GPUIntegerCoordinate? Z { get; init; } = Z;
}

/// <summary>
/// WebIDL dictionary GPUPipelineDescriptorBase。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpupipelinedescriptorbase">WebGPU: 10.1 Base pipelines</see>
/// </remarks>
/// <param name="Layout">GPUPipelineDescriptorBase 字典中的 layout 成员，WebIDL 类型为 GPUPipelineLayout, GPUAutoLayoutMode。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelinedescriptorbase-layout">WebGPU: 10.1 Base pipelines</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUPipelineDescriptorBase(
    GPUPipelineDescriptorBaseLayout Layout,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("layout")]
    public GPUPipelineDescriptorBaseLayout Layout { get; init; } = Layout;
}

/// <summary>
/// WebIDL dictionary GPUPipelineErrorInit。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpupipelineerrorinit">WebGPU: 10. Pipelines</see>
/// </remarks>
/// <param name="Reason">GPUPipelineErrorInit 字典中的 reason 成员，WebIDL 类型为 GPUPipelineErrorReason。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelineerrorinit-reason">WebGPU: 10. Pipelines</see></param>
[Shape]
public class GPUPipelineErrorInit(
    GPUPipelineErrorReason Reason)
{
    [Wire("reason")]
    public GPUPipelineErrorReason Reason { get; init; } = Reason;
}

/// <summary>
/// WebIDL dictionary GPUPipelineLayoutDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpupipelinelayoutdescriptor">WebGPU: 8.3.1 Pipeline Layout Creation</see>
/// </remarks>
/// <param name="BindGroupLayouts">GPUPipelineLayoutDescriptor 字典中的 bindGroupLayouts 成员，WebIDL 类型为 sequence&lt;GPUBindGroupLayout&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelinelayoutdescriptor-bindgrouplayouts">WebGPU: 8.3.1 Pipeline Layout Creation</see></param>
/// <param name="ImmediateSize">GPUPipelineLayoutDescriptor 字典中的 immediateSize 成员，WebIDL 类型为 GPUSize32。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelinelayoutdescriptor-immediatesize">WebGPU: 8.3.1 Pipeline Layout Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUPipelineLayoutDescriptor(
    GPUBindGroupLayout?[] BindGroupLayouts,
    GPUSize32? ImmediateSize = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("bindGroupLayouts")]
    public GPUBindGroupLayout?[] BindGroupLayouts { get; init; } = BindGroupLayouts;
    [Wire("immediateSize")]
    public GPUSize32? ImmediateSize { get; init; } = ImmediateSize;
}

/// <summary>
/// WebIDL dictionary GPUPrimitiveState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuprimitivestate">WebGPU: 10.3.2 Primitive State</see>
/// </remarks>
/// <param name="Topology">GPUPrimitiveState 字典中的 topology 成员，WebIDL 类型为 GPUPrimitiveTopology。可省略。WebIDL 默认值：triangle-list。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprimitivestate-topology">WebGPU: 10.3.2 Primitive State</see></param>
/// <param name="StripIndexFormat">GPUPrimitiveState 字典中的 stripIndexFormat 成员，WebIDL 类型为 GPUIndexFormat。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprimitivestate-stripindexformat">WebGPU: 10.3.2 Primitive State</see></param>
/// <param name="FrontFace">GPUPrimitiveState 字典中的 frontFace 成员，WebIDL 类型为 GPUFrontFace。可省略。WebIDL 默认值：ccw。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprimitivestate-frontface">WebGPU: 10.3.2 Primitive State</see></param>
/// <param name="CullMode">GPUPrimitiveState 字典中的 cullMode 成员，WebIDL 类型为 GPUCullMode。可省略。WebIDL 默认值：none。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprimitivestate-cullmode">WebGPU: 10.3.2 Primitive State</see></param>
/// <param name="UnclippedDepth">GPUPrimitiveState 字典中的 unclippedDepth 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprimitivestate-unclippeddepth">WebGPU: 10.3.2 Primitive State</see></param>
[Shape]
public class GPUPrimitiveState(
    GPUPrimitiveTopology Topology = GPUPrimitiveTopology.TriangleList,
    GPUIndexFormat? StripIndexFormat = default,
    GPUFrontFace FrontFace = GPUFrontFace.Ccw,
    GPUCullMode CullMode = GPUCullMode.None,
    bool UnclippedDepth = false)
{
    [Wire("topology")]
    public GPUPrimitiveTopology Topology { get; init; } = Topology;
    [Wire("stripIndexFormat")]
    public GPUIndexFormat? StripIndexFormat { get; init; } = StripIndexFormat;
    [Wire("frontFace")]
    public GPUFrontFace FrontFace { get; init; } = FrontFace;
    [Wire("cullMode")]
    public GPUCullMode CullMode { get; init; } = CullMode;
    [Wire("unclippedDepth")]
    public bool UnclippedDepth { get; init; } = UnclippedDepth;
}

/// <summary>
/// WebIDL dictionary GPUProgrammableStage。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpuprogrammablestage">WebGPU: 10.1.2 GPUProgrammableStage</see>
/// </remarks>
/// <param name="Module">GPUProgrammableStage 字典中的 module 成员，WebIDL 类型为 GPUShaderModule。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-module">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="EntryPoint">GPUProgrammableStage 字典中的 entryPoint 成员，WebIDL 类型为 USVString。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-entrypoint">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="Constants">GPUProgrammableStage 字典中的 constants 成员，WebIDL 类型为 record&lt;USVString, GPUPipelineConstantValue&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-constants">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
[Shape]
public class GPUProgrammableStage(
    GPUShaderModule Module,
    string? EntryPoint = default,
    Dictionary<string, GPUPipelineConstantValue>? Constants = default)
{
    [Wire("module")]
    public GPUShaderModule Module { get; init; } = Module;
    [Wire("entryPoint")]
    public string? EntryPoint { get; init; } = EntryPoint;
    [Wire("constants")]
    public Dictionary<string, GPUPipelineConstantValue>? Constants { get; init; } = Constants;
}

/// <summary>
/// WebIDL dictionary GPUQuerySetDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuquerysetdescriptor">WebGPU: 20.1.1 QuerySet Creation</see>
/// </remarks>
/// <param name="Type">GPUQuerySetDescriptor 字典中的 type 成员，WebIDL 类型为 GPUQueryType。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuquerysetdescriptor-type">WebGPU: 20.1.1 QuerySet Creation</see></param>
/// <param name="Count">GPUQuerySetDescriptor 字典中的 count 成员，WebIDL 类型为 GPUSize32。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuquerysetdescriptor-count">WebGPU: 20.1.1 QuerySet Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUQuerySetDescriptor(
    GPUQueryType Type,
    GPUSize32 Count,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("type")]
    public GPUQueryType Type { get; init; } = Type;
    [Wire("count")]
    public GPUSize32 Count { get; init; } = Count;
}

/// <summary>
/// WebIDL dictionary GPUQueueDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gpuqueuedescriptor">WebGPU: 19.1 GPUQueueDescriptor</see>
/// </remarks>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUQueueDescriptor(
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
}

/// <summary>
/// WebIDL dictionary GPURenderBundleDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderbundledescriptor">WebGPU: 18.1.1 Render Bundle Creation</see>
/// </remarks>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPURenderBundleDescriptor(
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
}

/// <summary>
/// WebIDL dictionary GPURenderBundleEncoderDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderbundleencoderdescriptor">WebGPU: 18.1.2 Encoding</see>
/// </remarks>
/// <param name="ColorFormats">GPURenderPassLayout 字典中的 colorFormats 成员，WebIDL 类型为 sequence&lt;GPUTextureFormat&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-colorformats">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="DepthReadOnly">GPURenderBundleEncoderDescriptor 字典中的 depthReadOnly 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderbundleencoderdescriptor-depthreadonly">WebGPU: 18.1.2 Encoding</see></param>
/// <param name="StencilReadOnly">GPURenderBundleEncoderDescriptor 字典中的 stencilReadOnly 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderbundleencoderdescriptor-stencilreadonly">WebGPU: 18.1.2 Encoding</see></param>
/// <param name="DepthStencilFormat">GPURenderPassLayout 字典中的 depthStencilFormat 成员，WebIDL 类型为 GPUTextureFormat。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-depthstencilformat">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="SampleCount">GPURenderPassLayout 字典中的 sampleCount 成员，WebIDL 类型为 GPUSize32。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-samplecount">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPURenderBundleEncoderDescriptor(
    GPUTextureFormat?[] ColorFormats,
    bool DepthReadOnly = false,
    bool StencilReadOnly = false,
    GPUTextureFormat? DepthStencilFormat = default,
    GPUSize32? SampleCount = default,
    string? Label = default) : GPURenderPassLayout(ColorFormats, DepthStencilFormat, SampleCount, Label)
{
    [Wire("depthReadOnly")]
    public bool DepthReadOnly { get; init; } = DepthReadOnly;
    [Wire("stencilReadOnly")]
    public bool StencilReadOnly { get; init; } = StencilReadOnly;
}

/// <summary>
/// WebIDL dictionary GPURenderPassColorAttachment。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpasscolorattachment">WebGPU: 17.1.1.1 Color Attachments</see>
/// </remarks>
/// <param name="View">GPURenderPassColorAttachment 字典中的 view 成员，WebIDL 类型为 GPUTexture, GPUTextureView。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-view">WebGPU: 17.1.1.1 Color Attachments</see></param>
/// <param name="LoadOp">GPURenderPassColorAttachment 字典中的 loadOp 成员，WebIDL 类型为 GPULoadOp。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-loadop">WebGPU: 17.1.1.1 Color Attachments</see></param>
/// <param name="StoreOp">GPURenderPassColorAttachment 字典中的 storeOp 成员，WebIDL 类型为 GPUStoreOp。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-storeop">WebGPU: 17.1.1.1 Color Attachments</see></param>
/// <param name="DepthSlice">GPURenderPassColorAttachment 字典中的 depthSlice 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-depthslice">WebGPU: 17.1.1.1 Color Attachments</see></param>
/// <param name="ResolveTarget">GPURenderPassColorAttachment 字典中的 resolveTarget 成员，WebIDL 类型为 GPUTexture, GPUTextureView。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-resolvetarget">WebGPU: 17.1.1.1 Color Attachments</see></param>
/// <param name="ClearValue">GPURenderPassColorAttachment 字典中的 clearValue 成员，WebIDL 类型为 GPUColor。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasscolorattachment-clearvalue">WebGPU: 17.1.1.1 Color Attachments</see></param>
[Shape]
public class GPURenderPassColorAttachment(
    GPURenderPassColorAttachmentView View,
    GPULoadOp LoadOp,
    GPUStoreOp StoreOp,
    GPUIntegerCoordinate? DepthSlice = default,
    GPURenderPassColorAttachmentResolveTarget? ResolveTarget = default,
    GPUColor? ClearValue = default)
{
    [Wire("view")]
    public GPURenderPassColorAttachmentView View { get; init; } = View;
    [Wire("loadOp")]
    public GPULoadOp LoadOp { get; init; } = LoadOp;
    [Wire("storeOp")]
    public GPUStoreOp StoreOp { get; init; } = StoreOp;
    [Wire("depthSlice")]
    public GPUIntegerCoordinate? DepthSlice { get; init; } = DepthSlice;
    [Wire("resolveTarget")]
    public GPURenderPassColorAttachmentResolveTarget? ResolveTarget { get; init; } = ResolveTarget;
    [Wire("clearValue")]
    public GPUColor? ClearValue { get; init; } = ClearValue;
}

/// <summary>
/// WebIDL dictionary GPURenderPassDepthStencilAttachment。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpassdepthstencilattachment">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see>
/// </remarks>
/// <param name="View">GPURenderPassDepthStencilAttachment 字典中的 view 成员，WebIDL 类型为 GPUTexture, GPUTextureView。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-view">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="DepthClearValue">GPURenderPassDepthStencilAttachment 字典中的 depthClearValue 成员，WebIDL 类型为 float。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-depthclearvalue">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="DepthLoadOp">GPURenderPassDepthStencilAttachment 字典中的 depthLoadOp 成员，WebIDL 类型为 GPULoadOp。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-depthloadop">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="DepthStoreOp">GPURenderPassDepthStencilAttachment 字典中的 depthStoreOp 成员，WebIDL 类型为 GPUStoreOp。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-depthstoreop">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="DepthReadOnly">GPURenderPassDepthStencilAttachment 字典中的 depthReadOnly 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-depthreadonly">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="StencilClearValue">GPURenderPassDepthStencilAttachment 字典中的 stencilClearValue 成员，WebIDL 类型为 GPUStencilValue。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-stencilclearvalue">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="StencilLoadOp">GPURenderPassDepthStencilAttachment 字典中的 stencilLoadOp 成员，WebIDL 类型为 GPULoadOp。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-stencilloadop">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="StencilStoreOp">GPURenderPassDepthStencilAttachment 字典中的 stencilStoreOp 成员，WebIDL 类型为 GPUStoreOp。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-stencilstoreop">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
/// <param name="StencilReadOnly">GPURenderPassDepthStencilAttachment 字典中的 stencilReadOnly 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdepthstencilattachment-stencilreadonly">WebGPU: 17.1.1.2 Depth/Stencil Attachments</see></param>
[Shape]
public class GPURenderPassDepthStencilAttachment(
    GPURenderPassDepthStencilAttachmentView View,
    float? DepthClearValue = default,
    GPULoadOp? DepthLoadOp = default,
    GPUStoreOp? DepthStoreOp = default,
    bool DepthReadOnly = false,
    GPUStencilValue? StencilClearValue = default,
    GPULoadOp? StencilLoadOp = default,
    GPUStoreOp? StencilStoreOp = default,
    bool StencilReadOnly = false)
{
    [Wire("view")]
    public GPURenderPassDepthStencilAttachmentView View { get; init; } = View;
    [Wire("depthClearValue")]
    public float? DepthClearValue { get; init; } = DepthClearValue;
    [Wire("depthLoadOp")]
    public GPULoadOp? DepthLoadOp { get; init; } = DepthLoadOp;
    [Wire("depthStoreOp")]
    public GPUStoreOp? DepthStoreOp { get; init; } = DepthStoreOp;
    [Wire("depthReadOnly")]
    public bool DepthReadOnly { get; init; } = DepthReadOnly;
    [Wire("stencilClearValue")]
    public GPUStencilValue? StencilClearValue { get; init; } = StencilClearValue;
    [Wire("stencilLoadOp")]
    public GPULoadOp? StencilLoadOp { get; init; } = StencilLoadOp;
    [Wire("stencilStoreOp")]
    public GPUStoreOp? StencilStoreOp { get; init; } = StencilStoreOp;
    [Wire("stencilReadOnly")]
    public bool StencilReadOnly { get; init; } = StencilReadOnly;
}

/// <summary>
/// WebIDL dictionary GPURenderPassDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpassdescriptor">WebGPU: 17.1.1 Render Pass Encoder Creation</see>
/// </remarks>
/// <param name="ColorAttachments">GPURenderPassDescriptor 字典中的 colorAttachments 成员，WebIDL 类型为 sequence&lt;GPURenderPassColorAttachment&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdescriptor-colorattachments">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="DepthStencilAttachment">GPURenderPassDescriptor 字典中的 depthStencilAttachment 成员，WebIDL 类型为 GPURenderPassDepthStencilAttachment。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdescriptor-depthstencilattachment">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="OcclusionQuerySet">GPURenderPassDescriptor 字典中的 occlusionQuerySet 成员，WebIDL 类型为 GPUQuerySet。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdescriptor-occlusionqueryset">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="TimestampWrites">GPURenderPassDescriptor 字典中的 timestampWrites 成员，WebIDL 类型为 GPURenderPassTimestampWrites。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdescriptor-timestampwrites">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="MaxDrawCount">GPURenderPassDescriptor 字典中的 maxDrawCount 成员，WebIDL 类型为 GPUSize64。可省略。WebIDL 默认值：50000000。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpassdescriptor-maxdrawcount">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPURenderPassDescriptor(
    GPURenderPassColorAttachment?[] ColorAttachments,
    GPURenderPassDepthStencilAttachment? DepthStencilAttachment = default,
    GPUQuerySet? OcclusionQuerySet = default,
    GPURenderPassTimestampWrites? TimestampWrites = default,
    GPUSize64? MaxDrawCount = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("colorAttachments")]
    public GPURenderPassColorAttachment?[] ColorAttachments { get; init; } = ColorAttachments;
    [Wire("depthStencilAttachment")]
    public GPURenderPassDepthStencilAttachment? DepthStencilAttachment { get; init; } = DepthStencilAttachment;
    [Wire("occlusionQuerySet")]
    public GPUQuerySet? OcclusionQuerySet { get; init; } = OcclusionQuerySet;
    [Wire("timestampWrites")]
    public GPURenderPassTimestampWrites? TimestampWrites { get; init; } = TimestampWrites;
    [Wire("maxDrawCount")]
    public GPUSize64? MaxDrawCount { get; init; } = MaxDrawCount;
}

/// <summary>
/// WebIDL dictionary GPURenderPassLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpasslayout">WebGPU: 17.1.1.4 Render Pass Layout</see>
/// </remarks>
/// <param name="ColorFormats">GPURenderPassLayout 字典中的 colorFormats 成员，WebIDL 类型为 sequence&lt;GPUTextureFormat&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-colorformats">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="DepthStencilFormat">GPURenderPassLayout 字典中的 depthStencilFormat 成员，WebIDL 类型为 GPUTextureFormat。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-depthstencilformat">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="SampleCount">GPURenderPassLayout 字典中的 sampleCount 成员，WebIDL 类型为 GPUSize32。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasslayout-samplecount">WebGPU: 17.1.1.4 Render Pass Layout</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPURenderPassLayout(
    GPUTextureFormat?[] ColorFormats,
    GPUTextureFormat? DepthStencilFormat = default,
    GPUSize32? SampleCount = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("colorFormats")]
    public GPUTextureFormat?[] ColorFormats { get; init; } = ColorFormats;
    [Wire("depthStencilFormat")]
    public GPUTextureFormat? DepthStencilFormat { get; init; } = DepthStencilFormat;
    [Wire("sampleCount")]
    public GPUSize32? SampleCount { get; init; } = SampleCount;
}

/// <summary>
/// WebIDL dictionary GPURenderPassTimestampWrites。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpasstimestampwrites">WebGPU: 17.1.1 Render Pass Encoder Creation</see>
/// </remarks>
/// <param name="QuerySet">GPURenderPassTimestampWrites 字典中的 querySet 成员，WebIDL 类型为 GPUQuerySet。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasstimestampwrites-queryset">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="BeginningOfPassWriteIndex">GPURenderPassTimestampWrites 字典中的 beginningOfPassWriteIndex 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasstimestampwrites-beginningofpasswriteindex">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
/// <param name="EndOfPassWriteIndex">GPURenderPassTimestampWrites 字典中的 endOfPassWriteIndex 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpasstimestampwrites-endofpasswriteindex">WebGPU: 17.1.1 Render Pass Encoder Creation</see></param>
[Shape]
public class GPURenderPassTimestampWrites(
    GPUQuerySet QuerySet,
    GPUSize32? BeginningOfPassWriteIndex = default,
    GPUSize32? EndOfPassWriteIndex = default)
{
    [Wire("querySet")]
    public GPUQuerySet QuerySet { get; init; } = QuerySet;
    [Wire("beginningOfPassWriteIndex")]
    public GPUSize32? BeginningOfPassWriteIndex { get; init; } = BeginningOfPassWriteIndex;
    [Wire("endOfPassWriteIndex")]
    public GPUSize32? EndOfPassWriteIndex { get; init; } = EndOfPassWriteIndex;
}

/// <summary>
/// WebIDL dictionary GPURenderPipelineDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurenderpipelinedescriptor">WebGPU: 10.3.1 Render Pipeline Creation</see>
/// </remarks>
/// <param name="Vertex">GPURenderPipelineDescriptor 字典中的 vertex 成员，WebIDL 类型为 GPUVertexState。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpipelinedescriptor-vertex">WebGPU: 10.3.1 Render Pipeline Creation</see></param>
/// <param name="Layout">GPUPipelineDescriptorBase 字典中的 layout 成员，WebIDL 类型为 GPUPipelineLayout, GPUAutoLayoutMode。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpupipelinedescriptorbase-layout">WebGPU: 10.1 Base pipelines</see></param>
/// <param name="Primitive">GPURenderPipelineDescriptor 字典中的 primitive 成员，WebIDL 类型为 GPUPrimitiveState。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpipelinedescriptor-primitive">WebGPU: 10.3.1 Render Pipeline Creation</see></param>
/// <param name="DepthStencil">GPURenderPipelineDescriptor 字典中的 depthStencil 成员，WebIDL 类型为 GPUDepthStencilState。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpipelinedescriptor-depthstencil">WebGPU: 10.3.1 Render Pipeline Creation</see></param>
/// <param name="Multisample">GPURenderPipelineDescriptor 字典中的 multisample 成员，WebIDL 类型为 GPUMultisampleState。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpipelinedescriptor-multisample">WebGPU: 10.3.1 Render Pipeline Creation</see></param>
/// <param name="Fragment">GPURenderPipelineDescriptor 字典中的 fragment 成员，WebIDL 类型为 GPUFragmentState。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurenderpipelinedescriptor-fragment">WebGPU: 10.3.1 Render Pipeline Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPURenderPipelineDescriptor(
    GPUVertexState Vertex,
    GPUPipelineDescriptorBaseLayout Layout,
    GPUPrimitiveState? Primitive = default,
    GPUDepthStencilState? DepthStencil = default,
    GPUMultisampleState? Multisample = default,
    GPUFragmentState? Fragment = default,
    string? Label = default) : GPUPipelineDescriptorBase(Layout, Label)
{
    [Wire("vertex")]
    public GPUVertexState Vertex { get; init; } = Vertex;
    [Wire("primitive")]
    public GPUPrimitiveState? Primitive { get; init; } = Primitive;
    [Wire("depthStencil")]
    public GPUDepthStencilState? DepthStencil { get; init; } = DepthStencil;
    [Wire("multisample")]
    public GPUMultisampleState? Multisample { get; init; } = Multisample;
    [Wire("fragment")]
    public GPUFragmentState? Fragment { get; init; } = Fragment;
}

/// <summary>
/// WebIDL dictionary GPURequestAdapterOptions。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpurequestadapteroptions">WebGPU: 4.2.2 Adapter Selection</see>
/// </remarks>
/// <param name="FeatureLevel">GPURequestAdapterOptions 字典中的 featureLevel 成员，WebIDL 类型为 DOMString。可省略。WebIDL 默认值：core。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurequestadapteroptions-featurelevel">WebGPU: 4.2.2 Adapter Selection</see></param>
/// <param name="PowerPreference">GPURequestAdapterOptions 字典中的 powerPreference 成员，WebIDL 类型为 GPUPowerPreference。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurequestadapteroptions-powerpreference">WebGPU: 4.2.2 Adapter Selection</see></param>
/// <param name="ForceFallbackAdapter">GPURequestAdapterOptions 字典中的 forceFallbackAdapter 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurequestadapteroptions-forcefallbackadapter">WebGPU: 4.2.2 Adapter Selection</see></param>
/// <param name="XrCompatible">GPURequestAdapterOptions 字典中的 xrCompatible 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpurequestadapteroptions-xrcompatible">WebGPU: 4.2.2 Adapter Selection</see></param>
[Shape]
public class GPURequestAdapterOptions(
    string? FeatureLevel = default,
    GPUPowerPreference? PowerPreference = default,
    bool ForceFallbackAdapter = false,
    bool XrCompatible = false)
{
    [Wire("featureLevel")]
    public string? FeatureLevel { get; init; } = FeatureLevel;
    [Wire("powerPreference")]
    public GPUPowerPreference? PowerPreference { get; init; } = PowerPreference;
    [Wire("forceFallbackAdapter")]
    public bool ForceFallbackAdapter { get; init; } = ForceFallbackAdapter;
    [Wire("xrCompatible")]
    public bool XrCompatible { get; init; } = XrCompatible;
}

/// <summary>
/// WebIDL dictionary GPUSamplerBindingLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpusamplerbindinglayout">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="Type">GPUSamplerBindingLayout 字典中的 type 成员，WebIDL 类型为 GPUSamplerBindingType。可省略。WebIDL 默认值：filtering。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerbindinglayout-type">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
[Shape]
public class GPUSamplerBindingLayout(
    GPUSamplerBindingType Type = GPUSamplerBindingType.Filtering)
{
    [Wire("type")]
    public GPUSamplerBindingType Type { get; init; } = Type;
}

/// <summary>
/// WebIDL dictionary GPUSamplerDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpusamplerdescriptor">WebGPU: 7.1.1 GPUSamplerDescriptor</see>
/// </remarks>
/// <param name="AddressModeU">GPUSamplerDescriptor 字典中的 addressModeU 成员，WebIDL 类型为 GPUAddressMode。可省略。WebIDL 默认值：clamp-to-edge。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-addressmodeu">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="AddressModeV">GPUSamplerDescriptor 字典中的 addressModeV 成员，WebIDL 类型为 GPUAddressMode。可省略。WebIDL 默认值：clamp-to-edge。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-addressmodev">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="AddressModeW">GPUSamplerDescriptor 字典中的 addressModeW 成员，WebIDL 类型为 GPUAddressMode。可省略。WebIDL 默认值：clamp-to-edge。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-addressmodew">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="MagFilter">GPUSamplerDescriptor 字典中的 magFilter 成员，WebIDL 类型为 GPUFilterMode。可省略。WebIDL 默认值：nearest。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-magfilter">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="MinFilter">GPUSamplerDescriptor 字典中的 minFilter 成员，WebIDL 类型为 GPUFilterMode。可省略。WebIDL 默认值：nearest。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-minfilter">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="MipmapFilter">GPUSamplerDescriptor 字典中的 mipmapFilter 成员，WebIDL 类型为 GPUMipmapFilterMode。可省略。WebIDL 默认值：nearest。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-mipmapfilter">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="LodMinClamp">GPUSamplerDescriptor 字典中的 lodMinClamp 成员，WebIDL 类型为 float。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-lodminclamp">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="LodMaxClamp">GPUSamplerDescriptor 字典中的 lodMaxClamp 成员，WebIDL 类型为 float。可省略。WebIDL 默认值：32。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-lodmaxclamp">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="Compare">GPUSamplerDescriptor 字典中的 compare 成员，WebIDL 类型为 GPUCompareFunction。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-compare">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="MaxAnisotropy">GPUSamplerDescriptor 字典中的 maxAnisotropy 成员，WebIDL 类型为 unsigned short。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpusamplerdescriptor-maxanisotropy">WebGPU: 7.1.1 GPUSamplerDescriptor</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUSamplerDescriptor(
    GPUAddressMode AddressModeU = GPUAddressMode.ClampToEdge,
    GPUAddressMode AddressModeV = GPUAddressMode.ClampToEdge,
    GPUAddressMode AddressModeW = GPUAddressMode.ClampToEdge,
    GPUFilterMode MagFilter = GPUFilterMode.Nearest,
    GPUFilterMode MinFilter = GPUFilterMode.Nearest,
    GPUMipmapFilterMode MipmapFilter = GPUMipmapFilterMode.Nearest,
    float LodMinClamp = 0f,
    float LodMaxClamp = 32f,
    GPUCompareFunction? Compare = default,
    ushort MaxAnisotropy = 1,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("addressModeU")]
    public GPUAddressMode AddressModeU { get; init; } = AddressModeU;
    [Wire("addressModeV")]
    public GPUAddressMode AddressModeV { get; init; } = AddressModeV;
    [Wire("addressModeW")]
    public GPUAddressMode AddressModeW { get; init; } = AddressModeW;
    [Wire("magFilter")]
    public GPUFilterMode MagFilter { get; init; } = MagFilter;
    [Wire("minFilter")]
    public GPUFilterMode MinFilter { get; init; } = MinFilter;
    [Wire("mipmapFilter")]
    public GPUMipmapFilterMode MipmapFilter { get; init; } = MipmapFilter;
    [Wire("lodMinClamp")]
    public float LodMinClamp { get; init; } = LodMinClamp;
    [Wire("lodMaxClamp")]
    public float LodMaxClamp { get; init; } = LodMaxClamp;
    [Wire("compare")]
    public GPUCompareFunction? Compare { get; init; } = Compare;
    [Wire("maxAnisotropy")]
    public ushort MaxAnisotropy { get; init; } = MaxAnisotropy;
}

/// <summary>
/// WebIDL dictionary GPUShaderModuleCompilationHint。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpushadermodulecompilationhint">WebGPU: 9.1.1.1 Shader Module Compilation Hints</see>
/// </remarks>
/// <param name="EntryPoint">GPUShaderModuleCompilationHint 字典中的 entryPoint 成员，WebIDL 类型为 USVString。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpushadermodulecompilationhint-entrypoint">WebGPU: 9.1.1.1 Shader Module Compilation Hints</see></param>
/// <param name="Layout">GPUShaderModuleCompilationHint 字典中的 layout 成员，WebIDL 类型为 GPUPipelineLayout, GPUAutoLayoutMode。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpushadermodulecompilationhint-layout">WebGPU: 9.1.1.1 Shader Module Compilation Hints</see></param>
[Shape]
public class GPUShaderModuleCompilationHint(
    string EntryPoint,
    GPUShaderModuleCompilationHintLayout? Layout = default)
{
    [Wire("entryPoint")]
    public string EntryPoint { get; init; } = EntryPoint;
    [Wire("layout")]
    public GPUShaderModuleCompilationHintLayout? Layout { get; init; } = Layout;
}

/// <summary>
/// WebIDL dictionary GPUShaderModuleDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpushadermoduledescriptor">WebGPU: 9.1.1 Shader Module Creation</see>
/// </remarks>
/// <param name="Code">GPUShaderModuleDescriptor 字典中的 code 成员，WebIDL 类型为 USVString。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpushadermoduledescriptor-code">WebGPU: 9.1.1 Shader Module Creation</see></param>
/// <param name="CompilationHints">GPUShaderModuleDescriptor 字典中的 compilationHints 成员，WebIDL 类型为 sequence&lt;GPUShaderModuleCompilationHint&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpushadermoduledescriptor-compilationhints">WebGPU: 9.1.1 Shader Module Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUShaderModuleDescriptor(
    string Code,
    GPUShaderModuleCompilationHint[]? CompilationHints = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("code")]
    public string Code { get; init; } = Code;
    [Wire("compilationHints")]
    public GPUShaderModuleCompilationHint[]? CompilationHints { get; init; } = CompilationHints;
}

/// <summary>
/// WebIDL dictionary GPUStencilFaceState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpustencilfacestate">WebGPU: 10.3.6 Depth/Stencil State</see>
/// </remarks>
/// <param name="Compare">GPUStencilFaceState 字典中的 compare 成员，WebIDL 类型为 GPUCompareFunction。可省略。WebIDL 默认值：always。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustencilfacestate-compare">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="FailOp">GPUStencilFaceState 字典中的 failOp 成员，WebIDL 类型为 GPUStencilOperation。可省略。WebIDL 默认值：keep。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustencilfacestate-failop">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="DepthFailOp">GPUStencilFaceState 字典中的 depthFailOp 成员，WebIDL 类型为 GPUStencilOperation。可省略。WebIDL 默认值：keep。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustencilfacestate-depthfailop">WebGPU: 10.3.6 Depth/Stencil State</see></param>
/// <param name="PassOp">GPUStencilFaceState 字典中的 passOp 成员，WebIDL 类型为 GPUStencilOperation。可省略。WebIDL 默认值：keep。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustencilfacestate-passop">WebGPU: 10.3.6 Depth/Stencil State</see></param>
[Shape]
public class GPUStencilFaceState(
    GPUCompareFunction Compare = GPUCompareFunction.Always,
    GPUStencilOperation FailOp = GPUStencilOperation.Keep,
    GPUStencilOperation DepthFailOp = GPUStencilOperation.Keep,
    GPUStencilOperation PassOp = GPUStencilOperation.Keep)
{
    [Wire("compare")]
    public GPUCompareFunction Compare { get; init; } = Compare;
    [Wire("failOp")]
    public GPUStencilOperation FailOp { get; init; } = FailOp;
    [Wire("depthFailOp")]
    public GPUStencilOperation DepthFailOp { get; init; } = DepthFailOp;
    [Wire("passOp")]
    public GPUStencilOperation PassOp { get; init; } = PassOp;
}

/// <summary>
/// WebIDL dictionary GPUStorageTextureBindingLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpustoragetexturebindinglayout">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="Format">GPUStorageTextureBindingLayout 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustoragetexturebindinglayout-format">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Access">GPUStorageTextureBindingLayout 字典中的 access 成员，WebIDL 类型为 GPUStorageTextureAccess。可省略。WebIDL 默认值：write-only。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustoragetexturebindinglayout-access">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="ViewDimension">GPUStorageTextureBindingLayout 字典中的 viewDimension 成员，WebIDL 类型为 GPUTextureViewDimension。可省略。WebIDL 默认值：2d。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpustoragetexturebindinglayout-viewdimension">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
[Shape]
public class GPUStorageTextureBindingLayout(
    GPUTextureFormat Format,
    GPUStorageTextureAccess Access = GPUStorageTextureAccess.WriteOnly,
    GPUTextureViewDimension ViewDimension = GPUTextureViewDimension._2d)
{
    [Wire("format")]
    public GPUTextureFormat Format { get; init; } = Format;
    [Wire("access")]
    public GPUStorageTextureAccess Access { get; init; } = Access;
    [Wire("viewDimension")]
    public GPUTextureViewDimension ViewDimension { get; init; } = ViewDimension;
}

/// <summary>
/// WebIDL dictionary GPUTexelCopyBufferInfo。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gputexelcopybufferinfo">WebGPU: 11.2.2 GPUTexelCopyBufferInfo</see>
/// </remarks>
/// <param name="Buffer">GPUTexelCopyBufferInfo 字典中的 buffer 成员，WebIDL 类型为 GPUBuffer。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferinfo-buffer">WebGPU: 11.2.2 GPUTexelCopyBufferInfo</see></param>
/// <param name="Offset">GPUTexelCopyBufferLayout 字典中的 offset 成员，WebIDL 类型为 GPUSize64。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-offset">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
/// <param name="BytesPerRow">GPUTexelCopyBufferLayout 字典中的 bytesPerRow 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-bytesperrow">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
/// <param name="RowsPerImage">GPUTexelCopyBufferLayout 字典中的 rowsPerImage 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-rowsperimage">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
[Shape]
public class GPUTexelCopyBufferInfo(
    GPUBuffer Buffer,
    GPUSize64? Offset = default,
    GPUSize32? BytesPerRow = default,
    GPUSize32? RowsPerImage = default) : GPUTexelCopyBufferLayout(Offset, BytesPerRow, RowsPerImage)
{
    [Wire("buffer")]
    public GPUBuffer Buffer { get; init; } = Buffer;
}

/// <summary>
/// WebIDL dictionary GPUTexelCopyBufferLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gputexelcopybufferlayout">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see>
/// </remarks>
/// <param name="Offset">GPUTexelCopyBufferLayout 字典中的 offset 成员，WebIDL 类型为 GPUSize64。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-offset">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
/// <param name="BytesPerRow">GPUTexelCopyBufferLayout 字典中的 bytesPerRow 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-bytesperrow">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
/// <param name="RowsPerImage">GPUTexelCopyBufferLayout 字典中的 rowsPerImage 成员，WebIDL 类型为 GPUSize32。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopybufferlayout-rowsperimage">WebGPU: 11.2.1 GPUTexelCopyBufferLayout</see></param>
[Shape]
public class GPUTexelCopyBufferLayout(
    GPUSize64? Offset = default,
    GPUSize32? BytesPerRow = default,
    GPUSize32? RowsPerImage = default)
{
    [Wire("offset")]
    public GPUSize64? Offset { get; init; } = Offset;
    [Wire("bytesPerRow")]
    public GPUSize32? BytesPerRow { get; init; } = BytesPerRow;
    [Wire("rowsPerImage")]
    public GPUSize32? RowsPerImage { get; init; } = RowsPerImage;
}

/// <summary>
/// WebIDL dictionary GPUTexelCopyTextureInfo。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gputexelcopytextureinfo">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see>
/// </remarks>
/// <param name="Texture">GPUTexelCopyTextureInfo 字典中的 texture 成员，WebIDL 类型为 GPUTexture。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-texture">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="MipLevel">GPUTexelCopyTextureInfo 字典中的 mipLevel 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-miplevel">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="Origin">GPUTexelCopyTextureInfo 字典中的 origin 成员，WebIDL 类型为 GPUOrigin3D。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-origin">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
/// <param name="Aspect">GPUTexelCopyTextureInfo 字典中的 aspect 成员，WebIDL 类型为 GPUTextureAspect。可省略。WebIDL 默认值：all。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexelcopytextureinfo-aspect">WebGPU: 11.2.3 GPUTexelCopyTextureInfo</see></param>
[Shape]
public class GPUTexelCopyTextureInfo(
    GPUTexture Texture,
    GPUIntegerCoordinate? MipLevel = default,
    GPUOrigin3D? Origin = default,
    GPUTextureAspect Aspect = GPUTextureAspect.All)
{
    [Wire("texture")]
    public GPUTexture Texture { get; init; } = Texture;
    [Wire("mipLevel")]
    public GPUIntegerCoordinate? MipLevel { get; init; } = MipLevel;
    [Wire("origin")]
    public GPUOrigin3D? Origin { get; init; } = Origin;
    [Wire("aspect")]
    public GPUTextureAspect Aspect { get; init; } = Aspect;
}

/// <summary>
/// WebIDL dictionary GPUTextureBindingLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gputexturebindinglayout">WebGPU: 8.1.1 Bind Group Layout Creation</see>
/// </remarks>
/// <param name="SampleType">GPUTextureBindingLayout 字典中的 sampleType 成员，WebIDL 类型为 GPUTextureSampleType。可省略。WebIDL 默认值：float。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturebindinglayout-sampletype">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="ViewDimension">GPUTextureBindingLayout 字典中的 viewDimension 成员，WebIDL 类型为 GPUTextureViewDimension。可省略。WebIDL 默认值：2d。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturebindinglayout-viewdimension">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
/// <param name="Multisampled">GPUTextureBindingLayout 字典中的 multisampled 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturebindinglayout-multisampled">WebGPU: 8.1.1 Bind Group Layout Creation</see></param>
[Shape]
public class GPUTextureBindingLayout(
    GPUTextureSampleType SampleType = GPUTextureSampleType.Float,
    GPUTextureViewDimension ViewDimension = GPUTextureViewDimension._2d,
    bool Multisampled = false)
{
    [Wire("sampleType")]
    public GPUTextureSampleType SampleType { get; init; } = SampleType;
    [Wire("viewDimension")]
    public GPUTextureViewDimension ViewDimension { get; init; } = ViewDimension;
    [Wire("multisampled")]
    public bool Multisampled { get; init; } = Multisampled;
}

/// <summary>
/// WebIDL dictionary GPUTextureDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#gputexturedescriptor">WebGPU: 6.1.1 GPUTextureDescriptor</see>
/// </remarks>
/// <param name="Size">GPUTextureDescriptor 字典中的 size 成员，WebIDL 类型为 GPUExtent3D。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-size">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="Format">GPUTextureDescriptor 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-format">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="Usage">GPUTextureDescriptor 字典中的 usage 成员，WebIDL 类型为 GPUTextureUsageFlags。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-usage">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="MipLevelCount">GPUTextureDescriptor 字典中的 mipLevelCount 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-miplevelcount">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="SampleCount">GPUTextureDescriptor 字典中的 sampleCount 成员，WebIDL 类型为 GPUSize32。可省略。WebIDL 默认值：1。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-samplecount">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="Dimension">GPUTextureDescriptor 字典中的 dimension 成员，WebIDL 类型为 GPUTextureDimension。可省略。WebIDL 默认值：2d。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-dimension">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="ViewFormats">GPUTextureDescriptor 字典中的 viewFormats 成员，WebIDL 类型为 sequence&lt;GPUTextureFormat&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-viewformats">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="TextureBindingViewDimension">GPUTextureDescriptor 字典中的 textureBindingViewDimension 成员，WebIDL 类型为 GPUTextureViewDimension。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputexturedescriptor-texturebindingviewdimension">WebGPU: 6.1.1 GPUTextureDescriptor</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUTextureDescriptor(
    GPUExtent3D Size,
    GPUTextureFormat Format,
    GPUTextureUsageFlags Usage,
    GPUIntegerCoordinate? MipLevelCount = default,
    GPUSize32? SampleCount = default,
    GPUTextureDimension Dimension = GPUTextureDimension._2d,
    GPUTextureFormat[]? ViewFormats = default,
    GPUTextureViewDimension? TextureBindingViewDimension = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("size")]
    public GPUExtent3D Size { get; init; } = Size;
    [Wire("format")]
    public GPUTextureFormat Format { get; init; } = Format;
    [Wire("usage")]
    public GPUTextureUsageFlags Usage { get; init; } = Usage;
    [Wire("mipLevelCount")]
    public GPUIntegerCoordinate? MipLevelCount { get; init; } = MipLevelCount;
    [Wire("sampleCount")]
    public GPUSize32? SampleCount { get; init; } = SampleCount;
    [Wire("dimension")]
    public GPUTextureDimension Dimension { get; init; } = Dimension;
    [Wire("viewFormats")]
    public GPUTextureFormat[]? ViewFormats { get; init; } = ViewFormats;
    [Wire("textureBindingViewDimension")]
    public GPUTextureViewDimension? TextureBindingViewDimension { get; init; } = TextureBindingViewDimension;
}

/// <summary>
/// WebIDL dictionary GPUTextureViewDescriptor。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gputextureviewdescriptor">WebGPU: 6.2.1 Texture View Creation</see>
/// </remarks>
/// <param name="Format">GPUTextureViewDescriptor 字典中的 format 成员，WebIDL 类型为 GPUTextureFormat。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-format">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="Dimension">GPUTextureViewDescriptor 字典中的 dimension 成员，WebIDL 类型为 GPUTextureViewDimension。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-dimension">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="Usage">GPUTextureViewDescriptor 字典中的 usage 成员，WebIDL 类型为 GPUTextureUsageFlags。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-usage">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="Aspect">GPUTextureViewDescriptor 字典中的 aspect 成员，WebIDL 类型为 GPUTextureAspect。可省略。WebIDL 默认值：all。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-aspect">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="BaseMipLevel">GPUTextureViewDescriptor 字典中的 baseMipLevel 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-basemiplevel">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="MipLevelCount">GPUTextureViewDescriptor 字典中的 mipLevelCount 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-miplevelcount">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="BaseArrayLayer">GPUTextureViewDescriptor 字典中的 baseArrayLayer 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。WebIDL 默认值：0。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-basearraylayer">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="ArrayLayerCount">GPUTextureViewDescriptor 字典中的 arrayLayerCount 成员，WebIDL 类型为 GPUIntegerCoordinate。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-arraylayercount">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="Swizzle">GPUTextureViewDescriptor 字典中的 swizzle 成员，WebIDL 类型为 DOMString。可省略。WebIDL 默认值：rgba。 <see href="https://gpuweb.github.io/gpuweb/#dom-gputextureviewdescriptor-swizzle">WebGPU: 6.2.1 Texture View Creation</see></param>
/// <param name="Label">GPUObjectDescriptorBase 字典中的 label 成员，WebIDL 类型为 USVString。可省略。WebIDL 默认值：。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuobjectdescriptorbase-label">WebGPU: 3.1.3 Object Descriptors</see></param>
[Shape]
public class GPUTextureViewDescriptor(
    GPUTextureFormat? Format = default,
    GPUTextureViewDimension? Dimension = default,
    GPUTextureUsageFlags? Usage = default,
    GPUTextureAspect Aspect = GPUTextureAspect.All,
    GPUIntegerCoordinate? BaseMipLevel = default,
    GPUIntegerCoordinate? MipLevelCount = default,
    GPUIntegerCoordinate? BaseArrayLayer = default,
    GPUIntegerCoordinate? ArrayLayerCount = default,
    string? Swizzle = default,
    string? Label = default) : GPUObjectDescriptorBase(Label)
{
    [Wire("format")]
    public GPUTextureFormat? Format { get; init; } = Format;
    [Wire("dimension")]
    public GPUTextureViewDimension? Dimension { get; init; } = Dimension;
    [Wire("usage")]
    public GPUTextureUsageFlags? Usage { get; init; } = Usage;
    [Wire("aspect")]
    public GPUTextureAspect Aspect { get; init; } = Aspect;
    [Wire("baseMipLevel")]
    public GPUIntegerCoordinate? BaseMipLevel { get; init; } = BaseMipLevel;
    [Wire("mipLevelCount")]
    public GPUIntegerCoordinate? MipLevelCount { get; init; } = MipLevelCount;
    [Wire("baseArrayLayer")]
    public GPUIntegerCoordinate? BaseArrayLayer { get; init; } = BaseArrayLayer;
    [Wire("arrayLayerCount")]
    public GPUIntegerCoordinate? ArrayLayerCount { get; init; } = ArrayLayerCount;
    [Wire("swizzle")]
    public string? Swizzle { get; init; } = Swizzle;
}

/// <summary>
/// WebIDL dictionary GPUUncapturedErrorEventInit。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuuncapturederroreventinit">WebGPU: 22.4 Telemetry</see>
/// </remarks>
/// <param name="Error">GPUUncapturedErrorEventInit 字典中的 error 成员，WebIDL 类型为 GPUError。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuuncapturederroreventinit-error">WebGPU: 22.4 Telemetry</see></param>
/// <param name="Bubbles">EventInit 字典中的 bubbles 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://dom.spec.whatwg.org/#dom-eventinit-bubbles">DOM Standard: 2.2 Interface Event</see></param>
/// <param name="Cancelable">EventInit 字典中的 cancelable 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://dom.spec.whatwg.org/#dom-eventinit-cancelable">DOM Standard: 2.2 Interface Event</see></param>
/// <param name="Composed">EventInit 字典中的 composed 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://dom.spec.whatwg.org/#dom-eventinit-composed">DOM Standard: 2.2 Interface Event</see></param>
[Shape]
public class GPUUncapturedErrorEventInit(
    GPUError Error,
    bool Bubbles = false,
    bool Cancelable = false,
    bool Composed = false) : EventInit(Bubbles, Cancelable, Composed)
{
    [Wire("error")]
    public GPUError Error { get; init; } = Error;
}

/// <summary>
/// WebIDL dictionary GPUVertexAttribute。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuvertexattribute">WebGPU: 10.3.7.1 Vertex Formats</see>
/// </remarks>
/// <param name="Format">GPUVertexAttribute 字典中的 format 成员，WebIDL 类型为 GPUVertexFormat。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexattribute-format">WebGPU: 10.3.7.1 Vertex Formats</see></param>
/// <param name="Offset">GPUVertexAttribute 字典中的 offset 成员，WebIDL 类型为 GPUSize64。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexattribute-offset">WebGPU: 10.3.7.1 Vertex Formats</see></param>
/// <param name="ShaderLocation">GPUVertexAttribute 字典中的 shaderLocation 成员，WebIDL 类型为 GPUIndex32。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexattribute-shaderlocation">WebGPU: 10.3.7.1 Vertex Formats</see></param>
[Shape]
public class GPUVertexAttribute(
    GPUVertexFormat Format,
    GPUSize64 Offset,
    GPUIndex32 ShaderLocation)
{
    [Wire("format")]
    public GPUVertexFormat Format { get; init; } = Format;
    [Wire("offset")]
    public GPUSize64 Offset { get; init; } = Offset;
    [Wire("shaderLocation")]
    public GPUIndex32 ShaderLocation { get; init; } = ShaderLocation;
}

/// <summary>
/// WebIDL dictionary GPUVertexBufferLayout。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuvertexbufferlayout">WebGPU: 10.3.7.1 Vertex Formats</see>
/// </remarks>
/// <param name="ArrayStride">GPUVertexBufferLayout 字典中的 arrayStride 成员，WebIDL 类型为 GPUSize64。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexbufferlayout-arraystride">WebGPU: 10.3.7.1 Vertex Formats</see></param>
/// <param name="Attributes">GPUVertexBufferLayout 字典中的 attributes 成员，WebIDL 类型为 sequence&lt;GPUVertexAttribute&gt;。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexbufferlayout-attributes">WebGPU: 10.3.7.1 Vertex Formats</see></param>
/// <param name="StepMode">GPUVertexBufferLayout 字典中的 stepMode 成员，WebIDL 类型为 GPUVertexStepMode。可省略。WebIDL 默认值：vertex。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexbufferlayout-stepmode">WebGPU: 10.3.7.1 Vertex Formats</see></param>
[Shape]
public class GPUVertexBufferLayout(
    GPUSize64 ArrayStride,
    GPUVertexAttribute[] Attributes,
    GPUVertexStepMode StepMode = GPUVertexStepMode.Vertex)
{
    [Wire("arrayStride")]
    public GPUSize64 ArrayStride { get; init; } = ArrayStride;
    [Wire("attributes")]
    public GPUVertexAttribute[] Attributes { get; init; } = Attributes;
    [Wire("stepMode")]
    public GPUVertexStepMode StepMode { get; init; } = StepMode;
}

/// <summary>
/// WebIDL dictionary GPUVertexState。定义于 WebGPU。
/// </summary>
/// <remarks>
/// <see href="https://gpuweb.github.io/gpuweb/#dictdef-gpuvertexstate">WebGPU: 10.3.7.1 Vertex Formats</see>
/// </remarks>
/// <param name="Module">GPUProgrammableStage 字典中的 module 成员，WebIDL 类型为 GPUShaderModule。必须提供该成员。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-module">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="Buffers">GPUVertexState 字典中的 buffers 成员，WebIDL 类型为 sequence&lt;GPUVertexBufferLayout&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuvertexstate-buffers">WebGPU: 10.3.7.1 Vertex Formats</see></param>
/// <param name="EntryPoint">GPUProgrammableStage 字典中的 entryPoint 成员，WebIDL 类型为 USVString。可省略。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-entrypoint">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
/// <param name="Constants">GPUProgrammableStage 字典中的 constants 成员，WebIDL 类型为 record&lt;USVString, GPUPipelineConstantValue&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;dictionary&quot;&#10;                }。 <see href="https://gpuweb.github.io/gpuweb/#dom-gpuprogrammablestage-constants">WebGPU: 10.1.2 GPUProgrammableStage</see></param>
[Shape]
public class GPUVertexState(
    GPUShaderModule Module,
    GPUVertexBufferLayout?[]? Buffers = default,
    string? EntryPoint = default,
    Dictionary<string, GPUPipelineConstantValue>? Constants = default) : GPUProgrammableStage(Module, EntryPoint, Constants)
{
    [Wire("buffers")]
    public GPUVertexBufferLayout?[]? Buffers { get; init; } = Buffers;
}
