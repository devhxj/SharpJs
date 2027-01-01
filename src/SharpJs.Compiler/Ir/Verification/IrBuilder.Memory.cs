using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? TryLowerMemoryInstruction(ref LowerContext ctx, IlInstruction insn)
    {
        switch (insn.OpCode)
        {
            case ILOpCode.Localloc:
            {
                var size = ctx.Pop();
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.NativeInt), StackType.NativeInt, RuntimeOp.MemoryLocAlloc, [size]));
                return true;
            }
            case ILOpCode.Cpblk:
            {
                var size = ctx.Pop();
                var source = ctx.Pop();
                var destination = ctx.Pop();
                ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryBlockCopy, [destination, source, size]));
                return true;
            }
            case ILOpCode.Initblk:
            {
                var size = ctx.Pop();
                var value = ctx.Pop();
                var destination = ctx.Pop();
                ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryBlockInit, [destination, value, size]));
                return true;
            }
            case ILOpCode.Sizeof:
            {
                var type = OperandType(ref ctx, insn);
                if (MemoryLayout.Resolve(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } layout)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"Cannot determine managed layout for sizeof({type.Display}).");
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, layout.Size));
                return true;
            }
            case ILOpCode.Mkrefany:
            {
                var type = OperandType(ref ctx, insn);
                var reference = ctx.Pop();
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ValueType), StackType.ValueType, RuntimeOp.MemoryMakeRefAny,
                    [reference, LiteralArgument(ref ctx, VerifiedTypeToken.Resolve(ctx.Set, ctx.Formatter, type))]));
                return true;
            }
            case ILOpCode.Refanytype:
            {
                var reference = ctx.Pop();
                // 与 refanyval 共用运行时的空引用及 TypedReference 形态检查，保留异常发生的路径。
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ValueType), StackType.ValueType, RuntimeOp.MemoryRefAnyType, [reference]));
                return true;
            }
            case ILOpCode.Refanyval:
            {
                var type = OperandType(ref ctx, insn);
                var reference = ctx.Pop();
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ManagedRef, exactType: type), StackType.ManagedRef, RuntimeOp.MemoryRefAnyValue,
                    [reference, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(type))]));
                return true;
            }
            case ILOpCode.Calli:
                return LowerCallIndirect(ref ctx, insn);
            case ILOpCode.Arglist:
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
        var signature = ctx.Members.IndirectCall((StandaloneSignatureHandle)insn.Entity);
        var count = ArgumentCount(signature);
        var args = new int[count + 1];
        args[0] = ctx.Pop();
        for (var i = count - 1; i >= 0; i--)
            args[i + 1] = ctx.Pop();
        var returnType = signature.ReturnType;
        StackType? result = returnType == TypeInfo.Void ? null :
            StorageStack(ctx.Formatter, returnType, TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter));
        int? slot = result is { } type ? ctx.Push(type, exactType: returnType) : null;
        ctx.Ops.Add(new IrRuntimeCall(slot, result, RuntimeOp.MemoryCallIndirect, [.. args])
            { PointerSignature = StaticPointerSignature.FromCall(signature) });
        return true;
    }

    private static bool? MemoryCall(ref LowerContext ctx, RawCall call, bool create)
    {
        var parent = call.Parent;
        var match = MemoryCallMatcher.Match(ctx.Set, parent, call.Name, call.Signature);
        switch (match.Protocol)
        {
            case MemoryProtocol.TaskReferenceSpan:
                return LowerProtocolCall(ref ctx, call, RuntimeOp.TaskReferenceSpan, create);
            case MemoryProtocol.SpanFromPointer:
            {
                var args = ctx.PopArguments(2);
                var element = ctx.Formatter.EnumStorage(match.Element!) ?? match.Element!;
                var scalar = PrimitiveStorage.FromType(element);
                var storage = scalar.IsPrimitive ? null :
                    BinaryStorage.Describe(ctx.Set, ctx.OwnerAssembly, ctx.Formatter, ctx.Session.MemberNames, ctx.Bindings, element);
                if (!scalar.IsPrimitive && storage == null)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported pointer span element {element.Display}.");
                int span = ctx.Push(StackType.ValueType, isStruct: true, exactType: parent);
                ctx.Ops.Add(storage == null
                    ? new IrRuntimeCall(span, StackType.ValueType, RuntimeOp.MemorySpanFromPointer, [.. args])
                        { ElementTag = TypeFacts.RuntimeTypeTag(element) }
                    : new IrRuntimeCall(span, StackType.ValueType, RuntimeOp.MemoryStructSpan, [.. args]) { Storage = storage });
                return create || StoreConstructedValue(ref ctx, parent);
            }
            case MemoryProtocol.GetPinnableReference:
                return LowerProtocolCall(ref ctx, call, RuntimeOp.MemoryGetPinnableReference, false);
            case MemoryProtocol.ArgIteratorCreate:
                return LowerProtocolCall(ref ctx, call, RuntimeOp.MemoryArgIteratorCreate, create);
            case MemoryProtocol.ArgIteratorNext:
                return LowerProtocolCall(ref ctx, call, RuntimeOp.MemoryArgIteratorNext, create);
            case MemoryProtocol.ArgIteratorRemainingCount:
                return LowerProtocolCall(ref ctx, call, RuntimeOp.MemoryArgIteratorCount, create);
            default:
                return null;
        }
    }
}
