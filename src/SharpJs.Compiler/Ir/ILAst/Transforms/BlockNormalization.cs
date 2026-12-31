using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    /// <summary>把同一栈值的两次顺序写入恢复为链式赋值，保留一次右值求值和原写入次序。</summary>
    /// <remarks>两端必须同为无别名的 int32 参数，否则内层写入的转换可能改变外层接收的值。</remarks>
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
                !TypeShapeInfo.IsPrimitive(function.Method.Parameters[a.Index].Type, PrimitiveTypeCode.Int32) ||
                !TypeShapeInfo.IsPrimitive(function.Method.Parameters[b.Index].Type, PrimitiveTypeCode.Int32)) continue;
            inner.Children[0] = producer.Value;
            outer.Children[0] = new AssignmentResult(inner);
            stores.RemoveRange(i, 2);
            shared.StoreCount = shared.LoadCount = 0;
            function.Rewrites++;
        }
    }

    /// <summary>自底向上折叠已证明的 Concat，保留 .NET 将 null 当成空串的行为。</summary>
    private static void FoldStrings(StructuredMethodIr function, ILInstruction consumer)
    {
        for (int i = 0; i < consumer.Children.Length; i++)
        {
            var value = consumer.Children[i];
            FoldStrings(function, value);
            if (value is not Instruction { Operation: BoundCall { Target: IrBoundCallTarget bound } } ||
                !function.Bindings!.For(bound.Binding).Concatenation ||
                !value.Children.All(c => c is Instruction { Operation: BoundLoadConst { Value: string or null } })) continue;
            consumer.Children[i] = new Instruction(new BoundLoadConst(StackType.Object,
                string.Concat(value.Children.Cast<Instruction>().Select(c => (string?)((BoundLoadConst)c.Operation).Value))),
                StackType.Object, [], value.Origin);
            function.Rewrites++;
        }
    }

    /// <summary>在存储身份、复制要求和数值转换都能保留时，将间接写入还原为局部赋值。</summary>
    private static StLoc? DirectStore(StructuredMethodIr function, StLoc store)
    {
        if (store is not { Variable: null, Value: Instruction
            { Children: [Instruction { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } reference }, ..] } write })
            return null;
        var variable = function.Locals[target.Index];
        var local = function.Method.Locals[target.Index];
        if (local.IsByRef) return null;
        if (write.Operation is BoundInitObj { IsRefCell: true } init && reference.NeedsClone &&
            local.StructInitTypeKey == init.TypeKey)
            return new StLoc(variable, new Instruction(init with { IsRefCell = false }, StackType.ValueType, [], write.Origin), store.Origin);
        if (write.Operation is BoundStoreIndirect { NeedsClone: true } && reference.NeedsClone &&
            write.Children[1].ResultType == StackType.ValueType)
            return new StLoc(variable, new CopyValue(write.Children[1], StackType.ValueType, write.Origin), store.Origin);
        // 可空值允许有值与 null 互换，引用单元捕获的是变量。可变载荷仍按值复制。
        if (write.Operation is BoundStoreIndirect { Marshal.Kind: ValueKind.Object } nullable &&
            reference.NeedsClone == nullable.NeedsClone && Metadata.NullableTypeInfo.IsNullable(local.Type))
        {
            var value = write.Children[1];
            if (nullable.NeedsClone && value is not Instruction { Operation: BoundLoadConst { Value: null } })
                value = new CopyValue(value, StackType.Object, write.Origin);
            return new StLoc(variable, value, store.Origin);
        }
        if (variable.AddressCount != 1 || write.Operation is not BoundStoreIndirect { NeedsClone: false } indirect || reference.NeedsClone ||
            indirect.Marshal.Kind != reference.Marshal.Kind || write.Children[1].ResultType != variable.StackType)
            return null;
        var rhs = write.Children[1];
        // 移除引用单元也会移除其写入时的截断。显式保留 i4 位模式，防止 JS 数值越过 32 位边界。
        if (variable.StackType == StackType.Int32 && reference.Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32)
        {
            if (rhs is Instruction { Operation: BoundLoadConst { Value: int } })
                return new StLoc(variable, rhs, store.Origin);
            rhs = new Instruction(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32),
                StackType.Int32, [rhs], rhs.Origin);
        }
        else if (variable.StackType != StackType.Object) return null;
        return new StLoc(variable, rhs, store.Origin);
    }

    /// <summary>条件表达式与实参重排会把构造目标的地址、构造值和写回拆到三个语句中。
    /// 结构恢复后重新检查局部地址，复用直接写入的复制与截断规则。</summary>
    private sealed class RecoveredStores(StructuredMethodIr function) : LexicalFlowVisitor
    {
        internal bool Run()
        {
            if (!function.Locals.Any(v => v.AddressCount != 0)) return false;
            int before = function.Rewrites;
            Visit(function.Body, Root);
            return before != function.Rewrites;
        }

        protected override void Read(ILInstruction instruction, Scope scope) { }

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            for (int i = stores.Count - 1; i >= 0; i--)
            {
                if (stores[i] is not { Variable: null, Value: Instruction { Operation: BoundStoreIndirect,
                    Children: [var address, var value] } write } store) continue;
                int definition = -1;
                if (address is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.StackSlot,
                    IsSingleDefinition: true, LoadCount: 1, Definitions: [{ Value: Instruction
                        { Operation: BoundMakeRef { Target: IrLocalReferenceTarget } } cell } source] } })
                {
                    // 仅捕获槽本身，不提前读取内容。字段、数组元素与 ref 局部的地址都可能执行检查或改变目标。
                    definition = stores.IndexOf(source, 0, i);
                    if (definition < 0) continue;
                    store = new StLoc(null, new Instruction(write.Operation, write.ResultType, [cell, value], write.Origin), store.Origin);
                }
                if (DirectStore(function, store) is not { } direct) continue;
                stores[i] = direct;
                function.Rewrites++;
                if (definition >= 0)
                {
                    stores.RemoveAt(definition);
                    i--;
                }
                if (i > 0 && stores[i - 1] is { Variable: { Kind: VariableKind.StackSlot,
                        IsSingleDefinition: true, LoadCount: 1 } slot, Value: not AssignmentResult } previous &&
                    value is LdLoc load && load.Variable == slot && ILInlining.TryInline(direct, slot, previous.Value))
                    stores.RemoveAt(--i);
            }
        }
    }
}
