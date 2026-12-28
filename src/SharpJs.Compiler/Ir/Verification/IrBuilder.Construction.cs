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
        FrameworkAssembly.IsCoreScope(owner) &&
        signature.Header is { IsInstance: true, HasExplicitThis: false, IsGeneric: false,
            CallingConvention: SignatureCallingConvention.Default } &&
        signature.GenericParameterCount == 0 && signature.ParameterTypes.IsEmpty && signature.ReturnType == TypeInfo.Void;

    private static bool IsDelegateConstructor(MethodSignature<TypeInfo> signature) =>
        signature.Header is { IsInstance: true, HasExplicitThis: false, IsGeneric: false,
            CallingConvention: SignatureCallingConvention.Default } && signature.ReturnType == TypeInfo.Void &&
        signature.ParameterTypes is [var target, var pointer] &&
        TypeShapeInfo.IsPrimitive(target, PrimitiveTypeCode.Object) &&
        TypeShapeInfo.IsPrimitive(pointer, PrimitiveTypeCode.IntPtr);

    /// <summary>call 基类构造器只初始化已有 this。newobj 才能分配对象并写入类型链。</summary>
    private static bool LowerExceptionBase(ref LowerContext ctx, IlInstruction insn, ExceptionConstructor constructor,
        MethodSignature<TypeInfo> signature)
    {
        var declaring = (TypeDefinitionHandle)ctx.Parameters[0].Type.Handle!.Value;
        var parent = ctx.OwnerAssembly.Metadata.GetTypeDefinition(declaring).BaseType;
        if (parent.IsNil || !FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly,
            TokenResolver.TypeOf(ctx.OwnerAssembly, parent, ctx.Formatter, ctx.Inst), constructor.Types[0]))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 只能初始化直接异常基类。");

        if (!TryPopArgs(ref ctx, insn, ArgumentCount(signature), out var args)) return false;
        // 投影层先按 IL 顺序求值，再按生成器记录的参数角色重排，保留两种双字符串重载的顺序。
        var missing = LiteralArgument(ref ctx, null);
        int Argument(int index) => index < 0 ? missing : args[index + 1];
        AddRuntime(ref ctx, RuntimeOp.InitializeException,
            [args[0], Argument(constructor.MessageIndex), Argument(constructor.InnerIndex), Argument(constructor.ParameterIndex),
             LiteralArgument(ref ctx, constructor.DefaultMessage), LiteralArgument(ref ctx, constructor.Types[0])], null);
        return true;
    }

    private static bool LowerDelegateConstructor(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (!ctx.TryPop(insn, out var function, out _) || !ctx.TryPop(insn, out var target, out _)) return false;
        // 同一指针可被不同构造点复用，甚至经多个基本块汇合。捕获约定属于这次构造，
        // 不能修改 ldftn 或依赖目标的非空性。缺少 Invoke 时也不能用泛型元数推测。
        if (TypeFacts.DelegateParameterCount(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } arity)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法确定委托 {type.Display} 的 Invoke 签名。");
        ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: type), target, function,
            TypeFacts.RuntimeTypeTag(type), arity));
        return true;
    }

    private static bool LowerExternalConstructor(ref LowerContext ctx, IlInstruction insn, RawCall call, BindingEntry? binding)
    {
        var pType = call.Parent;
        var mName = call.Name;
        var mSig = call.Signature;
        var mFull = call.FullSignature;
        if (mName == ".ctor" && IsDelegateConstructor(mSig) &&
            TypeFacts.IsDelegateType(ctx.Set, ctx.OwnerAssembly, pType, ctx.Formatter))
            return LowerDelegateConstructor(ref ctx, insn, pType);
        if (binding is { } ctorBinding)
            return LowerBindingCall(ref ctx, insn, ctorBinding, mFull, mSig.ParameterTypes, pType, isConstructor: true);
        if (IsObjectConstructor(pType, mName, mSig))
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, RuntimeOp.CreateObject, []));
            return true;
        }
        // A value type's implicit parameterless constructor has no MethodDef.
        if (mName == ".ctor" && mSig.Header.IsInstance && mSig.ParameterTypes.IsEmpty &&
            mSig.ReturnType.Display == "void" &&
            (ctx.Bindings.TryGetDefaultValue(ctx.Set, pType, out _) ||
                DefaultValuePlan.TryGetRuntime(ctx.Set, pType, out _)))
            return PushDefault(ref ctx, insn, pType);
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的外部类型：{mFull}。");
    }

    private static bool LowerNewObj(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method, BindingEntry? binding)
    {
        var (targetAsm, targetHandle, _, sig, declaringType, targetInst, fullSig) = method;
        if (IsDelegateConstructor(sig) && TypeFacts.IsDelegateDefinition(ctx.Set, targetAsm, declaringType, ctx.Formatter))
            return LowerDelegateConstructor(ref ctx, insn, method.OwnerType(closed: true));

        // newobj 的表绑定先于构造器内联模板，并且不从栈上读取 this。
        if (binding is { } resolvedCtorBinding)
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

        if (FrameworkAssembly.IsFramework(targetAsm)
            ? ctx.Scope.FrameworkBodies?.Contains(targetAsm, targetHandle, targetInst) != true
            : ctx.Bindings.IsRuntimeInterceptedType(targetAsm.TypeName(declaringType), framework: false, targetAsm.Name))
        {
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的框架类型：{fullSig}。");
        }

        if (!TryPopArgs(ref ctx, insn, sig.ParameterTypes.Length, out var args)) return false;
        typeInfo = method.OwnerType(closed: true);
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackType.Object;
        ctx.Ops.Add(new IrNewObj(ctx.Push(st, isStruct: isStruct, exactType: typeInfo), TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs), TypePlan.MangledFactoryName(sig), [.. args], isStruct));
        return true;
    }
}
