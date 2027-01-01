// Copyright (c) 2014-2020 Daniel Grunwald
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// Adapted from ILSpy's ExpressionBuilder.TranslateCondition, ConvertVariable,
// VisitIfInstruction and TranslatedExpression conversion contracts for ESTree.
// Upstream revision and the JavaScript-specific differences are documented in
// docs/GOAL.md §12. CIL copy and address operations remain explicit.
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按值、条件或布尔边界消费结构化 IR，构造带源码位置的 ESTree 表达式。</summary>
    /// <remarks>表达式中的语句区域交回当前 MethodWriter，沿用外层方法的变量、捕获和导入别名。</remarks>
    private sealed partial class StructuredExpressionLowerer(StructuredMethodIr function, ModuleScope imports, bool isExport,
        MethodWriter writer, Dictionary<string, string>? bindings = null, ILInstruction? checkedReceiver = null)
    {
        // 方法指针和表达式树的参数名是 ILAst 内部的绑定键。进入独立箭头函数时再分配
        // JS 标识符，不能改写共享的 ILAst，也不能把外层闭包的捕获名一起重命名。
        private StructuredExpressionLowerer Child(IEnumerable<(string Key, string Name)> parameters,
            ILInstruction? receiver = null)
        {
            var scope = writer.ChildScope();
            var names = bindings == null ? new Dictionary<string, string>(StringComparer.Ordinal) : new(bindings);
            foreach (var inherited in names.Values) scope.Reserve(inherited);
            foreach (var (parameter, name) in scope.DeclareNumbered(parameters,
                static p => string.IsNullOrEmpty(p.Name) ? p.Key : JsIdentifier.Escape(p.Name)))
                names[parameter.Key] = name;
            return new(function, imports, isExport, writer, names, receiver);
        }

        private Identifier Binding(string name) => new(bindings?.GetValueOrDefault(name) ?? name);

        private Expression ExpressionFactory(ExpressionFactoryValue tree)
        {
            var child = Child(tree.Parameters);
            var creation = tree.Creation;
            var names = tree.Parameters.Select(p => (Node)child.Binding(p.Key)).ToArray();
            var statements = CallbackInputs(names, creation?.InvokeArity ?? names.Length, creation?.Boundary);
            var result = tree.Locals.Count != 0 || tree.IsAsync ? child.LambdaBody(tree, statements) :
                creation?.Boundary?.Result.Kind == ValueKind.Boolean ? child.LowerBoolean(tree.Body) : child.Lower(tree.Body);
            if (tree is { Kind: LambdaKind.Callback, Body.ResultType: null })
            {
                statements.Add(new NonSpecialExpressionStatement(result));
                return new ArrowFunctionExpression(NodeList.From(names), BodyOf(statements), false, false);
            }
            var lambda = CallbackBody(names, statements, result, creation?.Boundary, tree.IsAsync);
            if (tree.Kind == LambdaKind.Callback) return lambda;
            // 每次 Compile 都有自己的目标身份。普通委托的调用列表和类型测试也适用于恢复的 lambda。
            ArgumentNullException.ThrowIfNull(creation);
            var callback = CreateDelegate(creation, new ObjectExpression(NodeList.Empty<Node>()), lambda, Literal(""), Integer(creation.InvokeArity));
            return tree.Kind == LambdaKind.Delegate ? callback : new ArrowFunctionExpression(NodeList.Empty<Node>(), callback, true, false);
        }

        /// <summary>只拆开正文顶层的顺序求值。条件分支和短路右侧的前缀仍留在原表达式内。</summary>
        private Expression LambdaBody(ExpressionFactoryValue tree, List<Statement> statements)
        {
            var body = tree.Body;
            var start = statements.Count;
            var locals = new HashSet<ILVariable>(tree.Locals);
            if (body is OrderedValue ordered)
            {
                foreach (var step in ordered.Children.AsSpan(..^1))
                {
                    if (step is AssignmentResult { Store.Variable: { IsSingleDefinition: true } local } assignment &&
                        locals.Remove(local))
                        statements.Add(MethodWriter.Declare(local, Lower(assignment.Store.Value), constant: true));
                    else statements.Add(new NonSpecialExpressionStatement(Lower(step)));
                }
                body = ordered.Children[^1];
            }
            statements.InsertRange(start, tree.Locals.Where(locals.Contains).Select(v => (Statement)MethodWriter.Declare(v, null)));
            return Lower(body);
        }

        // Conditions only consume truthiness. Boolean boundaries require an actual
        // JavaScript boolean. CIL consumers of comparisons require an integer 0/1.
        private enum ExpressionUse { Value, Condition, Boolean }

        private readonly record struct TranslatedExpression(
            Expression Syntax, ILInstruction Instruction, ExpressionUse Representation = ExpressionUse.Value)
        {
            public StackType? ResultType => Instruction.ResultType;

            public Expression ConvertTo(ExpressionUse use)
            {
                var expression = use switch
                {
                    ExpressionUse.Value when Representation != ExpressionUse.Value && ResultType == StackType.Int32 =>
                        new ConditionalExpression(Syntax, Integer(1), Integer(0)),
                    ExpressionUse.Boolean when Representation != ExpressionUse.Boolean => BooleanValue(Syntax),
                    _ => Syntax
                };
                // A semantic operation can return a child's node unchanged. Keep
                // that child's more precise position when it already has one.
                if (Instruction.Origin is { } origin && expression.UserData is null) expression.UserData = origin;
                return expression;
            }
        }

        public Expression Lower(ILInstruction instruction) => Translate(instruction, ExpressionUse.Value);

        public Expression LowerBoolean(ILInstruction instruction) => Translate(instruction, ExpressionUse.Boolean);

        // Recovered labels are signed i4 values, including negative keys.
        public Expression SwitchSelector(ILInstruction operand) => Signed(operand);

        private Expression Translate(ILInstruction instruction, ExpressionUse use)
        {
            // 只有条件消费方可以把空状态和 0/false 视为同一分支。数值及可空返回仍须还原默认值。
            if (use == ExpressionUse.Condition && instruction is Instruction
                { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableDefault, DispatchSlot: null, CloneReturn: false },
                    Children: [{ ResultType: not StackType.ManagedRef } value, Instruction { Operation: BoundLoadConst { Value: false or 0 } }] })
                return Lower(value);
            var result = instruction switch
            {
                ContainerValue region => new TranslatedExpression(Invoke(new ArrowFunctionExpression(
                    NodeList.Empty<Node>(), writer.ValueRegion(region.Body), false, false)), region),
                Instruction { Operation: BoundThrow } thrown => new TranslatedExpression(
                    Invoke(new ArrowFunctionExpression(NodeList.Empty<Node>(),
                        BodyOf([new ThrowStatement(Lower(thrown.Children[0]))]), false, false)), thrown),
                NullableRegion region => new TranslatedExpression(NullableChain(region), region),
                NullableRead read => new TranslatedExpression(imports.RuntimeCall(RuntimeOp.NullableRead, Lower(read.Children[0]),
                    ExprBoolean(read.RefInput), ExprBoolean(read.RefOutput), ExprBoolean(read.ResultType == StackType.ValueType),
                    writer.Temporary("$nullExit")), read),
                CapturedValue capture => new TranslatedExpression(Binding(capture.Name), capture),
                ArrayValues values => new TranslatedExpression(new ArrayExpression(
                    NodeList.From<Expression?>(values.Children.Select(value => Lower(value)).ToArray())), values),
                ArraySpread spread => new TranslatedExpression(new SpreadElement(Lower(spread.Children[0])), spread),
                InterpolatedStringValue text => new TranslatedExpression(Template(text), text),
                ExpressionFactoryValue tree => new TranslatedExpression(ExpressionFactory(tree), tree),
                NativeAwait awaited => new TranslatedExpression(new AwaitExpression(Lower(awaited.Children[0])), awaited),
                LdLoc load => new TranslatedExpression(ReadElement(Variable(load.Variable), load.Variable.IterationCoercion), instruction),
                // 条件可直接使用字符串等具有真值的表达式。仅在布尔边界补足 Boolean 规范化。
                ComparisonValue comparison => new TranslatedExpression(
                    LowerCondition((Transfer)comparison.Children[0], true), comparison, ExpressionUse.Condition),
                OrderedValue ordered => new TranslatedExpression(new SequenceExpression(NodeList.From(
                    ordered.Children.Select((child, i) => i + 1 == ordered.Children.Length
                        ? Translate(child, use) : Lower(child)).ToArray())), ordered, use),
                AssignmentResult { UnitStep: { } step } update => new TranslatedExpression(
                    CounterUpdate(Variable(update.Store.Variable!), step.Operation, step.Prefix), update),
                AssignmentResult assignment => new TranslatedExpression(Assign(Variable(assignment.Store.Variable!),
                    Lower(assignment.Store.Value)), assignment),
                DelegateValue binding => new TranslatedExpression(TranslateDelegate(binding), binding),
                NullCoalescingStore store => new TranslatedExpression(new AssignmentExpression(
                    Operator.NullishCoalescingAssignment, Lower(store.Children[0]), Lower(store.Children[1])), store),
                CopyValue copy => new TranslatedExpression(Clone(Lower(copy.Children[0]), true), copy),
                OptionalAccess optional => new TranslatedExpression(TranslateOptionalAccess(optional.Access), optional),
                NullCoalescingValue coalesce => new TranslatedExpression(
                    Coalesce(coalesce.Children[0], coalesce.Children[1]), coalesce),
                ShortCircuitValue logical => TranslateShortCircuit(logical, use),
                ConditionalValue conditional => TranslateConditional(conditional, use),
                Instruction operation => TranslateInstruction(operation),
                _ => throw new InvalidOperationException($"Cannot lower {instruction.GetType().Name} as an expression.")
            };
            return result.ConvertTo(use);
        }

        // Each region owns a fresh marker. A failed unwrap skips all subsequent
        // arguments and writes. User exceptions propagate with their identity.
        private Expression NullableChain(NullableRegion region)
        {
            var marker = writer.Temporary("$nullExit");
            var error = writer.Temporary("$nullError");
            var handler = new CatchClause(error, Block(
                new IfStatement(Binary(Operator.StrictEquality, error, marker), Block(new ReturnStatement(Null())), null),
                new ThrowStatement(error)));
            var body = BodyOf([new TryStatement(Block(new ReturnStatement(Lower(region.Children[0]))), handler, null)]);
            return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(marker), body, false, false),
                new ObjectExpression(NodeList.Empty<Node>()));
        }

        private TranslatedExpression TranslateInstruction(Instruction instruction)
        {
            // 字符串长度等已在白名单阶段附加了判空，此时所有被调方法的返回点才齐备。
            // 只消去恒为恒等操作的检查，令实参在原位置执行一次。
            if (instruction is { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullCheck,
                    DispatchSlot: null, CloneReturn: false }, Children: [var receiver] } && KnownNonNull(receiver))
                return new(Lower(receiver), instruction);
            if (instruction.Children is [LdLoc { TestedType: not null } tested] &&
                (instruction.Operation is BoundCastClass cast && cast.TypeTag == tested.TestedType ||
                 instruction.Operation is BoundIsInst type && type.TypeTag == tested.TestedType))
                return new(Lower(tested), instruction);
            if (NullableFacts.Unboxed(instruction) is { } original)
                return new(Lower(original), instruction);
            if (instruction.Operation is BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.And } &&
                LiftedComparison(instruction.Children[0], instruction.Children[1]) is { } comparisonResult)
                return new(comparisonResult, instruction, ExpressionUse.Boolean);
            if (instruction.Operation is BoundLoadElem { Access: not ArrayAccess.Managed } read)
                return new(ReadVectorElement(instruction, read), instruction);
            if (instruction.Operation is BoundPostfixElement update)
                return new(ReadVectorElement(instruction, update.Read, update.Increment), instruction);
            if (instruction.Operation is BoundStoreElem { DirectStorage: { } storageLayout })
                return new(StoreVectorElement(instruction, storageLayout), instruction);
            if (instruction.Operation is BoundNewArray { InitializerCount: > 0 } vector)
                return new(InitializeVector(vector, instruction.Children), instruction);
            if (instruction.Operation is BoundBinary { Type: StackType.Int32, Op:
                IrBinaryOp.Div or IrBinaryOp.Rem or IrBinaryOp.DivUn or IrBinaryOp.RemUn } division &&
                TryDivide(division.Op, instruction.Children[0], instruction.Children[1]) is { } quotient)
                return new(quotient, instruction);
            if (instruction.Operation is BoundBinary { Type: StackType.Int64 or StackType.NativeInt, Op:
                IrBinaryOp.Div or IrBinaryOp.Rem or IrBinaryOp.DivUn or IrBinaryOp.RemUn } wideDivision &&
                TryDivideWide(wideDivision, instruction.Children[0], instruction.Children[1]) is { } wideQuotient)
                return new(wideQuotient, instruction);
            if (instruction.Operation is BoundBinary { Type: StackType.Int32,
                Op: IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Mul } arithmetic)
            {
                var result = IntegerOperand(instruction);
                // 乘法可能产生 -0，即使绝对值很小，返回 i4 之前也必须把它归一化。
                return new(arithmetic.FitsInt32 || Int32Range.Of(instruction) != null
                    ? result.Syntax : result.AsInt32(), instruction);
            }
            if (instruction.Operation is BoundConv { SourceType: StackType.Int32, Kind:
                    IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 } conversion &&
                Int32Range.Of(instruction.Children[0]) is { } range && range.Fits(NumericConversion.For(conversion.Kind)))
                return new(Lower(instruction.Children[0]), instruction);
            if (instruction.Operation is BoundBinary { ComparisonKind: { } kind } comparison)
            {
                var test = new Transfer(new Comparison(comparison.Type, kind), instruction.Children, instruction.Origin);
                return new(LowerCondition(test, true), instruction, ExpressionUse.Condition);
            }
            // This synthetic conversion is the runtime binding's requested JS
            // representation, including when spilled before the call.
            if (instruction.Operation is BoundUnary { Op: IrUnaryOp.ToBoolean })
                return new(LowerBoolean(instruction.Children[0]), instruction);
            if (instruction.Operation is BoundArguments)
                return new(new ArrayExpression(NodeList.From<Expression?>(Arguments(instruction, 0))), instruction);
            if (instruction.Operation is BoundCall or BoundRuntimeCall or BoundNewObj or BoundInvokeDelegate)
                return new(TranslateCall(instruction), instruction);
            if (instruction.Children is [var address, ..] &&
                DirectStorage(address, instruction.Operation is BoundLoadIndirect or BoundStoreIndirect) is { } storage)
            {
                // Adapt the immediate ref-unwrapping in TranslateTarget to
                // member access and initialization. A shared/escaped address
                // arrives as a load of the cell and cannot match here.
                switch (instruction.Operation)
                {
                    case BoundInitObj { IsRefCell: true } init:
                        var initial = NewExpressionOf(imports.TypeName(init.TypeKey));
                        return new(storage is Identifier ? Assign(storage, initial)
                            : imports.RuntimeCall(RuntimeOp.CopyValue, initial, storage), instruction);
                    case BoundLoadIndirect load:
                        return new(Clone(storage, load.NeedsClone), instruction);
                    case BoundStoreIndirect store:
                        return new(WriteStorage(storage, Lower(instruction.Children[1]), store.NeedsClone, store.Marshal,
                            instruction.Children[1]), instruction);
                    case BoundLoadField { ReceiverIsByRef: true } load:
                        return new(Clone(Member(storage, load.FieldJsName), load.NeedsClone), instruction);
                    case BoundMakeFieldRef { ReceiverIsByRef: true } field when !imports.ComparesAddresses:
                        return new(MakeReference(Member(storage, field.FieldJsName),
                            field.FieldIsStruct, field.Marshal), instruction);
                    case BoundStoreField { ReceiverIsByRef: true } store:
                        var value = Translate(instruction.Children[1], store.FieldMarshal.Kind == ValueKind.Boolean
                            ? ExpressionUse.Boolean : ExpressionUse.Value);
                        return new(WriteStorage(Member(storage, store.FieldJsName),
                            value, store.NeedsClone, store.FieldMarshal, instruction.Children[1]), instruction);
                }
            }
            if (instruction.Operation is BoundLoadField { ReceiverIsByRef: false } fieldLoad && KnownNonNull(instruction.Children[0]))
                return new(Clone(Member(Lower(instruction.Children[0]), fieldLoad.FieldJsName), fieldLoad.NeedsClone), instruction);
            if (instruction.Operation is BoundStoreField { ReceiverIsByRef: false } fieldStore && KnownNonNull(instruction.Children[0]))
            {
                var operands = TranslateOperands(instruction);
                return new(WriteStorage(Member(operands[0], fieldStore.FieldJsName),
                    operands[1], fieldStore.NeedsClone, fieldStore.FieldMarshal, instruction.Children[1]), instruction);
            }
            // ldlen 是非负整数。托管向量的长度已经落在 Int32 范围内。
            if (instruction is { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 },
                Children: [Instruction { Operation: BoundArrayLength } length] })
                return new(Lower(length), instruction);
            if (instruction.Operation is BoundArrayLength && KnownNonNull(instruction.Children[0]))
                return new(Member(Lower(instruction.Children[0]), "length"), instruction);
            if (instruction.Operation is BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I4 or IrConvKind.U4 })
                return new(Signed(instruction.Children[0]), instruction);
            if (instruction is { Operation: BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.U8 or IrConvKind.U },
                Children: [var input] } && Int32Range.Of(input) is { Min: >= 0 })
                return new(instruction.ResultType == StackType.Int64 ? ToBigInt(Lower(input)) : Lower(input), instruction);
            // 原生整数以 number 存储，移位的完整中间值可能越过安全整数范围。
            // 后继只取低字时，先在 bigint 域完成截断，避免浮点舍入吃掉低位。
            if (instruction is { Operation: BoundConv { SourceType: StackType.NativeInt, Kind:
                IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I4 or IrConvKind.U4 } narrow,
                Children: [Instruction { Operation: BoundBinary bits } expression] } && IsNativeBitOperation(bits))
            {
                var args = TranslateOperands(expression);
                return new(RenderConv(imports, narrow with { SourceType = StackType.Int64 },
                    NativeBits(bits.Op, args[0], args[1])), instruction);
            }
            if (instruction is { Operation: BoundConv { SourceType: StackType.NativeInt, Kind: IrConvKind.I4 or IrConvKind.U4 },
                Children: [Instruction { Operation: BoundBinary { Type: StackType.NativeInt, Op: IrBinaryOp.Div or IrBinaryOp.Rem } native,
                    Children: [var dividend, var divisor] }] } &&
                TryDivideWide(native, dividend, divisor, narrow: true) is { } word)
                return new(Int32Value(word), instruction);
            return new(RenderSemantic(instruction, TranslateOperands(instruction)), instruction);
        }

        private bool KnownNonNull(ILInstruction value) =>
            value == checkedReceiver || ReferenceFacts.NonNull(value, writer.NonNullThis, imports.Frontend.HasKnownResult);

        private Expression? DirectStorage(ILInstruction operand, bool indirect = false)
        {
            // 直接解引用局部或参数时，读取或赋值本身就在这里发生，无需构造闭包。
            // 不能把此规则扩大到方法接收者，后续实参可能替换该位置中的引用或标量。
            if (indirect && operand is Instruction { Operation: BoundMakeRef
                { Target: IrLocalReferenceTarget or IrParameterReferenceTarget } local })
                return ResolveReference(local.Target);
            // 整个字段链都基于稳定的结构体位置时，闭包每次重新读取这条链，仍能跟随外层写回。
            return operand is Instruction { HasDirectStructStorage: true } address ? Resolve(address) : null;

            Expression Resolve(Instruction location) =>
                location.Operation is BoundMakeFieldRef field
                    ? Member(Resolve((Instruction)location.Children[0]), field.FieldJsName)
                    : ResolveReference(((BoundMakeRef)location.Operation).Target);
        }

        private Expression[] TranslateOperands(Instruction instruction)
        {
            // 这些 CIL 操作本身只读低位。检查算术、除法和余数必须看到已回绕的有符号值。
            if (instruction.Operation is BoundBinary { Type: StackType.Int32, RequiredHelper: null, ComparisonKind: null } binary)
                return [LowInt32Bits(instruction.Children[0]), LowInt32Bits(IntegerWidth.ShiftCount(binary, instruction.Children[1]))];
            if (instruction.Operation is BoundBinary { Type: StackType.Int64 or StackType.NativeInt,
                Op: IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn } shift)
                return [Lower(instruction.Children[0]), WideShiftCount(shift, instruction.Children[1])];
            if (instruction.Operation is BoundUnary { Type: StackType.Int32, Op: IrUnaryOp.Neg or IrUnaryOp.Not } or
                BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 })
                return [LowInt32Bits(instruction.Children[0])];

            // Use the destination representation at typed stores. Do not infer
            // a Boolean requirement from the i4 verification type alone.
            var booleanOperand = instruction.Operation switch
            {
                BoundCapture { Access: not CaptureAccess.Load, Marshal.Kind: ValueKind.Boolean } or
                    BoundStoreStaticField { FieldMarshal.Kind: ValueKind.Boolean } => 0,
                BoundStoreField { FieldMarshal.Kind: ValueKind.Boolean } or
                    BoundStoreIndirect { Marshal.Kind: ValueKind.Boolean } => 1,
                BoundStoreElem { Marshal.Kind: ValueKind.Boolean } => 2,
                _ => -1
            };
            var operands = new Expression[instruction.Children.Length];
            for (var i = 0; i < operands.Length; i++)
                operands[i] = Translate(instruction.Children[i], i == booleanOperand ? ExpressionUse.Boolean : ExpressionUse.Value);
            return operands;
        }

        private bool TryBooleanComparison(ILInstruction left, ILInstruction right, out Expression expression)
        {
            // Only producers of normalized 0/1 may be compared this way. A local
            // with a Boolean signature can still contain a noncanonical i4.
            if (right is Instruction { Operation: BoundLoadConst { Value: 0 or 1 } constant } && BooleanFacts.IsNormalized(left))
            {
                var positive = constant.Value is 1;
                expression = left switch
                {
                    ComparisonValue { Children: [Transfer test] } => LowerCondition(test, positive),
                    Instruction { Operation: BoundBinary { Type: StackType.Int32, ComparisonKind: { } kind } } =>
                        CompareInt32(kind, left.Children[0], left.Children[1], positive),
                    _ => positive ? LowerBoolean(left) : BooleanValue(Negate(LowerBoolean(left)))
                };
                return true;
            }
            if (left is Instruction { Operation: BoundLoadConst { Value: 0 or 1 } } && BooleanFacts.IsNormalized(right))
                return TryBooleanComparison(right, left, out expression);
            if (BooleanFacts.IsNormalized(left) && BooleanFacts.IsNormalized(right))
            {
                expression = Binary(Operator.StrictEquality, LowerBoolean(left), LowerBoolean(right));
                return true;
            }
            expression = null!;
            return false;
        }

        private TranslatedExpression TranslateShortCircuit(ShortCircuitValue logical, ExpressionUse use)
        {
            var condition = LowerCondition(logical.Test, logical.Positive);
            var right = logical.Right;
            if (use == ExpressionUse.Value && !BooleanFacts.IsNormalized(right))
            {
                // Match ILSpy's distinction between Boolean RHS expressions and
                // arbitrary i4 values. The evaluated arm must retain its value.
                var value = Lower(right);
                // JS && returns its falsy LHS, || its truthy LHS. Normalize
                // only that operand and keep the selected i4 (including 2).
                var test = logical.And && logical.Test is { End: Predicate { ConditionType: StackType.Int32 },
                    Children: [not LogicalTest] } ? condition : BooleanValue(condition);
                return new(Int32Value(Logical(logical.And ? Operator.LogicalAnd : Operator.LogicalOr, test, value)), logical);
            }
            return new(Logical(logical.And ? Operator.LogicalAnd : Operator.LogicalOr,
                condition, Translate(right, ExpressionUse.Condition)), logical, ExpressionUse.Condition);
        }

        private TranslatedExpression TranslateConditional(ConditionalValue conditional, ExpressionUse use)
        {
            // 右结合的条件链按从左到右的顺序阅读。优先把短分支放在前面，
            // 两边同样简单时沿用空值优先的顺序。反转交给原比较以保留 NaN 语义。
            var reverse = conditional.WhenFalse is not ConditionalValue && (conditional.WhenTrue is ConditionalValue ||
                conditional.Test.End is Predicate { ConditionType: StackType.Object, BranchWhenTrue: true });
            var condition = LowerCondition(conditional.Test, !reverse);
            if (condition is BooleanLiteral literal)
            {
                var selected = literal.Value != reverse ? conditional.WhenTrue : conditional.WhenFalse;
                return new(Translate(selected, use), conditional, use);
            }
            var yes = Translate(conditional.WhenTrue, use);
            var no = Translate(conditional.WhenFalse, use);
            if (reverse) (yes, no) = (no, yes);
            Expression result;
            var representation = use;
            if (use == ExpressionUse.Boolean)
            {
                // ILSpy's VisitIfInstruction uses &&/|| only after converting the
                // selected arms to Boolean. Do the same at the JS boundary.
                result = (yes, no) switch
                {
                    (BooleanLiteral { Value: true }, BooleanLiteral { Value: false }) => BooleanValue(condition),
                    (BooleanLiteral { Value: false }, BooleanLiteral { Value: true }) => BooleanValue(Negate(condition)),
                    (_, BooleanLiteral { Value: false }) => Logical(Operator.LogicalAnd, BooleanValue(condition), yes),
                    (BooleanLiteral { Value: true }, _) => Logical(Operator.LogicalOr, BooleanValue(condition), no),
                    (BooleanLiteral { Value: false }, _) => Logical(Operator.LogicalAnd, BooleanValue(Negate(condition)), no),
                    (_, BooleanLiteral { Value: true }) => Logical(Operator.LogicalOr, BooleanValue(Negate(condition)), yes),
                    _ => new ConditionalExpression(condition, yes, no)
                };
            }
            else
            {
                result = no is not ConditionalExpression && condition is UnaryExpression { Operator: Operator.LogicalNot } inverted
                    ? new ConditionalExpression(inverted.Argument, no, yes)
                    : new ConditionalExpression(condition, yes, no);
                // A value-context conditional keeps the exact values of both arms.
                representation = ExpressionUse.Value;
            }
            return new(result, conditional, representation);
        }

        private Expression ReferenceTest(ILInstruction value, bool present) =>
            ReferenceFacts.Defined(value) || Integers.IsSignedOrNull(value)
                ? Binary(present ? Operator.StrictInequality : Operator.StrictEquality, Lower(value), new NullLiteral("null"))
                : NullishTest(Lower(value), present);

        public Expression LowerCondition(Transfer transfer, bool positive)
        {
            var operands = transfer.Children;
            Expression expression;
            if (operands is [LogicalTest logical])
            {
                expression = BooleanFacts.AlwaysEvaluatesRight(logical)
                    ? LowerCondition(logical.Right, logical.RightPositive == positive)
                    : Logical(logical.And == positive ? Operator.LogicalAnd : Operator.LogicalOr,
                        LowerCondition(logical.Left, positive),
                        LowerCondition(logical.Right, logical.RightPositive == positive));
            }
            else if (transfer.End is Comparison { OperandType: StackType.Int32 } integer)
            {
                expression = CompareInt32(integer.Kind, operands[0], operands[1], positive);
            }
            else if (transfer.End is Comparison { OperandType: StackType.Int64 } wide &&
                IntegerWidth.CommonWords(operands[0], operands[1]) is { } words)
            {
                expression = CompareInt32(wide.Kind, words.Left, words.Right, positive, words.ZeroExtended);
            }
            else if (transfer.End is Comparison { OperandType: StackType.Int64 or StackType.NativeInt } comparison &&
                CompareZero(comparison.Kind, operands[0], operands[1], positive, comparison.OperandType) is { } zero)
            {
                expression = zero;
            }
            else if (transfer.End is Predicate predicate && operands is [ComparisonValue { Children: [Transfer nested] }])
            {
                // 将分支极性传给原比较。整数可反转关系，浮点数仍由原比较保留 unordered 语义。
                expression = LowerCondition(nested, predicate.BranchWhenTrue == positive);
            }
            else if (transfer.End is Predicate branchTest && operands is
                [Instruction { Operation: BoundBinary { Type: StackType.Int32, ComparisonKind: { } kind } } compare])
            {
                expression = CompareInt32(kind, compare.Children[0], compare.Children[1], branchTest.BranchWhenTrue == positive);
            }
            else if (transfer.End is Predicate pair && operands is [var conjunction] && NullableFacts.Both(conjunction))
            {
                bool present = pair.BranchWhenTrue == positive;
                expression = Logical(present ? Operator.LogicalAnd : Operator.LogicalOr,
                    ReferenceTest(conjunction.Children[0].Children[0], present),
                    ReferenceTest(conjunction.Children[1].Children[0], present));
            }
            else if (transfer.End is Predicate { ConditionType: StackType.Object } reference)
            {
                expression = ReferenceTest(operands[0], reference.BranchWhenTrue == positive);
            }
            else
            {
                expression = transfer.End switch
                {
                    Predicate branch => branch.BranchWhenTrue
                        ? Translate(operands[0], ExpressionUse.Condition)
                        : Negate(Translate(operands[0], ExpressionUse.Condition)),
                    Comparison branch => BranchComparison(branch, Lower(operands[0]), Lower(operands[1])),
                    _ => throw new InvalidOperationException($"Cannot lower {transfer.End.GetType().Name} as a condition.")
                };
                if (!positive) expression = Negate(expression);
            }
            if (transfer.Origin is { } origin && expression.UserData is null) expression.UserData = origin;
            return expression;
        }

        private Expression CompareInt32(IrCmpKind kind, ILInstruction left, ILInstruction right, bool positive,
            bool zeroExtended = false)
        {
            if (kind is IrCmpKind.Eq or IrCmpKind.NeUn && TryBooleanComparison(left, right, out var condition))
                return (kind == IrCmpKind.Eq) == positive ? condition : Negate(condition);
            if (CompareZero(kind, left, right, positive, StackType.Int32) is { } zero) return zero;
            var op = ComparisonOperator(kind, positive);
            return IsUnsignedOrUnordered(kind) || zeroExtended && kind is not (IrCmpKind.Eq or IrCmpKind.NeUn)
                ? Binary(op, Unsigned(left), Unsigned(right))
                : Binary(op, Signed(left), Signed(right));

            Expression Unsigned(ILInstruction value) =>
                Int32Range.Of(value) is { Min: >= 0 } ? Lower(value) : Uint32Value(Lower(value));
        }

        /// <summary>对无符号整数，大于零等于非零。仅移动字面量零，另一侧仍原地求值一次。</summary>
        private Expression? CompareZero(IrCmpKind kind, ILInstruction left, ILInstruction right, bool positive, StackType type)
        {
            bool wide = type == StackType.Int64;
            if (kind is IrCmpKind.LtUn or IrCmpKind.GeUn ||
                wide && kind is IrCmpKind.Eq or IrCmpKind.NeUn && IntegerWidth.Constant(left) == 0)
                (left, right) = (right, left);
            bool? nonZero = kind switch
            {
                IrCmpKind.GtUn or IrCmpKind.LtUn => true,
                IrCmpKind.LeUn or IrCmpKind.GeUn => false,
                IrCmpKind.NeUn when wide => true,
                IrCmpKind.Eq when wide => false,
                _ => null
            };
            if (nonZero == null || IntegerWidth.Constant(right) != 0) return null;
            if (type == StackType.Int32 && BooleanFacts.CanTestDirectly(function, left))
            {
                // cgt.un 0 经常包住已经是条件的比较。只有最终使用点才决定要不要生成 0/1。
                var test = Translate(left, ExpressionUse.Condition);
                return nonZero == positive ? test : Negate(test);
            }
            var operand = type == StackType.Int32 ? Signed(left) : Lower(left);
            // 零测试只观察最终 64 位。将按位运算内部的截断合并到结果上，
            // 保留一次定宽运算，让引擎直接处理机器字。普通相等测试不额外引入截断。
            if (wide && left is Instruction { Operation: BoundBinary { Op: IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor }
                or BoundUnary { Op: IrUnaryOp.Not } })
                operand = TruncateBigInt(64, operand, unsigned: false, combineOnly: !IsUnsignedOrUnordered(kind));
            return Binary(nonZero == positive ? Operator.StrictInequality : Operator.StrictEquality, operand,
                wide ? BigIntegerValue(0) : Integer(0));
        }

        private Expression Signed(ILInstruction operand) =>
            IsSignedValue(operand) ? Lower(operand) : Int32Value(Lower(operand));

        private HashSet<ILVariable>? signedIterations;

        /// <summary>每个元素或每一行的同一列都提供规范 i4 时，循环变量无需重复转换。
        /// 此时已知导出参数的实际表示，不能仅凭 CIL 栈类型把 bool 当成 0 或 1。</summary>
        internal void ObserveIteration(ArrayValues source, ILVariable[] variables)
        {
            if (variables is [var item])
            {
                if (item.StackType == StackType.Int32 && source.Children.All(SignedElement))
                    (signedIterations ??= []).Add(item);
                return;
            }
            for (int i = 0; i < variables.Length; i++)
                if (variables[i].StackType == StackType.Int32 && source.Children.All(row => IsSignedValue(row.Children[i])))
                    (signedIterations ??= []).Add(variables[i]);

            bool SignedElement(ILInstruction value) => value is ArraySpread
                { Children: [LdLoc { Variable.Definitions: [{ Value: ArrayValues values }] }] }
                    ? values.Children.All(IsSignedValue) : IsSignedValue(value);
        }

        private Int32Representation Integers => new(function, isExport, signedIterations,
            returnsSigned: imports.Frontend.HasKnownResult);
        private bool IsSignedValue(ILInstruction value) => Integers.IsSignedValue(value);
        public bool IsSignedStorage(ILVariable variable) => Integers.IsSignedStorage(variable);

        private static Expression Negate(Expression expression) => expression switch
        {
            BooleanLiteral constant => ExprBoolean(!constant.Value),
            UnaryExpression { Operator: Operator.LogicalNot } negated => negated.Argument,
            BinaryExpression { Operator: Operator.StrictEquality } comparison =>
                Binary(Operator.StrictInequality, comparison.Left, comparison.Right),
            BinaryExpression { Operator: Operator.StrictInequality } comparison =>
                Binary(Operator.StrictEquality, comparison.Left, comparison.Right),
            // Inverting a relational operator would change the unordered NaN case.
            _ => Unary(Operator.LogicalNot, expression)
        };

        private Expression Variable(ILVariable variable) => variable.Kind == VariableKind.Parameter &&
            function.Method.IsInstance && variable.Index == 0 ? new ThisExpression() :
            new Identifier(variable.Name ?? throw new InvalidOperationException(
                $"Variable {variable.Kind}[{variable.Index}] has no JavaScript name."));

        private Expression ResolveReference(IrReferenceTarget target) => target switch
        {
            IrLocalReferenceTarget local => Variable(function.Locals[local.Index]),
            IrThisReferenceTarget => new ThisExpression(),
            IrParameterReferenceTarget parameter => Variable(function.Parameters[parameter.Index]),
            IrNamedReferenceTarget named => imports.ModuleField(null, named.Name),
            IrMemberReferenceTarget member => Member(new Identifier(imports.TypeName(member.ReceiverTypeKey)), member.MemberName),
            _ => throw new InvalidOperationException($"Unknown reference target {target.GetType().Name}.")
        };
    }
}
