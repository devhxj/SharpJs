using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>记录已从自举实现验证的字符串操作，供字符串折叠和分支恢复使用。</summary>
/// <remarks>
/// 先核对程序集和方法句柄，再把证明附到当前绑定行。消费者按行身份匹配，
/// 否则用户替换同签名绑定后，旧实现的证明可能错误地消去一次调用。
/// </remarks>
internal sealed class BindingFacts
{
    public BindingEntry? OrdinalEquality { get; private set; }
    public BindingEntry? Concatenation { get; private set; }
    public BindingEntry? StringLength { get; private set; }
    public BindingEntry? StringCharacter { get; private set; }

    public void Observe(BindingEntry entry, IrMethod implementation)
    {
        if (entry.SelfHosted is not { } source || implementation.Assembly != source.Assembly ||
            implementation.MethodHandle != source.Handle) return;
        var facts = VerifiedMethodSemantics.Read(implementation).ReadBindingFacts();
        if (facts.OrdinalEquality &&
            entry.FullSignature == "bool System.String::op_Equality(string, string)") OrdinalEquality = entry;
        if (facts.Concatenation &&
            entry.FullSignature == "string System.String::Concat(string, string)") Concatenation = entry;
        if (facts.StringLength &&
            entry.FullSignature == "instance int32 System.String::get_Length()") StringLength = entry;
        if (facts.StringCharacter &&
            entry.FullSignature == "instance char System.String::get_Chars(int32)") StringCharacter = entry;
    }
}
