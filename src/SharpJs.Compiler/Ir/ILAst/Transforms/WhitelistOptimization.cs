using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在通用变换之后，对实际存活的托管调用和自举调用核实可选替换。</summary>
/// <remarks>
/// 验证图证明方法的行为，声明只提供候选表达式。必须同时核实实际声明映像、闭合签名、
/// 运算方向和操作数表示。失败不登记任何发射依赖，也不改变原树。
/// </remarks>
internal sealed class WhitelistOptimization(OptimizationIndex? rules = null)
{
    private readonly Dictionary<(OptimizationCandidate, int, bool? ScalarHash), InlineTemplate?> templates = [];
    private readonly Dictionary<BindingEntry, bool> factories = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<(string Owner, string Method)> rewrittenMethods = [];
    internal IReadOnlySet<(string Owner, string Method)> RewrittenMethods => rewrittenMethods;

    internal void Run(StructuredMethodIr function, bool isExport)
    {
        if (function.Bindings == null) return;
        var before = function.Rewrites;
        new Visitor(this, function, isExport).Run();
        if (function.Rewrites != before) function.Complete(nameof(WhitelistOptimization));
    }

    private InlineTemplate? Template(SignatureScope scope, string signature, int arity,
        BindingEntry? implementation = null, bool? scalarHash = null)
    {
        // 首次遇到有方法体证明的调用才加载索引。托管调用直接使用真实定义，不回查基础适配。
        var candidate = (rules ?? OptimizationIndex.BuiltIns).Find(scope, signature);
        if (candidate == null) return null;
        if (implementation?.SelfHosted is { } source &&
            (candidate.Signature != implementation.FullSignature || candidate.MethodToken != source.Token ||
             candidate.ProducerId != BindingDeclarations.ModuleVersionId(source.Assembly))) return null;

        if (!templates.TryGetValue((candidate, arity, scalarHash), out var template))
        {
            template = InlineTemplate.TryParse(candidate.Expression, arity, out var parsed, out _) ? parsed : null;
            if (scalarHash is { } hash) template = template?.ScalarComparison(hash);
            templates.Add((candidate, arity, scalarHash), template);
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
                    if (bound.Binding.ExtraArguments is ImportArguments.Hash or ImportArguments.Equality)
                    {
                        TryScalarComparison(node, bound);
                        return;
                    }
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

        /// <summary>只消去在同一表达式内创建并立即消费的默认比较器。读取实例身份仍走原工厂。</summary>
        private void TryScalarComparison(Instruction node, IrBoundCallTarget target)
        {
            if (node.ResultType != StackType.Int32 || target.Binding.SelfHosted?.IsBuiltIn != true ||
                node.Children is not [Instruction
                {
                    Operation: BoundCall { DispatchSlot: null, SlotArity: 0, SpreadLast: false, CloneReturn: false,
                        Target: IrBoundCallTarget { Binding: { ExtraArguments: ImportArguments.ResultType,
                            SelfHosted.IsBuiltIn: true }, DefaultComparison: var code } factory },
                    Children: [Instruction { Operation: BoundLoadConst { Value: string } },
                        Instruction { Operation: BoundLoadConst { Value: string payload } }]
                }, .., Instruction { Operation: BoundLoadConst { Value: string tag } }] || tag != payload)
                return;

            // 默认实例的内置工厂只有缓存填充，没有可观察的初始化。其余工厂或用户接收者均不得消去。
            // 排除项也约束被折叠的工厂。布尔值可能是 i4，浮点 NaN 自反，字符散列包含两个半字。
            bool hash = target.Binding.ExtraArguments == ImportArguments.Hash;
            StackType? storage = code switch
            {
                PrimitiveTypeCode.SByte or PrimitiveTypeCode.Byte or PrimitiveTypeCode.Int16 or
                    PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Int32 or PrimitiveTypeCode.UInt32 => StackType.Int32,
                PrimitiveTypeCode.Char when !hash => StackType.Int32,
                PrimitiveTypeCode.Int64 or PrimitiveTypeCode.UInt64 when !hash => StackType.Int64,
                PrimitiveTypeCode.String when !hash => StackType.Object,
                _ => null
            };
            if (storage == null || node.Children.Length != (hash ? 3 : 4) ||
                node.Children[1].ResultType != storage || !hash && node.Children[2].ResultType != storage ||
                !index.CanElideFactory(factory) ||
                index.Template(target.DeclaringScope, target.Signature, node.Children.Length, target.Binding, hash)
                    is not { } template) return;
            node.InlineCall(template, 1..^1);
            function.Rewrites++;
            function.Decisions.Add($"ILAst whitelist: {target.Signature}");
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

    private bool CanElideFactory(IrBoundCallTarget target)
    {
        // 排除项可以只针对某一闭合实例。声明类型的初始化副作用则在同一实现上只需检查一次。
        if ((rules ?? OptimizationIndex.BuiltIns).Exclusion(target.DeclaringScope, target.Signature) != null)
            return false;
        if (factories.TryGetValue(target.Binding, out var safe)) return safe;
        var source = target.Binding.SelfHosted!;
        var reader = source.Assembly.Metadata;
        var owner = reader.GetMethodDefinition(source.Handle).GetDeclaringType();
        return factories[target.Binding] = !TypeFacts.HasStaticInitializer(reader, reader.GetTypeDefinition(owner));
    }
}
