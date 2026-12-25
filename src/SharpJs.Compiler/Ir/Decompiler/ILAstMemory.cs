using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;
using IL = ICSharpCode.Decompiler.IL;
using IrInstruction = SharpJs.Compiler.Ir.ILAst.ILInstruction;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    private sealed partial class Expressions
    {
        private IrInstruction MemoryCall(IL.ILInstruction node, RuntimeOp operation, StackType? result,
            List<StLoc> prefix, params IL.ILInstruction[] arguments) =>
            Apply(node, new BoundRuntimeCall(result, operation, arguments.Length, false), arguments, prefix);

        protected override IrInstruction VisitLocAlloc(IL.LocAlloc inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryLocAlloc, StackType.NativeInt, prefix, inst.Argument);

        protected override IrInstruction VisitLocAllocSpan(IL.LocAllocSpan inst, List<StLoc> prefix)
        {
            var element = inst.Type.TypeArguments.Count == 1 ? TypeName(inst.Type.TypeArguments[0]) : null;
            var tag = element is null ? "System.Byte" : TypePlan.RuntimeTypeTag(element);
            var size = MemoryLayout.ElementSize(tag);
            if (size == 0) throw new Rejected(inst, "unverified span element width");
            var origin = owner.Origin(inst);
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryLocAllocSpan, 3, false), origin,
                Read(inst.Argument, prefix),
                Constant(size, StackType.Int32, origin),
                Constant(tag, StackType.Object, origin));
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
            var width = MemoryLayout.ElementSize(TypePlan.RuntimeTypeTag(TypeName(inst.Type)));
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
            return Operation(new BoundRuntimeCall(StackType.ValueType, RuntimeOp.MemoryMakeRefAny, 2, false), origin,
                Read(inst.Argument, prefix), Constant(TypePlan.RuntimeTypeTag(TypeName(inst.Type)), StackType.Object, origin));
        }

        protected override IrInstruction VisitRefAnyType(IL.RefAnyType inst, List<StLoc> prefix) =>
            MemoryCall(inst, RuntimeOp.MemoryRefAnyType, StackType.ValueType, prefix, inst.Argument);

        protected override IrInstruction VisitRefAnyValue(IL.RefAnyValue inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            return Operation(new BoundRuntimeCall(StackType.ManagedRef, RuntimeOp.MemoryRefAnyValue, 2, false), origin,
                Read(inst.Argument, prefix), Constant(TypePlan.RuntimeTypeTag(TypeName(inst.Type)), StackType.Object, origin));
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
            StackType? result = inst.ResultType == IL.StackType.Void ? null : Representation(inst.ResultType);
            var operation = new BoundRuntimeCall(result, RuntimeOp.MemoryCallIndirect, args.Length, false)
            {
                ElementTag = inst.IsInstance ? "instance" : null
            };
            return Operation(operation, origin, args);
        }

        protected override IrInstruction VisitArglist(IL.Arglist inst, List<StLoc> prefix)
        {
            var origin = owner.Origin(inst);
            var fixedCount = owner.Method.Parameters.Length - (owner.Method.IsInstance ? 1 : 0);
            return Operation(new BoundRuntimeCall(StackType.Object, RuntimeOp.MemoryArglist, 1, false), origin,
                Constant(fixedCount, StackType.Int32, origin));
        }

        private static TypeInfo TypeName(ICSharpCode.Decompiler.TypeSystem.IType type) =>
            new(type.FullName, TypeSource.Other);

    }

    private sealed partial class Statements
    {
        protected override Flow VisitPinnedRegion(IL.PinnedRegion inst)
        {
            List<StLoc> stores = [];
            var init = expressions.Read(inst.Init, stores);
            var origin = owner.Origin(inst) ?? init.Origin;
            var binding = owner.Variable(inst.Variable);
            var pointer = Operation(new BoundRuntimeCall(binding.StackType, RuntimeOp.MemoryPinnedReference, 1, false), origin, init);
            stores.Add(new StLoc(binding, pointer, origin));
            var body = Visit(inst.Body);
            return new Sequence(Group(stores), body);
        }
    }
}
