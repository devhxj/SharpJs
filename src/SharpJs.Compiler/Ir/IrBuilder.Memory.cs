using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool IsMemoryInstruction(string m) => m is
        "localloc" or "cpblk" or "initblk" or "sizeof" or "mkrefany" or "refanytype" or "refanyval" or "calli" or "arglist";

    private static bool TryLowerMemoryInstruction(ref LowerContext ctx, IlInstruction insn, out bool handled)
    {
        handled = true;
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
                var type = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (MemoryLayout.Resolve(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } layout)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"Cannot determine managed layout for sizeof({type.Display}).");
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, layout.Size));
                return true;
            }
            case "mkrefany":
            {
                var type = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var reference, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ValueType), StackType.ValueType, RuntimeOp.MemoryMakeRefAny,
                    [reference, LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type))]));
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
                var type = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var reference, out _)) return false;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ManagedRef, exactType: type), StackType.ManagedRef, RuntimeOp.MemoryRefAnyValue,
                    [reference, LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type))]));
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
                handled = false;
                return false;
        }
    }

    private static bool LowerCallIndirect(ref LowerContext ctx, IlInstruction insn)
    {
        if (ctx.OwnerAssembly.Metadata.EntityHandleOrNull(insn.Operand.Token) is not { Kind: HandleKind.StandaloneSignature } raw)
            return ctx.Error(DiagnosticIds.InvalidIL, $"calli 缺少有效签名 IL_{insn.Offset:X4}。");
        var signature = ctx.OwnerAssembly.Metadata.GetStandaloneSignature((StandaloneSignatureHandle)raw)
            .DecodeMethodSignature(ctx.Formatter, ctx.Inst);
        var count = signature.ParameterTypes.Length + (signature.Header.IsInstance ? 1 : 0);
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

    private static bool? MemoryCall(ref LowerContext ctx, IlInstruction instruction, bool create)
    {
        if (!TryReadRawCall(ref ctx, instruction, out var call) || HasBinding(ref ctx, call)) return null;
        var parent = call.Parent;
        var parameters = call.Signature.ParameterTypes;
        if (parent.Display == "System.MemoryExtensions" && call.Name == "AsSpan" &&
            parameters.Length is 1 or 3 && parameters[0].Display.EndsWith("[]", StringComparison.Ordinal))
            return LowerIntrinsic(ref ctx, instruction, call, parameters.Length == 1
                ? RuntimeOp.SpanFromArray : RuntimeOp.SpanFromSlice, false);
        if (parent.DefinitionName is "System.Span`1" or "System.ReadOnlySpan`1" && parent.Args is [var element])
        {
            if (call.Name == ".ctor" && parameters is [var reference] && reference.Display.EndsWith('&') &&
                element.DefinitionName is "System.Threading.Tasks.Task" or "System.Threading.Tasks.Task`1")
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.TaskReferenceSpan, create);
            if (call.Name == ".ctor" && parameters is [{ Display: "void*" or "native int" or "System.IntPtr" }, { Display: "int32" }])
            {
                if (!TryPopArgs(ref ctx, instruction, 2, out var args)) return false;
                var width = MemoryLayout.ElementSize(TypePlan.RuntimeTypeTag(element));
                if (width == 0) return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported pointer span element {element.Display}.");
                int size = LiteralArgument(ref ctx, width);
                int tag = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(element));
                AddRuntime(ref ctx, RuntimeOp.MemorySpanFromPointer, [.. args, size, tag], StackType.ValueType, parent);
                return create || StoreConstructedValue(ref ctx, instruction, parent);
            }
            if (call.Name == "GetPinnableReference" && parameters.IsEmpty)
                return LowerIntrinsic(ref ctx, instruction, call, RuntimeOp.MemoryGetPinnableReference, false);
        }
        if (parent.Display != "System.ArgIterator") return null;
        RuntimeOp? op = (call.Name, parameters.Length) switch
        {
            (".ctor", 1) => RuntimeOp.MemoryArgIteratorCreate,
            ("GetNextArg", 0) => RuntimeOp.MemoryArgIteratorNext,
            ("GetRemainingCount", 0) => RuntimeOp.MemoryArgIteratorCount,
            _ => null
        };
        return op == null ? null : LowerIntrinsic(ref ctx, instruction, call, op.Value, create);
    }
}
