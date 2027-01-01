using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerInvocation(ref LowerContext ctx, IlInstruction insn, ILAstSession.MethodInput input)
    {
        bool isVirtual = insn.OpCode is ILOpCode.Callvirt or ILOpCode.Ldvirtftn;
        ctx.Receiver = isVirtual ? input.ReceiverAt(insn.NextOffset, ctx.Members) : default;
        return LowerInvocation(ref ctx, insn, ctx.Members.Method(insn.Entity), isVirtual);
    }

    private static bool LowerInvocation(ref LowerContext ctx, IlInstruction insn, RawCall call, bool isVirtual)
    {
        if (!ResolveCallSite(ref ctx, insn, call, isVirtual, out var raw, out var resolved, out var lookup)) return false;
        if (insn.OpCode is ILOpCode.Ldftn or ILOpCode.Ldvirtftn)
            return LowerLoadFunction(ref ctx, insn, raw, resolved, lookup, isVirtual);
        return LowerResolvedInvocation(ref ctx, insn, raw, resolved, lookup, isVirtual, out _);
    }

    /// <summary>直接调用使用当前栈，方法指针使用独立的形参栈。两者共用同一份实现选择和调用验证。</summary>
    /// <remarks>只有静态接口的托管分派改变取址身份。自举或宿主适配保留被适配方法的身份。</remarks>
    private static bool LowerResolvedInvocation(ref LowerContext ctx, IlInstruction insn, RawCall? raw,
        ResolvedMethod? resolved, WhiteListLookup.Result lookup, bool isVirtual, out MethodDispatch.Method? staticImplementation)
    {
        staticImplementation = null;
        bool create = insn.OpCode == ILOpCode.Newobj;
        if (resolved is { } native && ctx.NativeMember(native))
            return LowerWebMember(ref ctx, insn, native, create);
        if (isVirtual) ctx.DispatchSlot = DispatchSlot(ref ctx, resolved, lookup);
        try
        {
            if (raw is { } call && TryLowerProtocol(ref ctx, insn, call, lookup, create, isVirtual) is bool handled)
                return handled;

            if (resolved is { } method)
                return create ? LowerNewObj(ref ctx, insn, method, lookup.Entry)
                    : LowerCall(ref ctx, insn, method, lookup, isVirtual, out staticImplementation);
            if (raw is not { } external) return false;
            return create ? !external.IsSpecification && LowerExternalConstructor(ref ctx, insn, external, lookup.Entry)
                : LowerExternalCall(ref ctx, insn, external, lookup, isVirtual);
        }
        finally { ctx.DispatchSlot = null; }
    }

    /// <summary>直接调用和取方法指针共享闭合签名、声明范围、禁项和继承解析。</summary>
    /// <remarks>ldvirtftn 的栈顶只有接收者。其余实参要等到委托调用时才存在。</remarks>
    private static bool ResolveCallSite(ref LowerContext ctx, IlInstruction insn, RawCall call, bool isVirtual, out RawCall? raw,
        out ResolvedMethod? resolved, out WhiteListLookup.Result lookup)
    {
        raw = call.Definition.IsNil || call.Parent.Owner != ctx.OwnerAssembly ? call : null;
        var signature = call.Signature;
        var known = isVirtual ? MethodDispatch.ResolveKnownOverride(ctx.Set, ctx.OwnerAssembly, call,
            ctx.Receiver, insn.OpCode, ctx.ConstrainedType, ctx.Formatter) : null;
        if (known is { } implementation)
        {
            var owner = implementation.Owner;
            raw = null;
            resolved = new(owner.Assembly, implementation.Handle, implementation.Name, signature, owner.Type, owner.Inst,
                owner.Assembly.MethodDisplayName(implementation.Handle, ctx.Formatter, owner.Inst));
        }
        else resolved = ResolveMethod(ref ctx, call);
        if (resolved is { } target && (known != null ||
            WebProjection.IsHost(target.Assembly, target.DeclaringType) || ctx.NativeMember(target)))
        {
            lookup = new(target.FullSignature);
            return ctx.Bindings.Restriction(ctx.Set, call) is not { } denied ||
                RefuseBinding(ref ctx, insn, denied, call.FullSignature);
        }
        var receiver = DereferenceReceiver(insn.OpCode == ILOpCode.Ldvirtftn
            ? ctx.Stack.LastOrDefault().ExactType : ReceiverType(ref ctx, isVirtual, signature));
        lookup = WhiteListLookup.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, call, receiver, ctx.ConstrainedType != null);
        // 已确认的禁用契约也约束内联和专用调用协议，必须在选择这些实现前检查。
        if (lookup.Entry is { Status: BindingStatus.Refused } refused)
            return RefuseBinding(ref ctx, insn, refused, lookup.Signature);
        return true;
    }

    /// <summary>接口调用和已绑定的框架虚方法优先调用接收者的用户实现。</summary>
    /// <remarks>
    /// 接口接收者已知是原生载体时沿用查表结果。框架基类引用可能指向用户子类，按闭包中实际的重写决定。
    /// <c>constrained.</c> 前缀由 <see cref="LowerManagedCall"/> 解析到值类型自身的实现。其余接收者在运行时
    /// 既可能是带槽的用户类型，也可能是没有槽的载体。槽名与 RTA 登记和 类型桥接共用同一来源。
    /// </remarks>
    private static string? DispatchSlot(ref LowerContext ctx, ResolvedMethod? resolved, WhiteListLookup.Result lookup)
    {
        // 闭合为引用类型时 constrained. 仍然是一次虚调用，地址中可以存放派生类。
        if (ctx.ConstrainedType is { } constraint && TypeFacts.IsValueType(ctx.Set, constraint, ctx.Formatter)) return null;
        if (resolved is { } method && TypeFacts.IsInterfaceDefinition(method.Assembly, method.DeclaringType))
        {
            if (!method.Signature.Header.IsInstance || method.Name == ".ctor") return null;
            if (ReceiverType(ref ctx, true, method.Signature) is { } receiver && IsNativeReceiver(ref ctx, receiver)) return null;
            var name = ctx.Session.MemberNames.Slot(method.Declaration);
            // 外部适配不一定实现了内置载体的判空协议。单独验证一个方法也没有完整的分派闭包。
            if (lookup.Entry is not null and not { SelfHosted.IsBuiltIn: true } || ctx.Scope.DispatchBridges == null)
                return name;
            return ReachableSlot(ref ctx, name);
        }
        if (lookup.Entry is not { Status: BindingStatus.Bound } || ctx.Scope.DispatchBridges is not { Count: > 0 })
            return null;
        var declaration = lookup.InheritedDeclaration ?? resolved?.Declaration;
        return declaration is { } methodSlot && ctx.Session.MemberNames.BoundClassSlot(methodSlot) is { } slot ? ReachableSlot(ref ctx, slot) : null;
    }

    /// <summary>已绑定类槽和接口槽共享闭合实现集合。没有可调用的桥时，由载体在实参求值后检查接收者。</summary>
    private static string? ReachableSlot(ref LowerContext ctx, string slot)
    {
        if (ctx.Scope.DispatchBridges is not { } bridges || !bridges.Contains(slot)) return null;
        // 闭包中别的调用点可能需要同名桥。只有每个来源都精确且均不拥有该桥时，
        // 才能直接使用载体实现。实参已知时排除其他闭合实例的桥。
        if (ctx.Receiver.Sources is not { } sources) return slot;
        foreach (var source in sources)
        {
            if (!source.Exact) return slot;
            foreach (var bridge in bridges[slot])
                if (source.Matches(ctx.Set, bridge.Assembly, bridge.Type, bridge.Arguments)) return slot;
        }
        return null;
    }

    private static bool IsNativeReceiver(ref LowerContext ctx, TypeInfo receiver)
    {
        if (TypeShapeInfo.TryGetArray(receiver, out _, out _) ||
            TypeShapeInfo.PrimitiveCode(receiver) is not (default(PrimitiveTypeCode) or PrimitiveTypeCode.Object)) return true;
        // 非密封的框架基类也可能通过派生实例提供用户接口实现。
        return TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, receiver, out var assembly, out var definition) &&
               FrameworkAssembly.IsFramework(assembly) &&
               (assembly.Metadata.GetTypeDefinition(definition).Attributes & System.Reflection.TypeAttributes.Sealed) != 0;
    }

    // null 表示未识别，false 表示已匹配但验证失败。后者可能已经弹栈，不能继续尝试其他协议。
    // 先按闭合签名查显式绑定（包括明确拒绝），再用开放签名识别框架协议。
    private static bool? TryLowerProtocol(ref LowerContext ctx, IlInstruction insn, RawCall call,
        WhiteListLookup.Result lookup, bool create, bool isVirtual)
    {
        // 原始栈操作只在接收者协议之后消费。提前截断会把 constrained. 的枚举和元组格式化
        // 当成普通 Object.ToString，丢失闭合值类型的表示。
        bool bound = lookup.Entry != null;
        if (!bound)
        {
            if (!create && ProtocolFactory(ref ctx, call, lookup.Protocol, isVirtual) is bool factory) return factory;
            if (MemoryCall(ref ctx, call, create) is bool memory) return memory;
            if (call.IsFramework && ConfiguredAsyncCall(ref ctx, call) is bool asyncResult) return asyncResult;
            if (CollectionCall(ref ctx, insn, call, create) is bool collection) return collection;
        }
        // constrained. 的元组等值类型自有相等、散列及格式化语义，Object 的适配只适用于其基实现。
        if ((!bound || ctx.ConstrainedType != null && FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, call.Parent)) &&
            LanguageCall(ref ctx, call, create, isVirtual) is bool language) return language;

        // 多维数组的 Get/Set/Address 是 CIL 伪方法，沿用数组指令语义，不经过普通成员分派。
        if (RectangularCall(ref ctx, insn, call, create) is bool rectangular) return rectangular;
        return bound ? null : NullableCall(ref ctx, insn, call, create);
    }

    // ref 形参保留 & 包装，ldloca 和 constrained. 已经携带接收者本身的类型。
    private static TypeInfo? DereferenceReceiver(TypeInfo? type) =>
        type != null && TypeShapeInfo.IsByReference(type, out var element) ? element : type;

    private static TypeInfo? ReceiverType(ref LowerContext ctx, bool isVirtual, MethodSignature<TypeInfo> signature)
    {
        if (!isVirtual || !signature.Header.IsInstance) return null;
        return ctx.ConstrainedType ?? ctx.Peek(ArgumentCount(signature)).ExactType;
    }

    private static bool LowerExternalCall(ref LowerContext ctx, IlInstruction insn, RawCall call, WhiteListLookup.Result lookup, bool isVirtual)
    {
        var mFull = call.FullSignature;
        if (TryLowerBoundCall(ref ctx, insn, lookup, call.Name, call.Signature, call.Parent, reference: call) is bool bound)
            return bound;
        if (IsObjectConstructor(call.Parent, call.Name, call.Signature))
        {
            ctx.Pop();
            return true;
        }
        if (CoreOperation(ref ctx, lookup.RawOperation, call.Signature, isVirtual) is bool externalCore)
            return externalCore;
        if (TryLowerDelegateRuntimeCall(ref ctx, call.Parent, call.Name, call.Signature) is bool invoked)
            return invoked;
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法解析 {mFull} 的实现，且没有可用的适配。");
    }

    private static bool? TryLowerBoundCall(ref LowerContext ctx, IlInstruction insn, WhiteListLookup.Result lookup,
        string name, MethodSignature<TypeInfo> signature, TypeInfo owner,
        MethodDefinitionHandle definition = default, RawCall? reference = null)
    {
        if (lookup.Entry is not { } binding) return null;
        // 自托管绑定的实现体必须继续解析，避免调用自身。未解析的外部引用没有定义句柄。
        if (!definition.IsNil && binding.SelfHosted is { } self &&
            ReferenceEquals(self.Assembly, owner.Owner) && self.Handle == definition) return null;
        // C# 对具体值可直接 call 重写，对泛型则发 constrained. callvirt。
        // 两者的绑定都可以来自基类，直接调用的实际类型取自最近的重写声明。
        var valueReceiver = ctx.ConstrainedType ?? (lookup.InheritedDeclaration != null ? owner : null);
        if (valueReceiver is { } type && binding.RuntimeOperation is RuntimeOp.ObjectEquals or RuntimeOp.ObjectHash &&
            TypeFacts.IsValueType(ctx.Set, type, ctx.Formatter))
        {
            // 实际重写的导入已经优先匹配。其余值接收者没有 object 身份，使用闭合的值语义。
            // Nullable<T> 的装箱身份是 T，空值由同一实现按 null 处理。
            var args = ctx.PopArguments(ArgumentCount(signature));
            var payload = NullableTypeInfo.TryGetUnderlying(ctx.Set, type, out var element) ? element : type;
            var tag = LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(payload));
            var op = binding.RuntimeOperation == RuntimeOp.ObjectEquals ? RuntimeOp.ValueEqualsObject : RuntimeOp.ValueHash;
            AddRuntime(ref ctx, op, [.. args, tag], StackType.Int32, signature.ReturnType);
            return true;
        }
        if (name == ".ctor" && signature.Header.IsInstance)
        {
            var receiver = ctx.Peek(ArgumentCount(signature));
            if (ctx.IsConstructor && ctx.IsInstance && insn.OpCode == ILOpCode.Call && receiver.ExactType == ctx.Parameters[0].Type)
            {
                if (binding.ExceptionConstructor is { } constructor && ctx.Bindings.IsExceptionBase(owner))
                    return LowerExceptionBase(ref ctx, constructor, signature);
                if (binding.ExtraArguments.Payload == ImportPayload.SequenceConstructor &&
                    ctx.Parameters[0].Type.Handle is { Kind: HandleKind.TypeDefinition } token)
                {
                    var parent = ctx.OwnerAssembly.Metadata.GetTypeDefinition((TypeDefinitionHandle)token).BaseType;
                    if (parent.IsNil || !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly,
                        TokenResolver.TypeOf(ctx.OwnerAssembly, parent, ctx.Formatter, ctx.Inst), owner))
                        return ctx.CallError(insn, lookup.Signature, DiagnosticIds.UnmappedApi, "只能初始化直接序列基类");
                    return LowerBindingCall(ref ctx, insn, binding, lookup.Signature, signature.ParameterTypes,
                        TypeInfo.Void, declaringType: owner);
                }
            }
            if (binding.ExtraArguments.Payload == ImportPayload.SequenceConstructor ||
                receiver.Type != StackType.ManagedRef) return null;
            if (!definition.IsNil) owner = owner with { Display = Naming.TypeWithArgs(owner.Display, owner.Args) };
            return LowerBoundInitialization(ref ctx, insn, binding, signature.ParameterTypes, owner);
        }
        string? callbackSlot = null;
        if (MethodDispatch.ResolveBuilderCallback(ctx.Set, ctx.Formatter, binding.RuntimeOperation, signature) is { } callback)
        {
            if (callback.Target is not { } target)
                return ctx.Error(DiagnosticIds.UnmappedApi,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法解析状态机的 IAsyncStateMachine.MoveNext：{lookup.Signature}。");
            callbackSlot = ctx.Session.MemberNames.Slot(target);
        }
        string? notification = null;
        if (MethodDispatch.ResolveAwaiterCallback(ctx.Set, ctx.Formatter, binding.RuntimeOperation, signature) is { } notify)
        {
            if (notify.Target is not { } registration)
                return ctx.CallError(insn, lookup.Signature, DiagnosticIds.UnmappedApi, "无法解析等待器的续体注册接口");
            notification = ctx.Session.MemberNames.Slot(registration);
        }
        var comparison = MethodDispatch.DefaultComparerElement(ctx.Set, ctx.OwnerAssembly, owner, name, signature,
            binding.ResultDefinition);
        return LowerBindingCall(ref ctx, insn, binding, lookup.Signature, signature.ParameterTypes, signature.ReturnType,
            hasReceiver: signature.Header.IsInstance, callbackSlot: callbackSlot, declaringType: lookup.BindingOwner ?? owner,
            defaultComparison: comparison, declaration: definition.IsNil ? null : owner.Owner!.Metadata.GetMethodDefinition(definition),
            reference: reference, notification: notification);
    }

    private static bool LowerCall(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method,
        WhiteListLookup.Result lookup, bool isVirtual, out MethodDispatch.Method? staticImplementation)
    {
        staticImplementation = null;
        var (_, targetHandle, methodName, sig, _, _, fullSig) = method;
        if (TryLowerInlineMember(ref ctx, insn, method, create: false) is bool inline) return inline;
        var declInfo = method.OwnerType();
        if (TryLowerBoundCall(ref ctx, insn, lookup, methodName, sig, declInfo, targetHandle) is bool bound)
            return bound;

        if (ctx.ConstrainedType is { } constrainedStatic && MethodDispatch.IsStaticInterfaceMember(method.Declaration))
        {
            if (MethodDispatch.ResolveStatic(ctx.Set, ctx.Formatter, constrainedStatic, method.Declaration) is not { } implementation)
                return ctx.Error(DiagnosticIds.UnmappedApi,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 没有找到 {constrainedStatic.Display} 对 {fullSig} 的唯一静态实现。");
            // 更换分派目标，保留调用方的闭合签名和原始诊断文本。
            staticImplementation = implementation;
            method = new ResolvedMethod(implementation.Owner.Assembly, implementation.Handle, implementation.Name,
                sig, implementation.Owner.Type, implementation.Owner.Inst, fullSig);
            declInfo = method.OwnerType();
        }
        if (CoreOperation(ref ctx, lookup.RawOperation, sig, isVirtual) is bool core) return core;
        return TryLowerDelegateRuntimeCall(ref ctx, declInfo, method.Name, sig)
            ?? LowerManagedCall(ref ctx, insn, method, declInfo, isVirtual);
    }

    private static bool LowerManagedCall(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method,
        TypeInfo declInfo, bool isVirtual)
    {
        var (targetAsm, targetHandle, methodName, sig, declaringType, targetInst, fullSig) = method;
        var isInstanceCall = sig.Header.IsInstance;
        // 抽象实例槽仍可能动态分派到实现。静态调用经过宿主、内联和约束解析后必须有真实方法体。
        if (!isInstanceCall && !FrameworkAssembly.IsFramework(targetAsm) &&
            targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress == 0)
            return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "没有托管实现或适配");
        // 仅接收者的引用形态影响分派。在弹出实参之前读取。
        var totalArgs = ArgumentCount(sig);
        var recvState = isInstanceCall ? ctx.Peek(totalArgs) : default;
        var argSlots = ctx.PopArguments(totalArgs);

        IrCallTarget target;
        if (!isInstanceCall)
        {
            if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(targetAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
            {
                target = ModuleCall(targetModule, targetHandle, targetInst, sig, ctx.Formatter, ctx.Session.Structs,
                    ctx.Bindings.IsProducer(targetAsm), !targetModule.SameFile(ctx.OwnerModule));
            }
            else
            {
                bool framework = FrameworkAssembly.IsFramework(targetAsm);
                if (framework && ctx.Scope.FrameworkBodies?.Contains(targetAsm, targetHandle, targetInst) != true)
                {
                    var reason = ctx.Scope.FrameworkBodies?.Limitation(targetAsm, targetHandle, targetInst) ?? "当前调用上下文需要框架适配";
                    return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, reason);
                }
                target = new IrInternalStaticCallTarget(targetAsm, targetHandle,
                    TypePlan.InternalTypeKey(targetAsm, declaringType, targetInst.TypeArgs),
                    ctx.Session.MemberNames.Slot(targetAsm, targetHandle, targetInst))
                {
                    Instance = targetInst,
                    Signature = fullSig,
                    DeclaringScope = new(targetAsm.Name, framework)
                };
            }
        }
        else
        {
            var declIsVt = TypeFacts.IsStructType(ctx.Set, declInfo, ctx.Formatter);
            var recvIsByRefCell = recvState.Type == StackType.ManagedRef;
            var declaringTypeKey = TypePlan.InternalTypeKey(targetAsm, declaringType, targetInst.TypeArgs);
            var mangled = ctx.Session.MemberNames.Slot(targetAsm, targetHandle, targetInst);
            var constrainedNeedsBox = false;
            string? constrainedTag = null;
            var effectiveVirtual = isVirtual;

            // constrained. 直接命中值类型实现时保留原地址，回退到继承实现时才装箱。
            if (ctx.ConstrainedType is { } ct)
            {
                var ctIsVt = TypeFacts.IsValueType(ctx.Set, ct, ctx.Formatter);
                if (ctIsVt && TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, ct, out var ctAsm, out var ctDef))
                {
                    var receiver = new MethodDispatch.Owner(ctAsm, ctDef, new(ct.Args, targetInst.MethodArgs));
                    var slot = new MethodDispatch.Method(new(targetAsm, declaringType, targetInst), targetHandle);
                    if (MethodDispatch.Resolve(ctx.Set, ctx.Formatter, receiver, slot) is { } dm &&
                        dm.Owner.Assembly == ctAsm && dm.Owner.Type == ctDef)
                    {
                        targetAsm = ctAsm;
                        declaringType = ctDef;
                        targetHandle = dm.Handle;
                        targetInst = dm.Owner.Inst;
                        mangled = ctx.Session.MemberNames.Slot(dm);
                        declaringTypeKey = TypePlan.InternalTypeKey(ctAsm, ctDef, ct.Args);
                        declIsVt = true;
                        effectiveVirtual = false;
                    }
                    else
                    {
                        constrainedNeedsBox = true;
                        constrainedTag = TypeFacts.RuntimeTypeTag(ct);
                    }
                }
            }

            if (IsObjectConstructor(declInfo, methodName, sig))
                return true;

            // 接口声明的调用分派到用户实现的槽；资源协议（IDisposable、异步枚举器等）由编译器生成的
            // 状态机与迭代器承载。只有通过闭包验证的托管声明才允许没有自举载体或现成的转发桥。
            var managedFrameworkBody = ctx.Scope.FrameworkBodies is { } frameworkBodies &&
                (frameworkBodies.Contains(targetAsm, targetHandle, targetInst) ||
                 effectiveVirtual && frameworkBodies.HasDispatch(targetAsm, targetHandle, targetInst));
            if (FrameworkAssembly.IsFramework(targetAsm) && !managedFrameworkBody && !constrainedNeedsBox)
            {
                bool resource = MethodDispatch.IsResourceSlot(targetAsm, declaringType, methodName, sig) &&
                    isVirtual && !declIsVt && !recvState.IsStruct;
                bool unsupported = ctx.DispatchSlot is { } bridge
                    ? ctx.Scope.DispatchBridges is { } bridges && !bridges.Contains(bridge) && !resource
                    : !resource;
                if (unsupported)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的框架实例方法：{fullSig}。");
            }

            // 已解析的重写可以声明在结构体上，但 object 栈槽仍是原箱或 null。
            // 以此区分直接调用箱内实例和经 constrained. 操作值的地址。
            var valueReceiver = recvState.Type != StackType.Object && (declIsVt || recvState.IsStruct);
            var methodAttributes = targetAsm.Metadata.GetMethodDefinition(targetHandle).Attributes;
            bool virtualSlot = methodAttributes.HasFlag(System.Reflection.MethodAttributes.Virtual);
            target = new IrInstanceCallTarget(
                targetAsm, targetHandle, declaringTypeKey, mangled,
                effectiveVirtual && virtualSlot,
                valueReceiver, recvIsByRefCell,
                constrainedNeedsBox, constrainedTag, methodName == ".ctor",
                (managedFrameworkBody || !FrameworkAssembly.IsFramework(targetAsm)))
            {
                RequiresNullCheck = effectiveVirtual,
                FixedImplementation = !virtualSlot || methodAttributes.HasFlag(System.Reflection.MethodAttributes.Final),
                DeclaredOnStruct = declIsVt,
                NativeReceiver = WebProjection.IsHost(targetAsm, declaringType)
            };
        }

        return EmitManagedCall(ref ctx, target, argSlots, sig.ReturnType);
    }
}
