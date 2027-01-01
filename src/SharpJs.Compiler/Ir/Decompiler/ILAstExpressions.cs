using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    /// <summary>翻译值表达式，将必须先执行的操作按 CIL 求值顺序写入当前前缀。</summary>
    /// <remarks>短路分支和延迟实参由 Lazy 独占前缀。提前并入外层会在未选中的分支触发副作用。</remarks>
    private sealed partial class Expressions(ILAstTranslation owner) : IL.ILVisitor<List<StLoc>, ILInstruction>
    {
        private int depth;
        internal ILInstruction Read(IL.ILInstruction node, List<StLoc> prefix)
        {
            if (treeConstruction != null && !node.ILRangeIsEmpty &&
                node is IL.CallInstruction or IL.LdObj or IL.BinaryNumericInstruction or IL.NewArr or
                    IL.LdLoc { Variable.IsSingleDefinition: false })
                return ReadTreeConstant(node, treeConstruction);
            owner.visited.Add(node.GetType().Name);
            depth++;
            try
            {
                var value = node.AcceptVisitor(this, prefix);
                return depth % 32 == 0 && value is Instruction { Operation: BoundBinary or BoundUnary or BoundConv }
                    ? owner.Snapshot(value, prefix, "depth limit") : value;
            }
            finally { depth--; }
        }

        internal ILInstruction Lazy(IL.ILInstruction node)
        {
            List<StLoc> prefix = [];
            var value = Read(node, prefix);
            RejectLazySuspension(node, prefix);
            return prefix.Count == 0 ? value : new OrderedValue(prefix, value);
        }

        // 短路右臂和循环条件会成为逗号表达式，不能在这里提升包含 try 的挂起语句。
        private static void RejectLazySuspension(IL.ILInstruction node, List<StLoc> prefix)
        {
            if (prefix.Exists(s => s.Value is Instruction { Operation: BoundSuspend }))
                throw new Rejected(node, "conditional suspension requires a statement scope");
        }

        protected override ILInstruction Default(IL.ILInstruction inst, List<StLoc> prefix) =>
            throw new Rejected(inst, "unsupported expression");

        protected override ILInstruction VisitLdLoc(IL.LdLoc load, List<StLoc> prefix)
        {
            var origin = owner.Origin(load);
            if (treeParameters != null && treeParameters.TryGetValue(load.Variable, out var nameInTree))
                return new CapturedValue(nameInTree, origin, Representation(load.ResultType));
            if (owner.statements.Exceptions.Contains(load.Variable)) return Operation(new BoundLoadException(), origin);
            var variable = owner.Variable(load.Variable);
            // ILSpy 展开共享返回块时会把 stloc 和尾部 ldloc 的范围合到返回值上。
            // 合流值已在各前驱求值，合成的返回读取没有独立 CIL 站点。普通读取仍需
            // 核对原始站点上的捕获、引用和值复制，不能因为变量是栈槽就跳过验证。
            if (load is { Variable: { Kind: IL.VariableKind.StackSlot, StoreCount: > 1, AddressCount: 0 },
                    Parent: IL.Leave { IsLeavingFunction: true } } && !owner.source.OriginalRanges.ContainsKey(load))
                return new LdLoc(variable, origin);
            var op = owner.Site(load).LastOrDefault();
            if (op != null && owner.projection.Captures.TryGetValue(op, out var name) == true)
                return new CapturedValue(name, origin);
            if (op is BoundMakeRef { Target: IrThisReferenceTarget } reference)
                return Operation(reference, origin);
            var value = new LdLoc(variable, origin);
            return op is BoundLoadArg { NeedsClone: true } or BoundLoadLocal { NeedsClone: true }
                ? new CopyValue(value, variable.StackType, origin) : value;
        }

        protected override ILInstruction VisitLdLoca(IL.LdLoca address, List<StLoc> prefix)
        {
            var origin = owner.Origin(address);
            // ILSpy 会给按值读取的结构体补 ldloca。状态机恢复后它甚至带有原 ldloc 的 IL 范围。
            // 消费方的已验证表示决定是否需要地址，否则会误读引用包装器上的同名字段。
            if (address.Parent is IL.LdFlda { Parent: IL.LdObj read })
            {
                var synthetic = address.ILRangeIsEmpty && address.Variable.Kind == IL.VariableKind.StackSlot;
                var source = owner.Site(read).LastOrDefault();
                if (source is BoundLoadField { ReceiverIsByRef: false } field && (field.ReceiverIsValueType || synthetic) ||
                    synthetic && source is BoundRuntimeCall { Operation: RuntimeOp.TupleGet })
                    return new LdLoc(owner.Variable(address.Variable), origin);
            }
            return owner.Site(address).LastOrDefault() switch
            {
                BoundMakeRef reference => Operation(reference, origin),
                BoundLoadLocal or BoundLoadArg => new LdLoc(owner.Variable(address.Variable), origin) { IsAddress = true },
                // 例如结构体属性自增，ILSpy 可将 dup 拆成 getter 和 setter 各自的 ldloca。
                // 只复用本方法同一元数据局部已验证的取址规则，不能沿用其他生存期的值。
                null when address.ILRangeIsEmpty && owner.recovery == null &&
                    address.Variable is { Kind: IL.VariableKind.Local, Index: int index } &&
                    index != owner.projection.RemovedLocal && owner.projection.Addressed.TryGetValue(index, out var location) &&
                    owner.Variable(address.Variable) == owner.target.Locals[index] =>
                    Operation(location, origin ?? owner.Origin(address.Parent!)),
                _ => throw new Rejected(address, "unverified storage address")
            };
        }

        protected override ILInstruction VisitAddressOf(IL.AddressOf address, List<StLoc> prefix) => Read(address.Value, prefix);
        protected override ILInstruction VisitLdcI4(IL.LdcI4 c, List<StLoc> p) => Constant(c.Value, StackType.Int32, owner.Origin(c));
        protected override ILInstruction VisitLdcI8(IL.LdcI8 c, List<StLoc> p) => Constant(c.Value, StackType.Int64, owner.Origin(c));
        protected override ILInstruction VisitLdcF4(IL.LdcF4 c, List<StLoc> p) => Constant(c.Value, StackType.Float64, owner.Origin(c));
        protected override ILInstruction VisitLdcF8(IL.LdcF8 c, List<StLoc> p) => Constant(c.Value, StackType.Float64, owner.Origin(c));
        protected override ILInstruction VisitLdNull(IL.LdNull c, List<StLoc> p) => Constant(null, StackType.Object, owner.Origin(c));
        protected override ILInstruction VisitLdStr(IL.LdStr c, List<StLoc> p) => Constant(c.Value, StackType.Object, owner.Origin(c));

        protected override ILInstruction VisitDefaultValue(IL.DefaultValue inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var site = owner.Site(inst);
            if (site.Length == 0 && inst is { ILRangeIsEmpty: true, Parent: IL.StLoc store })
                site = owner.Site(store);
            if (site.LastOrDefault() is BoundInitObj init)
                return Operation(init with { IsRefCell = false }, origin);
            // 闭合泛型的 default(T) 可在验证时确定为标量零值或 null。ILSpy 仍将 T 标为 VT。
            if (site is [BoundLoadConst literal, BoundStoreIndirect])
                return Operation(literal, origin);
            // ILSpy 内联 default 后只保留值。复用验证过的整段构造过程（包括嵌套默认值），
            // 仅移除已消去的写回。若构造仍依赖外部操作数，Expand 会拒绝该变换。
            if (owner.Projection(inst).StoresFactoryResult(site))
                return Expand(inst, site[..^1], [], prefix);
            return inst.ResultType switch
            {
                IL.StackType.I4 => Constant(0, StackType.Int32, origin),
                IL.StackType.F4 or IL.StackType.F8 => Constant(0d, StackType.Float64, origin),
                IL.StackType.I => Constant(0, StackType.NativeInt, origin),
                IL.StackType.I8 => Constant(0L, StackType.Int64, origin),
                IL.StackType.Obj => Constant(null, StackType.Object, origin),
                IL.StackType.VT when inst.Type.IsKnownType(KnownTypeCode.NullableOfT) =>
                    Constant(null, StackType.ValueType, origin),
                IL.StackType.VT when inst.Type.IsKnownType(KnownTypeCode.Decimal) => DecimalConstant(0m, origin),
                _ => throw new Rejected(inst, "default requires a closed struct initializer")
            };
        }

        protected override ILInstruction VisitLdTypeToken(IL.LdTypeToken inst, List<StLoc> prefix) => Token(inst);
        protected override ILInstruction VisitLdMemberToken(IL.LdMemberToken inst, List<StLoc> prefix) => Token(inst);

        private Instruction Token(IL.ILInstruction node)
        {
            if (owner.Site(node) is not [BoundLoadConst token])
                throw new Rejected(node, "missing verified metadata handle");
            var origin = owner.Origin(node);
            return token.Value is VerifiedTypeToken type ? TypeLiteral(type, origin) : Operation(token, origin);
        }

        // RuntimeTypeHandle 与 Type 共享闭合身份。ldtoken 和 mkrefany 按同一套元数据登记分类。
        private static Instruction TypeLiteral(VerifiedTypeToken type, SourcePosition? origin) =>
            Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.TypeToken, 3, false), origin,
                Constant(type.Tag, StackType.Object, origin),
                Constant(type.ValueType ? 1 : 0, StackType.Int32, origin),
                Constant(type.Primitive ? 1 : 0, StackType.Int32, origin));

        protected override ILInstruction VisitCkfinite(IL.Ckfinite inst, List<StLoc> prefix) =>
            Apply(inst, new BoundRuntimeCall(null, RuntimeOp.CheckFinite, 1, false), [inst.Argument], prefix);

        protected override ILInstruction VisitLdcDecimal(IL.LdcDecimal inst, List<StLoc> prefix)
        {
            // ILSpy 把构造调用折叠为常量。只有已验证的框架适配能保证与运行时的 decimal 表示一致。
            if (!inst.ILRangeIsEmpty && owner.Site(inst).LastOrDefault() is BoundCall call &&
                call.Target is not IrBoundCallTarget { Binding.Scope: Bindings.BindingScope.Framework, Binding.SelfHosted.IsBuiltIn: true })
                throw new Rejected(inst, "preserve decimal construction without a verified framework adapter");
            return DecimalConstant(inst.Value, owner.Origin(inst));
        }

        // 直接传递 GetBits 顺序的四个有符号字，避免文本往返以及负零、尾随零丢失。
        private static Instruction DecimalConstant(decimal value, SourcePosition? origin)
        {
            var words = decimal.GetBits(value);
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.DecimalConstant, words.Length, false), origin,
                [.. words.Select(word => Constant(word, StackType.Int32, origin))]);
        }

        protected override ILInstruction VisitBinaryNumericInstruction(IL.BinaryNumericInstruction binary, List<StLoc> prefix)
        {
            var op = treeParameters != null ? TreeArithmetic(binary) : owner.Site(binary).LastOrDefault();
            if (binary.IsLifted && op is BoundBinary or BoundUnary)
                return Lift(binary, op is BoundBinary ? [binary.Left, binary.Right] : [binary.Right],
                    prefix, args => Operation(op, owner.Origin(binary), args));
            if (op is BoundUnary unary)
                return Operation(unary, owner.Origin(binary), Read(binary.Right, prefix));
            if (op is not BoundBinary) throw new Rejected(binary, "unverified numeric operation");
            if (op is BoundBinary { Type: StackType.NativeInt } native)
            {
                var args = Arguments([binary.Left, binary.Right], prefix);
                // 移位计数独立于被移位值的宽度，保持 i4 才能直接使用 CIL 的低六位。
                var operands = native.Op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn ? 1 : args.Length;
                for (int i = 0; i < operands; i++)
                    if (args[i].ResultType == StackType.Int32)
                        args[i] = Operation(new BoundConv(StackType.NativeInt, IrConvKind.I, StackType.Int32), args[i].Origin, args[i]);
                return Operation(op, owner.Origin(binary), args);
            }
            return Apply(binary, op, [binary.Left, binary.Right], prefix);
        }

        private Comparison ComparisonOf(IL.Comp c)
        {
            var type = Representation(c.InputType);
            // ILSpy 只为整数关系保留符号。引用的 cgt.un 以及条件反转后的 <=
            // 仍按空引用比较，即使右操作数来自调用而非字面量 ldnull。
            // 工厂恢复的中间算术只保留栈宽度。比较必须沿用运算数的符号。
            var unsigned = c.Sign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned ||
                treeParameters != null && c.Left is IL.BinaryNumericInstruction && IsUnsignedTreeValue(c.Left) ||
                type is StackType.Object or StackType.ManagedRef;
            var kind = c.Kind switch
            {
                IL.ComparisonKind.Equality => IrCmpKind.Eq,
                IL.ComparisonKind.Inequality => IrCmpKind.NeUn,
                IL.ComparisonKind.LessThan => unsigned ? IrCmpKind.LtUn : IrCmpKind.Lt,
                IL.ComparisonKind.LessThanOrEqual => unsigned ? IrCmpKind.LeUn : IrCmpKind.Le,
                IL.ComparisonKind.GreaterThan => unsigned ? IrCmpKind.GtUn : IrCmpKind.Gt,
                _ => unsigned ? IrCmpKind.GeUn : IrCmpKind.Ge
            };
            return new Comparison(type, kind);
        }

        protected override ILInstruction VisitComp(IL.Comp compare, List<StLoc> prefix)
        {
            if (compare.IsLifted)
                return Lift(compare, [compare.Left, compare.Right], prefix, args =>
                    new ComparisonValue(new Transfer(ComparisonOf(compare), args, owner.Origin(compare))));
            // ConditionDetection can invert cgt to <= while retaining its IL
            // range. Only the transformed comparison describes its polarity.
            return new ComparisonValue(Test(compare, prefix));
        }

        internal Transfer Test(IL.ILInstruction node, List<StLoc> prefix, bool positive = true)
        {
            owner.visited.Add(node.GetType().Name);
            var origin = owner.Origin(node);
            if (positive && node is IL.MatchInstruction pattern &&
                Read(pattern, prefix) is ComparisonValue { Children: [Transfer match] }) return match;
            if (node is IL.Comp { IsLifted: false } c)
            {
                if (c.Right is IL.LdcI4 { Value: 0, ILRangeIsEmpty: true } &&
                    c.Kind is IL.ComparisonKind.Equality or IL.ComparisonKind.Inequality)
                    return Test(c.Left, prefix, positive == (c.Kind == IL.ComparisonKind.Inequality));
                // ILSpy can drop the unsigned sign of an object cgt.un.
                // With an explicit ldnull this is still a presence test,
                // including when the comparison itself is returned as I4.
                if (c.Right is IL.LdNull &&
                    c.Kind is IL.ComparisonKind.Equality or IL.ComparisonKind.Inequality or IL.ComparisonKind.GreaterThan)
                {
                    var operand = Read(c.Left, prefix);
                    // ILSpy 会把 box T 和空值测试合并成 comp.vt。闭合后 0、false 均有值。
                    if (KnownPresence(operand, prefix) is { } present)
                        return new Transfer(new Predicate(positive == (c.Kind != IL.ComparisonKind.Equality)),
                            [Constant(present ? 1 : 0, StackType.Int32, origin)], origin);
                    return new Transfer(new Predicate(positive == (c.Kind != IL.ComparisonKind.Equality),
                        StackType.Object), [operand], origin ?? operand.Origin);
                }
                var children = Arguments([c.Left, c.Right], prefix);
                var branch = ComparisonOf(c);
                // 原生地址的零值为 0。ldftn 的非空值携带已绑定的方法，不能当作普通数值转换。
                // 有符号性不影响判零，cgt.un p, 0 与 p != 0 等价。保留地址计算的唯一一次求值。
                if (branch is { OperandType: StackType.NativeInt, Kind: IrCmpKind.Eq or IrCmpKind.NeUn or IrCmpKind.GtUn or IrCmpKind.LeUn } &&
                    children[1] is Instruction { Operation: BoundConv { Kind: IrConvKind.I or IrConvKind.U },
                        Children: [Instruction { Operation: BoundLoadConst { Value: 0 } }] })
                    return new Transfer(new Predicate(positive == (branch.Kind is IrCmpKind.NeUn or IrCmpKind.GtUn),
                        StackType.NativeInt), [children[0]], origin);
                var test = new Transfer(branch, children, origin);
                if (positive) return test;
                return new Transfer(new Predicate(false), [new ComparisonValue(test)], origin);
            }
            if (positive && node is IL.IfInstruction logical &&
                (logical.FalseInst is IL.LdcI4 { Value: 0 } || logical.TrueInst is IL.LdcI4 { Value: 1 }))
            {
                var and = logical.FalseInst is IL.LdcI4 { Value: 0 };
                var left = Test(logical.Condition, prefix);
                var right = LazyTest(and ? logical.TrueInst : logical.FalseInst);
                return new Transfer(new Predicate(true), [new LogicalTest(left, right, and, true)], origin);
            }
            var value = Read(node, prefix);
            return new Transfer(new Predicate(positive, value.ResultType ?? StackType.Int32), [value], origin);
        }

        /// <summary>只读取前一条语句写入的确定值，保留初始化副作用，不能越过可能通过别名写回的调用。</summary>
        private bool? KnownPresence(ILInstruction operand, List<StLoc> prefix)
        {
            if (operand is Instruction { Operation: BoundLoadConst literal }) return literal.Value != null;
            if (operand is not LdLoc { Variable: { Kind: VariableKind.Local } local } || prefix.Count == 0 ||
                prefix[^1] is not { Value: Instruction write } last) return null;
            if (last.Variable == local && write.Operation is BoundLoadConst constant) return constant.Value != null;
            if (last.Variable != null || write.Children is not [Instruction
                { Operation: BoundMakeRef { Target: IrLocalReferenceTarget target } address }, ..] ||
                owner.target.Locals[target.Index] != local) return null;
            if (write.Operation is BoundInitObj { IsRefCell: true }) return true;
            if (write.Operation is not BoundStoreIndirect) return null;
            if (address.ValueStorage != null && !NullableTypeInfo.IsNullable(owner.Method.Locals[target.Index].Type))
                return true;
            return write.Children[1] is Instruction { Operation: BoundLoadConst { Value: null } } ? false : null;
        }

        internal Transfer LazyTest(IL.ILInstruction node)
        {
            List<StLoc> prefix = [];
            var test = Test(node, prefix);
            if (prefix.Count == 0) return test;
            RejectLazySuspension(node, prefix);
            var value = new ComparisonValue(test);
            return new Transfer(new Predicate(true), [new OrderedValue(prefix, value)], test.Origin);
        }

        protected override ILInstruction VisitIfInstruction(IL.IfInstruction inst, List<StLoc> prefix)
        {
            var test = Test(inst.Condition, prefix);
            return BooleanFacts.Conditional(owner.target, test, Lazy(inst.TrueInst), Lazy(inst.FalseInst));
        }

        protected override ILInstruction VisitNullCoalescingInstruction(IL.NullCoalescingInstruction inst, List<StLoc> prefix) =>
            new NullCoalescingValue(Read(inst.ValueInst, prefix), Lazy(inst.FallbackInst), owner.Origin(inst));

        protected override ILInstruction VisitConv(IL.Conv inst, List<StLoc> prefix)
        {
            if (inst.IsLifted && owner.Site(inst).LastOrDefault() is BoundConv lifted)
                return Lift(inst, [inst.Argument], prefix, args => Operation(lifted, owner.Origin(inst), args));
            var arg = Read(inst.Argument, prefix);
            if (inst.ILRangeIsEmpty)
            {
                if (IsNativeReference(inst)) return NativeReference(inst, arg);
                // ILSpy 在合并边和操作数上补入的转换没有独立 CIL 位置。保留 Number 与
                // BigInt 之间的转换，否则同一条表达式会因选择了不同分支而改变类型。
                return ImplicitConversion(inst) is { } adaptation
                    ? Operation(adaptation, arg.Origin, arg) : arg;
            }
            if (owner.Site(inst).LastOrDefault() is BoundConv conversion)
            {
                if (conversion.Kind == IrConvKind.R4 && arg is Instruction { Operation: BoundConv { RoundToSingle: true } })
                    return arg;
                return Operation(conversion, owner.Origin(inst), arg);
            }
            if (owner.Site(inst).LastOrDefault() is BoundRuntimeCall { Operation: RuntimeOp.MemoryPinnedReference } pin)
                return Operation(pin, owner.Origin(inst), arg);
            throw new Rejected(inst, $"unverified numeric conversion {inst.InputType} -> {inst.TargetType} ({inst.Kind}, {owner.Site(inst).LastOrDefault()?.GetType().Name ?? "no site"})");
        }

        private ILInstruction Unary(IL.UnaryInstruction inst, List<StLoc> prefix)
        {
            var site = owner.Site(inst);
            var op = site.LastOrDefault();
            if (inst is IL.BitNot { IsLifted: true } && op is BoundUnary)
                return Lift(inst, [inst.Argument], prefix, args => Operation(op, owner.Origin(inst), args));
            var value = Read(inst.Argument, prefix);
            return op switch
            {
                BoundBox { ReferenceIdentity: true } or BoundCopy => value,
                BoundRuntimeCall => Expand(inst, site, [value], prefix),
                BoundUnary or BoundBox or BoundUnboxAny or BoundIsInst or BoundCastClass or BoundLoadFunction =>
                    Operation(op, owner.Origin(inst), value),
                _ => throw new Rejected(inst, "unverified unary operation")
            };
        }

        protected override ILInstruction VisitBitNot(IL.BitNot inst, List<StLoc> prefix) => Unary(inst, prefix);
        protected override ILInstruction VisitBox(IL.Box inst, List<StLoc> prefix) => Unary(inst, prefix);
        protected override ILInstruction VisitUnboxAny(IL.UnboxAny inst, List<StLoc> prefix) => Unary(inst, prefix);
        protected override ILInstruction VisitUnbox(IL.Unbox inst, List<StLoc> prefix) => Unary(inst, prefix);

        // ILReader inserts this on a constrained receiver. The verified closed
        // call target already distinguishes a managed pointer from its value.
        protected override ILInstruction VisitLdObjIfRef(IL.LdObjIfRef inst, List<StLoc> prefix) =>
            inst.Parent is IL.CallInstruction call && call.Arguments.FirstOrDefault() == inst
                ? Read(inst.Target, prefix) : throw new Rejected(inst, "unverified constrained receiver");
        protected override ILInstruction VisitIsInst(IL.IsInst inst, List<StLoc> prefix) => Unary(inst, prefix);
        protected override ILInstruction VisitCastClass(IL.CastClass inst, List<StLoc> prefix) => Unary(inst, prefix);
    }
}
