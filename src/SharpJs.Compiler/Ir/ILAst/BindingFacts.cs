using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

// Facts refer to the exact live binding row whose implementation was lowered.
// An export with a matching name, signature or fidelity note is insufficient.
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
