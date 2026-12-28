#nullable enable
using System;

namespace SharpJs.Bindings;

/// <summary>
/// Whitelist mapping strategy declared on binding types and members, aligned with Jazor's <c>Op</c>.
/// </summary>
internal enum Op
{
    /// <summary>跳过该成员的可选替换，保留原有的托管实现或必要适配。</summary>
    Discard = 0,
    /// <summary>声明使用宿主表示的类型。具体成员仍须单独解析。</summary>
    Allowed = 1,
    /// <summary>Maps a type to a native JS host name (e.g. <c>Array</c>, <c>Map</c>, <c>Math</c>) or remaps a member name.</summary>
    Alias = 2,
    /// <summary>按声明类的模块路径导入自举 C# 方法。显式 value 指定导出名，否则使用声明方法名。</summary>
    Import = 3,
    /// <summary>Expands a single-expression template (<c>__arg1</c>, <c>__arg2</c>, ...).</summary>
    Inline = 4,
    /// <summary>仅当投影、别名、单表达式和自举导入都无法表达调用点语义时使用。必须指定成员。</summary>
    Compile = 5,
    /// <summary>独立禁用该成员。必须填写 Note，可达调用产生 SJS0009。</summary>
    Reject = 6,
}

/// <summary>
/// Declares a SharpJs whitelist rule on a binding type, static method or assembly,
/// following Jazor's <c>[Jazor(Op.*)]</c> convention.
/// </summary>
[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct |
    AttributeTargets.Method,
    AllowMultiple = true,
    Inherited = false)]
internal sealed class JazorAttribute : Attribute
{
    /// <summary>Explicit form specifying the mapping <paramref name="op"/>, canonical CIL <paramref name="member"/>, and optional target or module path.</summary>
    public JazorAttribute(Op op, string member, string? value = null, string? modulePath = null)
    {
        Op = op;
        Member = member;
        Value = value;
        ModulePath = modulePath;
    }

    /// <summary>导入自举实现或指定编译器介入的成员。只有纯 CIL 操作的 Import 可以省略成员。</summary>
    public JazorAttribute(Op op, Runtime.RuntimeOp operation, string? member = null)
    {
        Op = op;
        Operation = operation;
        Member = member;
    }

    public Op Op { get; }
    public Runtime.RuntimeOp? Operation { get; }
    public string? Member { get; }
    public string? Value { get; }
    public string? ModulePath { get; }

    /// <summary>保真说明。使用 <see cref="Op.Reject"/> 时必须说明禁用原因。</summary>
    public string? Note { get; set; }

    /// <summary>可选的目标程序集简单名。按类型转发后的声明映像匹配，未限定时仍须核实框架身份。</summary>
    public string? TargetAssembly { get; set; }

    /// <summary>序列工厂请求闭合结果类型和可赋值的元素类型。仅用于 Import。</summary>
    /// <remarks>实现末尾接收两个 string。元素标记以 | 分隔，首项为实际元素类型，后续项仅用于引用协变。</remarks>
    public bool PassSequenceType { get; set; }

    /// <summary>普通 Import 在末尾接收返回类型的默认值和复制标志，供擦除类型的自举实现使用。</summary>
    /// <remarks>参数依次为 object 和 int。标志为 1 时，将该类型的值传给回调前需要复制。</remarks>
    public bool PassResultDefault { get; set; }

    /// <summary>请求一个输出类型变量的默认值。实现的对应参数为 out，在可选的比较类型标记前接收一个 object。</summary>
    public string? PassOutDefault { get; set; }

    /// <summary>以签名中的类型变量指定默认相等比较的声明类型。实现末尾接收闭合类型标记。</summary>
    public string? PassEqualityType { get; set; }

    /// <summary>以签名中的类型变量指定还需计算散列的键。与 <see cref="PassEqualityType"/> 互斥。</summary>
    public string? PassKeyType { get; set; }

    /// <summary>入口可能委托给引用数组的 ICollection&lt;T&gt; 查找，需保留元素的 Equals(object) 重写。</summary>
    public bool ReferenceArrayEquality { get; set; }

    /// <summary>Differential case ID proving CoreCLR-vs-JS behavior (GOAL §8).</summary>
    public string? DifferentialCase { get; set; }

    /// <summary>Inline 单独登记托管调用的可选表达式，Import 可为自举调用附加表达式。须有差分证据且通过方法体等价检查。</summary>
    public string? Optimize { get; set; }

    /// <summary>目标由编译器合成在调用方程序集内，要求目标类型具有 CompilerGeneratedAttribute。</summary>
    public bool CompilerGenerated { get; set; }

    /// <summary>Compile 入口在接收者解析后直接读取 CIL 栈操作数，保留托管地址和运行时句柄的表示。</summary>
    public bool RawStack { get; set; }

    /// <summary>Type whose CIL <c>initobj</c> uses this parameterless factory.</summary>
    public string? DefaultValueFor { get; set; }
}
