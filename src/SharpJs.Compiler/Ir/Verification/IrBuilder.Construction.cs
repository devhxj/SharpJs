using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

using SharpJs.Compiler.Dispatching;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>闭合工厂复用普通 newobj 或默认值验证。独立求值栈让分配和异常留在回调执行点。</summary>
    private static bool ResultFactoryArgument(ref LowerContext ctx, IlInstruction site, TypeInfo type, out int slot)
    {
        var plan = ParameterlessConstruction.Resolve(ctx.Set, ctx.Formatter, ctx.OwnerAssembly, type);
        slot = ctx.TemporarySlot;
        if (plan.Mode == ParameterlessConstruction.Kind.Missing)
        {
            slot = LiteralArgument(ref ctx, null);
            return true;
        }
        var body = ctx;
        body.Stack = [];
        body.Ops = System.Collections.Immutable.ImmutableArray.CreateBuilder<IrOp>();
        body.DispatchSlot = null;
        body.IsConstructor = false;
        switch (plan.Mode)
        {
            case ParameterlessConstruction.Kind.Default:
                if (!PushDefault(ref body, site, type)) return false;
                break;
            case ParameterlessConstruction.Kind.Object:
                AddRuntime(ref body, RuntimeOp.CreateObject, [], StackType.Object, type);
                break;
            case ParameterlessConstruction.Kind.Constructor:
                var call = plan.Constructor;
                var target = ResolveMethod(ref body, call);
                var binding = WhiteListLookup.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, call, null);
                if (!LowerResolvedInvocation(ref body, site with { OpCode = ILOpCode.Newobj }, null,
                    target, binding, false, out _)) return false;
                break;
            default:
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{site.Offset:X4} 无法解析 {type.Display} 的无参构造。");
        }
        ctx.Ops.Add(new IrLoadCallback(slot, new([], body.Ops.ToImmutable())));
        return true;
    }

    // 核心库的 Object::.ctor 在已有对象上只消耗 this，newobj 则分配空对象。
    // 绑定键不含程序集范围，不能据此跳过用户定义的同名构造器。
    private static bool IsObjectConstructor(TypeInfo owner, string name, MethodSignature<TypeInfo> signature) =>
        name == ".ctor" && owner.DefinitionName == typeof(object).FullName && owner.Args.IsEmpty &&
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
    private static bool LowerExceptionBase(ref LowerContext ctx, ExceptionConstructor constructor,
        MethodSignature<TypeInfo> signature)
    {
        var declaring = (TypeDefinitionHandle)ctx.Parameters[0].Type.Handle!.Value;
        var parent = ctx.OwnerAssembly.Metadata.GetTypeDefinition(declaring).BaseType;
        if (parent.IsNil || !FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly,
            TokenResolver.TypeOf(ctx.OwnerAssembly, parent, ctx.Formatter, ctx.Inst), constructor.Types[0]))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 只能初始化直接异常基类。");

        var args = ctx.PopArguments(ArgumentCount(signature));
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
        var function = ctx.Pop();
        var target = ctx.Pop();
        // 同一指针可被不同构造点复用，甚至经多个基本块汇合。捕获约定属于这次构造，
        // 不能修改 ldftn 或依赖目标的非空性。缺少 Invoke 时也不能用泛型元数推测。
        if (TypeFacts.DelegateSignature(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } invoke)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法确定委托 {type.Display} 的 Invoke 签名。");
        ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: type), target, function,
            TypeFacts.RuntimeTypeTag(type), invoke.ParameterTypes.Length)
            { Boundary = DelegateBoundary(invoke, ctx.Boundaries, creation: true) });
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
            mSig.ReturnType == TypeInfo.Void &&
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
        if (TryLowerInlineMember(ref ctx, insn, method, create: true) is bool inline) return inline;

        if (targetAsm.Metadata.GetTypeDefinition(declaringType).Attributes.HasFlag(System.Reflection.TypeAttributes.Abstract))
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 直接实例化了抽象类型：{fullSig}。");

        if (FrameworkAssembly.IsFramework(targetAsm)
            ? ctx.Scope.FrameworkBodies?.Contains(targetAsm, targetHandle, targetInst) != true
            : ctx.Bindings.IsRuntimeInterceptedType(targetAsm.TypeName(declaringType), framework: false, targetAsm.Name))
        {
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的框架类型：{fullSig}。");
        }

        var args = ctx.PopArguments(sig.ParameterTypes.Length);
        // 和可达性共用已解析的构造器身份。保留实际的类型实参顺序，避免再次解码入口的引用站点。
        if (ctx.StateMachine is { } machine && machine.CloseIterator(ctx.OwnerAssembly, method.Declaration.Owner) is { } state)
            ctx.StateMachine = machine with { Instance = state };
        typeInfo = method.OwnerType(closed: true);
        var isStruct = TypeFacts.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackType.Object;
        var preferred = TypePlan.InternalTypeJsName(targetAsm, declaringType);
        ctx.Ops.Add(new IrNewObj(ctx.Push(st, isStruct: isStruct, exactType: typeInfo),
            TypePlan.InternalTypeKey(targetAsm, declaringType, targetInst.TypeArgs),
            ctx.Session.MemberNames.Factory(targetAsm, targetHandle, targetInst), [.. args], isStruct)
        {
            VariableName = JsNaming.ReadableStem(preferred)
        });
        return true;
    }
}
