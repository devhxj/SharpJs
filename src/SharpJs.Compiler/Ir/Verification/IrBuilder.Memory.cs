using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? TryLowerMemoryInstruction(ref LowerContext ctx, IlInstruction insn)
    {
        switch (insn.OpCode.Mnemonic)
        {
            case "localloc":
            {
                if (!ctx.TryPop(insn, out var size, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.NativeInt), StackType.NativeInt, RuntimeOp.MemoryLocAlloc, [size]));
                return true;
            }
            case "cpblk":
            {
                if (!ctx.TryPop(insn, out var size, out _) || !ctx.TryPop(insn, out var source, out _) || !ctx.TryPop(insn, out var destination, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryBlockCopy, [destination, source, size]));
                return true;
            }
            case "initblk":
            {
                if (!ctx.TryPop(insn, out var size, out _) || !ctx.TryPop(insn, out var value, out _) || !ctx.TryPop(insn, out var destination, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryBlockInit, [destination, value, size]));
                return true;
            }
            case "sizeof":
            {
                var type = OperandType(ref ctx, insn);
                if (MemoryLayout.Resolve(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } layout)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"Cannot determine managed layout for sizeof({type.Display}).");
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, layout.Size));
                return true;
            }
            case "mkrefany":
            {
                var type = OperandType(ref ctx, insn);
                if (!ctx.TryPop(insn, out var reference, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ValueType), StackType.ValueType, RuntimeOp.MemoryMakeRefAny,
                    [reference, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(type))]));
                return true;
            }
            case "refanytype":
            {
                if (!ctx.TryPop(insn, out var reference, out var referenceState)) return false;
                if (referenceState.Type != StackType.ValueType)
                    return ctx.Error(DiagnosticIds.InvalidIL,
                        $"refanytype 需要 TypedReference 操作数（IL_{insn.Offset:X4}）。");
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ValueType), StackType.ValueType, RuntimeOp.MemoryRefAnyType, [reference]));
                return true;
            }
            case "refanyval":
            {
                var type = OperandType(ref ctx, insn);
                if (!ctx.TryPop(insn, out var reference, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ManagedRef, exactType: type), StackType.ManagedRef, RuntimeOp.MemoryRefAnyValue,
                    [reference, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(type))]));
                return true;
            }
            case "calli":
                return LowerCallIndirect(ref ctx, insn);
            case "arglist":
            {
                var fixedCount = ctx.Parameters.Length - (ctx.IsInstance ? 1 : 0);
                int count = LiteralArgument(ref ctx, fixedCount);
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, RuntimeOp.MemoryArglist, [count]));
                return true;
            }
            default:
                return null;
        }
    }

    private static bool LowerCallIndirect(ref LowerContext ctx, IlInstruction insn)
    {
        if (ctx.OwnerAssembly.Metadata.EntityHandleOrNull(insn.Operand.Token) is not { Kind: HandleKind.StandaloneSignature } raw)
            return ctx.Error(DiagnosticIds.InvalidIL, $"calli 缺少有效签名 IL_{insn.Offset:X4}。");
        var signature = ctx.OwnerAssembly.Metadata.GetStandaloneSignature((StandaloneSignatureHandle)raw)
            .DecodeMethodSignature(ctx.Formatter, ctx.Inst);
        var count = ArgumentCount(signature);
        var args = new int[count + 1];
        if (!ctx.TryPop(insn, out args[0], out _)) return false;
        for (var i = count - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out args[i + 1], out _)) return false;
        var returnType = signature.ReturnType;
        if (returnType.Display == "void")
        {
            ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryCallIndirect, [.. args]));
            return true;
        }
        var st = StackTypeOf(returnType);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(st, returnType.Display == "float32", exactType: returnType), st,
            RuntimeOp.MemoryCallIndirect, [.. args]));
        return true;
    }

    private static bool? MemoryCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create)
    {
        var parent = call.Parent;
        var match = MemoryCallMatcher.Match(parent, call.Name, call.Signature, call.MethodArgs);
        switch (match.Protocol)
        {
            case MemoryProtocol.SpanFromArray:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.SpanFromArray, false);
            case MemoryProtocol.SpanFromSlice:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.SpanFromSlice, false);
            case MemoryProtocol.TaskReferenceSpan:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.TaskReferenceSpan, create);
            case MemoryProtocol.SpanFromPointer:
            {
                if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return false;
                var element = match.Element!;
                var elementTag = TypeFacts.RuntimeTypeTag(element);
                var width = PrimitiveStorage.FromType(element).Width;
                if (width == 0) return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported pointer span element {element.Display}.");
                int size = LiteralArgument(ref ctx, width);
                int tag = LiteralArgument(ref ctx, elementTag);
                AddRuntime(ref ctx, RuntimeOp.MemorySpanFromPointer, [.. args, size, tag], StackType.ValueType, parent);
                return create || StoreConstructedValue(ref ctx, instruction, parent);
            }
            case MemoryProtocol.GetPinnableReference:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.MemoryGetPinnableReference, false);
            case MemoryProtocol.ArgIteratorCreate:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.MemoryArgIteratorCreate, create);
            case MemoryProtocol.ArgIteratorNext:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.MemoryArgIteratorNext, create);
            case MemoryProtocol.ArgIteratorRemainingCount:
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.MemoryArgIteratorCount, create);
            default:
                return null;
        }
    }
}
