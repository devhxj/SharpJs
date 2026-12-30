namespace SharpJs.Web.WebAssembly;

/// <summary>
/// WebIDL interface Exception。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#exception">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Exception")]
public class Exception
{
    /// <summary>
    /// 构造浏览器提供的 Exception 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-exception">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
    /// </remarks>
    /// <param name="exceptionTag"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-exception-exceptiontag-payload-options-exceptiontag">WebAssembly JavaScript Interface: 5.9 Exceptions</see></param>
    /// <param name="payload"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-exception-exceptiontag-payload-options-payload">WebAssembly JavaScript Interface: 5.9 Exceptions</see></param>
    /// <param name="options"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-exception-exceptiontag-payload-options-options">WebAssembly JavaScript Interface: 5.9 Exceptions</see></param>
    [Snippet("new WebAssembly.Exception(__arg1, __arg2, (__arg3 ?? undefined))")]
    public extern Exception(Tag exceptionTag, object[] payload, ExceptionOptions? options = default);

    /// <summary>
    /// JavaScript Exception.getArg(exceptionTag, index) 的强类型绑定，WebIDL 返回类型为 any。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-getarg">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
    /// </remarks>
    /// <param name="exceptionTag">WebIDL 参数 exceptionTag：Tag。调用时必须传入。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-getarg">WebAssembly JavaScript Interface: exceptionTag</see></param>
    /// <param name="index">WebIDL 参数 index：unsigned long。调用时必须传入。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-getarg">WebAssembly JavaScript Interface: index</see></param>
    [Snippet("(__arg1).getArg(__arg2, __arg3)")]
    public extern object GetArg(Tag exceptionTag, uint index);

    /// <summary>
    /// JavaScript Exception.is(exceptionTag) 的强类型绑定，WebIDL 返回类型为 boolean。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-is">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
    /// </remarks>
    /// <param name="exceptionTag"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-is-exceptiontag-exceptiontag">WebAssembly JavaScript Interface: 5.9 Exceptions</see></param>
    [Snippet("(__arg1).is(__arg2)")]
    public extern bool Is(Tag exceptionTag);

    /// <summary>
    /// JavaScript 属性 Exception.stack：DOMString, undefined。只读；由宿主 API 提供当前值。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exception-stack">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
    /// </remarks>
    public extern string? Stack
    {
        [Snippet("(__arg1).stack")]
        get;
    }
}

/// <summary>
/// WebIDL interface Global。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#global">WebAssembly JavaScript Interface: 5.5 Globals</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Global")]
public class Global
{
    /// <summary>
    /// 构造浏览器提供的 Global 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-global-global">WebAssembly JavaScript Interface: 5.5 Globals</see>
    /// </remarks>
    /// <param name="descriptor"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-global-global-descriptor-v-descriptor">WebAssembly JavaScript Interface: 5.5 Globals</see></param>
    /// <param name="v"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-global-global-descriptor-v-v">WebAssembly JavaScript Interface: 5.5 Globals</see></param>
    [Snippet("new WebAssembly.Global(__arg1, (__arg2 ?? undefined))")]
    public extern Global(GlobalDescriptor descriptor, object? v = default);

    /// <summary>
    /// JavaScript Global.valueOf() 的强类型绑定，WebIDL 返回类型为 any。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-global-valueof">WebAssembly JavaScript Interface: 5.5 Globals</see>
    /// </remarks>
    [Snippet("(__arg1).valueOf()")]
    public extern object ValueOf();

    /// <summary>
    /// JavaScript 属性 Global.value：any。可读取或赋值；赋值按 WebIDL 类型转换规则处理。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-global-value">WebAssembly JavaScript Interface: 5.5 Globals</see>
    /// </remarks>
    public extern object Value
    {
        [Snippet("(__arg1).value")]
        get;
        [Snippet("((__arg1).value = __arg2)")]
        set;
    }
}

/// <summary>
/// WebIDL interface Instance。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#instance">WebAssembly JavaScript Interface: 5.2 Instances</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Instance")]
public class Instance
{
    /// <summary>
    /// 构造浏览器提供的 Instance 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-instance-instance">WebAssembly JavaScript Interface: 5.2 Instances</see>
    /// </remarks>
    /// <param name="module"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-instance-instance-module-importobject-module">WebAssembly JavaScript Interface: 5.2 Instances</see></param>
    /// <param name="importObject"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-instance-instance-module-importobject-importobject">WebAssembly JavaScript Interface: 5.2 Instances</see></param>
    [Snippet("new WebAssembly.Instance(__arg1, (__arg2 ?? undefined))")]
    public extern Instance(Module module, object? importObject = default);

