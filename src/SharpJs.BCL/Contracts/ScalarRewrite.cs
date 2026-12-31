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
    IntegerText
}

/// <summary>自举字符串原语的完整表达式。声明和验证图使用同一份定义，保留空值与整数转换。</summary>
internal static class StringExpressions
{
    internal const string Length = "((__arg1).length | 0)";
    internal const string Character = "((__arg1).charCodeAt((__arg2) | 0) | 0)";
    internal const string Equal = "((__arg1 ?? null) === (__arg2 ?? null))";
    internal const string Concat = "((__arg1 ?? \"\") + (__arg2 ?? \"\"))";
    // 与 NumericModule.SignedBits 共用边界约定。此处只在生成整数文本时解释宽整数。
    internal const string IntegerBits = "__arg1 === 2 ** 63 ? 9223372036854775807n : BigInt(__arg1)";
}
