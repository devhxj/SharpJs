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
// docs/ILAST-INTEGRATION.md. CIL copy and address operations remain explicit.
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
        MethodWriter writer, Dictionary<string, string>? bindings = null)
    {
        // 方法指针和表达式树的参数名是 ILAst 内部的绑定键。进入独立箭头函数时再分配
        // JS 标识符，不能改写共享的 ILAst，也不能把外层闭包的捕获名一起重命名。
        private StructuredExpressionLowerer Child(IEnumerable<(string Key, string Name)> parameters)
        {
            var scope = writer.ChildScope();
            var names = bindings == null ? new Dictionary<string, string>(StringComparer.Ordinal) : new(bindings);
            foreach (var inherited in names.Values) scope.Reserve(inherited);
            foreach (var (parameter, name) in scope.DeclareNumbered(parameters,
                static p => string.IsNullOrEmpty(p.Name) ? p.Key : JsIdentifier.Escape(p.Name)))
                names[parameter.Key] = name;
            return new(function, imports, isExport, writer, names);
        }

        private Identifier Binding(string name) => new(bindings?.GetValueOrDefault(name) ?? name);

        private Expression ExpressionFactory(ExpressionFactoryValue tree)
        {
            var child = Child(tree.Parameters);
            var creation = tree.Creation;
            var arity = Integer(creation.InvokeArity);
            var names = tree.Parameters.Select(p => (Node)child.Binding(p.Key)).ToArray();
            var statements = CallbackInputs(names, creation.InvokeArity, creation.Boundary);
            var result = tree.Locals.Count == 0 ? child.Lower(tree.Body) : child.LambdaBody(tree, statements);
            var lambda = CallbackBody(names, statements, result, creation.Boundary);
            // 每次 Compile 都有自己的目标身份。普通委托的调用列表和类型测试也适用于恢复的 lambda。
            var callback = CreateDelegate(creation, new ObjectExpression(NodeList.Empty<Node>()), lambda, Literal(""), arity);
            return tree.IsDelegate ? callback : new ArrowFunctionExpression(NodeList.Empty<Node>(), callback, true, false);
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
                InterpolatedStringValue text => new TranslatedExpression(Template(text), text),
                ExpressionFactoryValue tree => new TranslatedExpression(ExpressionFactory(tree), tree),
                LdLoc load => new TranslatedExpression(Variable(load.Variable), instruction),
                ComparisonValue comparison => new TranslatedExpression(
                    LowerCondition((Transfer)comparison.Children[0], true), comparison, ExpressionUse.Boolean),
                OrderedValue ordered => new TranslatedExpression(new SequenceExpression(NodeList.From(
                    ordered.Children.Select((child, i) => i + 1 == ordered.Children.Length
                        ? Translate(child, use) : Lower(child)).ToArray())), ordered, use),
                AssignmentResult assignment => new TranslatedExpression(Assign(Variable(assignment.Store.Variable!),
                    Lower(assignment.Store.Value)), assignment),
                DelegateValue binding => new TranslatedExpression(TranslateDelegate(binding), binding),
                NullCoalescingStore store => new TranslatedExpression(new AssignmentExpression(
                    Operator.NullishCoalescingAssignment, Lower(store.Children[0]), Lower(store.Children[1])), store),
                CopyValue copy => new TranslatedExpression(Clone(Lower(copy.Children[0]), true), copy),
                OptionalAccess optional => new TranslatedExpression(TranslateOptionalAccess(optional.Access), optional),
                NullCoalescingValue coalesce => new TranslatedExpression(Logical(Operator.NullishCoalescing,
                    Lower(coalesce.Children[0]), Lower(coalesce.Children[1])), coalesce),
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
            // MatchExpectedShiftSize. Only the mask implied by the actual
            // operation can disappear. Preserve narrower user masks.
            if (instruction.Children is [LdLoc { TestedType: not null } tested] &&
                (instruction.Operation is BoundCastClass cast && cast.TypeTag == tested.TestedType ||
                 instruction.Operation is BoundIsInst type && type.TypeTag == tested.TestedType))
                return new(Lower(tested), instruction);
            if (instruction is { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 or
                IrConvKind.I2 or IrConvKind.U2 or IrConvKind.I1 or IrConvKind.U1 } narrow, Children: [var bits] } &&
                IsWideBitOperation(bits))
            {
                var low = NumberCall(BigIntMethod("asIntN", Integer(32), TranslateWideBits(bits)));
                return new(narrow.Kind is IrConvKind.I4 or IrConvKind.U4 ? low : RenderConv(imports, narrow, low), instruction);
            }
            if (IsWideBitOperation(instruction))
                return new(NumberCall(BigIntMethod("asIntN", Integer(64), TranslateWideBits(instruction))), instruction);
            if (instruction.Operation is BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn } shift &&
                instruction.Children is [var operand, Instruction { Operation: BoundBinary { Op: IrBinaryOp.And, Type: StackType.Int32 },
                    Children: [{ ResultType: StackType.Int32 } count, Instruction { Operation: BoundLoadConst { Value: int mask } }] }] &&
                mask == 31)
                return new(RenderBinary(imports, shift, Lower(operand), Lower(count)), instruction);
            if (instruction.Operation is BoundBinary { ComparisonKind: { } kind } comparison)
            {
                var test = new Transfer(new Comparison(comparison.Type, kind), instruction.Children, instruction.Origin);
                return new(LowerCondition(test, true), instruction, ExpressionUse.Boolean);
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
                        return new(WriteStorage(storage, Lower(instruction.Children[1]), store.NeedsClone, store.Marshal), instruction);
                    case BoundLoadField { ReceiverIsByRef: true } load:
                        return new(Clone(Member(storage, load.FieldJsName), load.NeedsClone), instruction);
                    case BoundMakeFieldRef { ReceiverIsByRef: true } field:
                        return new(MakeReference(Member(storage, field.FieldJsName),
                            field.FieldIsStruct, field.Marshal), instruction);
                    case BoundStoreField { ReceiverIsByRef: true } store:
                        var value = Translate(instruction.Children[1], store.FieldMarshal.Kind == ValueKind.Boolean
                            ? ExpressionUse.Boolean : ExpressionUse.Value);
                        return new(WriteStorage(Member(storage, store.FieldJsName),
                            value, store.NeedsClone, store.FieldMarshal), instruction);
                }
            }
            if (instruction.Operation is BoundLoadField { ReceiverIsByRef: false } fieldLoad && KnownNonNull(instruction.Children[0]))
                return new(Clone(Member(Lower(instruction.Children[0]), fieldLoad.FieldJsName), fieldLoad.NeedsClone), instruction);
            if (instruction.Operation is BoundStoreField { ReceiverIsByRef: false } fieldStore && KnownNonNull(instruction.Children[0]))
            {
                var operands = TranslateOperands(instruction);
                return new(WriteStorage(Member(operands[0], fieldStore.FieldJsName),
                    operands[1], fieldStore.NeedsClone, fieldStore.FieldMarshal), instruction);
            }
            // ldlen 是非负整数。托管向量的长度已经落在 Int32 范围内。
            if (instruction is { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 },
                Children: [Instruction { Operation: BoundArrayLength } length] })
                return new(Lower(length), instruction);
            if (instruction.Operation is BoundArrayLength && KnownNonNull(instruction.Children[0]))
                return new(Member(Lower(instruction.Children[0]), "length"), instruction);
            return new(RenderSemantic(instruction.Operation, TranslateOperands(instruction)), instruction);
        }

        private bool KnownNonNull(ILInstruction value, int depth = 0) => depth < 12 && value switch
        {
            LdLoc { Variable: { Kind: VariableKind.Parameter, Index: 0, StoreCount: 0, AddressCount: 0 } }
                when writer.NonNullThis => true,
            Instruction { Operation: BoundNewObj or BoundNewArray or BoundNewException or BoundLoadConst { Value: string }
                or BoundBox { AlwaysAllocates: true } } or
                Instruction { Operation: BoundCall { Target: IrHostCallTarget
                    { Member.Operation: Metadata.HostOperation.Literal } } } or
                DelegateValue or ExpressionFactoryValue or LdLoc { NonNull: true } => true,
            OrderedValue ordered => KnownNonNull(ordered.Children[^1], depth + 1),
            NullCoalescingStore or NullCoalescingValue => KnownNonNull(value.Children[1], depth + 1),
            // castclass 成功时保留原引用。非空输入至多引发类型异常，不能在成功路径变成 null。
            Instruction { Operation: BoundCastClass, Children: [var source] } => KnownNonNull(source, depth + 1),
            ConditionalValue c => KnownNonNull(c.WhenTrue, depth + 1) && KnownNonNull(c.WhenFalse, depth + 1),
            LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var definition] } } =>
                KnownNonNull(definition.Value, depth + 1),
            _ => false
        };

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
            // Use the destination representation at typed stores. Do not infer
            // a Boolean requirement from the i4 verification type alone.
            var booleanOperand = instruction.Operation switch
            {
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
                var value = LowerBoolean(left);
                expression = constant.Value is 0 ? BooleanValue(Negate(value)) : value;
                return true;
            }
            if (left is Instruction { Operation: BoundLoadConst { Value: 0 or 1 } } && BooleanFacts.IsNormalized(right))
                return TryBooleanComparison(right, left, out expression);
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
            var missingFirst = conditional.Test.End is Predicate { ConditionType: StackType.Object, BranchWhenTrue: true };
            var condition = LowerCondition(conditional.Test, !missingFirst);
            if (condition is BooleanLiteral literal)
            {
                var selected = literal.Value != missingFirst ? conditional.WhenTrue : conditional.WhenFalse;
                return new(Translate(selected, use), conditional, use);
            }
            var yes = Translate(conditional.WhenTrue, use);
            var no = Translate(conditional.WhenFalse, use);
            if (missingFirst) (yes, no) = (no, yes);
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
                result = condition is UnaryExpression { Operator: Operator.LogicalNot } inverted
                    ? new ConditionalExpression(inverted.Argument, no, yes)
                    : new ConditionalExpression(condition, yes, no);
                // A value-context conditional keeps the exact values of both arms.
                representation = ExpressionUse.Value;
            }
            return new(result, conditional, representation);
        }

        public Expression LowerCondition(Transfer transfer, bool positive)
        {
            var operands = transfer.Children;
            Expression expression;
            if (operands is [LogicalTest logical])
            {
                expression = Logical(logical.And == positive ? Operator.LogicalAnd : Operator.LogicalOr,
                    LowerCondition(logical.Left, positive),
                    LowerCondition(logical.Right, logical.RightPositive == positive));
            }
            else if (transfer.End is Comparison { OperandType: StackType.Int32 } integer)
            {
                expression = CompareInt32(integer.Kind, operands[0], operands[1], positive);
            }
            else if (transfer.End is Predicate { ConditionType: StackType.Object } reference)
            {
                bool present = reference.BranchWhenTrue == positive;
                expression = operands[0] is Instruction { Operation: BoundIsInst }
                    ? Binary(present ? Operator.StrictInequality : Operator.StrictEquality, Lower(operands[0]), new NullLiteral("null"))
                    : NullishTest(Lower(operands[0]), present);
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

        private Expression CompareInt32(IrCmpKind kind, ILInstruction left, ILInstruction right, bool positive)
        {
            if (kind is IrCmpKind.Eq or IrCmpKind.NeUn && TryBooleanComparison(left, right, out var condition))
                return (kind == IrCmpKind.Eq) == positive ? condition : Negate(condition);
            if (kind == IrCmpKind.GtUn && right is Instruction { Operation: BoundLoadConst { Value: 0 } })
                return Binary(positive ? Operator.StrictInequality : Operator.StrictEquality, Signed(left), Integer(0));
            var op = ComparisonOperator(kind, positive);
            return IsUnsignedOrUnordered(kind)
                ? Binary(op, Uint32Value(Lower(left)), Uint32Value(Lower(right)))
                : Binary(op, Signed(left), Signed(right));
        }

        private Expression Signed(ILInstruction operand) =>
            operand is Instruction { Operation: BoundLoadConst { Value: int } } ||
            operand is LdLoc load && IsSignedStorage(load.Variable) ? Lower(operand) : Int32Value(Lower(operand));

        // An i4 stack type alone also admits JS booleans and unsigned values.
        // Check the entry representation and every surviving definition.
        public bool IsSignedStorage(ILVariable variable)
        {
            if (variable.StackType != StackType.Int32 || variable.AddressCount != 0 ||
                (variable.Definitions?.Count ?? 0) != variable.StoreCount) return false;
            var initial = variable.Kind switch
            {
                VariableKind.Parameter => isExport && function.Method.Parameters[variable.Index].Marshal.Kind
                    is ValueKind.Int32 or ValueKind.UInt32,
                VariableKind.Local => function.Method.Locals[variable.Index].Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32,
                _ => variable.DeclareAtStore
            };
            if (!initial) return false;
            if (variable.Definitions is null) return true;
            foreach (var store in variable.Definitions)
            {
                if (store.Value is LdLoc { Variable: { Kind: VariableKind.Parameter, StoreCount: 0 } parameter } &&
                    IsSignedStorage(parameter)) continue;
                if (store.Value is Instruction { Operation: BoundLoadConst { Value: int } or
                    BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Mul or
                        IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn }
                    or BoundUnary { Type: StackType.Int32, Op: IrUnaryOp.Neg or IrUnaryOp.Not } }
                    or ShortCircuitValue) continue;
                return false;
            }
            return true;
        }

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
            IrNamedReferenceTarget named => new Identifier(named.Name),
            IrMemberReferenceTarget member => Member(new Identifier(imports.TypeName(member.ReceiverTypeKey)), member.MemberName),
            _ => throw new InvalidOperationException($"Unknown reference target {target.GetType().Name}.")
        };
    }
}
