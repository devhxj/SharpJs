namespace SharpJs.Runtime;

/// <summary>为自举运行时的公开静态方法声明编译器操作，可同时声明 BCL 绑定和默认值工厂。</summary>
/// <remarks>
/// RuntimeModuleCatalog 按操作解析导出方法，BindingDeclarations 按元数据读取签名和工厂。
/// 多个签名可以复用同一实现。同一操作只能指向一个方法，命名参数也属于元数据协议。
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
internal sealed class RuntimeIntrinsicAttribute(RuntimeOp operation) : Attribute
{
    /// <summary>与编译器共享的操作标识，按构造函数实参解码。</summary>
    public RuntimeOp Operation { get; } = operation;
    /// <summary>可选的规范 CIL 成员签名，缺省时不为此声明生成成员绑定。</summary>
    public string? Binds { get; set; }
    /// <summary>编译器已有的 CIL 调用规则对应的完整签名。显式绑定和拒绝始终优先。</summary>
    /// <remarks>
    /// 由生成器写入验证阶段的操作索引。类型和方法形参保留为 !0、!!0 等元数据占位符，
    /// 声明类型保留泛型元数。仅适用于框架成员，不能作为用户绑定截断可达性。
    /// 映射值类型构造器的工厂须返回独立的新值，调用者可直接将它存入目标地址。
    /// </remarks>
    public string? CilCall { get; set; }
    /// <summary>直接消费求值栈的操作数。在方法分派后选择，保留句柄、地址和原始返回槽。</summary>
    public bool RawStack { get; set; }
    /// <summary>将核心库中同名且完全符合此泛型模板的非泛型重载也加入生成表。</summary>
    public bool IncludeSpecializations { get; set; }
    /// <summary>缺省实参的连续区间。仅允许 null、布尔和 Int32 常量，不会重复求值原有实参。</summary>
    public object?[]? Defaults { get; set; }
    /// <summary>缺省区间在实现签名中的起点，包含接收者，从零计数。省略时追加到末尾。</summary>
    public int InsertAt { get; set; }
    /// <summary>向实现追加闭合返回类型的默认值和复制标志，供接收谓词的查找操作使用。</summary>
    public bool PassResultPolicy { get; set; }
    /// <summary>从无参工厂读取的只读静态值，使用“字段类型 声明类型::名称”签名。</summary>
    public string? CilField { get; set; }
    /// <summary>由此方法创建默认值的类型元数据名，泛型定义保留元数。</summary>
    public string? DefaultValueFor { get; set; }
    /// <summary>-1 表示无参工厂，否则将指定泛型实参的默认值作为唯一参数传入，下标从零开始。</summary>
    public int DefaultArgumentIndex { get; set; } = -1;
    /// <summary>验证该签名的差分用例标识，随绑定声明传递给验证工具。</summary>
    public string? DifferentialCase { get; set; }
}
