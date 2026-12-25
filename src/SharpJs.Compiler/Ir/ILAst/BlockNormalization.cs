using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    private static void ChainAssignments(StructuredMethodIr function, ILBlock block)
    {
        var stores = block.Statements;
        for (int i = stores.Count - 3; i >= 0; i--)
        {
            if (stores[i] is not { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true,
                    StackType: StackType.Int32, LoadCount: 2 } shared } producer ||
                stores[i + 1] is not { Variable: { Kind: VariableKind.Parameter, AddressCount: 0 } a,
                    Value: LdLoc first } inner ||
                stores[i + 2] is not { Variable: { Kind: VariableKind.Parameter, AddressCount: 0 } b,
                    Value: LdLoc second } outer || a == b || first.Variable != shared || second.Variable != shared ||
                function.Method.Parameters[a.Index].Type.Display != "int32" ||
                function.Method.Parameters[b.Index].Type.Display != "int32") continue;
            inner.Children[0] = producer.Value;
            outer.Children[0] = new AssignmentResult(inner);
            stores.RemoveRange(i, 2);
            shared.StoreCount = shared.LoadCount = 0;
            function.Rewrites++;
        }
    }

    private static void FoldStrings(StructuredMethodIr function, ILInstruction consumer)
    {
        for (int i = 0; i < consumer.Children.Length; i++)
        {
            var value = consumer.Children[i];
            FoldStrings(function, value);
            if (value is not Instruction { Operation: BoundCall { Target: IrBoundCallTarget bound },
                Children: [Instruction { Operation: BoundLoadConst { Value: string or null } a },
                           Instruction { Operation: BoundLoadConst { Value: string or null } b }] } ||
                !ReferenceEquals(bound.Binding, function.Bindings!.Concatenation)) continue;
            consumer.Children[i] = new Instruction(new BoundLoadConst(StackType.Object,
                string.Concat((string?)a.Value, (string?)b.Value)), StackType.Object, [], value.Origin);
            function.Rewrites++;
        }
    }

    private static StLoc? DirectStore(StructuredMethodIr function, StLoc store)
    {
        if (store is not { Variable: null, Value: Instruction
            { Children: [Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } reference }, ..] } write })
            return null;
        var variable = function.Locals[target.Index];
        var local = function.Method.Locals[target.Index];
        if (local.IsByRef) return null;
        if (write.Operation is BoundInitObj { IsRefCell: true } init && reference.NeedsClone &&
            local.StructInitJsType == init.TypeJsName)
            return new StLoc(variable, new Instruction(init with { IsRefCell = false }, StackType.ValueType, [], write.Origin), store.Origin);
        // Setting a nullable local to null updates the very storage captured
        // by any outstanding reference. Keep counting all other addresses.
        if (write.Operation is BoundStoreIndirect { NeedsClone: false } && !reference.NeedsClone &&
            write.Children[1] is Instruction { Operation: BoundLoadConst { Value: null } } &&
            Metadata.NullableTypeInfo.IsNullable(local.Type))
            return new StLoc(variable, write.Children[1], store.Origin);
        if (variable.AddressCount != 1 || write.Operation is not BoundStoreIndirect { NeedsClone: false } indirect || reference.NeedsClone ||
            indirect.Marshal.Kind != reference.Marshal.Kind || write.Children[1].ResultType != variable.StackType)
            return null;
        var rhs = write.Children[1];
        if (variable.StackType == StackType.Int32 && reference.Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32)
            rhs = new Instruction(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32),
                StackType.Int32, [rhs], rhs.Origin);
        else if (variable.StackType != StackType.Object) return null;
        return new StLoc(variable, rhs, store.Origin);
    }

}
