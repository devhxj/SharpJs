#nullable enable
using System;

namespace SharpJs.BCL.Contracts;

/// <summary>
/// Whitelist mapping strategy declared on binding types and members, aligned with Jazor's <c>Op</c>.
/// </summary>
internal enum Op
{
    /// <summary>排除该成员对应的改写，保留原有的托管实现或必要适配。</summary>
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

/// <summary>源码预检的可见范围。编译器始终只检查从入口可达的调用。</summary>
internal enum RejectScope { All, Module }

/// <summary>从完成值或任务源的闭合结果签名派生出站转换。仅供生成器识别自举实现的末尾形参。</summary>
/// <remarks>JS 交付值与托管值相同时省略回调。异步完成操作保留原始托管结果供等待器读取。</remarks>
internal delegate object? BoundaryProjection(object? value);

/// <summary>按闭合返回类型验证的无参构造回调。无公开构造器的引用类型传 null，由适配器决定异常语义。</summary>
internal delegate object? ResultFactory();

/// <summary>格式化入口的擦除形参。生成器记录此形参，验证器按闭合签名先装箱，引用原样传递。</summary>
/// <remarks>它只在自举声明中区分格式化观察与普通的 object 载体。实现按对象协议读取，不能测试该接口的运行时身份。</remarks>
internal interface IFormattedValue;

/// <summary>标记只按闭合委托签名调用的自举形参。允许判空、延迟调用和多次调用。</summary>
/// <remarks>实现不得向调用方返回该委托、比较其身份、访问目标或读取调用列表。
/// 验证器先核对开放签名中的委托位置，作为普通泛型数据传入的委托仍保留完整身份。</remarks>
internal interface IInvocationCallback;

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

    /// <summary>将操作绑定到自举方法、带 Snippet 的 extern 或需要调用点语义的成员。
    /// 纯 CIL 操作省略成员签名，Inline 直接使用 extern 上的表达式。</summary>
    public JazorAttribute(Op op, RuntimeOp operation, string? member = null)
    {
        Op = op;
        Operation = operation;
        Member = member;
    }

    public Op Op { get; }
    public RuntimeOp? Operation { get; }
    public string? Member { get; }
    public string? Value { get; }
    public string? ModulePath { get; }

    /// <summary>仅用于类型声明，描述原样通过 JS 边界的自举值。</summary>
    public ValueCarrier Carrier { get; set; }

    /// <summary>保真说明。使用 <see cref="Op.Reject"/> 时必须说明禁用原因。</summary>
    public string? Note { get; set; }

    /// <summary>仅用于 Reject。允许同一程序集中的纯 .NET 代码使用同步等待等依赖执行环境的 API。</summary>
    public RejectScope RejectScope { get; set; }

    /// <summary>可选的目标程序集简单名。按类型转发后的声明映像匹配，未限定时仍须核实框架身份。</summary>
    public string? TargetAssembly { get; set; }

    /// <summary>根据实际调用点的返回类型或首个数组实参生成上下文。</summary>
    public ImportContext Context { get; set; }

    /// <summary>工厂实际创建的核心库类型。普通工厂使用返回类型实参，
    /// Sequence 视图工厂使用所属类型的完整实参，并验证结果实现声明的序列接口。</summary>
    public Type? FactoryType { get; set; }

    /// <summary>输出默认值对应的类型变量。实现必须以 out 接收相应实参。</summary>
    public string? OutDefault { get; set; }

    /// <summary>签名中比较对象的类型变量。默认比较与用户比较器共享这一处类型来源。</summary>
    public string? ComparisonType { get; set; }

    /// <summary>本次调用执行的比较。只保存比较器的工厂不指定运算。</summary>
    public ComparisonUse Compare { get; set; }

    /// <summary>需要解析的唯一 IEqualityComparer&lt;T&gt; 形参及其槽位。</summary>
    public ComparerUse Comparer { get; set; }

    /// <summary>Differential case ID proving CoreCLR-vs-JS behavior (GOAL §8).</summary>
    public string? DifferentialCase { get; set; }

    /// <summary>Inline 单独登记托管调用的等价变换，Import 可附加同类候选。须有差分证据和 ILAst 行为证明。</summary>
    public ScalarRewrite Optimize { get; set; }

    /// <summary>目标由编译器合成在调用方程序集内，要求目标类型具有 CompilerGeneratedAttribute。</summary>
    public bool CompilerGenerated { get; set; }

    /// <summary>Compile 入口在接收者解析后直接读取 CIL 栈操作数，保留托管地址和运行时句柄的表示。</summary>
    public bool RawStack { get; set; }

    /// <summary>以元数据全名指定默认值工厂。开放泛型构造器按类型参数顺序接收各项默认值。</summary>
    public string? DefaultValueFor { get; set; }
}
