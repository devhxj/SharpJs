namespace SharpJs.Web.WebAssembly;

/// <summary>
/// WebIDL dictionary ExceptionOptions。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-exceptionoptions">WebAssembly JavaScript Interface: 5.9 Exceptions</see>
/// </remarks>
/// <param name="TraceStack">ExceptionOptions 字典中的 traceStack 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-exceptionoptions-tracestack">WebAssembly JavaScript Interface: 5.9 Exceptions</see></param>
[Shape]
public class ExceptionOptions(
    bool TraceStack = false)
{
    [Wire("traceStack")]
    public bool TraceStack { get; init; } = TraceStack;
}

/// <summary>
/// WebIDL dictionary GlobalDescriptor。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-globaldescriptor">WebAssembly JavaScript Interface: 5.5 Globals</see>
/// </remarks>
/// <param name="Value">GlobalDescriptor 字典中的 value 成员，WebIDL 类型为 ValueType。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-globaldescriptor-value">WebAssembly JavaScript Interface: 5.5 Globals</see></param>
/// <param name="Mutable">GlobalDescriptor 字典中的 mutable 成员，WebIDL 类型为 boolean。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;boolean&quot;,&#10;                  &quot;value&quot;: false&#10;                }。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-globaldescriptor-mutable">WebAssembly JavaScript Interface: 5.5 Globals</see></param>
[Shape]
public class GlobalDescriptor(
    ValueType Value,
    bool Mutable = false)
{
    [Wire("value")]
    public ValueType Value { get; init; } = Value;
    [Wire("mutable")]
    public bool Mutable { get; init; } = Mutable;
}

/// <summary>
/// WebIDL dictionary MemoryDescriptor。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-memorydescriptor">WebAssembly JavaScript Interface: 5.3 Memories</see>
/// </remarks>
/// <param name="Initial">MemoryDescriptor 字典中的 initial 成员，WebIDL 类型为 AddressValue。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memorydescriptor-initial">WebAssembly JavaScript Interface: 5.3 Memories</see></param>
/// <param name="Maximum">MemoryDescriptor 字典中的 maximum 成员，WebIDL 类型为 AddressValue。可省略。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memorydescriptor-maximum">WebAssembly JavaScript Interface: 5.3 Memories</see></param>
/// <param name="Address">MemoryDescriptor 字典中的 address 成员，WebIDL 类型为 AddressType。可省略。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-memorydescriptor-address">WebAssembly JavaScript Interface: 5.3 Memories</see></param>
[Shape]
public class MemoryDescriptor(
    AddressValue Initial,
    AddressValue? Maximum = default,
    AddressType? Address = default)
{
    [Wire("initial")]
    public AddressValue Initial { get; init; } = Initial;
    [Wire("maximum")]
    public AddressValue? Maximum { get; init; } = Maximum;
    [Wire("address")]
    public AddressType? Address { get; init; } = Address;
}

/// <summary>
/// WebIDL dictionary ModuleExportDescriptor。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-moduleexportdescriptor">WebAssembly JavaScript Interface: 5.1 Modules</see>
/// </remarks>
/// <param name="Name">ModuleExportDescriptor 字典中的 name 成员，WebIDL 类型为 USVString。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-moduleexportdescriptor-name">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
/// <param name="Kind">ModuleExportDescriptor 字典中的 kind 成员，WebIDL 类型为 ImportExportKind。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-moduleexportdescriptor-kind">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
[Shape]
public class ModuleExportDescriptor(
    string Name,
    ImportExportKind Kind)
{
    [Wire("name")]
    public string Name { get; init; } = Name;
    [Wire("kind")]
    public ImportExportKind Kind { get; init; } = Kind;
}

/// <summary>
/// WebIDL dictionary ModuleImportDescriptor。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-moduleimportdescriptor">WebAssembly JavaScript Interface: 5.1 Modules</see>
/// </remarks>
/// <param name="Module">ModuleImportDescriptor 字典中的 module 成员，WebIDL 类型为 USVString。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-moduleimportdescriptor-module">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
/// <param name="Name">ModuleImportDescriptor 字典中的 name 成员，WebIDL 类型为 USVString。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-moduleimportdescriptor-name">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
/// <param name="Kind">ModuleImportDescriptor 字典中的 kind 成员，WebIDL 类型为 ImportExportKind。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-moduleimportdescriptor-kind">WebAssembly JavaScript Interface: 5.1 Modules</see></param>
[Shape]
public class ModuleImportDescriptor(
    string Module,
    string Name,
    ImportExportKind Kind)
{
    [Wire("module")]
    public string Module { get; init; } = Module;
    [Wire("name")]
    public string Name { get; init; } = Name;
    [Wire("kind")]
    public ImportExportKind Kind { get; init; } = Kind;
}

