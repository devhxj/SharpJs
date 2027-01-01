namespace SharpJs.BCL.Contracts;

/// <summary>白名单声明的标量等价变换。操作数使用已经验证的 CIL 表示，声明不能改变基础绑定。</summary>
/// <remarks>候选按具体重载登记。只有方法体或比较器协议证明同一运算时才可在 ILAst 上替换调用。</remarks>
internal enum ScalarRewrite
{
    None,
    SelectGreater,
    SelectLesser,
    IsNaN,
    IsPositiveInfinity,
    IsNegativeInfinity,
    Equal,
    HashInt32,
    StringEquality,
    Concatenate,
    StringLength,
    /// <summary>静态可解析的整数格式，复用插值孔的位宽与补零语义。</summary>
    IntegerText,
    /// <summary>直接消费的默认整数排序。窄整数返回差值，其余整数返回符号。</summary>
    IntegerOrder,
    /// <summary>接收者非空且下标在范围内时直接读 UTF-16 码元。</summary>
    StringCharacter,
    /// <summary>已证明起点与可选长度均有效的 UTF-16 区间。</summary>
    StringSlice,
    StringNullOrEmpty,
    StringInequality,
    /// <summary>将已验证的单精度向量方法体分解为各分量的运算，保留托管结构体边界。</summary>
    VectorComponents
}

/// <summary>自举字符串原语的完整表达式。声明和验证图使用同一份定义，保留空值与整数转换。</summary>
internal static class StringExpressions
{
    internal const string Length = "((__arg1).length | 0)";
    internal const string Character = "((__arg1).charCodeAt((__arg2) | 0) | 0)";
    internal const string Slice = "(__arg1).slice((__arg2) | 0, ((__arg2) | 0) + ((__arg3) | 0))";
    internal const string Equal = "((__arg1 ?? null) === (__arg2 ?? null))";
    internal const string Concat = "((__arg1 ?? \"\") + (__arg2 ?? \"\"))";
    // nint/nuint 的有符号 number 栈槽在正上界会舍入到 2^63。只在还原整数文本和位模式时夹到上界。
    internal const string NativeBits = "__arg1 === 2 ** 63 ? 9223372036854775807n : BigInt(__arg1)";
}
