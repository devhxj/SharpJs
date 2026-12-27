namespace SharpJs.Runtime;

/// <summary>为自举运行时的公开静态方法声明编译器操作标识。</summary>
/// <remarks>
/// <c>RuntimeModuleCatalog</c> 按操作标识解析运行时导出方法。同一操作只能指向一个方法；
/// 面向 BCL 签名的编译期映射由 <c>[Jazor(Op.Compile, ...)]</c> 独立声明。
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
internal sealed class RuntimeIntrinsicAttribute(RuntimeOp operation) : Attribute
{
    /// <summary>与编译器共享的操作标识，按构造函数实参解码。</summary>
    public RuntimeOp Operation { get; } = operation;
}
