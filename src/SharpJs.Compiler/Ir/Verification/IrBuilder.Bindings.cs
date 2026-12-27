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
        var binding = new BindingEntry(call.FullSignature, "", "", "", Kind: BindingKind.Compile)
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

    private static bool LowerBindingCall(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string fullSig,
        ImmutableArray<TypeInfo> parameters, TypeInfo returnType, bool hasReceiver = false, bool isConstructor = false)
    {
        if (binding.Status == BindingStatus.Refused || binding.Kind == BindingKind.Discard)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了被明确拒绝的 API：{fullSig}（{binding.FidelityNote}）。");

        // 接口分派把弹栈前的原始操作数交给接收者的槽。必须在下面改写实参槽之前记录。
        // 栈不足时先记空集，随后的弹栈会报告下溢。
        int arity = parameters.Length + 1;
        var slotOperands = ctx.InterfaceSlot is not null && hasReceiver && ctx.Stack.Count >= arity
            ? ImmutableArray.CreateRange(Enumerable.Range(ctx.Stack.Count - arity, arity))
            : default;

        // List<T>.Find 未命中时返回 default(T)。必须在弹栈前压入默认值，避免覆写输入槽位。
        if (binding.Kind == BindingKind.Compile && binding.CompileOperation == RuntimeOp.ListFind)
        {
            if (!PushDefault(ref ctx, insn, returnType) ||
                !TryPopArgs(ref ctx, insn, parameters.Length + (hasReceiver ? 1 : 0) + 1, out var findArgs)) return false;
            bool copy = TypeFacts.IsStructType(ctx.Set, returnType, ctx.Formatter);
            AddRuntime(ref ctx, RuntimeOp.ListFind, [.. findArgs, LiteralArgument(ref ctx, copy ? 1 : 0)],
                copy ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, returnType), returnType, copy);
            return true;
        }

        if (!TryPopArgs(ref ctx, insn, parameters.Length + (hasReceiver ? 1 : 0), out var args)) return false;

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
            // 接口槽收到的是未转换的原始值，转换结果不能覆写原槽。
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
                InterfaceSlot = ctx.InterfaceSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
            });
            return true;
        }
        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            // 模板直接在接收者上取成员，无法先分派到用户类型的接口槽。
            if (!slotOperands.IsDefaultOrEmpty)
                return ctx.Error(DiagnosticIds.InvalidContractArgument,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用接口成员 {fullSig}：接口声明不能使用内联模板，否则用户实现无法被调用。");
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        var target = new IrBoundCallTarget(binding);
        if (isConstructor && returnType.DefinitionName == typeof(List<>).FullName &&
            FrameworkAssembly.IsFramework(returnType.DeclaredAssemblyName) &&
            returnType.Args is [var element])
        {
            int list = ctx.TemporarySlot;
            ctx.Ops.Add(new IrCall(list, StackType.Object, target, [.. args]));
            var tags = new List<string> { TypeFacts.RuntimeTypeTag(element) };
            if (!TypeFacts.IsValueType(ctx.Set, element, ctx.Formatter) && !NullableTypeInfo.IsNullable(element))
            {
                tags.Add("System.Object");
                tags.AddRange(CovariantArrayTags(ref ctx, element).Select(tag => tag[..^2]));
            }
            AddRuntime(ref ctx, RuntimeOp.TagList, [list, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(returnType)),
                LiteralArgument(ref ctx, string.Join("|", tags.Distinct(StringComparer.Ordinal)))], StackType.Object, returnType);
            return true;
        }
        // 自托管绑定可能缓存实参或将泛型形参擦除为 object。闭合边界处复制值类型，
        // 并在目标形参不是 bool 时将 CIL int32 布尔值转为 JS boolean。不复制 byref 接收者。
        var implParams = binding.SelfHosted is { } sh
            ? sh.Assembly.Metadata.GetMethodDefinition(sh.Handle).DecodeSignature(ctx.Formatter, Instantiation.Empty).ParameterTypes
            : default;
        for (int i = 0; i < parameters.Length; i++)
        {
            int index = hasReceiver ? i + 1 : i;
            if (TypeShapeInfo.IsPrimitive(parameters[i], PrimitiveTypeCode.Boolean) &&
                !implParams.IsDefault && index < implParams.Length &&
                !TypeShapeInfo.IsPrimitive(implParams[index], PrimitiveTypeCode.Boolean))
            {
                // 与编译钩子相同：接口槽需要未转换的原始值。
                var converted = slotOperands.IsDefaultOrEmpty ? args[index] : ctx.TemporarySlot;
                ctx.Ops.Add(new IrUnary(converted, StackType.Int32, IrUnaryOp.ToBoolean, args[index]));
                if (!slotOperands.IsDefaultOrEmpty) args[index] = converted;
            }
            if (!TypeFacts.IsStructType(ctx.Set, parameters[i], ctx.Formatter)) continue;
            int copy = ctx.TemporarySlot;
            ctx.Ops.Add(new IrRuntimeCall(copy, StackType.ValueType, RuntimeOp.CopyValue, [args[index]]));
            args[index] = copy;
        }

        return EmitManagedCall(ref ctx, target, args, returnType, isConstructor, ctx.InterfaceSlot, slotOperands);
    }

    private static bool EmitManagedCall(ref LowerContext ctx, IrCallTarget target, int[] args, TypeInfo returnType,
        bool isConstructor = false, string? interfaceSlot = null, ImmutableArray<int> slotOperands = default)
    {
        IrCall Call(int? result, StackType? type, bool clone) => new(result, type, target, [.. args], clone)
        {
            InterfaceSlot = interfaceSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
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
