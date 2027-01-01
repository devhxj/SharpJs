using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在通用变换之后，依据白名单对仍存活的托管调用和自举调用执行经验证的等价改写。</summary>
/// <remarks>
/// 验证图证明方法的行为，声明只提供候选表达式。必须同时核实实际声明映像、闭合签名、
/// 运算方向和操作数表示。失败不登记任何发射依赖，也不改变原树。
/// </remarks>
internal sealed partial class WhitelistOptimization(OptimizationIndex rules)
{
    private readonly Dictionary<BindingEntry, bool> factories = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<(string Owner, string Method)> rewrittenMethods = [];
    internal IReadOnlySet<(string Owner, string Method)> RewrittenMethods => rewrittenMethods;

    internal void Run(StructuredMethodIr function, IrMethod? method = null, ILAstSession? session = null)
    {
        if (function.Bindings == null) return;
        var before = function.Rewrites;
        if (method != null && session != null) RewriteVectorBody(function, method, session);
        new Visitor(this, function).Run();
        if (function.Rewrites != before) function.Complete(nameof(WhitelistOptimization));
    }

    private bool Permits(SignatureScope scope, string signature, ScalarRewrite operation,
        BindingEntry? implementation = null)
    {
        // 只有证明成功才查表。选择方向与实际运算相同的候选，导入还必须指向被验证的方法。
        var candidate = rules.Find(scope, signature);
        return candidate?.Rewrite == operation && (implementation == null ||
            candidate.Signature == implementation.FullSignature && candidate.Producer == implementation.SelfHosted?.Definition);
    }

    /// <summary>操作数已经过验证和裁剪。比较器的接收者、标签在这里不再占用占位符。</summary>
    private static class Expressions
    {
        // 窄整数返回有符号差值，两个 i4 相减的结果在 number 中仍然精确。
        // bigint 避免经 number 中转。无符号数只在比较次序时恢复原始位模式。
        internal static readonly InlineTemplate Difference = InlineTemplate.Required("__arg1 - __arg2", 2);
        internal static readonly InlineTemplate SignedOrder = InlineTemplate.Required("Math.sign(__arg1 - __arg2)", 2);
        internal static readonly InlineTemplate UnsignedOrder = InlineTemplate.Required("Math.sign((__arg1 >>> 0) - (__arg2 >>> 0))", 2);
        internal static readonly InlineTemplate BigIntOrder =
            InlineTemplate.Required("__arg1 === __arg2 ? 0 : __arg1 < __arg2 ? -1 : 1", 2);
        internal static readonly InlineTemplate UnsignedWideOrder =
            InlineTemplate.Required("__arg1 === __arg2 ? 0 : BigInt.asUintN(64, __arg1) < BigInt.asUintN(64, __arg2) ? -1 : 1", 2);
        internal static readonly InlineTemplate Character = InlineTemplate.NativeMethod("charCodeAt", 2);
        internal static readonly InlineTemplate SliceFrom = InlineTemplate.NativeMethod("slice", 2);
        internal static readonly InlineTemplate SliceRange = InlineTemplate.NativeMethod("slice", 3);
        internal static readonly InlineTemplate Identity = InlineTemplate.Required("__arg1", 1);
        internal static readonly InlineTemplate EmptyText = InlineTemplate.Required("!__arg1", 1);

        internal static readonly IReadOnlyDictionary<ScalarRewrite, InlineTemplate> ByOperation =
            new Dictionary<ScalarRewrite, InlineTemplate>
            {
                [ScalarRewrite.SelectGreater] = InlineTemplate.Required("__arg1 >= __arg2 ? __arg1 : __arg2", 2),
                [ScalarRewrite.SelectLesser] = InlineTemplate.Required("__arg1 <= __arg2 ? __arg1 : __arg2", 2),
                [ScalarRewrite.IsNaN] = InlineTemplate.Required("Number.isNaN(__arg1)", 1),
                [ScalarRewrite.IsPositiveInfinity] = InlineTemplate.Required("__arg1 === Infinity", 1),
                [ScalarRewrite.IsNegativeInfinity] = InlineTemplate.Required("__arg1 === -Infinity", 1),
                [ScalarRewrite.Equal] = InlineTemplate.Required("__arg1 === __arg2", 2),
                [ScalarRewrite.HashInt32] = InlineTemplate.Required("__arg1 | 0", 1),
                [ScalarRewrite.StringEquality] = InlineTemplate.Required(StringExpressions.Equal, 2),
                [ScalarRewrite.StringInequality] = InlineTemplate.Required("(__arg1 ?? null) !== (__arg2 ?? null)", 2),
                [ScalarRewrite.Concatenate] = InlineTemplate.Required("__arg1 + __arg2", 2)
            };
    }