    /// <summary>
    /// JavaScript 属性 Instance.exports：object。只读；由宿主 API 提供当前值。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-instance-exports">WebAssembly JavaScript Interface: 5.2 Instances</see>
    /// </remarks>
    public extern object Exports
    {
        [Snippet("(__arg1).exports")]
        get;
    }
}

/// <summary>
/// WebIDL interface Memory。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#memory">WebAssembly JavaScript Interface: 5.3 Memories</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Memory")]
public class Memory
{
    /// <summary>
    /// 构造浏览器提供的 Memory 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-memory">WebAssembly JavaScript Interface: 5.3 Memories</see>
    /// </remarks>
    /// <param name="descriptor"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-memory-descriptor-descriptor">WebAssembly JavaScript Interface: 5.3 Memories</see></param>
    [Snippet("new WebAssembly.Memory(__arg1)")]
    public extern Memory(MemoryDescriptor descriptor);

    /// <summary>
    /// JavaScript Memory.grow(delta) 的强类型绑定，WebIDL 返回类型为 AddressValue。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-grow">WebAssembly JavaScript Interface: 5.3 Memories</see>
    /// </remarks>
    /// <param name="delta"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-grow-delta-delta">WebAssembly JavaScript Interface: 5.3 Memories</see></param>
    [Snippet("(__arg1).grow(__arg2)")]
    public extern AddressValue Grow(AddressValue delta);

    /// <summary>
    /// JavaScript Memory.toFixedLengthBuffer() 的强类型绑定，WebIDL 返回类型为 ArrayBuffer。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-tofixedlengthbuffer">WebAssembly JavaScript Interface: 5.3 Memories</see>
    /// </remarks>
    [Snippet("(__arg1).toFixedLengthBuffer()")]
    public extern ArrayBuffer ToFixedLengthBuffer();

    /// <summary>
    /// JavaScript Memory.toResizableBuffer() 的强类型绑定，WebIDL 返回类型为 ArrayBuffer。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-toresizablebuffer">WebAssembly JavaScript Interface: 5.3 Memories</see>
    /// </remarks>
    [Snippet("(__arg1).toResizableBuffer()")]
    public extern ArrayBuffer ToResizableBuffer();

    /// <summary>
    /// JavaScript 属性 Memory.buffer：ArrayBuffer。只读；由宿主 API 提供当前值。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memory-buffer">WebAssembly JavaScript Interface: 5.3 Memories</see>
    /// </remarks>
    public extern ArrayBuffer Buffer
    {
        [Snippet("(__arg1).buffer")]
        get;
    }
}

/// <summary>
/// WebIDL interface Module。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#module">WebAssembly JavaScript Interface: 5.1 Modules</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Module")]
public class Module
{
    /// <summary>
    /// 构造浏览器提供的 Module 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-module">WebAssembly JavaScript Interface: 5.1 Modules</see>
    /// </remarks>
    /// <param name="bytes">WebIDL 参数 bytes：AllowSharedBufferSource。调用时必须传入。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-module">WebAssembly JavaScript Interface: bytes</see></param>
    /// <param name="options">WebIDL 参数 options：WebAssemblyCompileOptions。可省略。WebIDL 默认值：{&#10;                      &quot;type&quot;: &quot;dictionary&quot;&#10;                    }。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-module">WebAssembly JavaScript Interface: options</see></param>
    [Snippet("new WebAssembly.Module(__arg1, (__arg2 ?? undefined))")]
    public extern Module(IAllowSharedBufferSource bytes, WebAssemblyCompileOptions? options = default);

    /// <summary>
    /// JavaScript Module.exports(moduleObject) 的强类型绑定，WebIDL 返回类型为 sequence&lt;ModuleExportDescriptor&gt;。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-exports">WebAssembly JavaScript Interface: 5.1 Modules</see>
    /// </remarks>
    /// <param name="moduleObject"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-exports-moduleobject-moduleobject">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
    [Snippet("WebAssembly.Module.exports(__arg1)")]
    public static extern ModuleExportDescriptor[] Exports(Module moduleObject);

