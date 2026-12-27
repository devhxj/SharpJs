using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 核心库的 Object::.ctor 在已有对象上只消耗 this，newobj 则分配空对象。
    // 绑定键不含程序集范围，不能据此跳过用户定义的同名构造器。
    private static bool IsObjectConstructor(TypeInfo owner, string name, MethodSignature<TypeInfo> signature) =>
        name == ".ctor" && owner.DefinitionName == "System.Object" && owner.Args.IsEmpty &&
        FrameworkAssembly.IsCore(owner.DeclaredAssemblyName) &&
        signature.Header is { IsInstance: true, HasExplicitThis: false, IsGeneric: false,
            CallingConvention: SignatureCallingConvention.Default } &&
        signature.GenericParameterCount == 0 && signature.ParameterTypes.IsEmpty && signature.ReturnType == TypeInfo.Void;

    private static bool IsDelegateConstructor(MethodSignature<TypeInfo> signature) =>
        signature.Header.IsInstance && signature.ReturnType.Display == "void" &&
        signature.ParameterTypes is [{ Display: "object" }, { Display: "native int" or "System.IntPtr" }];

    private static bool LowerDelegateConstructor(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (!ctx.TryPop(insn, out var function, out _) || !ctx.TryPop(insn, out var target, out _)) return false;
        ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: type), target, function, TypeFacts.RuntimeTypeTag(type)));
        return true;
    }

    private static bool LowerExternalConstructor(ref LowerContext ctx, IlInstruction insn, RawCall call)
    {
        var pType = call.Parent;
        var mName = call.Name;
        var mSig = call.Signature;
        var mFull = call.FullSignature;
        if (mName == ".ctor" && IsDelegateConstructor(mSig) &&
            TypeFacts.IsDelegateType(ctx.Set, ctx.OwnerAssembly, pType, ctx.Formatter))
            return LowerDelegateConstructor(ref ctx, insn, pType);
        if (ctx.Bindings.TryGet(mFull, out var ctorBinding))
            return LowerBindingCall(ref ctx, insn, ctorBinding, mFull, mSig.ParameterTypes, pType, isConstructor: true);
        if (IsObjectConstructor(pType, mName, mSig))
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, RuntimeOp.CreateObject, []));
            return true;
        }
        // A value type's implicit parameterless constructor has no MethodDef.
        if (mName == ".ctor" && mSig.Header.IsInstance && mSig.ParameterTypes.IsEmpty &&
            mSig.ReturnType.Display == "void" &&
            (ctx.Bindings.TryGetDefaultValue(pType.Display, out _) || WhiteList.Runtime.Defaults.ContainsKey(pType.DefinitionName)))
            return PushDefault(ref ctx, insn, pType);
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的外部类型：{mFull}。");
    }

    private static bool LowerNewObj(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method)
    {
        var (targetAsm, targetHandle, _, sig, declaringType, targetInst, fullSig) = method;
        if (IsDelegateConstructor(sig) && TypeFacts.IsDelegateDefinition(ctx.Set, targetAsm, declaringType, ctx.Formatter))
            return LowerDelegateConstructor(ref ctx, insn, method.OwnerType(closed: true));

        // newobj 的表绑定先于构造器内联模板，并且不从栈上读取 this。
        if (ctx.Bindings.TryGet(fullSig, out var resolvedCtorBinding))
            return LowerBindingCall(ref ctx, insn, resolvedCtorBinding, fullSig, sig.ParameterTypes,
                method.OwnerType(closed: true), isConstructor: true);

        var typeInfo = method.OwnerType();
        if (IsObjectConstructor(typeInfo, method.Name, sig))
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, RuntimeOp.CreateObject, []));
            return true;
        }
        if (BindingScanner.TryReadInlineAttribute(targetAsm, targetHandle, ctx.Formatter, out var inlineCtorTemplate))
        {
            if (targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress != 0)
                return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{fullSig} 的 [ESInline] 只能标在 extern 构造函数上。");
            if (!TryPopArgs(ref ctx, insn, sig.ParameterTypes.Length, out var cArgs)) return false;
            return LowerInline(ref ctx, insn, fullSig, inlineCtorTemplate, cArgs, typeInfo, isConstructor: true);
        }

        if (ctx.Bindings.Hosts.TryGet(targetAsm, targetHandle, out var hostCtor) && hostCtor.Operation == HostOperation.Construct)
            return LowerHostCall(ref ctx, insn, hostCtor, sig.ParameterTypes.Length, typeInfo);

        if (FrameworkAssembly.IsFramework(targetAsm.Name) || ctx.Bindings.IsRuntimeInterceptedType(targetAsm.TypeName(declaringType)))
        {
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的框架类型：{fullSig}。");
        }

        if (!TryPopArgs(ref ctx, insn, sig.ParameterTypes.Length, out var args)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackType.Object;
        ctx.Ops.Add(new IrNewObj(ctx.Push(st, isStruct: isStruct, exactType: typeInfo), TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs), TypePlan.MangledFactoryName(sig), [.. args], isStruct));
        return true;
    }
}
