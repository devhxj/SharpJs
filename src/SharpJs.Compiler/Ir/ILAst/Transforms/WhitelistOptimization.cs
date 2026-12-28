using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在通用变换之后，对实际存活的托管调用和自举调用核实可选替换。</summary>
/// <remarks>
/// 验证图证明方法的行为，声明只提供候选表达式。必须同时核实实际声明映像、闭合签名、
/// 运算方向和操作数表示。失败不登记任何发射依赖，也不改变原树。
/// </remarks>
internal sealed class WhitelistOptimization(OptimizationIndex? rules = null)
{
    private readonly Dictionary<(OptimizationCandidate, int), InlineTemplate?> templates = [];
    private readonly HashSet<(string Owner, string Method)> rewrittenMethods = [];
    internal IReadOnlySet<(string Owner, string Method)> RewrittenMethods => rewrittenMethods;

    internal void Run(StructuredMethodIr function, bool isExport)
    {
        if (function.Bindings is not { HasCandidates: true }) return;
        var before = function.Rewrites;
        new Visitor(this, function, isExport).Run();
        if (function.Rewrites != before) function.Complete(nameof(WhitelistOptimization));
    }

    private InlineTemplate? Template(SignatureScope scope, string signature, int arity, BindingEntry? implementation = null)
    {
        // 首次遇到有方法体证明的调用才加载索引。托管调用直接使用真实定义，不能回查适配或 Fallback。
        var candidate = (rules ?? OptimizationIndex.BuiltIns).Find(scope, signature);
        if (candidate == null) return null;
        if (implementation?.SelfHosted is { } source &&
            (candidate.Signature != implementation.FullSignature || candidate.MethodToken != source.Token ||
             candidate.ProducerId != BindingDeclarations.ModuleVersionId(source.Assembly))) return null;

        if (!templates.TryGetValue((candidate, arity), out var template))
        {
            template = InlineTemplate.TryParse(candidate.Expression, arity, out var parsed, out _) ? parsed : null;
            templates.Add((candidate, arity), template);
        }
        return template;
    }

    private sealed class Visitor(WhitelistOptimization index, StructuredMethodIr function, bool isExport) : LexicalFlowVisitor
    {
        internal void Run() => Visit(function.Body, Root);

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region)
            {
                Visit(region.Body, scope);
                return;
            }
            foreach (var child in instruction.Children) Read(child, scope);
            if (instruction is not Instruction { Operation: BoundCall
                { DispatchSlot: null, SlotArity: 0, CloneReturn: false } call } node) return;

            var facts = function.Bindings!;
            Comparison? selection;
            FloatingPredicate? predicate = null;
            InlineTemplate? template;
            string signature;
            switch (call.Target)
            {
                case IrBoundCallTarget { Binding: { Kind: BindingKind.Import, SelfHosted: not null } } bound:
                    selection = facts.For(bound.Binding).IntegerSelection;
                    if (selection == null) return;
                    signature = bound.Signature;
                    template = index.Template(bound.DeclaringScope, signature, call.Arity, bound.Binding);
                    break;
                case IrInternalStaticCallTarget { Signature: { } key } target:
                    var proof = facts.Managed(target);
                    if (proof.IntegerSelection == null && proof.Predicate == null) return;
                    selection = proof.IntegerSelection;
                    predicate = proof.Predicate;
                    signature = key;
                    template = index.Template(target.DeclaringScope, key, call.Arity);
                    break;
                default:
                    return;
            }
            if (template == null) return;
            if (selection is { } comparison)
            {
                if (node.Children is not [var left, var right] || node.ResultType != comparison.OperandType ||
                    !Stable(left, comparison.OperandType) || !Stable(right, comparison.OperandType) ||
                    !template.MatchesIntegerSelection(comparison.Kind == IrCmpKind.Ge)) return;
            }
            else
            {
                // 三种一元模板都只读取实参一次。不得使用可重新求值的 x !== x 模板。
                if (node.Children is not [{ ResultType: StackType.Float64 }] || node.ResultType != StackType.Int32 ||
                    !(predicate switch
                    {
                        FloatingPredicate.IsNaN => template.IsNumberNaN,
                        FloatingPredicate.PositiveInfinity => template.MatchesInfinity(false),
                        FloatingPredicate.NegativeInfinity => template.MatchesInfinity(true),
                        _ => false
                    })) return;
            }
            node.InlineCall(template);
            if (call.Target is IrInternalStaticCallTarget managed)
                index.rewrittenMethods.Add((managed.TypeJsName, managed.MethodJsName));
            function.Rewrites++;
            function.Decisions.Add($"ILAst whitelist: {signature}");
        }

        // 比较和结果会重复读取实参。只接受已规范化的稳定值，有副作用时保留原调用。
        private bool Stable(ILInstruction value, StackType type)
        {
            if (value.ResultType != type) return false;
            if (value is Instruction { Operation: BoundLoadConst { Value: int or long } }) return true;
            if (!isExport || value is not LdLoc { IsAddress: false,
                Variable: { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0 } variable }) return false;
            return (type, function.Method.Parameters[variable.Index].Marshal.Kind) is
                (StackType.Int32, Emit.ValueKind.Int32) or (StackType.Int64, Emit.ValueKind.Int64);
        }
    }
}
