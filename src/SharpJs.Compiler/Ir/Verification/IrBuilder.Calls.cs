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
        bool create = insn.OpCode.Mnemonic == "newobj";
        bool isVirtual = insn.OpCode.Mnemonic == "callvirt";
        var handle = ReadMethodHandle(ref ctx, insn, out var methodArgs);
        RawCall? raw = handle.Kind == HandleKind.MemberReference ? ReadRawCall(ref ctx, handle, methodArgs) : null;
        if (raw is { } call && TryLowerProtocol(ref ctx, insn, call, create, isVirtual) is bool handled)
            return handled;

        if (ResolveMethod(ref ctx, insn, handle, methodArgs, raw) is { } method)
            return create ? LowerNewObj(ref ctx, insn, method) : LowerCall(ref ctx, insn, method, isVirtual);
        if (raw is not { } external) return false;
        return create ? !external.IsSpecification && LowerExternalConstructor(ref ctx, insn, external)
            : LowerExternalCall(ref ctx, insn, external, isVirtual);
    }

    // null 表示未识别，false 表示已匹配但验证失败。后者可能已经弹栈，不能继续尝试其他协议。
    // 先按闭合签名查显式绑定（包括明确拒绝），再用开放签名识别框架协议。
    private static bool? TryLowerProtocol(ref LowerContext ctx, IlInstruction insn, RawCall call, bool create, bool isVirtual)
    {
        bool bound = ctx.Bindings.TryGet(call.FullSignature, out _);
        if (!bound)
        {
            var declaration = call.IsFramework ? call.DeclarationSignature(ctx.Formatter) : null;
            if (!create && declaration != null && ProtocolFactory(ref ctx, insn, call, declaration, isVirtual) is bool factory) return factory;
            if (MemoryCall(ref ctx, insn, call, create) is bool memory) return memory;
            if (declaration != null && DeclaredIntrinsic(ref ctx, insn, call, create, declaration) is bool intrinsic) return intrinsic;
            if (call.IsFramework && ConfiguredAsyncCall(ref ctx, insn, call) is bool asyncResult) return asyncResult;
            if (CollectionCall(ref ctx, insn, call, create) is bool collection) return collection;
            if (call.IsFramework && isVirtual && ConstrainedString(ref ctx, insn, call) is bool text) return text;
            if (LanguageCall(ref ctx, insn, call, create) is bool language) return language;
        }

        // 多维数组的 Get/Set/Address 是 CIL 伪方法，沿用数组指令语义，不经过普通成员分派。
        if (RectangularCall(ref ctx, insn, call, create) is bool rectangular) return rectangular;
        return bound ? null : NullableCall(ref ctx, insn, call, create);
    }

    private static bool? DeclaredIntrinsic(ref LowerContext ctx, IlInstruction insn, RawCall call, bool create, string key)
    {
        // using 可能只留下 IDisposable.Dispose。只有已知框架接收者才能补查运行时声明，
        // 否则仍须执行用户的释放逻辑。显式绑定（含拒绝项）优先于内建协议。
        if (call.Parent.DefinitionName == typeof(IDisposable).FullName && call.Name == nameof(IDisposable.Dispose) &&
            call.Signature is { Header.IsInstance: true, ParameterTypes: [], ReturnType.Display: "void" })
        {
            var receiver = DereferenceReceiver(ReceiverType(ref ctx, true, call.Signature));
            if (receiver is null || !FrameworkAssembly.IsFramework(receiver.DeclaredAssemblyName)) return null;
            key = Naming.MethodSignatureText(call.Signature, receiver.Display + "::" + call.Name);
            if (ctx.Bindings.TryGet(key, out var binding))
                return LowerBindingCall(ref ctx, insn, binding, key, call.Signature.ParameterTypes,
                    call.Signature.ReturnType, hasReceiver: true);
        }
        if (!WhiteList.Runtime.CilCalls.TryGetValue(key, out var mapped) || mapped.RawStack) return null;
        // call .ctor 只允许将构造值写回已有地址。基类构造器接收对象引用，不能替换 this。
        if (!create && call.Name == ".ctor")
        {
            int receiver = ctx.Stack.Count - ArgumentCount(call.Signature);
            if (receiver < 0 || ctx.Stack[receiver].Type != StackType.ManagedRef) return null;
        }
        if (mapped.PassResultPolicy)
            return LowerResultPolicy(ref ctx, insn, call, mapped.Operation);
        return LowerIntrinsic(ref ctx, insn, call, mapped.Operation, create, mapped);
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

    private static bool LowerExternalCall(ref LowerContext ctx, IlInstruction insn, RawCall call, bool isVirtual)
    {
        var mFull = call.FullSignature;
        if (TryLowerBoundCall(ref ctx, insn, isVirtual, mFull, call.Name, call.Signature, call.Parent) is bool bound)
            return bound;
        if (IsObjectConstructor(call.Parent, call.Name, call.Signature))
            return ctx.TryPop(insn, out _, out _);
        if (call.IsFramework && CoreOperation(ref ctx, insn, mFull, call.Signature, isVirtual) is bool externalCore)
            return externalCore;
        if (TryLowerDelegateRuntimeCall(ref ctx, insn, call.Parent, call.Name, call.Signature) is bool invoked)
            return invoked;
        return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的 API：{mFull}。");
    }

    // 查表时必须仍能看到接收者。声明签名优先，只有虚调用允许以精确接收者补查。
    private static bool? TryLowerBoundCall(ref LowerContext ctx, IlInstruction insn, bool isVirtual,
        string fullSignature, string name, MethodSignature<TypeInfo> signature, TypeInfo owner,
        MethodDefinitionHandle definition = default)
    {
        var receiver = ReceiverType(ref ctx, isVirtual, signature);
        if (!ctx.Bindings.TryGetCall(fullSignature, signature, name, receiver, out var matched, out var binding))
            return null;
        // 自托管绑定的实现体必须继续解析，避免调用自身。未解析的外部引用没有定义句柄。
        if (!definition.IsNil && binding.SelfHosted is { } self &&
            ReferenceEquals(self.Assembly, owner.Owner) && self.Handle == definition) return null;
        if (name == ".ctor" && signature.Header.IsInstance)
        {
            if (!definition.IsNil) owner = owner with { Display = Naming.TypeWithArgs(owner.Display, owner.Args) };
            return LowerBoundInitialization(ref ctx, insn, binding, signature.ParameterTypes, owner);
        }
        return LowerBindingCall(ref ctx, insn, binding, matched, signature.ParameterTypes, signature.ReturnType,
            hasReceiver: signature.Header.IsInstance);
    }

    private static bool LowerCall(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method, bool isVirtual)
    {
        var (targetAsm, targetHandle, methodName, sig, declaringType, targetInst, fullSig) = method;
        // 普通调用先检查 extern 内联模板，再检查表绑定和宿主成员。
        if (BindingScanner.TryReadInlineAttribute(targetAsm, targetHandle, ctx.Formatter, out var inlineTemplate))
        {
            if (targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress != 0)
                return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{fullSig} 的 [ESInline] 只能标在 extern 成员上。");
            if (!TryPopArgs(ref ctx, insn, ArgumentCount(sig), out var iArgs)) return false;
            return LowerInline(ref ctx, insn, fullSig, inlineTemplate, iArgs, sig.ReturnType, isConstructor: false);
        }

        var declInfo = method.OwnerType();
        if (TryLowerBoundCall(ref ctx, insn, isVirtual, fullSig, methodName, sig, declInfo, targetHandle) is bool bound)
            return bound;

        if (ctx.Bindings.Hosts.TryGet(targetAsm, targetHandle, out var host))
        {
            if (host.Operation == HostOperation.Construct)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"不能在已有对象上调用宿主构造函数 {fullSig}。");
            return LowerHostCall(ref ctx, insn, host, ArgumentCount(sig), sig.ReturnType);
        }

        if (ctx.Bindings.Hosts.ContainsType(targetAsm, declaringType))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"宿主成员缺少映射 {fullSig}。");
        if (!sig.Header.IsInstance && ctx.ConstrainedType is { } constrainedStatic &&
            TypeFacts.IsInterfaceDefinition(targetAsm, declaringType))
        {
            var slot = new MethodDispatch.Method(new(targetAsm, declaringType, targetInst), targetHandle);
            if (MethodDispatch.ResolveStatic(ctx.Set, ctx.Formatter, constrainedStatic, slot) is not { } implementation)
                return ctx.Error(DiagnosticIds.UnmappedApi,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 没有找到 {constrainedStatic.Display} 对 {fullSig} 的唯一静态实现。");
            // 更换分派目标，保留调用方的闭合签名和原始诊断文本。
            method = new ResolvedMethod(implementation.Owner.Assembly, implementation.Handle, implementation.Name,
                sig, implementation.Owner.Type, implementation.Owner.Inst, fullSig);
            declInfo = method.OwnerType();
        }
        if (FrameworkAssembly.IsFramework(method.Assembly.Name) &&
            CoreOperation(ref ctx, insn, fullSig, sig, isVirtual) is bool core) return core;
        return TryLowerDelegateRuntimeCall(ref ctx, insn, declInfo, method.Name, sig)
            ?? LowerManagedCall(ref ctx, insn, method, declInfo, isVirtual);
    }

    private static bool LowerManagedCall(ref LowerContext ctx, IlInstruction insn, ResolvedMethod method,
        TypeInfo declInfo, bool isVirtual)
    {
        var (targetAsm, targetHandle, methodName, sig, declaringType, targetInst, fullSig) = method;
        var isInstanceCall = sig.Header.IsInstance;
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
            else if (!FrameworkAssembly.IsFramework(targetAsm.Name))
            {
                target = new IrInternalStaticCallTarget(targetAsm, targetHandle, TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs), TypePlan.MangledMethodName(methodName, sig, targetInst.MethodArgs), ctx.Scope.NeedsTypeImports);
            }
            else
            {
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的 API：{fullSig}。");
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

            if (FrameworkAssembly.IsFramework(targetAsm.Name) && !constrainedNeedsBox)
            {
                if (!MethodDispatch.IsResourceSlot(targetAsm, declaringType, methodName, sig) || !isVirtual ||
                    declIsVt || recvState.IsStruct || recvState.IsDirectRef)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的框架实例方法：{fullSig}。");
            }

            target = new IrInstanceCallTarget(
                targetAsm, targetHandle, declTypeJs, mangled,
                effectiveVirtual && targetAsm.Metadata.GetMethodDefinition(targetHandle).Attributes
                    .HasFlag(System.Reflection.MethodAttributes.Virtual),
                declIsVt || recvState.IsStruct, recvIsByRefCell,
                constrainedNeedsBox, constrainedTag, methodName == ".ctor",
                ctx.Scope.NeedsTypeImports && !FrameworkAssembly.IsFramework(targetAsm.Name))
            {
                RequiresNullCheck = effectiveVirtual
            };
        }

        return EmitManagedCall(ref ctx, target, argSlots, sig.ReturnType);
    }
}
