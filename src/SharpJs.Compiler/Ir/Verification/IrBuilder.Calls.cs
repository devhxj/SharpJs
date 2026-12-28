using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerInvocation(ref LowerContext ctx, IlInstruction insn)
    {
        bool isVirtual = insn.OpCode.Mnemonic is "callvirt" or "ldvirtftn";
        if (!ResolveCallSite(ref ctx, insn, isVirtual, out var raw, out var resolved, out var lookup)) return false;
        if (insn.OpCode.Mnemonic is "ldftn" or "ldvirtftn")
            return LowerLoadFunction(ref ctx, insn, raw, resolved, lookup, isVirtual);
        return LowerResolvedInvocation(ref ctx, insn, raw, resolved, lookup, isVirtual, out _);
    }

    /// <summary>直接调用使用当前栈，方法指针使用独立的形参栈。两者共用同一份实现选择和调用验证。</summary>
    /// <remarks>只有静态接口的托管分派改变取址身份。自举或宿主适配保留被适配方法的身份。</remarks>
    private static bool LowerResolvedInvocation(ref LowerContext ctx, IlInstruction insn, RawCall? raw,
        ResolvedMethod? resolved, WhiteListLookup.Result lookup, bool isVirtual, out MethodDispatch.Method? staticImplementation)
    {
        staticImplementation = null;
        bool create = insn.OpCode.Mnemonic == "newobj";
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
    private static bool ResolveCallSite(ref LowerContext ctx, IlInstruction insn, bool isVirtual, out RawCall? raw,
        out ResolvedMethod? resolved, out WhiteListLookup.Result lookup)
    {
        var handle = ReadMethodHandle(ref ctx, insn, out var methodArgs);
        raw = handle.Kind == HandleKind.MemberReference ? ReadRawCall(ref ctx, handle, methodArgs) : null;
        resolved = ResolveMethod(ref ctx, insn, handle, methodArgs, raw);
        lookup = default;
        if ((raw?.Signature ?? resolved?.Signature) is not { } signature) return false;
        var receiver = DereferenceReceiver(insn.OpCode.Mnemonic == "ldvirtftn"
            ? ctx.Stack.LastOrDefault().ExactType : ReceiverType(ref ctx, isVirtual, signature));
        if (raw is { } site)
            lookup = WhiteListLookup.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, site.Parent, site.Name,
                signature, site.FullSignature, site.MethodArgs, receiver, site.Member);
        else if (resolved is { } definition)
            lookup = WhiteListLookup.Resolve(ctx.Set, ctx.Formatter, ctx.Bindings, definition.OwnerType(closed: true),
                definition.Name, signature, definition.FullSignature, definition.Inst.MethodArgs, receiver);
        else return false;
        // 已确认的禁用契约也约束宿主、内联和专用调用协议，必须在选择这些实现前检查。
        if (lookup.Entry is { Status: BindingStatus.Refused } refused)
            return RefuseBinding(ref ctx, insn, refused, lookup.Signature);
        if (resolved == null && lookup is { UsesManagedBody: true, InheritedDeclaration: { } inherited } && raw is { } reference)
        {
            var owner = inherited.Owner;
            var qualifier = Naming.TypeWithArgs(owner.Assembly.TypeName(owner.Type), owner.Inst.TypeArgs);
            resolved = new(owner.Assembly, inherited.Handle, reference.Name, reference.Signature, owner.Type, owner.Inst,
                Naming.MethodSignatureText(reference.Signature, qualifier + "::" + reference.Name));
        }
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
        if (ctx.ConstrainedType is not null) return null;
        if (resolved is { } method && TypeFacts.IsInterfaceDefinition(method.Assembly, method.DeclaringType))
        {
            if (!method.Signature.Header.IsInstance || method.Name == ".ctor") return null;
            if (ReceiverType(ref ctx, true, method.Signature) is { } receiver && IsNativeReceiver(ref ctx, receiver)) return null;
            return MethodDispatch.SlotName(ctx.Set, method.Assembly, method.Handle, method.Name, method.Signature, method.Inst, ctx.Formatter);
        }
        if (lookup.Entry is not { Status: BindingStatus.Bound } || ctx.Scope.DispatchBridges is not { Count: > 0 } bridges)
            return null;
        var declaration = lookup.InheritedDeclaration ?? resolved?.Declaration;
        return declaration?.BoundClassSlot(ctx.Set, ctx.Formatter) is { } slot && bridges.Contains(slot) ? slot : null;
    }

    private static bool IsNativeReceiver(ref LowerContext ctx, TypeInfo receiver)
    {
        if (TypeShapeInfo.TryGetArray(receiver, out _, out _) || TypeShapeInfo.PrimitiveCode(receiver) != default) return true;
        // 框架接口本身不是载体：它的静态类型同时允许用户实现和白名单载体。
        return TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, receiver, out var assembly, out var definition) &&
               FrameworkAssembly.IsFramework(assembly) && !TypeFacts.IsInterfaceDefinition(assembly, definition);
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
            if (!create && ProtocolFactory(ref ctx, insn, call, lookup.Protocol, isVirtual) is bool factory) return factory;
            if (MemoryCall(ref ctx, insn, call, create) is bool memory) return memory;
            if (call.IsFramework && ConfiguredAsyncCall(ref ctx, insn, call) is bool asyncResult) return asyncResult;
            if (CollectionCall(ref ctx, insn, call, create) is bool collection) return collection;
            if (LanguageCall(ref ctx, insn, call, create, isVirtual) is bool language) return language;
        }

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
        var receiver = ctx.Stack.Count - signature.ParameterTypes.Length - 1;
        return ctx.ConstrainedType ?? (receiver >= 0 ? ctx.Stack[receiver].ExactType : null);
    }

    private static bool LowerExternalCall(ref LowerContext ctx, IlInstruction insn, RawCall call, WhiteListLookup.Result lookup, bool isVirtual)
    {
        var mFull = call.FullSignature;
        if (TryLowerBoundCall(ref ctx, insn, lookup, call.Name, call.Signature, call.Parent) is bool bound)
            return bound;
        if (IsObjectConstructor(call.Parent, call.Name, call.Signature))
            return ctx.TryPop(insn, out _, out _);
        if (CoreOperation(ref ctx, insn, lookup.RawOperation, call.Signature, isVirtual) is bool externalCore)
            return externalCore;
        if (TryLowerDelegateRuntimeCall(ref ctx, insn, call.Parent, call.Name, call.Signature) is bool invoked)
            return invoked;
        var hint = call.IsFramework ? "请通过 --framework 或 --ref 提供匹配的实现程序集。" : "";
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法解析 {mFull} 的实现，且没有可用的适配。{hint}");
    }

    private static bool? TryLowerBoundCall(ref LowerContext ctx, IlInstruction insn, WhiteListLookup.Result lookup,
        string name, MethodSignature<TypeInfo> signature, TypeInfo owner,
        MethodDefinitionHandle definition = default)
    {
        if (lookup.Entry is not { } binding) return null;
        // 自托管绑定的实现体必须继续解析，避免调用自身。未解析的外部引用没有定义句柄。
        if (!definition.IsNil && binding.SelfHosted is { } self &&
            ReferenceEquals(self.Assembly, owner.Owner) && self.Handle == definition) return null;
        if (name == ".ctor" && signature.Header.IsInstance)
        {
            int receiverIndex = ctx.Stack.Count - ArgumentCount(signature);
            if (binding.ExceptionConstructor is { } constructor && ctx.IsConstructor && ctx.IsInstance &&
                insn.OpCode.Mnemonic == "call" && receiverIndex >= 0 &&
                ctx.Stack[receiverIndex].ExactType == ctx.Parameters[0].Type && ctx.Bindings.IsExceptionBase(owner))
                return LowerExceptionBase(ref ctx, insn, constructor, signature);
            if (receiverIndex >= 0 && ctx.Stack[receiverIndex].Type != StackType.ManagedRef) return null;
            if (!definition.IsNil) owner = owner with { Display = Naming.TypeWithArgs(owner.Display, owner.Args) };
            return LowerBoundInitialization(ref ctx, insn, binding, signature.ParameterTypes, owner);
        }
        string? callbackSlot = null;
        if (MethodDispatch.ResolveBuilderCallback(ctx.Set, ctx.Formatter, binding.CompileOperation, signature) is { } callback)
        {
            if (callback.Target is not { } target)
                return ctx.Error(DiagnosticIds.UnmappedApi,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法解析状态机的 IAsyncStateMachine.MoveNext：{lookup.Signature}。");
            callbackSlot = target.Slot(ctx.Set, ctx.Formatter);
        }
        return LowerBindingCall(ref ctx, insn, binding, lookup.Signature, signature.ParameterTypes, signature.ReturnType,
            hasReceiver: signature.Header.IsInstance, callbackSlot: callbackSlot, declaringType: owner);
    }

    private static bool LowerCall(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method,
        WhiteListLookup.Result lookup, bool isVirtual, out MethodDispatch.Method? staticImplementation)
    {
        staticImplementation = null;
        var (targetAsm, targetHandle, methodName, sig, declaringType, _, fullSig) = method;
        // 普通调用先检查 extern 内联模板，再检查表绑定和宿主成员。
        if (BindingScanner.TryReadInlineAttribute(targetAsm, targetHandle, ctx.Formatter, out var inlineTemplate))
        {
            if (targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress != 0)
                return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{fullSig} 的 [ESInline] 只能标在 extern 成员上。");
            if (!TryPopArgs(ref ctx, insn, ArgumentCount(sig), out var iArgs)) return false;
            return LowerInline(ref ctx, insn, fullSig, inlineTemplate, iArgs, sig.ReturnType, isConstructor: false);
        }

        var declInfo = method.OwnerType();
        if (TryLowerBoundCall(ref ctx, insn, lookup, methodName, sig, declInfo, targetHandle) is bool bound)
            return bound;

        if (ctx.Bindings.Hosts.TryGet(targetAsm, targetHandle, out var host))
        {
            if (host.Operation == HostOperation.Construct)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"不能在已有对象上调用宿主构造函数 {fullSig}。");
            return LowerHostCall(ref ctx, insn, host, ArgumentCount(sig), sig.ReturnType);
        }

        if (ctx.Bindings.Hosts.ContainsType(targetAsm, declaringType))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"宿主成员缺少映射 {fullSig}。");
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
        if (CoreOperation(ref ctx, insn, lookup.RawOperation, sig, isVirtual) is bool core) return core;
        return TryLowerDelegateRuntimeCall(ref ctx, insn, declInfo, method.Name, sig)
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
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {fullSig} 时没有托管实现或适配。");
        // 仅接收者的引用形态影响分派。在弹出实参之前读取，栈不足仍由 TryPopArgs 报告。
        var totalArgs = ArgumentCount(sig);
        var receiverIndex = ctx.Stack.Count - totalArgs;
        var recvState = isInstanceCall && receiverIndex >= 0 ? ctx.Stack[receiverIndex] : default;
        if (!TryPopArgs(ref ctx, insn, totalArgs, out var argSlots)) return false;

        IrCallTarget target;
        if (!isInstanceCall)
        {
            if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(targetAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
            {
                var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
                var jsName = TypePlan.ModuleMethodName(targetModule, targetHandle, methodName, targetInst.MethodArgs, ctx.Formatter);
                target = new IrModuleCallTarget(targetAsm, targetHandle, jsName, isCross ? targetModule.OutputPath : null, isCross, MarshallingTable.For(sig.ReturnType), [.. sig.ParameterTypes.Select(MarshallingTable.For)]);
            }
            else
            {
                bool framework = FrameworkAssembly.IsFramework(targetAsm);
                if (framework && ctx.Scope.FrameworkBodies?.Contains(targetAsm, targetHandle, targetInst) != true)
                {
                    var reason = ctx.Scope.FrameworkBodies?.Limitation(targetAsm, targetHandle, targetInst) ?? "当前调用上下文需要框架适配";
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {fullSig} 时，{reason}。");
                }
                target = new IrInternalStaticCallTarget(targetAsm, targetHandle,
                    TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs),
                    TypePlan.MangledMethodName(methodName, sig, targetInst.MethodArgs))
                {
                    Signature = fullSig,
                    DeclaringScope = new(targetAsm.Name, framework)
                };
            }
        }
        else
        {
            var declIsVt = TypeFacts.IsStructType(ctx.Set, declInfo, ctx.Formatter);
            var recvIsByRefCell = recvState.Type == StackType.ManagedRef && !recvState.IsDirectRef;
            var declTypeJs = TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs);
            var mangled = MethodDispatch.SlotName(ctx.Set, targetAsm, targetHandle, methodName, sig, targetInst, ctx.Formatter);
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
                        mangled = dm.Slot(ctx.Set, ctx.Formatter);
                        declTypeJs = TypePlan.InternalTypeJsName(ctAsm, ctDef, ct.Args);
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
            // 状态机与迭代器承载，不属于白名单成员。其余成员在闭包内没有实现者时必然失败，提前报告。
            var managedFrameworkBody = ctx.Scope.FrameworkBodies?.Contains(targetAsm, targetHandle, targetInst) == true;
            if (FrameworkAssembly.IsFramework(targetAsm) && !managedFrameworkBody && !constrainedNeedsBox)
            {
                bool resource = MethodDispatch.IsResourceSlot(targetAsm, declaringType, methodName, sig) &&
                    isVirtual && !declIsVt && !recvState.IsStruct && !recvState.IsDirectRef;
                bool unsupported = ctx.DispatchSlot is { } bridge
                    ? ctx.Scope.DispatchBridges is { } bridges && !bridges.Contains(bridge) && !resource
                    : !resource;
                if (unsupported)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的框架实例方法：{fullSig}。");
            }

            target = new IrInstanceCallTarget(
                targetAsm, targetHandle, declTypeJs, mangled,
                effectiveVirtual && targetAsm.Metadata.GetMethodDefinition(targetHandle).Attributes
                    .HasFlag(System.Reflection.MethodAttributes.Virtual),
                declIsVt || recvState.IsStruct, recvIsByRefCell,
                constrainedNeedsBox, constrainedTag, methodName == ".ctor",
                (managedFrameworkBody || !FrameworkAssembly.IsFramework(targetAsm)))
            {
                RequiresNullCheck = effectiveVirtual
            };
        }

        return EmitManagedCall(ref ctx, target, argSlots, sig.ReturnType);
    }
}
