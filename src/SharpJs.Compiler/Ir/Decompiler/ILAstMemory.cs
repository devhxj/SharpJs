using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;
using IL = ICSharpCode.Decompiler.IL;
using IrInstruction = SharpJs.Compiler.Ir.ILAst.ILInstruction;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    // fixed 清理写回 pinned local 的地址由固定协议直接消费，不会调用 ref.get/set。
    internal static bool IsNativeReference(IL.Conv conversion) =>
        conversion is { InputType: IL.StackType.I, ResultType: IL.StackType.Ref,
            Parent: not IL.StLoc { Variable.Kind: IL.VariableKind.PinnedLocal } };

    private sealed partial class Expressions
    {
        /// <summary>ILSpy 在原生地址进入 ref 槽时合成转换。按接收位置闭合元素类型，不能按地址的位宽读值。</summary>
        private IrInstruction NativeReference(IL.Conv conversion, IrInstruction address)
        {
            var compilation = owner.source.Function!.Method!.Compilation;
            IL.ILInstruction child = conversion;
            while (child.Parent is IL.IfInstruction choice) child = choice;
            // stackalloc 经常只留下 void*，元素类型来自 stloc、形参或 ref 返回签名。
            var expected = child.Parent switch
            {
                IL.StLoc store => store.Variable.Type,
                IL.Leave { IsLeavingFunction: true } => owner.source.Function.ReturnType,
                IL.CallInstruction call => call.GetParameter(child.ChildIndex)?.Type,
                IL.CallIndirect call => call.FunctionPointerType.ParameterTypes[call.Arguments.IndexOf(child)],
                IL.StObj store when store.Value == child => store.Type,
                _ => null
            };
            var element = expected is ByReferenceType reference ? reference.ElementType :
                (conversion.Argument.InferType(compilation) as PointerType)?.ElementType;
            if (element == null) throw new Rejected(conversion, "missing native reference element type");
            var type = owner.Types.Close(element);
            var storage = new TypeNameFormatter(owner.Types.Set).EnumStorage(type) ?? type;
            if (!PrimitiveStorage.FromType(storage).IsPrimitive)
            {
                var layout = owner.session?.Storage(storage) ?? throw new Rejected(conversion, "unsupported native reference layout");
                return Operation(new BoundRuntimeCall(StackType.ManagedRef, RuntimeOp.MemoryStructReference, 1, false)
                    { Storage = layout }, address.Origin, address);
            }
            return Operation(new BoundRuntimeCall(StackType.ManagedRef, RuntimeOp.MemoryReference, 1, false)
                { ElementTag = TypeFacts.RuntimeTypeTag(storage) }, address.Origin, address);
        }

        private IrInstruction MemoryCall(IL.ILInstruction node, RuntimeOp operation, StackType? result,
            List<StLoc> prefix, params IL.ILInstruction[] arguments) =>
            Apply(node, new BoundRuntimeCall(result, operation, arguments.Length, false), arguments, prefix);

        protected override IrInstruction VisitLocAlloc(IL.LocAlloc inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryLocAlloc, StackType.NativeInt, prefix, inst.Argument);

        protected override IrInstruction VisitLocAllocSpan(IL.LocAllocSpan inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var formatter = new TypeNameFormatter(owner.Types.Set);
            var type = inst.Type.TypeArguments.Count == 1 ? owner.Types.Close(inst.Type.TypeArguments[0])
                : formatter.GetPrimitiveType(System.Reflection.Metadata.PrimitiveTypeCode.Byte);
            var element = formatter.EnumStorage(type) ?? type;
            var count = Read(inst.Argument, prefix);
            if (PrimitiveStorage.FromType(element).IsPrimitive)
                return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryLocAllocSpan, 1, false)
                    { ElementTag = TypeFacts.RuntimeTypeTag(element) }, origin, count);

            // ILSpy 将 localloc 和 Span(void*, int) 合并后只留下元素数。结构体仍需复用指针构造器的
            // 字节布局与释放协议，且有副作用的长度不能在分配和创建窗口时各求值一次。
            var layout = owner.session?.Storage(element) ?? throw new Rejected(inst, "unverified span element width");
            if (count is not Instruction { Operation: BoundLoadConst })
                count = owner.Snapshot(count, prefix, "stack allocation length");
            var bytes = Operation(new BoundBinary(StackType.NativeInt, IrBinaryOp.MulOvfUn, false), origin,
                count, Constant(layout.Size, StackType.NativeInt, origin));
            var address = Operation(new BoundRuntimeCall(StackType.NativeInt, RuntimeOp.MemoryLocAlloc, 1, false), origin, bytes);
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryStructSpan, 2, false)
                { Storage = layout }, origin, address, count);
        }

        protected override IrInstruction VisitCpblk(IL.Cpblk inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryBlockCopy, null, prefix, inst.DestAddress, inst.SourceAddress, inst.Size);

        protected override IrInstruction VisitInitblk(IL.Initblk inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryBlockInit, null, prefix, inst.Address, inst.Value, inst.Size);

        protected override IrInstruction VisitGetPinnableReference(IL.GetPinnableReference inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryGetPinnableReference, StackType.ManagedRef, prefix, inst.Argument);

        protected override IrInstruction VisitSizeOf(IL.SizeOf inst, List<StLoc> prefix)
        {
            if (owner.Site(inst) is [BoundLoadConst { Type: StackType.Int32 } size])
                return Operation(size, owner.Origin(inst));
            var width = MemoryLayout.ElementSize(owner.Types.Tag(inst.Type));
            return width > 0 ? Constant(width, StackType.Int32, owner.Origin(inst))
                : throw new Rejected(inst, "missing verified layout");
        }

        protected override IrInstruction VisitLdStrUtf8(IL.LdStrUtf8 inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryUtf8, 1, false), origin,
                Constant(inst.Value, StackType.Object, origin));
        }

        protected override IrInstruction VisitMakeRefAny(IL.MakeRefAny inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var type = VerifiedTypeToken.Resolve(owner.Types.Set, new TypeNameFormatter(owner.Types.Set), owner.Types.Close(inst.Type));
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryMakeRefAny, 2, false), origin,
                Read(inst.Argument, prefix), TypeLiteral(type, origin));
        }

        protected override IrInstruction VisitRefAnyType(IL.RefAnyType inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryRefAnyType, StackType.ValueType, prefix, inst.Argument);

        protected override IrInstruction VisitRefAnyValue(IL.RefAnyValue inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            return Operation(new BoundRuntimeCall(StackType.ManagedRef, RuntimeOp.MemoryRefAnyValue, 2, false), origin,
                Read(inst.Argument, prefix), Constant(owner.Types.Tag(inst.Type), StackType.Object, origin));
        }

        protected override IrInstruction VisitCallIndirect(IL.CallIndirect inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            // ECMA-335 puts the function pointer above all arguments. JS
            // resolves a callee first, so preserve the original argument reads.
            var args = new IrInstruction[inst.Arguments.Count + 1];
            for (int i = 0; i < inst.Arguments.Count; i++)
                args[i + 1] = owner.Snapshot(Read(inst.Arguments[i], prefix), prefix, "calli argument");
            args[0] = Read(inst.FunctionPointer, prefix);
            // calli 的签名已解码为闭合存储类型，枚举和结构体必须沿用验证时的栈表示。
            if (owner.Site(inst) is not [BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect } operation] ||
                operation.Arity != args.Length)
                throw new Rejected(inst, "missing verified calli signature");
            return Operation(operation, origin, args);
        }

        protected override IrInstruction VisitArglist(IL.Arglist inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var fixedCount = owner.Method.Parameters.Length - (owner.Method.IsInstance ? 1 : 0);
            return Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.MemoryArglist, 1, false), origin,
                Constant(fixedCount, StackType.Int32, origin));
        }
    }

    private sealed partial class Statements
    {
        protected override Flow VisitPinnedRegion(IL.PinnedRegion inst)
        {
            List<StLoc> stores = [];
            var init = expressions.Read(inst.Init, stores);
            var origin = owner.Origin(inst) ?? init.Origin;
            var binding = owner.Variable(inst.Variable);
            // ILSpy 会消去 fixed 入口的 conv.u。应从固定变量的闭合指针类型恢复元素宽度，
            // 不从数组第一个值推断布局（空数组、切片和默认元素都必须可固定）。
            BinaryStorage? layout = null;
            if (inst.Variable.Type is PointerType { ElementType: { } element } && !element.IsKnownType(KnownTypeCode.Void))
                layout = owner.session?.Storage(owner.Types.Close(element));
            var pointer = Operation(new BoundRuntimeCall(binding.StackType, RuntimeOp.MemoryPinnedReference, 1, false)
                { Storage = layout }, origin, init);
            // 固定表达式的副作用先完成。记下进入 fixed 时的帧边界，避免循环、
            // continue 和异常路径把每次固定的数组都保留到函数退出。
            var mark = owner.Snapshot(Operation(new BoundRuntimeCall(StackType.Int32, RuntimeOp.MemoryMark, 0, false),
                origin), stores, "fixed region");
            stores.Add(new StLoc(binding, pointer, origin));
            var body = Visit(inst.Body);
            var clause = FindFinally(inst.Body);
            // ILSpy 可以把编译器生成的清空 pinned local 的 finally 吸收到 PinnedRegion。
            // 其余清理仍归原始异常表，不能因为覆盖同一范围就吞掉外层 finally。
            if (clause != null)
            {
                var handler = owner.Sites.Where(p => p.Key >= clause.HandlerOffset &&
                        p.Key < clause.HandlerOffset + clause.HandlerLength).SelectMany(p => p.Value).ToArray();
                if (handler.Any(op => op is BoundStoreLocal) &&
                    handler.All(op => op is BoundLoadConst { Value: null or 0 } or BoundConv or BoundStoreLocal or BoundEndFinally))
                    Clauses.Add(clause.Index);
            }
            var release = Operation(new BoundRuntimeCall(null, RuntimeOp.MemoryRelease, 2, false),
                origin, mark, Constant(true, StackType.Int32, origin));
            var cleanup = Group([new StLoc(null, release, origin)]);
            return new Sequence(Group(stores), new Protected(body, [], cleanup)
            {
                Search = owner.plan?.SearchBeforeCleanup == true
            });
        }
    }
}
