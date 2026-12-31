using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>删除在第一次读取前已被所有后继路径覆盖的纯局部写入。</summary>
/// <remarks>从后向前记录必然覆盖的槽。分支取交集，读点终止证明。循环、标签、挂起和异常边
/// 都可能改变下一次观察的位置。保留这些区域中的写入，也不把外部覆盖事实带过它们。</remarks>
internal static class OverwrittenStores
{
    internal static bool Run(StructuredMethodIr function)
    {
        if (function.Suspension != null || !function.Method.ExceptionRegions.IsEmpty ||
            !function.Locals.Any(local => local is { AddressCount: 0, StoreCount: > 1 })) return false;
        int before = function.Rewrites;
        Visit(function.Body, []);
        return before != function.Rewrites;

        void Visit(Flow? flow, HashSet<ILVariable> overwritten)
        {
            switch (flow)
            {
                case null: break;
                case Sequence(var first, var next):
                    Visit(next, overwritten);
                    Visit(first, overwritten);
                    break;
                case Choice(var test, var yes, var no):
                    var alternative = new HashSet<ILVariable>(overwritten);
                    Visit(yes, overwritten);
                    Visit(no, alternative);
                    overwritten.IntersectWith(alternative);
                    Observe(test, overwritten);
                    break;
                case Operations(var block):
                    if (block.Exit.End is MethodReturn) overwritten.Clear();
                    var stores = block.Statements;
                    for (int i = stores.Count - 1; i >= 0; i--)
                    {
                        var store = stores[i];
                        if (store.Variable is { Kind: VariableKind.Local, AddressCount: 0, StoreCount: > 1 } slot &&
                            slot.Index != function.CapturedLocal && !function.Method.Locals[slot.Index].IsByRef &&
                            !overwritten.Add(slot) && SemanticHelper.IsPure(store.Value.Flags))
                        {
                            stores.RemoveAt(i);
                            function.Rewrites++;
                            continue;
                        }
                        Observe(store.Value, overwritten);
                    }
                    break;
                default:
                    overwritten.Clear();
                    break;
            }
        }
    }

    private static void Observe(ILInstruction expression, HashSet<ILVariable> overwritten)
    {
        if (overwritten.Count == 0) return;
        // 嵌入式语句和闭包可能在另一条路径或稍后读取变量。
        if (expression is ContainerValue or ExpressionFactoryValue)
        {
            overwritten.Clear();
            return;
        }
        if (expression is LdLoc read) overwritten.Remove(read.Variable);
        foreach (var child in expression.Children) Observe(child, overwritten);
    }
}
