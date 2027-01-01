using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>语言和内存协议在调用点确定实际操作。普通成员绑定由生成表提供，不构造临时白名单条目。</summary>
    private static bool LowerProtocolCall(ref LowerContext ctx, RawCall call,
        RuntimeOp operation, bool create)
    {
        var parameters = call.Signature.ParameterTypes;
        bool constructor = create || call.Name == ".ctor";
        bool receiver = !constructor && call.Signature.Header.IsInstance;
        var args = ctx.PopArguments(parameters.Length + (receiver ? 1 : 0));
        var slots = DispatchOperands(ref ctx, args, parameters.Length, receiver);
        return EmitRuntimeCall(ref ctx, operation, parameters, constructor ? call.Parent : call.Signature.ReturnType,
            args, slots, receiver, constructor, null) && (!constructor || create || StoreConstructedValue(ref ctx, call.Parent));
    }

    // 在约束接收者确定后保存虚槽的真实实参，不包含适配器使用的默认值或其他附加项。
    private static ImmutableArray<int> DispatchOperands(ref LowerContext ctx, int[] args, int parameterCount, bool hasReceiver) =>
        ctx.DispatchSlot is not null && hasReceiver ? ImmutableArray.Create(args, 0, parameterCount + 1) : default;

    // CIL 布尔值占用 i4 槽。用户实现仍需原始值，只有适配调用读取转换后的 JS 布尔值。
    private static void ConvertBoolean(ref LowerContext ctx, int[] args, int index, ImmutableArray<int> slotOperands)
    {
        var source = args[index];
        var converted = slotOperands.IsDefaultOrEmpty ? source : ctx.TemporarySlot;
        ctx.Ops.Add(new IrUnary(converted, StackType.Int32, IrUnaryOp.ToBoolean, source));
        args[index] = converted;
    }

    private static bool EmitRuntimeCall(ref LowerContext ctx, RuntimeOp operation, ImmutableArray<TypeInfo> parameters,
        TypeInfo returnType, int[] args, ImmutableArray<int> slotOperands, bool hasReceiver, bool isConstructor,
        string? callbackSlot, string? notification = null)
    {
        for (var i = 0; i < parameters.Length; i++)
            if (TypeShapeInfo.IsPrimitive(parameters[i], PrimitiveTypeCode.Boolean))
                ConvertBoolean(ref ctx, args, hasReceiver ? i + 1 : i, slotOperands);
        var hasValue = isConstructor || returnType != TypeInfo.Void;
        var clone = hasValue && TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter);
        var result = StorageStack(ctx.Formatter, returnType, clone);
        ctx.Ops.Add(new IrRuntimeCall(hasValue ? ctx.Push(result, isStruct: clone, exactType: returnType) : null,
            // 构造器工厂交付新值。保留值类型的栈标记供后续赋值使用，普通方法返回值仍需隔离别名。
            hasValue ? result : null, operation, [.. args], CloneReturn: clone && !isConstructor)
        {
            TaskType = SuspensionShape.TaskTag(returnType),
            CallbackSlot = callbackSlot, NotificationSlot = notification,
            DispatchSlot = ctx.DispatchSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
        });
        return true;
    }

    // Both initobj and call .ctor initialize an existing address below the explicit arguments.
    private static bool LowerBoundInitialization(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, ImmutableArray<TypeInfo> parameters, TypeInfo type)
    {
        return LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, parameters, type, isConstructor: true)
            && StoreConstructedValue(ref ctx, type);
    }

    // 两组操作数相同时只保留一份，绑定层让两个分支共用全部子项。
    private static ImmutableArray<int> DistinctOperands(int[] args, ImmutableArray<int> slotOperands) =>
        slotOperands.IsDefaultOrEmpty || slotOperands.SequenceEqual(args) ? default : slotOperands;

    private static bool RefuseBinding(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string signature) =>
        ctx.Error(DiagnosticIds.UnmappedApi,
            $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了被明确拒绝的 API：{signature}（{binding.FidelityNote}）。");

    private static bool LowerBindingCall(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string fullSig,
        ImmutableArray<TypeInfo> parameters, TypeInfo returnType, bool hasReceiver = false, bool isConstructor = false,
        string? callbackSlot = null, TypeInfo? declaringType = null, TypeInfo? defaultComparison = null,
        MethodDefinition? declaration = null, RawCall? reference = null, string? notification = null)
    {
        if (binding.Status == BindingStatus.Refused)
            return RefuseBinding(ref ctx, insn, binding, fullSig);

        // 默认值工厂也会使用 CIL 栈。先在原实参上方构造，再一起弹出，避免覆盖接收者或回调。
        var count = parameters.Length + (hasReceiver ? 1 : 0);
        if (binding.DefaultArgumentType(returnType, parameters, hasReceiver ? declaringType : null) is { } defaultType)
        {
            if (!PushDefault(ref ctx, insn, defaultType)) return false;
            count++;
        }
        var receiver = hasReceiver ? ctx.Peek(count) : default;
        var args = ctx.PopArguments(count);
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
        }
        var slotOperands = DispatchOperands(ref ctx, args, parameters.Length, hasReceiver);

        if (binding.Kind == BindingKind.Compile)
        {
            if (binding.RuntimeOperation is not { } operation)
                return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "缺少编译操作");
            if (operation == RuntimeOp.ContainsManagedReferences)
            {
                if (ctx.Members.Method(insn.Entity).MethodArgs is not [var type] ||
                    MemoryLayout.ContainsManagedReferences(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter) is not { } contains)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "无法确定闭合类型的托管引用布局");
                return LowerInline(ref ctx, insn, fullSig, contains ? "true" : "false", args, returnType, false);
            }
            if (operation == RuntimeOp.NewException)
            {
                if (!isConstructor || insn.OpCode != ILOpCode.Newobj ||
                    binding.ExceptionConstructor is not { } ctor || ctor.Types[0] != returnType.Display)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "异常构造需要 newobj 和已支持的构造签名");
                int? Argument(int index) => index < 0 ? null : args[index];
                ctx.Ops.Add(new IrNewException(ctx.Push(StackType.Object, exactType: returnType), ctor.Types,
                    ctor.DefaultMessage, Argument(ctor.MessageIndex), Argument(ctor.InnerIndex), Argument(ctor.ParameterIndex)));
                return true;
            }
            // 注册方式已落实到具体槽。后续阶段只关心挂起由直接异步方法还是构建器发起。
            operation = operation switch
            {
                RuntimeOp.AsyncBuilderAwaitSafe => RuntimeOp.AsyncBuilderAwait,
                RuntimeOp.SuspendSafeAwaiter => RuntimeOp.SuspendAwaiter,
                _ => operation
            };
            if (operation is RuntimeOp.AwaitTask or RuntimeOp.SuspendAwaiter)
            {
                if (!ctx.RuntimeAsync || insn.OpCode != ILOpCode.Call || parameters.Length != 1)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "挂起操作要求 runtime-async 方法内的直接调用");
                return EmitRuntimeCall(ref ctx, operation, parameters, returnType, args, slotOperands, false, false, null, notification);
            }
            // 普通自举调用必须经过 Import 的签名校验与模块解析。构建器还需要追加回调。
            if (callbackSlot == null)
                return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "缺少调用点编译规则");
            return EmitRuntimeCall(ref ctx, operation, parameters, returnType, args, slotOperands, hasReceiver, isConstructor, callbackSlot, notification);
        }
        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            // 模板直接在接收者上取成员，无法先分派到用户实现。
            if (!slotOperands.IsDefaultOrEmpty)
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "需要分派到用户实现，不能使用内联模板");
            // 不可变标量的模板接收当前值。先计算所有实参，再从地址取值，保证后续实参对接收者的写入可见。
            if (hasReceiver && binding.Kind == BindingKind.Inline && (ctx.ConstrainedType ?? declaringType) is { } type &&
                (TypeFacts.IsPrimitiveValueType(type) || BindingTable.Carrier(ctx.Set, type) is
                    ValueCarrier.String or ValueCarrier.Number or ValueCarrier.BigInt))
                args[0] = ScalarReceiver(ref ctx, args[0], receiver, type);
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        if (binding.SelfHosted is not { } sh)
            return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "缺少自举实现");
        var implParams = sh.Assembly.Metadata.GetMethodDefinition(sh.Handle).DecodeSignature(ctx.Formatter, Instantiation.Empty).ParameterTypes;
        foreach (int parameter in binding.SequenceArguments)
        {
            var sequence = parameters[parameter];
            if (MethodDispatch.ResolveEnumeration(ctx.Set, ctx.Formatter, ctx.OwnerAssembly, sequence) is not { } slots)
                return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "无法解析序列形参的枚举接口");
            var open = ctx.Session.MemberNames.Slot(slots.Open);
            // 没有托管实现时，数组、查询和生成器直接提供原生迭代协议。
            if (ctx.Scope.DispatchBridges?.Contains(open) == false) continue;
            int index = hasReceiver ? parameter + 1 : parameter;
            int adapted = ctx.TemporarySlot;
            bool copy = TypeFacts.NeedsValueCopy(ctx.Set, sequence.Args[0], ctx.Formatter);
            ctx.Ops.Add(new IrRuntimeCall(adapted, StackType.Object, RuntimeOp.ManagedSequence,
                [args[index], LiteralArgument(ref ctx, open), CallbackArgument(ref ctx, slots.Move),
                 CallbackArgument(ref ctx, slots.Current), CallbackArgument(ref ctx, slots.Dispose),
                 LiteralArgument(ref ctx, copy ? 1 : 0)]));
            args[index] = adapted;
        }
        var target = new IrBoundCallTarget(binding)
        {
            TaskType = SuspensionShape.TaskTag(returnType),
            OpensIterator = binding.RuntimeOperation == RuntimeOp.CollectionGetEnumerator && declaringType != null &&
                SuspensionShape.Classify(declaringType) is { Kind: StateMachineKind.Iterator, Reusable: true },
            DefaultComparison = defaultComparison,
            Callbacks = ImportedCallbacks(ref ctx, parameters, hasReceiver, declaration, reference, implParams),
            Signature = fullSig,
            DeclaringScope = declaringType == null ? default : WhiteListLookup.Scope(ctx.Set, declaringType)
        };
        // 自托管绑定可能缓存实参或将泛型形参擦除为 object。闭合边界处复制值类型，
        // 并在目标形参不是 bool 时将 CIL int32 布尔值转为 JS boolean。不复制 byref 接收者。
        for (int i = 0; i < parameters.Length; i++)
        {
            int index = hasReceiver ? i + 1 : i;
            if (i == 0 && binding.ExtraArguments.Payload == ImportPayload.FormatValue)
            {
                // box 自身已经按值复制。枚举保留声明表，Nullable<T> 的空值不产生箱。
                var input = parameters[i];
                if (TypeFacts.IsValueType(ctx.Set, input, ctx.Formatter))
                    args[index] = BoxOperand(ref ctx, args[index], StorageStack(ctx.Formatter, input), input, temporary: true);
                continue;
            }
            if (TypeShapeInfo.IsPrimitive(parameters[i], PrimitiveTypeCode.Boolean) &&
                index < implParams.Length &&
                !TypeShapeInfo.IsPrimitive(implParams[index], PrimitiveTypeCode.Boolean))
                ConvertBoolean(ref ctx, args, index, slotOperands);
            if (!TypeFacts.NeedsValueCopy(ctx.Set, parameters[i], ctx.Formatter)) continue;
            int copy = ctx.TemporarySlot;
            ctx.Ops.Add(new IrRuntimeCall(copy, StackType.ValueType, RuntimeOp.CopyValue, [args[index]]));
            args[index] = copy;
        }

        // 只有自举实现接收附加常量。用户虚槽仍使用弹栈前保存的原始实参。
        var extra = binding.ExtraArguments;
        if (extra.Payload is ImportPayload.EntryAssembly or ImportPayload.ReflectionTypes or ImportPayload.ManifestResources)
        {
            // 清单的闭包在所有自举方法完成验证后才确定，IR 只记录需要的不可变表。
            args = [.. args, LiteralArgument(ref ctx, new ReflectionInput(extra.Payload))];
        }
        else if (extra.Payload == ImportPayload.ReferenceStorage)
        {
            if (parameters is not [var source] || !TypeShapeInfo.IsByReference(source, out var from) ||
                !TypeShapeInfo.IsByReference(returnType, out var to))
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "引用重解释要求源和目标均为托管引用");
            var input = PrimitiveStorage.FromType(ctx.Formatter.EnumStorage(from) ?? from);
            var output = PrimitiveStorage.FromType(ctx.Formatter.EnumStorage(to) ?? to);
            // 同一种存储的引用保留原有地址和别名，包括枚举与其底层整数。不能只按宽度
            // 消除转换，float 与 int、short 与 ushort 在读取时对相同位模式有不同解释。
            if (FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, from, to) ||
                input.IsPrimitive && output.IsPrimitive && input.LoadCoercion == output.LoadCoercion &&
                PrimitiveStorage.IsBoolean(from) == PrimitiveStorage.IsBoolean(to))
                return LowerInline(ref ctx, insn, fullSig, "__arg1", args, returnType, false);
            if (BinaryStorage.Describe(ctx.Set, ctx.OwnerAssembly, ctx.Formatter, ctx.Session.MemberNames, ctx.Bindings, from) is not { } left ||
                BinaryStorage.Describe(ctx.Set, ctx.OwnerAssembly, ctx.Formatter, ctx.Session.MemberNames, ctx.Bindings, to) is not { } right)
                return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, "引用重解释需要已验证的连续存储布局");
            target = target with { Storage = [left, right] };
        }
        else if (extra.Payload is ImportPayload.BinaryStorage or ImportPayload.DeclaringStorage)
        {
            var items = ctx.Members.Method(insn.Entity).MethodArgs;
            if (extra.Payload == ImportPayload.DeclaringStorage)
            {
                if (declaringType?.Args is not [var element])
                    return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "声明存储要求单参数闭合泛型类型");
                items = [declaringType, element];
                args = [.. args, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(element))];
            }
            var layouts = ImmutableArray.CreateBuilder<BinaryStorage>(items.Length);
            foreach (var item in items)
            {
                if (BinaryStorage.Describe(ctx.Set, ctx.OwnerAssembly, ctx.Formatter, ctx.Session.MemberNames, ctx.Bindings, item) is not { } storage)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.UnmappedApi, $"二进制访问需要已验证的连续存储布局（{item.Display}）");
                layouts.Add(storage);
            }
            target = target with { Storage = layouts.MoveToImmutable() };
        }
        else if (extra.Payload == ImportPayload.GenericEnum)
        {
            if (ctx.Members.Method(insn.Entity).MethodArgs is not [var item] || item.IsGenericParameter)
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "枚举表要求一个闭合方法类型实参");
            var map = ctx.Formatter.EnumDefinition(item) is { } definition
                ? ctx.Scope.EnumTable(ctx.Formatter, definition, item) : null;
            args = [.. args, LiteralArgument(ref ctx, map)];
        }
        else if (extra.Payload == ImportPayload.PrimitiveReceiver)
        {
            // 先求值格式等实参，再读接收者地址。后续实参可能已经改写了同一个变量。
            if (!hasReceiver || declaringType == null || !TypeFacts.IsPrimitiveValueType(declaringType))
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "需要基元实例接收者");
            args[0] = ScalarReceiver(ref ctx, args[0], receiver, declaringType);
            target = target with { PrimitiveReceiver = TypeShapeInfo.PrimitiveCode(declaringType) };
            args = [.. args, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(declaringType))];
        }
        else if (extra.Payload == ImportPayload.ValueTaskSource)
        {
            if (MethodDispatch.ResolveSourceSlots(ctx.Set, ctx.Formatter, ctx.OwnerAssembly, parameters[0]) is not { } slots)
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法解析任务源的闭合接口");
            args = [.. args, CallbackArgument(ref ctx, slots.Status), CallbackArgument(ref ctx, slots.Continuation),
                CallbackArgument(ref ctx, slots.Result)];
            if (returnType.Args is [var sourceResult])
            {
                var projection = MarshallingTable.Boundary(sourceResult, ctx.Formatter, ctx.Session.Structs);
                if (projection.ProjectsValue) target = target with { ValueProjection = projection };
            }
        }
        else if (extra.Payload is ImportPayload.TaskContinuation or ImportPayload.TaskResult &&
            returnType.Args is [var callbackResult])
        {
            var projection = MarshallingTable.Boundary(callbackResult, ctx.Formatter, ctx.Session.Structs);
            if (projection.ProjectsValue) target = target with { ValueProjection = projection };
        }
        else if (extra.Payload == ImportPayload.ResultFactory)
        {
            if (!ResultFactoryArgument(ref ctx, insn, returnType, out var callback)) return false;
            args = [.. args, callback];
        }
        else if (extra.Payload == ImportPayload.ProjectValue)
        {
            var projection = MarshallingTable.Boundary(parameters[^1], ctx.Formatter, ctx.Session.Structs);
            // 擦除为 object 的布尔实参已在上方按形参类型归一化，等待器与 JS 共用同一个 boolean。
            if (projection.NeedsBoundaryWrapper) target = target with { ValueProjection = projection };
        }
        else if (extra.Payload == ImportPayload.ArrayElement)
        {
            if (parameters.IsEmpty || !TypeShapeInfo.IsSZArray(parameters[0], out var element))
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "首个形参必须为一维向量");
            var writable = WritableElementType(ref ctx, element);
            args = [.. args, LiteralArgument(ref ctx, writable == null ? null : TypeFacts.RuntimeTypeTag(writable))];
        }
        else if (extra.Payload is ImportPayload.ArrayFactory or ImportPayload.AsyncArrayFactory or ImportPayload.GenericVector)
        {
            var vector = returnType;
            if (extra.Payload == ImportPayload.GenericVector)
            {
                if (ctx.Members.Method(insn.Entity).MethodArgs is not [var item])
                    return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "向量工厂需要一个闭合方法类型实参");
                vector = ctx.Formatter.GetSZArrayType(item);
            }
            else if (extra.ProjectsValue)
            {
                if (!SuspensionShape.Classify(returnType).IsTask || returnType.Args is not [var result])
                    return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "序列工厂需要任务结果");
                vector = result;
                var projection = MarshallingTable.Boundary(vector, ctx.Formatter, ctx.Session.Structs);
                if (projection.ProjectsValue) target = target with { ValueProjection = projection };
            }
            if (!TypeShapeInfo.IsSZArray(vector, out var element))
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "序列工厂的返回类型必须为一维向量");
            if (!TryArrayLayout(ref ctx, insn, element, out var layout)) return false;
            target = target with { ArrayFactory = layout };
        }
        else if (extra.Payload is ImportPayload.Sequence or ImportPayload.SequenceConstructor or ImportPayload.ResultType)
        {
            // 工厂返回的载体要能通过声明类型和接口测试。类型身份包括 Nullable 外壳，
            // 比较时使用的载荷则与普通的闭合实参遵循同一规则。
            var sequence = extra.Payload != ImportPayload.ResultType;
            var baseCall = extra.Payload == ImportPayload.SequenceConstructor && !isConstructor;
            var graph = TypeFacts.FactoryTypes(ctx.Set, ctx.OwnerAssembly, ctx.Formatter,
                baseCall ? declaringType! : returnType, binding.ResultDefinition, sequence ? declaringType : null);
            if (graph == null)
                return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法解析工厂与返回值匹配的闭合类型");
            var tags = TypeFacts.ProjectTypeTags(ctx.Set, ctx.Formatter, graph, ctx.Scope.TypeTests,
                includeDeclarations: false, out var sequenceElement);
            int types = LiteralArgument(ref ctx, string.Join("|", tags));
            if (sequence)
            {
                if (sequenceElement == null)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法确定序列的闭合元素类型");
                target = target with { SequenceElement = sequenceElement };
                args = [.. args, types, LiteralArgument(ref ctx, ElementBox(ref ctx, sequenceElement))];
                // 基构造调用的 this 在显式实参下方。只在绑定操作数中调整位置，
                // CIL 的求值顺序仍由投影层保持，基构造返回的对象不再压入求值栈。
                if (extra.Payload == ImportPayload.SequenceConstructor)
                    args = [.. args, baseCall ? ctx.Pop() : LiteralArgument(ref ctx, null)];
            }
            else args = returnType.Args is [var element]
                    ? [.. args, types, LiteralArgument(ref ctx, TypeFacts.ComparisonTag(element))]
                    : [.. args, types];
        }
        else if (extra.Payload == ImportPayload.ResultDefault)
        {
            bool copy = TypeFacts.NeedsValueCopy(ctx.Set, BindingEntry.ResultStorage(returnType), ctx.Formatter);
            args = [.. args, LiteralArgument(ref ctx, copy ? 1 : 0)];
        }
        if (binding.Comparison is { } comparison)
        {
            var element = comparison.Resolve(parameters, declaringType);
            if (extra.RequiresOrdering)
            {
                var ordering = MethodDispatch.ResolveOrdering(ctx.Set, ctx.Formatter, ctx.OwnerAssembly, element,
                    extra.Comparer == ComparerUse.None ? null : parameters[^1]);
                args = [.. args, LiteralArgument(ref ctx, ordering.Tag), ordering.Comparable is { } compareTo
                    ? CallbackArgument(ref ctx, compareTo) : LiteralArgument(ref ctx, null)];
                if (extra.Comparer != ComparerUse.None)
                {
                    if (ordering.Comparer is not { } compare)
                        return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法解析排序比较器的闭合接口");
                    args = [.. args, CallbackArgument(ref ctx, compare)];
                }
            }
            else if (extra.RequiresComparison)
                args = [.. args, LiteralArgument(ref ctx, TypeFacts.ComparisonTag(element))];
            if (!extra.RequiresOrdering && extra.Comparer != ComparerUse.None)
            {
                if (MethodDispatch.ResolveComparerSlots(ctx.Set, ctx.Formatter, ctx.OwnerAssembly,
                    parameters[comparison.Parameter]) is not { } slots)
                    return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法解析比较器的闭合接口");
                args = extra.ComparerSlotCount == 1
                    ? [.. args, CallbackArgument(ref ctx, slots.Equality)]
                    : [.. args, CallbackArgument(ref ctx, slots.Equality), CallbackArgument(ref ctx, slots.Hash)];
                if (extra.Comparer == ComparerUse.WithDefault)
                {
                    // 源集合没有显式比较器时，用户的 Equals(object) 必须收到与 Default 相同的实例。
                    var graph = TypeFacts.FactoryTypes(ctx.Set, ctx.OwnerAssembly, ctx.Formatter,
                        parameters[comparison.Parameter], typeof(EqualityComparer<>).FullName);
                    if (graph == null)
                        return ctx.CallError(insn, fullSig, DiagnosticIds.InvalidContractArgument, "无法解析默认比较器的闭合类型");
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
        var slot = ctx.Session.MemberNames.Slot(declaration);
        return LiteralArgument(ref ctx, ctx.Scope.DispatchBridges?.Contains(slot) == false ? null : slot);
    }

    private static bool EmitManagedCall(ref LowerContext ctx, IrCallTarget target, int[] args, TypeInfo returnType,
        bool isConstructor = false, string? dispatchSlot = null, ImmutableArray<int> slotOperands = default)
    {
        IrCall Call(int? result, StackType? type, bool clone) => new(result, type, target, [.. args], clone)
        {
            DispatchSlot = dispatchSlot, SlotArgSlots = DistinctOperands(args, slotOperands)
        };
        if (!isConstructor && returnType == TypeInfo.Void)
        {
            ctx.Ops.Add(Call(null, null, false));
            return true;
        }
        bool copyResult = !isConstructor && TypeFacts.NeedsValueCopy(ctx.Set, returnType, ctx.Formatter);
        var rt = isConstructor ? StackType.Object : StorageStack(ctx.Formatter, returnType, copyResult);
        // 结构体入站转换已创建独立存储，槽仍为值类型，但不需要第二次逐字段复制。
        ctx.Ops.Add(Call(ctx.Push(rt, isStruct: copyResult, exactType: returnType), rt, copyResult && target.Web?.Result.StructLayout == null));
        return true;
    }

    private static bool LowerInline(ref LowerContext ctx, IlInstruction insn, string signature, string source,
        int[] args, TypeInfo returnType, bool isConstructor, bool alias = false, WebSignature? web = null)
    {
        if (!ctx.Scope.TryGetTemplate(source, args.Length, alias, out var template, out var error))
            return ctx.CallError(insn, signature, DiagnosticIds.InvalidInlineTemplate, $"发现无效的 JS 内联表达式（{error}）");

        var target = new IrInlineCallTarget(template) { Web = web };
        if (!isConstructor && returnType == TypeInfo.Void)
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
        else
        {
            var rt = isConstructor ? StackType.Object : StorageStack(ctx.Formatter, returnType);
            ctx.Ops.Add(new IrCall(ctx.Push(rt, exactType: returnType), rt, target, [.. args]));
        }
        return true;
    }
}