    /// <summary>
    /// JavaScript Module.imports(moduleObject) 的强类型绑定，WebIDL 返回类型为 sequence&lt;ModuleImportDescriptor&gt;。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-imports">WebAssembly JavaScript Interface: 5.1 Modules</see>
    /// </remarks>
    /// <param name="moduleObject"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-imports-moduleobject-moduleobject">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
    [Snippet("WebAssembly.Module.imports(__arg1)")]
    public static extern ModuleImportDescriptor[] Imports(Module moduleObject);

    /// <summary>
    /// JavaScript Module.customSections(moduleObject, sectionName) 的强类型绑定，WebIDL 返回类型为 sequence&lt;ArrayBuffer&gt;。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-customsections">WebAssembly JavaScript Interface: 5.1 Modules</see>
    /// </remarks>
    /// <param name="moduleObject"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-customsections-moduleobject-sectionname-moduleobject">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
    /// <param name="sectionName"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-module-customsections-moduleobject-sectionname-sectionname">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
    [Snippet("WebAssembly.Module.customSections(__arg1, __arg2)")]
    public static extern ArrayBuffer[] CustomSections(Module moduleObject, string sectionName);
}

/// <summary>
/// WebIDL interface Table。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#table">WebAssembly JavaScript Interface: 5.4 Tables</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Table")]
public class Table
{
    /// <summary>
    /// 构造浏览器提供的 Table 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-table">WebAssembly JavaScript Interface: 5.4 Tables</see>
    /// </remarks>
    /// <param name="descriptor"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-table-descriptor-value-descriptor">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    /// <param name="value"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-table-descriptor-value-value">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    [Snippet("new WebAssembly.Table(__arg1, (__arg2 ?? undefined))")]
    public extern Table(TableDescriptor descriptor, object? value = default);

    /// <summary>
    /// JavaScript Table.grow(delta, value) 的强类型绑定，WebIDL 返回类型为 AddressValue。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-grow">WebAssembly JavaScript Interface: 5.4 Tables</see>
    /// </remarks>
    /// <param name="delta"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-grow-delta-value-delta">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    /// <param name="value"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-grow-delta-value-value">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    [Snippet("(__arg1).grow(__arg2, (__arg3 ?? undefined))")]
    public extern AddressValue Grow(AddressValue delta, object? value = default);

    /// <summary>
    /// JavaScript Table.get(index) 的强类型绑定，WebIDL 返回类型为 any。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-get">WebAssembly JavaScript Interface: 5.4 Tables</see>
    /// </remarks>
    /// <param name="index"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-get-index-index">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    [Snippet("(__arg1).get(__arg2)")]
    public extern object Get(AddressValue index);

    /// <summary>
    /// JavaScript Table.set(index, value) 的强类型绑定，WebIDL 返回类型为 undefined。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-set">WebAssembly JavaScript Interface: 5.4 Tables</see>
    /// </remarks>
    /// <param name="index"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-set-index-value-index">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    /// <param name="value"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-set-index-value-value">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
    [Snippet("(__arg1).set(__arg2, (__arg3 ?? undefined))")]
    public extern void Set(AddressValue index, object? value = default);

    /// <summary>
    /// JavaScript 属性 Table.length：AddressValue。只读；由宿主 API 提供当前值。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-table-length">WebAssembly JavaScript Interface: 5.4 Tables</see>
    /// </remarks>
    public extern AddressValue Length
    {
        [Snippet("(__arg1).length")]
        get;
    }
}

/// <summary>
/// WebIDL interface Tag。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#tag">WebAssembly JavaScript Interface: 5.7.1 Tag types</see>
/// </remarks>
[Realm, Wire("globalThis.WebAssembly.Tag")]
public class Tag
{
    /// <summary>
    /// 构造浏览器提供的 Tag 对象；参数按对应 WebIDL 构造签名传递。
    /// </summary>
    /// <remarks>
    /// <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tag-tag">WebAssembly JavaScript Interface: 5.7.1 Tag types</see>
    /// </remarks>
    /// <param name="type"><see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tag-tag-type-type">WebAssembly JavaScript Interface: 5.7.1 Tag types</see></param>
    [Snippet("new WebAssembly.Tag(__arg1)")]
    public extern Tag(TagType type);
}