    private sealed partial class Visitor(WhitelistOptimization index, StructuredMethodIr function) : LexicalFlowVisitor
    {
        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region)
            {
                Visit(region.Body, scope);
                return;
            }
            var guarded = ReadConditional(instruction, scope);
            if (instruction is OptionalAccess or Instruction { Operation: BoundArrayLength }) hasGuardedRead = true;
            for (int i = 0; i < instruction.Children.Length; i++)
            {
                var child = instruction.Children[i];
                if (!guarded) Read(child, scope);
                // 长度调用经签名与实现验证后，才可以判定短路条件测试的是非空字符串。
                if (FoldValue(child) is { } replacement)
                {
                    instruction.Children[i] = replacement;
                    function.Rewrites++;
                }
            }
            if (instruction is not Instruction { Operation: BoundCall
                { DispatchSlot: null, SlotArity: 0, CloneReturn: false } call } node) return;

            var facts = function.Bindings!;
            VerifiedBindingFacts proof;
            string signature;
            SignatureScope owner;
            BindingEntry? source = null;
            switch (call.Target)
            {
                case IrBoundCallTarget { Binding: { Kind: BindingKind.Import, SelfHosted: not null } } bound:
                    if (bound.Binding.ExtraArguments.Payload == ImportPayload.PrimitiveReceiver)
                    {
                        TryIntegerText(node, call, bound);
                        return;
                    }
                    if (bound.Binding.ExtraArguments is { Payload: ImportPayload.None,
                        Comparison: ComparisonUse.Hash or ComparisonUse.Equality or ComparisonUse.Ordering, Comparer: ComparerUse.None })
                    {
                        TryScalarComparison(node, bound);
                        return;
                    }
                    source = bound.Binding;
                    proof = facts.For(source);
                    signature = bound.Signature;
                    owner = bound.DeclaringScope;
                    break;
                case IrInternalStaticCallTarget { Signature: { } key } target:
                    proof = facts.Managed(target);
                    signature = key;
                    owner = target.DeclaringScope;
                    break;
                default:
                    return;
            }

