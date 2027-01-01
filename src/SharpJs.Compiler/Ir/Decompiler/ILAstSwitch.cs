using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    // The string transform replaces executable calls. If their identity has
    // not been proved, the conservative profile keeps the original call tree.
    private ILInstruction Selector(IL.SwitchInstruction selection)
    {
        var text = selection.Value as IL.StringToInt;
        if (text != null)
        {
            visited.Add(nameof(IL.StringToInt));
            var facts = target.Bindings!;
            if (source.Recovery?.SwitchCalls is not { Count: > 0 } consumed)
                throw new Rejected(selection, "missing string switch calls");
            foreach (var call in consumed)
            {
                if (Site(call) is not [BoundCall { Target: IrBoundCallTarget binding }] ||
                    facts.For(binding.Binding) is { OrdinalEquality: false, StringCharacter: false, StringLength: false })
                    throw new Rejected(selection, "retain string comparisons with custom bindings");
            }
        }
        var value = expressions.Lazy(text?.Argument ?? selection.Value);
        if (text?.Map.Any(k => k.Key == null) == true)
            return new NullCoalescingValue(value, Constant(null, StackType.Object, null), value.Origin);
        return value;
    }

    /// <summary>把 ILSpy 的闭区间映射回 I4 栈。偏移比较还原后，有限范围可能横跨有符号边界。</summary>
    /// <remarks>LongSet 用整个 Int64 域表示比较的补集。无界的两端只能取交集，不能取低位后覆盖所有键。
    /// 有限的偏移范围按 32 位回绕，和逐个 case 标签的截断保持一致。</remarks>
    internal static IEnumerable<(long First, long Last)> SwitchRanges(StackType type, long first, long last)
    {
        if (type != StackType.Int32) { yield return (first, last); yield break; }
        if (unchecked((ulong)(last - first)) > uint.MaxValue)
        {
            first = Math.Max(first, int.MinValue);
            last = Math.Min(last, int.MaxValue);
            if (first <= last) yield return (first, last);
            yield break;
        }
        var start = unchecked((int)first);
        var end = unchecked((int)last);
        if (start <= end) yield return (start, end);
        else
        {
            yield return (start, int.MaxValue);
            yield return (int.MinValue, end);
        }
    }

    private sealed partial class Expressions
    {
        protected override ILInstruction VisitBlockContainer(IL.BlockContainer container, List<StLoc> prefix) =>
            new ContainerValue(owner.statements.ValueRegion(container), Representation(container.ResultType), owner.Origin(container));

        protected override ILInstruction VisitBlock(IL.Block block, List<StLoc> prefix)
        {
            if (block.Kind == IL.BlockKind.InterpolatedString && Interpolate(block, prefix) is { } text)
                return text;
            if (block.Kind is IL.BlockKind.ObjectInitializer or IL.BlockKind.CollectionInitializer or
                IL.BlockKind.ArrayInitializer or IL.BlockKind.WithInitializer or IL.BlockKind.CallWithNamedArgs)
            {
                if (block.Kind == IL.BlockKind.CallWithNamedArgs)
                {
                    if (block.FinalInstruction is not IL.CallInstruction ||
                        block.Instructions.Any(i => i is not IL.StLoc { Variable: { Kind: IL.VariableKind.NamedArgument,
                            StoreCount: 1, LoadCount: 1 } }))
                        throw new Rejected(block, "ambiguous named argument storage");
                }
                else if (block.Instructions.FirstOrDefault() is not IL.StLoc
                    { Variable: { Kind: IL.VariableKind.InitializerTarget, StoreCount: 1 } target } ||
                    !ReturnsInitializer(block.FinalInstruction, target))
                    throw new Rejected(block, "unverified initializer target");
                owner.target.Decisions.Add("ILSpy block: " + block.Kind);
                owner.target.Rewrites++;
            }
            foreach (var step in block.Instructions) owner.statements.Effect(step, prefix);
            if (block.FinalInstruction is IL.Nop) throw new Rejected(block, "missing block result");
            return Read(block.FinalInstruction, prefix);
        }

        // ILSpy 可把初始化后的隐式转换（如 T[] 到 ReadOnlySpan<T>）放进 final。
        // 这里只验证唯一来源，转换仍由 Read 按原调用点执行，不能直接返回底层数组。
        private static bool ReturnsInitializer(IL.ILInstruction value, IL.ILVariable target)
        {
            if (value is IL.Call { Arguments: [var operand] } call &&
                HighLevelStatements.Operator(call.Method) == ICSharpCode.Decompiler.CSharp.Syntax.OperatorType.Implicit)
                value = operand;
            return value is IL.LdLoc result && result.Variable == target;
        }

        protected override ILInstruction VisitStLoc(IL.StLoc store, List<StLoc> prefix)
        {
            var variable = owner.Variable(store.Variable);
            var value = Read(store.Value, prefix);
            var origin = owner.Origin(store);
            if (owner.NeedsStoreCopy(store))
                value = new CopyValue(value, variable.StackType, origin);
            // ILSpy may inline a store into a by-value call argument. The
            // expression result must remain independent of the stored struct.
            var assigned = new AssignmentResult(new StLoc(variable, value, origin));
            return value is CopyValue ? new CopyValue(assigned, variable.StackType, origin) : assigned;
        }

        protected override ILInstruction VisitSwitchInstruction(IL.SwitchInstruction selection, List<StLoc> prefix)
        {
            var value = owner.Selector(selection);
            var input = owner.Snapshot(value, prefix, "switch selector");
            var fallback = selection.GetDefaultSection();
            var result = Lazy(fallback.Body);
            foreach (var section in selection.Sections.Reverse())
            {
                owner.visited.Add(nameof(IL.SwitchSection));
                if (section == fallback) continue;
                var predicate = MatchSection(selection, section, input);
                if (predicate != null)
                {
                    result = new ConditionalValue(predicate, Lazy(section.Body), result);
                }
            }
            return result;
        }

        internal static Transfer? MatchSection(IL.SwitchInstruction sw, IL.SwitchSection section, LdLoc input)
        {
            var type = input.Variable.StackType;
            Transfer? match = null;
            void Add(Transfer check) => match = match == null ? check :
                Combine(match, check, false);
            Transfer Combine(Transfer left, Transfer right, bool and) =>
                new(new Predicate(true), [new LogicalTest(left, right, and, true)], input.Origin);
            Transfer Compare(IrCmpKind kind, object? key) =>
                new(new Comparison(type, kind),
                    [new LdLoc(input.Variable, input.Origin), Constant(key, type, input.Origin)], input.Origin);
            if (sw.Value is IL.StringToInt text)
            {
                foreach (var pair in text.Map)
                    if (section.Labels.Contains(pair.Value)) Add(Compare(IrCmpKind.Eq, pair.Key));
                return match;
            }
            object Key(long key) => type == StackType.Int32 ? (object)(int)key : key;
            foreach (var range in section.Labels.Intervals)
            foreach (var (start, last) in SwitchRanges(type, range.Start, range.InclusiveEnd))
            {
                Add(start == last ? Compare(IrCmpKind.Eq, Key(start)) :
                    Combine(Compare(IrCmpKind.Ge, Key(start)), Compare(IrCmpKind.Le, Key(last)), true));
            }
            return match;
        }
    }
}
