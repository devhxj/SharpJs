using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Only a compiler-owned local of the exact generated scalar-only type
    // can supply this proof. Never infer it from a JS helper's spelling.
    private static void ConsolidateCopies(StructuredMethodIr function)
    {
        foreach (var local in function.Locals)
        {
            // A fresh scalar value has no nested references to detach.
            // Consuming the constructor result immediately cannot expose a
            // second alias. A reference cell or a user copy still needs Clone.
            if (local is { AddressCount: 0, Definitions: [var fresh] } &&
                function.Method.Locals[local.Index] is { HasScalarClone: true, StructInitJsType: { } type } &&
                fresh.Value is CopyValue { Children: [Instruction { Operation: BoundNewObj
                    { IsValueType: true } created } value] } && created.TypeJsName == type)
            {
                fresh.Children[0] = value;
                function.Rewrites++;
                function.Decisions.Add("copy: fresh scalar constructor");
                continue;
            }
            if (local.Definitions == null || !function.Method.Locals[local.Index].HasScalarClone) continue;
            foreach (var store in local.Definitions)
            {
                if (store.Value is not CopyValue { Children: [CopyValue { Children: [LdLoc
                        { Variable: { Kind: VariableKind.Local } from }] } copy] }) continue;
                var source = function.Method.Locals[from.Index];
                if (!source.HasScalarClone || source.StructInitJsType != function.Method.Locals[local.Index].StructInitJsType ||
                    from.Definitions?.Any(d => d.Value is not Instruction { Operation: BoundInitObj }) == true ||
                    !OnlyFieldAddresses(function, from))
                {
                    function.Decisions.Add("copy: unproven storage identity");
                    continue;
                }
                // Each expression has its own isolation boundary. A later
                // overwrite of the destination cannot expose the inner copy.
                store.Children[0] = copy;
                function.Rewrites++;
            }
        }
    }

    private static bool OnlyFieldAddresses(StructuredMethodIr function, ILVariable variable)
    {
        if (variable.AddressCount == 0) return true;
        int fields = 0;
        Walk(function, function.Body!, Visit);
        return fields == variable.AddressCount;

        void Visit(ILInstruction node)
        {
            if (node is Instruction { Operation: BoundLoadField or BoundStoreField,
                Children: [LdLoc { IsAddress: true } address, ..] } && address.Variable == variable)
                fields++;
            if (node is Instruction { Operation: BoundLoadField or BoundStoreField, Children:
                [Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget local } }, ..] } &&
                function.Locals[local.Index] == variable) fields++;
            foreach (var child in node.Children) Visit(child);
        }
    }
}
