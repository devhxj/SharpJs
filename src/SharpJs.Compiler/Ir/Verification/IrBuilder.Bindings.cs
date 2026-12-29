using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>语言和内存协议在调用点确定实际操作。普通成员绑定由生成表提供，不构造临时白名单条目。</summary>
    private static bool LowerProtocolCall(ref LowerContext ctx, IlInstruction instruction, RawCall call,
        RuntimeOp operation, bool create)
    {
        var parameters = call.Signature.ParameterTypes;
        bool constructor = create || call.Name == ".ctor";
        bool receiver = !constructor && call.Signature.Header.IsInstance;
        var slots = DispatchOperands(ref ctx, parameters.Length, receiver);
        if (!TryPopArgs(ref ctx, instruction, parameters.Length + (receiver ? 1 : 0), out var args)) return false;
        return EmitRuntimeCall(ref ctx, operation, parameters, constructor ? call.Parent : call.Signature.ReturnType,
            args, slots, receiver, constructor, null) && (!constructor || create || StoreConstructedValue(ref ctx, instruction, call.Parent));
    }

    // 虚槽分派必须收到转换前的操作数。栈不足交给 TryPopArgs 报告，不能在这里提前访问。
    private static ImmutableArray<int> DispatchOperands(ref LowerContext ctx, int parameterCount, bool hasReceiver)
    {
        int arity = parameterCount + 1;
        return ctx.DispatchSlot is not null && hasReceiver && ctx.Stack.Count >= arity
            ? ImmutableArray.CreateRange(Enumerable.Range(ctx.Stack.Count - arity, arity))
            : default;
    }

    private static string? TaskTag(TypeInfo returnType) =>
        returnType.Args.Length == 1 && SuspensionShape.Classify(returnType).IsTask ? TypeFacts.RuntimeTypeTag(returnType) : null;

    private static bool EmitRuntimeCall(ref LowerContext ctx, RuntimeOp operation, ImmutableArray<TypeInfo> parameters,
        TypeInfo returnType, int[] args, ImmutableArray<int> slotOperands, bool hasReceiver, bool isConstructor, string? callbackSlot)
    {
        // CIL booleans occupy int32 slots. Convert at the typed call boundary,
        // before an implementation can store the value in an object or Promise.
        // 用户实现收到的是未转换的原始值，转换结果不能覆写原槽。
        for (var i = 0; i < parameters.Length; i++)
        {
            if (!TypeShapeInfo.IsPrimitive(parameters[i], PrimitiveTypeCode.Boolean)) continue;
            var slot = args[i + (hasReceiver ? 1 : 0)];
            var converted = slotOperands.IsDefaultOrEmpty ? slot : ctx.TemporarySlot;
            ctx.Ops.Add(new IrUnary(converted, StackType.Int32, IrUnaryOp.ToBoolean, slot));
            if (!slotOperands.IsDefaultOrEmpty) args[i + (hasReceiver ? 1 : 0)] = converted;
        }
        var hasValue = isConstructor || returnType.Display != "void";
        var clone = hasValue && TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter);
        var result = StorageStack(ctx.Formatter, returnType, clone);
        ctx.Ops.Add(new IrRuntimeCall(hasValue ? ctx.Push(result, returnType.Display == "float32", clone, exactType: returnType) : null,
            // 构造器工厂交付新值。保留值类型的栈标记供后续赋值使用，普通方法返回值仍需隔离别名。
            hasValue ? result : null, operation, [.. args], CloneReturn: clone && !isConstructor)
        {
            TaskType = TaskTag(returnType),
            CallbackSlot = callbackSlot,
            DispatchSlot = ctx.DispatchSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
        });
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
        string? callbackSlot = null, TypeInfo? declaringType = null, PrimitiveTypeCode defaultComparison = default)
    {
        if (binding.Status == BindingStatus.Refused)
            return RefuseBinding(ref ctx, insn, binding, fullSig);

        var slotOperands = DispatchOperands(ref ctx, parameters.Length, hasReceiver);

        // 默认值工厂也会使用 CIL 栈。先在原实参上方构造，再一起弹出，避免覆盖接收者或回调。
        var count = parameters.Length + (hasReceiver ? 1 : 0);
        if (binding.DefaultArgumentType(returnType, parameters) is { } defaultType)
        {
            if (!PushDefault(ref ctx, insn, defaultType)) return false;
            count++;
        }
        var receiver = hasReceiver && count <= ctx.Stack.Count ? ctx.Stack[^count] : default;
        if (!TryPopArgs(ref ctx, insn, count, out var args)) return false;
        // T 闭合成引用类型时，constrained. 的接收者是装着对象引用的地址。
        // 先完成实参求值，再读取一次该位置。虚槽和自举导入必须看到同一个对象。
        if (hasReceiver && receiver.Type == StackType.ManagedRef && ctx.ConstrainedType is { } constraint)
        {
            if (!TypeFacts.IsValueType(ctx.Set, constraint, ctx.Formatter))
                args[0] = ReadReceiver(ref ctx, args[0], receiver, StackType.Object);
            else if (declaringType != null && !TypeFacts.IsValueType(ctx.Set, declaringType, ctx.Formatter) &&
                TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, declaringType, out var image, out var definition) &&
                !TypeFacts.IsInterfaceDefinition(image, definition))
            {
                // 值类型直接实现的接口和重写保留地址。引用基类的实现需要闭合值的箱，
                // 例如 Enum 上的实例成员必须看到具体枚举身份，不能看到引用单元。
                var storage = StorageStack(ctx.Formatter, constraint, TypeFacts.NeedsValueCopy(ctx.Set, constraint, ctx.Formatter));
                var value = ReadReceiver(ref ctx, args[0], receiver, storage);
                args[0] = BoxOperand(ref ctx, value, storage, constraint, temporary: true);
            }
            if (!slotOperands.IsDefaultOrEmpty) slotOperands = slotOperands.SetItem(0, args[0]);
        }

        if (binding.Kind == BindingKind.Compile)
        {
            if (binding.RuntimeOperation is not { } operation)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"缺少编译操作 {fullSig}。");
            if (operation == RuntimeOp.NewException)
            {
                if (!isConstructor || insn.OpCode != ILOpCode.Newobj ||
                    binding.ExceptionConstructor is not { } ctor || ctor.Types[0] != returnType.Display)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"异常构造需要 newobj 和已支持的构造签名：{fullSig}。");
                int? Argument(int index) => index < 0 ? null : args[index];
                ctx.Ops.Add(new IrNewException(ctx.Push(StackType.Object, exactType: returnType), ctor.Types,
                    ctor.DefaultMessage, Argument(ctor.MessageIndex), Argument(ctor.InnerIndex), Argument(ctor.ParameterIndex)));
                return true;
            }
            // 普通自举调用必须经过 Import 的签名校验与模块解析。这里仅剩需要追加回调的构建器。
            if (callbackSlot == null)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"缺少调用点编译规则：{fullSig}。");
            return EmitRuntimeCall(ref ctx, operation, parameters, returnType, args, slotOperands, hasReceiver, isConstructor, callbackSlot);
        }
        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            // 模板直接在接收者上取成员，无法先分派到用户实现。
            if (!slotOperands.IsDefaultOrEmpty)
                return ctx.Error(DiagnosticIds.InvalidContractArgument,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {fullSig} 时需要分派到用户实现，不能使用内联模板。");
            if (hasReceiver && binding.Kind == BindingKind.Inline && (ctx.ConstrainedType ?? declaringType) is { } type &&
                TypeFacts.IsPrimitiveValueType(type))
                args[0] = ScalarReceiver(ref ctx, args[0], receiver, type);
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        if (binding.SelfHosted is not { } sh)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"缺少自举实现 {fullSig}。");
        var target = new IrBoundCallTarget(binding)
        {
            TaskType = TaskTag(returnType),
            OpensIterator = binding.RuntimeOperation == RuntimeOp.CollectionGetEnumerator && declaringType != null &&
                SuspensionShape.Classify(declaringType) is { Kind: StateMachineKind.Iterator, Reusable: true },
            DefaultComparison = defaultComparison,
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
            if (!TypeFacts.NeedsValueCopy(ctx.Set, parameters[i], ctx.Formatter)) continue;
            int copy = ctx.TemporarySlot;
            ctx.Ops.Add(new IrRuntimeCall(copy, StackType.ValueType, RuntimeOp.CopyValue, [args[index]]));
            args[index] = copy;
        }

        // 只有自举实现接收附加常量。用户虚槽仍使用弹栈前保存的原始实参。
        var extra = binding.ExtraArguments;
        if (extra == ImportArguments.ArrayElement)
        {
            if (parameters.IsEmpty || !TypeShapeInfo.IsSZArray(parameters[0], out var element))
                return ctx.Error(DiagnosticIds.InvalidContractArgument, $"首个形参必须为一维向量：{fullSig}。");
            args = [.. args, LiteralArgument(ref ctx, WritableElementType(ref ctx, element))];
        }
        else if (extra == ImportArguments.ArrayFactory)
        {
            if (!TypeShapeInfo.IsSZArray(returnType, out var element))
                return ctx.Error(DiagnosticIds.InvalidContractArgument, $"序列工厂的返回类型必须为一维向量：{fullSig}。");
            if (!TryArrayLayout(ref ctx, insn, element, 1, out var layout)) return false;
            target = target with { ArrayFactory = layout };
        }
        else if ((extra & (ImportArguments.SequenceType | ImportArguments.ResultType)) != 0)
        {
            // 工厂返回的载体要能通过声明类型和接口测试。类型身份包括 Nullable 外壳，
            // 比较时使用的载荷则与普通的闭合实参遵循同一规则。
            var graph = TypeFacts.FactoryTypes(ctx.Set, ctx.OwnerAssembly, ctx.Formatter, returnType, binding.ResultDefinition);
            if (graph == null)
                return ctx.Error(DiagnosticIds.InvalidContractArgument, $"无法解析工厂与返回值匹配的闭合类型：{fullSig}。");
            var tags = TypeFacts.ProjectTypeTags(ctx.Set, ctx.Formatter, graph, ctx.Scope.TypeTests,
                includeDeclarations: false, out var sequenceElement);
            int types = LiteralArgument(ref ctx, string.Join("|", tags));
            if ((extra & ImportArguments.SequenceType) != 0)
            {
                if (sequenceElement == null)
                    return ctx.Error(DiagnosticIds.InvalidContractArgument, $"无法确定序列的闭合元素类型：{fullSig}。");
                args = [.. args, types, LiteralArgument(ref ctx, ElementBox(ref ctx, sequenceElement))];
            }
            else args = returnType.Args is [var element]
                    ? [.. args, types, LiteralArgument(ref ctx, TypeFacts.ComparisonTag(element))]
                    : [.. args, types];
        }
        else if (binding.ExtraArguments == ImportArguments.ResultDefault)
        {
            bool copy = TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter);
            args = [.. args, LiteralArgument(ref ctx, copy ? 1 : 0)];
        }
        if (binding.Comparison is { } comparison)
        {
            if ((extra & ImportArguments.Key) != 0)
                args = [.. args, LiteralArgument(ref ctx, TypeFacts.ComparisonTag(comparison.Resolve(parameters)))];
            if ((extra & ImportArguments.ComparerSlots) != 0)
            {
                if (MethodDispatch.ResolveComparerSlots(ctx.Set, ctx.Formatter, ctx.OwnerAssembly,
                    parameters[comparison.Parameter]) is not { } slots)
                    return ctx.Error(DiagnosticIds.InvalidContractArgument, $"无法解析比较器的闭合接口：{fullSig}。");
                args = extra.ComparerSlotCount() == 1
                    ? [.. args, CallbackArgument(ref ctx, slots.Equality)]
                    : [.. args, CallbackArgument(ref ctx, slots.Equality), CallbackArgument(ref ctx, slots.Hash)];
                if ((extra & ImportArguments.ComparerDefault) != 0)
                {
                    // 源集合没有显式比较器时，用户的 Equals(object) 必须收到与 Default 相同的实例。
                    var graph = TypeFacts.FactoryTypes(ctx.Set, ctx.OwnerAssembly, ctx.Formatter,
                        parameters[comparison.Parameter], typeof(EqualityComparer<>).FullName);
                    if (graph == null)
                        return ctx.Error(DiagnosticIds.InvalidContractArgument, $"无法解析默认比较器的闭合类型：{fullSig}。");
                    var tags = TypeFacts.ProjectTypeTags(ctx.Set, ctx.Formatter, graph, ctx.Scope.TypeTests,
                        includeDeclarations: false, out _);
                    args = [.. args, LiteralArgument(ref ctx, string.Join("|", tags))];
                }
            }
        }
        // 嵌套的静态默认值工厂不能继承外层调用的用户虚槽。
        return EmitManagedCall(ref ctx, target, args, returnType, isConstructor, hasReceiver ? ctx.DispatchSlot : null, slotOperands);
    }

    // 隐式回调的接收者是显式实参，并非当前调用的 this。只按完整闭包裁剪未实现的槽。
    private static int CallbackArgument(ref LowerContext ctx, MethodDispatch.Method declaration)
    {
        var slot = declaration.Slot(ctx.Set, ctx.Formatter);
        return LiteralArgument(ref ctx, ctx.Scope.DispatchBridges?.Contains(slot) == false ? null : slot);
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
        bool copyResult = !isConstructor && TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter);
        var rt = isConstructor ? StackType.Object : StorageStack(ctx.Formatter, returnType, copyResult);
        ctx.Ops.Add(Call(ctx.Push(rt, !isConstructor && returnType.Display == "float32", copyResult, exactType: returnType), rt, copyResult));
        return true;
    }

    private static bool LowerInline(ref LowerContext ctx, IlInstruction insn, string signature, string source,
        int[] args, TypeInfo returnType, bool isConstructor, bool alias = false, WebSignature? web = null)
    {
        if (!ctx.Scope.TryGetTemplate(source, args.Length, alias, out var template, out var error))
            return ctx.Error(DiagnosticIds.InvalidInlineTemplate,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用 {signature} 时发现无效的 JS 内联表达式（{error}）。");

        var target = new IrInlineCallTarget(template) { Web = web };
        if (!isConstructor && returnType.Display == "void")
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
        else
        {
            var rt = isConstructor ? StackType.Object : StorageStack(ctx.Formatter, returnType);
            ctx.Ops.Add(new IrCall(ctx.Push(rt, returnType.Display == "float32", exactType: returnType), rt, target, [.. args]));
        }
        return true;
    }
}
