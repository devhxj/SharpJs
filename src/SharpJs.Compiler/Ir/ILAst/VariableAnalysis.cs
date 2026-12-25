using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Rebuild from active evaluation sites. Identity, never metadata index or
    // output spelling, distinguishes different definitions of the same slot.
    private static void Recount(StructuredMethodIr function)
    {
        function.Cancellation.ThrowIfCancellationRequested();
        foreach (var variable in function.Parameters) Clear(variable);
        foreach (var variable in function.Locals) Clear(variable);
        foreach (var variable in function.Merges) Clear(variable);
        foreach (var variable in function.Temporaries) Clear(variable);
        Walk(function, function.Body!, Count, recount: true);

        static void Clear(ILVariable variable)
        {
            variable.LoadCount = variable.StoreCount = variable.AddressCount = 0;
            variable.Definitions?.Clear();
        }

        void Count(ILInstruction node)
        {
            switch (node)
            {
                case ContainerValue region:
                    Walk(function, region.Body, Count, recount: true);
                    break;
                case LdLoc load:
                    load.Variable.LoadCount++;
                    if (load.IsAddress) load.Variable.AddressCount++;
                    break;
                case StLoc { Variable: { } variable } store:
                    variable.StoreCount++;
                    (variable.Definitions ??= []).Add(store);
                    break;
                case Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } }:
                    function.Locals[target.Index].AddressCount++;
                    break;
                case Instruction { Operation: BoundMakeRef { Target: IrNamedReferenceTarget named } }:
                    foreach (var parameter in function.Parameters)
                        if (parameter.Name == named.Name) parameter.AddressCount++;
                    break;
            }
            foreach (var child in node.Children) Count(child);
        }
    }

}
