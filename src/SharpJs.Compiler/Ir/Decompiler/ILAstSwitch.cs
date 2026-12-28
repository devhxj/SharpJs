using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Bindings;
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
            // BindingEntry 以完整签名为键。这里只用声明类型筛出潜在冲突，
            // 允许折叠仍须逐项匹配验证过的绑定，避免吞掉自定义比较或字符访问。
            if (!facts.HasOrdinalEquality || Sites.Values.SelectMany(x => x).OfType<BoundCall>()
                .Any(c => c.Target is IrBoundCallTarget b &&
                    SignatureTemplate.TryParse(b.Binding.FullSignature, false, out var method) &&
                    method.DeclaringType.Base == typeof(string).FullName
                    && facts.For(b.Binding) is { OrdinalEquality: false, StringCharacter: false, StringLength: false }))
                throw new Rejected(selection, "retain string comparisons with custom bindings");
        }
        var value = expressions.Lazy(text?.Argument ?? selection.Value);
        if (text?.Map.Any(k => k.Key == null) == true)
            return new NullCoalescingValue(value, Constant(null, StackType.Object, null), value.Origin);
        return value;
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
                    block.FinalInstruction is not IL.LdLoc result || result.Variable != target)
                    throw new Rejected(block, "unverified initializer target");
                owner.target.Decisions.Add("ILSpy block: " + block.Kind);
                owner.target.Rewrites++;
            }
            foreach (var step in block.Instructions) owner.statements.Effect(step, prefix);
            if (block.FinalInstruction is IL.Nop) throw new Rejected(block, "missing block result");
            return Read(block.FinalInstruction, prefix);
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
            {
                var start = range.Start;
                var last = range.InclusiveEnd;
                if (type == StackType.Int32)
                {
                    start = Math.Max(start, int.MinValue);
                    last = Math.Min(last, int.MaxValue);
                }
                if (start > last) continue;
                Add(start == last ? Compare(IrCmpKind.Eq, Key(start)) :
                    Combine(Compare(IrCmpKind.Ge, Key(start)), Compare(IrCmpKind.Le, Key(last)), true));
            }
            return match;
        }
    }
}