/// <summary>
/// WebIDL dictionary TableDescriptor。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-tabledescriptor">WebAssembly JavaScript Interface: 5.4 Tables</see>
/// </remarks>
/// <param name="Element">TableDescriptor 字典中的 element 成员，WebIDL 类型为 TableKind。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tabledescriptor-element">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
/// <param name="Initial">TableDescriptor 字典中的 initial 成员，WebIDL 类型为 AddressValue。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tabledescriptor-initial">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
/// <param name="Maximum">TableDescriptor 字典中的 maximum 成员，WebIDL 类型为 AddressValue。可省略。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tabledescriptor-maximum">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
/// <param name="Address">TableDescriptor 字典中的 address 成员，WebIDL 类型为 AddressType。可省略。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tabledescriptor-address">WebAssembly JavaScript Interface: 5.4 Tables</see></param>
[Shape]
public class TableDescriptor(
    TableKind Element,
    AddressValue Initial,
    AddressValue? Maximum = default,
    AddressType? Address = default)
{
    [Wire("element")]
    public TableKind Element { get; init; } = Element;
    [Wire("initial")]
    public AddressValue Initial { get; init; } = Initial;
    [Wire("maximum")]
    public AddressValue? Maximum { get; init; } = Maximum;
    [Wire("address")]
    public AddressType? Address { get; init; } = Address;
}

/// <summary>
/// WebIDL dictionary TagType。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-tagtype">WebAssembly JavaScript Interface: 5.7.1 Tag types</see>
/// </remarks>
/// <param name="Parameters">TagType 字典中的 parameters 成员，WebIDL 类型为 sequence&lt;ValueType&gt;。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-tagtype-parameters">WebAssembly JavaScript Interface: 5.7.1 Tag types</see></param>
[Shape]
public class TagType(
    ValueType[] Parameters)
{
    [Wire("parameters")]
    public ValueType[] Parameters { get; init; } = Parameters;
}

/// <summary>
/// WebIDL dictionary WebAssemblyCompileOptions。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/spec/js-api/">WebAssembly JavaScript Interface: WebAssemblyCompileOptions</see>
/// </remarks>
/// <param name="ImportedStringConstants">WebAssemblyCompileOptions 字典中的 importedStringConstants 成员，WebIDL 类型为 USVString?。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;null&quot;&#10;                }。 <see href="https://webassembly.github.io/spec/js-api/">WebAssembly JavaScript Interface: WebAssemblyCompileOptions.importedStringConstants</see></param>
/// <param name="Builtins">WebAssemblyCompileOptions 字典中的 builtins 成员，WebIDL 类型为 sequence&lt;USVString&gt;。可省略。WebIDL 默认值：{&#10;                  &quot;type&quot;: &quot;sequence&quot;,&#10;                  &quot;value&quot;: []&#10;                }。 <see href="https://webassembly.github.io/spec/js-api/">WebAssembly JavaScript Interface: WebAssemblyCompileOptions.builtins</see></param>
[Shape]
public class WebAssemblyCompileOptions(
    string? ImportedStringConstants = null,
    string[]? Builtins = default)
{
    [Wire("importedStringConstants")]
    public string? ImportedStringConstants { get; init; } = ImportedStringConstants;
    [Wire("builtins")]
    public string[]? Builtins { get; init; } = Builtins;
}

/// <summary>
/// WebIDL dictionary WebAssemblyInstantiatedSource。定义于 WebAssembly JavaScript Interface。
/// </summary>
/// <remarks>
/// <see href="https://webassembly.github.io/content-security-policy/js-api/#dictdef-webassemblyinstantiatedsource">WebAssembly JavaScript Interface: 5 The WebAssembly Namespace</see>
/// </remarks>
/// <param name="Module">WebAssemblyInstantiatedSource 字典中的 module 成员，WebIDL 类型为 Module。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-webassemblyinstantiatedsource-module">WebAssembly JavaScript Interface: 5 The WebAssembly Namespace</see></param>
/// <param name="Instance">WebAssemblyInstantiatedSource 字典中的 instance 成员，WebIDL 类型为 Instance。必须提供该成员。 <see href="https://webassembly.github.io/content-security-policy/js-api/#dom-webassemblyinstantiatedsource-instance">WebAssembly JavaScript Interface: 5 The WebAssembly Namespace</see></param>
[Shape]
public class WebAssemblyInstantiatedSource(
    Module Module,
    Instance Instance)
{
    [Wire("module")]
    public Module Module { get; init; } = Module;
    [Wire("instance")]
    public Instance Instance { get; init; } = Instance;
}
