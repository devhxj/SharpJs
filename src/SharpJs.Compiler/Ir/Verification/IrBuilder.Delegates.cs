using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerLoadFunction(ref LowerContext ctx, IlInstruction insn, bool isVirtual)
    {
        int? virtRecvSlot = null;
        if (isVirtual)
        {
            if (!ctx.TryPop(insn, out var recvSlot, out _)) return false;
            virtRecvSlot = recvSlot;
        }

        var handle = ReadMethodHandle(ref ctx, insn, out var methodArgs);
        if (ResolveMethod(ref ctx, insn, handle, methodArgs) is not { } method)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了未解析的方法指针（0x{insn.Operand.Token:X8}）。");

        var (targetAsm, targetHandle, methodName, sig, declaringType, targetInst, fullSig) = method;
        if (FrameworkAssembly.IsFramework(targetAsm.Name) &&
            !(isVirtual && MethodDispatch.IsResourceSlot(targetAsm, declaringType, methodName, sig)))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 不支持对框架方法取委托指针：{fullSig}。");

        var methodKey = $"{ctx.Set.IndexOf(targetAsm)}:{MetadataTokens.GetToken(targetHandle)}:{targetInst.Key}";
        if (!sig.Header.IsInstance && ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(targetAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
            var jsName = TypePlan.ModuleMethodName(targetModule, targetHandle, methodName, targetInst.MethodArgs, ctx.Formatter);
            ctx.Ops.Add(new IrLoadFunction(
                ctx.Push(StackType.NativeInt),
                IsInstance: false,
                methodKey,
                IsVirtual: false,
                VirtualReceiverSlot: null,
                isCross ? targetModule.OutputPath : null,
                isCross,
                jsName,
                InternalTypeJsName: null,
                NeedsTypesImport: false));
            return true;
        }

        var typeJs = TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs);
        var mangled = MethodDispatch.SlotName(ctx.Set, targetAsm, targetHandle, methodName, sig, targetInst, ctx.Formatter);
        ctx.Ops.Add(new IrLoadFunction(
            ctx.Push(StackType.NativeInt),
            sig.Header.IsInstance,
            methodKey,
            isVirtual,
            virtRecvSlot,
            FromModulePath: null,
            IsCrossModule: false,
            mangled,
            typeJs,
            NeedsTypesImport: ctx.Scope.NeedsTypeImports && (!isVirtual || !sig.Header.IsInstance)));
        return true;
    }

    private static bool? TryLowerDelegateRuntimeCall(ref LowerContext ctx, IlInstruction insn, TypeInfo declaringType,
        string methodName, MethodSignature<TypeInfo> sig)
    {
        if (!sig.Header.IsInstance || methodName != "Invoke" ||
            !TypeFacts.IsDelegateType(ctx.Set, ctx.OwnerAssembly, declaringType, ctx.Formatter)) return null;
        if (!TryPopArgs(ref ctx, insn, sig.ParameterTypes.Length, out var args) ||
            !ctx.TryPop(insn, out var delSlot, out _)) return false;
        if (sig.ReturnType.Display == "void")
        {
            ctx.Ops.Add(new IrInvokeDelegate(null, null, delSlot, [.. args]));
            return true;
        }
        var clone = TypeFacts.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
        var stack = clone ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, sig.ReturnType);
        var slot = ctx.Push(stack, sig.ReturnType.Display == "float32", clone, exactType: sig.ReturnType);
        ctx.Ops.Add(new IrInvokeDelegate(slot, stack, delSlot, [.. args], CloneReturn: clone));
        return true;
    }
}
