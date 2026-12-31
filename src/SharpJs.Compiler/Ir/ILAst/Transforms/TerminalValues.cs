namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在直接返回的基本块中拆分标量的连续写入，让每次读取指向求值时的版本。</summary>
/// <remarks>命名实参可以先读取旧值，再按形参顺序传递新值和旧值。只改写变量身份，
/// 计算是否可移动或删除仍交给 ILInlining 判断。取址、捕获、嵌套写入和异常清理
/// 都可能在返回表达式之外观察到写入，这些存储必须保持原样。</remarks>
internal static class TerminalValues
{
    internal static bool Run(StructuredMethodIr function)
    {
        if (!function.Method.ExceptionRegions.IsEmpty || function.Suspension != null) return false;
        bool changed = false;
        foreach (var block in function.Blocks)
        {
            if (block.Exit.End is not MethodReturn || block.Statements.Count == 0) continue;
            Dictionary<ILVariable, ILVariable>? values = null;
            foreach (var store in block.Statements)
            {
                if (store.Variable is not { AddressCount: 0, StackType: StackType.Int32 or StackType.Int64
                    or StackType.Float64 or StackType.Object } variable) continue;
                if (values?.ContainsKey(variable) == true) continue;
                if (variable.Kind == VariableKind.Parameter && variable.StackType != StackType.Object &&
                        !function.Method.Parameters[variable.Index].IsByRef ||
                    variable.Kind == VariableKind.Local && variable.StoreCount > 1 &&
                    variable.Index != function.CapturedLocal && !function.Method.Locals[variable.Index].IsByRef &&
                    // 引用槽的连续自更新可能是任意用户调用。保留命名的累加器，避免生成深嵌套调用链。
                    (variable.StackType != StackType.Object || variable.StoreCount == 2 ||
                        !variable.Definitions!.Any(write => Updates(write.Value, variable))))
                    (values ??= [])[variable] = variable;
            }
            if (values == null || HasNestedWrite(block.Exit) ||
                block.Statements.Any(s => HasNestedWrite(s.Value) ||
                    s.Variable is { } v && values.ContainsKey(v) && v.StackType != s.Value.ResultType)) continue;

            // 只查一次表。旧值的快照即使指向原参数，也不能跟随该参数后续的新版本。
            var written = values.Keys.ToHashSet();
            foreach (var store in block.Statements)
            {
                Substitute(store, values);
                if (store.Variable is not { } target) continue;
                if (written.Contains(target))
                {
                    var next = new ILVariable(VariableKind.StackSlot, target.StackType)
                        { SnapshotReason = "successive scalar assignments" };
                    function.Temporaries.Add(next);
                    store.Variable = next;
                    values[target] = next;
                    function.Rewrites++;
                }
                if (target.StackType is StackType.Int32 or StackType.Int64 or StackType.Float64 &&
                    store.Value is LdLoc { IsAddress: false, Variable: var source } &&
                    target.StackType == source.StackType &&
                    (written.Contains(target) || target is { Kind: VariableKind.StackSlot, IsSingleDefinition: true }) &&
                    (written.Contains(source) || source.Kind == VariableKind.StackSlot && source.StoreCount <= 1 && source.AddressCount == 0 ||
                        source is { Kind: VariableKind.Parameter, StoreCount: 0, AddressCount: 0 }))
                    values[target] = source;
            }
            Substitute(block.Exit, values);
            changed = true;
        }
        return changed;
    }

    // 复合赋值在求右值前会先把旧值放进一个栈临时量。这里检查定义，不能只看直接读点。
    private static bool Updates(ILInstruction value, ILVariable variable)
    {
        if (value is LdLoc load)
            return load.Variable == variable || load.Variable is
                { Kind: VariableKind.StackSlot, IsSingleDefinition: true, Definitions: [{ Value: LdLoc old }] } &&
                old.Variable == variable;
        foreach (var child in value.Children)
            if (Updates(child, variable)) return true;
        return false;
    }

    private static bool HasNestedWrite(ILInstruction node) =>
        // ContainerValue 的内部词法树独立持有读写，无法仅替换 Children 就更新其中的版本。
        (node.DirectFlags & InstructionFlags.MayWriteLocals) != 0 ||
        node is ContainerValue or ExpressionFactoryValue or NullCoalescingStore ||
        node.Children.Any(HasNestedWrite);

    private static void Substitute(ILInstruction node, Dictionary<ILVariable, ILVariable> values)
    {
        for (int i = 0; i < node.Children.Length; i++)
        {
            var child = node.Children[i];
            if (child is LdLoc read && values.TryGetValue(read.Variable, out var current))
                node.Children[i] = new LdLoc(current, read.Origin);
            else Substitute(child, values);
        }
    }
}
