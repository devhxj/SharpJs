using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerIntrinsic(ref LowerContext ctx, IlInstruction instruction, RawCall call,
        RuntimeOp operation, bool create)
    {
        // Use the same boolean, byref, value-copy and task boundary as table bindings.
        var binding = new BindingEntry(call.FullSignature, "", "", Kind: BindingKind.Compile)
        {
            CompileOperation = operation
        };
        if (call.Name == ".ctor" && !create)
            return LowerBoundInitialization(ref ctx, instruction, binding, call.Signature.ParameterTypes, call.Parent);
        return LowerBindingCall(ref ctx, instruction, binding, call.FullSignature, call.Signature.ParameterTypes,
            create ? call.Parent : call.Signature.ReturnType, !create && call.Signature.Header.IsInstance, create);
    }

    private static bool LowerHostCall(ref LowerContext ctx, IlInstruction insn, HostMember member, int count, TypeInfo type)
    {
        var target = new IrHostCallTarget(member);
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
        if (type.Display == "void")
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
        else
        {
            var result = StackTypeOf(type);
            ctx.Ops.Add(new IrCall(ctx.Push(result, type.Display == "float32", exactType: type), result, target, [.. args]));
        }
        return true;
    }

    // Both initobj and call .ctor initialize an existing address below the explicit arguments.
    private static bool LowerBoundInitialization(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, ImmutableArray<TypeInfo> parameters, TypeInfo type)
    {
        return LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, parameters, type, isConstructor: true)
            && StoreConstructedValue(ref ctx, insn, type);
    }

    // 两组操作数相同时只保留一份，绑定层让两个分支共用全部子项。
    private static ImmutableArray<int> DistinctOperands(int[] args, ImmutableArray<int> slotOperands) =>
        slotOperands.IsDefaultOrEmpty || slotOperands.SequenceEqual(args) ? default : slotOperands;

    private static bool RefuseBinding(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string signature) =>
        ctx.Error(DiagnosticIds.UnmappedApi,
            $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了被明确拒绝的 API：{signature}（{binding.FidelityNote}）。");

    private static bool LowerBindingCall(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string fullSig,
        ImmutableArray<TypeInfo> parameters, TypeInfo returnType, bool hasReceiver = false, bool isConstructor = false,
        string? callbackSlot = null, TypeInfo? declaringType = null)
    {
        if (binding.Status == BindingStatus.Refused)
            return RefuseBinding(ref ctx, insn, binding, fullSig);

        // 用户实现接收弹栈前的原始操作数。必须在下面改写实参槽之前记录。
        // 栈不足时先记空集，随后的弹栈会报告下溢。
        int arity = parameters.Length + 1;
        var slotOperands = ctx.DispatchSlot is not null && hasReceiver && ctx.Stack.Count >= arity
            ? ImmutableArray.CreateRange(Enumerable.Range(ctx.Stack.Count - arity, arity))
            : default;

        // 默认值工厂也会使用 CIL 栈。先在原实参上方构造，再一起弹出，避免覆盖接收者或回调。
        var count = parameters.Length + (hasReceiver ? 1 : 0);
        if (binding.ExtraArguments == ImportArguments.ResultDefault)
        {
            if (!PushDefault(ref ctx, insn, returnType)) return false;
            count++;
        }
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;

        if (binding.Kind == BindingKind.Compile)
        {
            if (binding.CompileOperation is not { } operation)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"缺少编译操作 {fullSig}。");
            if (operation == RuntimeOp.NewException)
            {
                if (!isConstructor || insn.OpCode.Mnemonic != "newobj" ||
                    binding.ExceptionConstructor is not { } ctor || ctor.Types[0] != returnType.Display)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"异常构造需要 newobj 和已支持的构造签名：{fullSig}。");
                int? Argument(int index) => index < 0 ? null : args[index];
                ctx.Ops.Add(new IrNewException(ctx.Push(StackType.Object, exactType: returnType), ctor.Types,
                    ctor.DefaultMessage, Argument(ctor.MessageIndex), Argument(ctor.InnerIndex), Argument(ctor.ParameterIndex)));
                return true;
            }
            // CIL booleans occupy int32 slots. Convert at the typed call boundary,
            // before an implementation can store the value in an object or Promise.
            // 用户实现收到的是未转换的原始值，转换结果不能覆写原槽。
            for (var i = 0; i < parameters.Length; i++)
            {
                if (TypeNameFormatter.SignatureName(parameters[i].Display) != "bool") continue;
                var slot = args[i + (hasReceiver ? 1 : 0)];
                var converted = slotOperands.IsDefaultOrEmpty ? slot : ctx.TemporarySlot;
                ctx.Ops.Add(new IrUnary(converted, StackType.Int32, IrUnaryOp.ToBoolean, slot));
                if (!slotOperands.IsDefaultOrEmpty) args[i + (hasReceiver ? 1 : 0)] = converted;
            }
            var hasValue = isConstructor || returnType.Display != "void";
            var clone = hasValue && TypeFacts.IsStructType(ctx.Set, returnType, ctx.Formatter);
            var result = clone ? StackType.ValueType :
                StorageStack(ctx.Set, ctx.Formatter, returnType);
            ctx.Ops.Add(new IrRuntimeCall(hasValue ? ctx.Push(result, returnType.Display == "float32", clone, exactType: returnType) : null,
                // 构造器工厂交付新值。保留值类型的栈标记供后续赋值使用，普通方法返回值仍需隔离别名。
                hasValue ? result : null, operation, [.. args], CloneReturn: clone && !isConstructor)
            {
                TaskType = returnType.Args.Length == 1 && SuspensionShape.Classify(returnType).IsTask
                    ? TypeFacts.RuntimeTypeTag(returnType) : null,
                CallbackSlot = callbackSlot,
                DispatchSlot = ctx.DispatchSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
            });
            return true;
        }
        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            // 模板直接在接收者上取成员，无法先分派到用户实现。
            if (!slotOperands.IsDefaultOrEmpty)
                return ctx.Error(DiagnosticIds.InvalidContractArgument,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {fullSig} 时需要分派到用户实现，不能使用内联模板。");
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        if (binding.SelfHosted is not { } sh)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"缺少自举实现 {fullSig}。");
        var target = new IrBoundCallTarget(binding)
        {
            Signature = fullSig,
            DeclaringScope = declaringType == null ? default : WhiteListLookup.Scope(ctx.Set, declaringType)
        };
        // 自托管绑定可能缓存实参或将泛型形参擦除为 object。闭合边界处复制值类型，
        // 并在目标形参不是 bool 时将 CIL int32 布尔值转为 JS boolean。不复制 byref 接收者。
        var implParams = sh.Assembly.Metadata.GetMethodDefinition(sh.Handle).DecodeSignature(ctx.Formatter, Instantiation.Empty).ParameterTypes;
        for (int i = 0; i < parameters.Length; i++)
        {
            int index = hasReceiver ? i + 1 : i;
            if (TypeShapeInfo.IsPrimitive(parameters[i], PrimitiveTypeCode.Boolean) &&
                index < implParams.Length &&
                !TypeShapeInfo.IsPrimitive(implParams[index], PrimitiveTypeCode.Boolean))
            {
                // 与编译钩子相同，用户实现需要未转换的原始值。
                var converted = slotOperands.IsDefaultOrEmpty ? args[index] : ctx.TemporarySlot;
                ctx.Ops.Add(new IrUnary(converted, StackType.Int32, IrUnaryOp.ToBoolean, args[index]));
                if (!slotOperands.IsDefaultOrEmpty) args[index] = converted;
            }
            if (!TypeFacts.IsStructType(ctx.Set, parameters[i], ctx.Formatter)) continue;
            int copy = ctx.TemporarySlot;
            ctx.Ops.Add(new IrRuntimeCall(copy, StackType.ValueType, RuntimeOp.CopyValue, [args[index]]));
            args[index] = copy;
        }

        if (binding.ExtraArguments == ImportArguments.SequenceType)
        {
            // 只有自举实现接收附加常量。用户虚槽仍使用弹栈前保存的原始实参。
            if (returnType.Args is not [var element])
                return ctx.Error(DiagnosticIds.InvalidContractArgument, $"无法确定序列的闭合元素类型：{fullSig}。");
            args = [.. args, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(returnType)),
                LiteralArgument(ref ctx, SequenceElementTags(ref ctx, element))];
        }
        else if (binding.ExtraArguments == ImportArguments.ResultDefault)
        {
            bool copy = TypeFacts.IsStructType(ctx.Set, returnType, ctx.Formatter);
            args = [.. args, LiteralArgument(ref ctx, copy ? 1 : 0)];
        }
        // 嵌套的静态默认值工厂不能继承外层调用的用户虚槽。
        return EmitManagedCall(ref ctx, target, args, returnType, isConstructor, hasReceiver ? ctx.DispatchSlot : null, slotOperands);
    }

    private static bool EmitManagedCall(ref LowerContext ctx, IrCallTarget target, int[] args, TypeInfo returnType,
        bool isConstructor = false, string? dispatchSlot = null, ImmutableArray<int> slotOperands = default)
    {
        IrCall Call(int? result, StackType? type, bool clone) => new(result, type, target, [.. args], clone)
        {
            DispatchSlot = dispatchSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
        };
        if (!isConstructor && returnType.Display == "void")
        {
            ctx.Ops.Add(Call(null, null, false));
            return true;
        }
        bool copyResult = !isConstructor && TypeFacts.IsStructType(ctx.Set, returnType, ctx.Formatter);
        var rt = isConstructor ? StackType.Object : copyResult ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, returnType);
        ctx.Ops.Add(Call(ctx.Push(rt, !isConstructor && returnType.Display == "float32", copyResult, exactType: returnType), rt, copyResult));
        return true;
    }

    private static bool LowerInline(ref LowerContext ctx, IlInstruction insn, string signature, string source,
        int[] args, TypeInfo returnType, bool isConstructor, bool alias = false)
    {
        if (!ctx.Scope.TryGetTemplate(source, args.Length, alias, out var template, out var error))
            return ctx.Error(DiagnosticIds.InvalidInlineTemplate,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {signature} 时发现无效的 JS 内联表达式（{error}）。");

        var target = new IrInlineCallTarget(template);
        if (!isConstructor && returnType.Display == "void")
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
        else
        {
            var rt = isConstructor ? StackType.Object : StorageStack(ctx.Set, ctx.Formatter, returnType);
            ctx.Ops.Add(new IrCall(ctx.Push(rt, returnType.Display == "float32", exactType: returnType), rt, target, [.. args]));
        }
        return true;
    }
}