            if (proof.Rewrite == ScalarRewrite.None || call.SpreadLast ||
                !index.Permits(owner, signature, proof.Rewrite, source)) return;
            if (proof.ChecksStringReceiver || proof.Rewrite == ScalarRewrite.StringNullOrEmpty)
            {
                if (source?.SelfHosted?.IsBuiltIn != true || !InlineTextAccess(node, call, proof.Rewrite)) return;
            }
            else if (proof.Rewrite == ScalarRewrite.Concatenate)
            {
                if (node.Children.Length < 2 || node.Children.Any(v => v.ResultType != StackType.Object)) return;
                // 空字符串只补到可能为空的操作数。中间拼接结果一定有值，不能反复判空。
                // 按原顺序消费每个参数一次，不引入转发函数或额外数组。
                var add = call with { Arity = 2, Target = new IrInlineCallTarget(Expressions.ByOperation[proof.Rewrite]) };
                var result = Text(node.Children[0]);
                for (int i = 1; i < node.Children.Length - 1; i++)
                    result = new Instruction(add, StackType.Object, [result, Text(node.Children[i])], node.Origin) { NonNullResult = true };
                node.Rewrite(add, [result, Text(node.Children[^1])]);
                node.NonNullResult = true;

                static ILInstruction Text(ILInstruction value) => ReferenceFacts.NonNull(value) ? value :
                    new NullCoalescingValue(value,
                        new Instruction(new BoundLoadConst(StackType.Object, ""), StackType.Object, [], value.Origin), value.Origin);
            }
            else
            {
                if (proof.Rewrite is ScalarRewrite.StringEquality or ScalarRewrite.StringInequality)
                {
                    // 两个形参各求值一次，顺序不变。空值处理沿用经验证的自举表达式。
                    if (node.Children is not [{ ResultType: StackType.Object }, { ResultType: StackType.Object }]) return;
                }
                else if (proof.Rewrite is ScalarRewrite.SelectGreater or ScalarRewrite.SelectLesser)
                {
                    if (node.Children is not [var left, var right] || node.ResultType != proof.OperandType ||
                        !Stable(left, proof.OperandType) || !Stable(right, proof.OperandType)) return;
                }
                else if (node.Children is not [{ ResultType: StackType.Float64 }] || node.ResultType != StackType.Int32)
                    return;
                node.InlineCall(Expressions.ByOperation[proof.Rewrite]);
            }
            if (call.Target is IrInternalStaticCallTarget managed)
                index.rewrittenMethods.Add((managed.TypeKey, managed.MethodJsName));
            function.Rewrites++;
            function.Decisions.Add($"ILAst whitelist: {signature}");
        }

        /// <summary>接收者已按声明类型读取。只丢弃确认为常量的格式和标签，保留所有动态实参的求值。</summary>
        private void TryIntegerText(Instruction node, BoundCall call, IrBoundCallTarget target)
        {
            if (node.ResultType != StackType.Object || call.SpreadLast ||
                target.Binding.SelfHosted?.IsBuiltIn != true || target.PrimitiveReceiver == default ||
                node.Children is not [var value, Instruction { Operation: BoundLoadConst { Value: var spec } },
                    Instruction { Operation: BoundLoadConst { Value: string tag } }] ||
                spec is not (null or string) || PrimitiveSignature.TagCode(tag) != target.PrimitiveReceiver ||
                InterpolationFormat.Parse(target.PrimitiveReceiver, 0, (string?)spec) is not { Radix: > 0 } format ||
                !index.Permits(target.DeclaringScope, target.Signature, ScalarRewrite.IntegerText, target.Binding))
                return;
            node.Rewrite(call with { Arity = 1, Target = new IntegerTextTarget(format) }, [value]);
            node.NonNullResult = true;
            function.Rewrites++;
            function.Decisions.Add($"ILAst whitelist: {target.Signature}");
        }

        /// <summary>只消去在同一表达式内创建并立即消费的默认比较器。读取实例身份仍走原工厂。</summary>
        private void TryScalarComparison(Instruction node, IrBoundCallTarget target)
        {
            var protocol = target.Binding.ExtraArguments;
            var ordering = protocol.RequiresOrdering;
            var hash = protocol.RequiresHash;
            var tagIndex = hash ? 2 : 3;
            if (node.ResultType != StackType.Int32 || target.Binding.SelfHosted?.IsBuiltIn != true ||
                node.Children.Length != tagIndex + (ordering ? 2 : 1) ||
                ordering && node.Children[^1] is not Instruction { Operation: BoundLoadConst { Value: null } } ||
                node.Children is not [Instruction
                {
                    Operation: BoundCall { DispatchSlot: null, SlotArity: 0, SpreadLast: false, CloneReturn: false,
                        Target: IrBoundCallTarget { Binding: { ExtraArguments.Payload: ImportPayload.ResultType,
                            SelfHosted.IsBuiltIn: true }, DefaultComparison: { } element } factory },
                    Children: [Instruction { Operation: BoundLoadConst { Value: string } },
                        Instruction { Operation: BoundLoadConst { Value: string payload } }]
                }, ..] ||
                node.Children[tagIndex] is not Instruction { Operation: BoundLoadConst { Value: string tag } } || tag != payload)
                return;

            // 默认实例的内置工厂只有缓存填充，没有可观察的初始化。其余工厂或用户接收者均不得消去。
            // 排除项也约束被折叠的工厂。布尔值可能是 i4，浮点 NaN 自反，字符散列包含两个半字。
            var code = TypeShapeInfo.PrimitiveCode(element);
            StackType? storage = code switch
            {
                PrimitiveTypeCode.SByte or PrimitiveTypeCode.Byte or PrimitiveTypeCode.Int16 or
                    PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Int32 or PrimitiveTypeCode.UInt32 => StackType.Int32,
                PrimitiveTypeCode.Char when !hash => StackType.Int32,
                PrimitiveTypeCode.Int64 or PrimitiveTypeCode.UInt64 when !hash => StackType.Int64,
                PrimitiveTypeCode.String when !hash && !ordering => StackType.Object,
                0 when !hash && function.Bindings?.Assemblies is { } set &&
                    BindingTable.Carrier(set, element) == ValueCarrier.BigInt => StackType.Object,
                _ => null
            };
            var operation = ordering ? ScalarRewrite.IntegerOrder : hash ? ScalarRewrite.HashInt32 : ScalarRewrite.Equal;
            if (storage == null || node.Children[1].ResultType != storage || !hash && node.Children[2].ResultType != storage ||
                !index.CanElideFactory(factory) ||
                !index.Permits(target.DeclaringScope, target.Signature, operation, target.Binding)) return;
            InlineTemplate expression;
            if (!ordering) expression = Expressions.ByOperation[operation];
            else if (storage == StackType.Int32)
            {
                var layout = PrimitiveStorage.FromCode(code);
                expression = layout.IsNarrowInteger ? Expressions.Difference :
                    layout.IsUInt32 ? Expressions.UnsignedOrder : Expressions.SignedOrder;
            }
            else
            {
                // 条件表达式的两个分支会再次读取操作数，字段、地址和有副作用的实参保留原调用。
                if (!ILInlining.IsStableOperand(node.Children[1]) || !ILInlining.IsStableOperand(node.Children[2])) return;
                expression = code == PrimitiveTypeCode.UInt64 ? Expressions.UnsignedWideOrder : Expressions.BigIntOrder;
            }
            node.InlineCall(expression, 1..tagIndex);
            function.Rewrites++;
            function.Decisions.Add($"ILAst whitelist: {target.Signature}");
        }

        // 比较和结果会重复读取实参。只接受已规范化的稳定值，有副作用时保留原调用。
        private bool Stable(ILInstruction value, StackType type)
        {
            if (value.ResultType != type) return false;
            if (value is Instruction { Operation: BoundLoadConst { Value: int or long } }) return true;
            if (value is not LdLoc { IsAddress: false,
                Variable: { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0 } variable }) return false;
            // 导出和内部形参在进入方法体时都已转换到 CIL 表示。布尔、地址以及
            // 其他使用同一栈宽的载体不能凭宽度进入可重复读取的整数比较。
            return (type, function.Method.Parameters[variable.Index].Marshal.Kind) is
                (StackType.Int32, Emit.ValueKind.Int32 or Emit.ValueKind.UInt32) or
                (StackType.Int64, Emit.ValueKind.Int64 or Emit.ValueKind.UInt64) or
                (StackType.NativeInt, Emit.ValueKind.NativeInt or Emit.ValueKind.NativeUInt);
        }
    }

    private bool CanElideFactory(IrBoundCallTarget target)
    {
        // 排除项可以只针对某一闭合实例。声明类型的初始化副作用则在同一实现上只需检查一次。
        if (rules.Exclusion(target.DeclaringScope, target.Signature) != null)
            return false;
        if (factories.TryGetValue(target.Binding, out var safe)) return safe;
        var source = target.Binding.SelfHosted!;
        var reader = source.Assembly.Metadata;
        var owner = reader.GetMethodDefinition(source.Handle).GetDeclaringType();
        return factories[target.Binding] = !TypeFacts.HasStaticInitializer(reader, reader.GetTypeDefinition(owner));
    }
}
