using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>使用同一次 ILSpy 读取的原始块绑定站点，并把变换后的树交给翻译管线。</summary>
    internal static IrMethod? BuildInScope(
        AssemblySet set,
        ModuleRecord? ownerModule,
        LoadedAssembly ownerAssembly,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        LoweringScope scope,
        StructuredMethodPipeline frontend,
        Instantiation? instantiation = null)
    {
        var inst = instantiation ?? Instantiation.Empty;
        if (BindMethod(set, ownerModule, ownerAssembly, handle, formatter, scope,
            frontend, inst) is not { } entry) return null;
        StateMachineBindings? projection = null;
        if (entry.Method.StateMachine is { Kind: StateMachineKind.Iterator or StateMachineKind.AsyncIterator, Instance: { } state } machine &&
            frontend.Session.RecoverStateMachine(ownerAssembly, handle, machine) is { } iterator)
        {
            // MoveNext 与清理方法按普通方法绑定，保留签名替换、实参转换和显式禁项。
            // 只投影恢复正文所用的站点。被还原的变量按其原始存储签名重新编号。
            projection = BindStateMachineBody(set, ownerAssembly, formatter, state, scope, frontend, entry.Method,
                machine, iterator);
            if (projection == null) return null;
            foreach (var region in iterator.Regions)
            {
                if (region.Sites.Count == 0 && !iterator.Body.Function!.Descendants.OfType<IL.TryCatchHandler>()
                        .Any(handler => RecoveredStateMachine.CleanupOf(handler) == region.Cleanup)) continue;
                if (BindMethod(set, ownerModule, ownerAssembly, region.Method, formatter, scope, frontend, state,
                    machine.Kind == StateMachineKind.AsyncIterator ? region : null)
                    is not { } part) return null;
                projection.Include(region, part.Method);
            }
        }
        frontend.Register(entry.Method, entry.Tree, projection);
        return entry.Method;
    }

    private static (IrMethod Method, ILAstMethodResult Tree)? BindMethod(
        AssemblySet set, ModuleRecord? ownerModule, LoadedAssembly ownerAssembly,
        MethodDefinitionHandle handle, TypeNameFormatter formatter,
        LoweringScope scope, StructuredMethodPipeline frontend, Instantiation inst,
        RecoveredStateMachine.Region? recovered = null)
    {
        var bindings = scope.Bindings;
        var diagnostics = scope.Diagnostics;
        var metadata = ownerAssembly.Metadata;
        var method = metadata.GetMethodDefinition(handle);
        var methodName = metadata.GetString(method.Name);
        var display = ownerAssembly.MethodDisplayName(handle, formatter, inst);
        var isConstructor = methodName == ".ctor";
        var isStaticCtor = methodName == ".cctor";

        if (ReadInput(frontend.Session, ownerAssembly, handle, method, inst, formatter, display, diagnostics)
            is not { } input) return null;
        var (body, sites, tree) = input;
        var genericCount = method.GetGenericParameters().Count;
        var erasedExport = ownerModule is not null && genericCount > 0 && inst.MethodArgs.IsDefaultOrEmpty;

        var signature = method.DecodeSignature(formatter, inst);
        // 调用方仍看到 Task / ValueTask。只有方法体的 ret 消费 T 或空栈，普通的
        // Task 工厂即使返回同一类型也必须在 ret 处返回任务对象本身。
        TypeInfo? asyncResult = null;
        if ((method.ImplAttributes & System.Reflection.MethodImplAttributes.Async) != 0)
        {
            if (SuspensionShape.Classify(signature.ReturnType).Kind != StateMachineKind.Async)
            {
                diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"{display} 的 runtime-async 返回类型不支持任务完成协议。"));
                return null;
            }
            asyncResult = signature.ReturnType.Args is [var value] ? value : TypeInfo.Void;
        }
        var isInstance = signature.Header.IsInstance;
        var structs = ownerModule != null && ModuleRecord.IsExport(method) && !erasedExport && !bindings.IsProducer(ownerAssembly)
            ? frontend.Session.Structs : null;
        var paramList = ReadParameters(set, ownerAssembly, ownerModule, method, signature, inst, formatter, scope, structs);
        // 自举模块直接接收闭合的托管数组，擦除后的适配器签名不能改写原始元素类型。
        if (structs != null)
        {
            var boundaries = new BoundaryContext(set, frontend.Session, ownerAssembly, formatter, bindings, scope);
            foreach (var parameter in paramList)
            {
                if (!TypeShapeInfo.IsSZArray(parameter.Type, out var element)) continue;
                if (InboundArray(boundaries, element, parameter.Marshal, out var error) is not { } spec)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"{display} 参数 {parameter.Name} {error}"));
                    return null;
                }
                paramList = paramList.SetItem(parameter.Index, parameter with { Marshal = spec });
            }
        }
        var members = frontend.Session.Members(ownerAssembly, method.GetDeclaringType(), inst, formatter);
        ImmutableArray<IrLocal> localList;
        try
        {
            localList = ReadLocals(set, ownerAssembly, members.Locals(body.LocalSignature), formatter, scope);
        }
        catch (BadImageFormatException exception)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 局部变量签名解码失败：{exception.Message}"));
            return null;
        }

        // 变换失败仍可在翻译时以保守配置重读。只有原始读取失败才没有可绑定的站点。
        if (tree.Failure is { } failure && tree.CompletedStages.IsEmpty)
        {
            var location = failure.Offset is int offset ? $" IL_{offset:X4}" : "";
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                $"{display}{location} {failure.Stage} — {failure.Reason}"));
            return null;
        }

        var blockIdByOffset = new Dictionary<int, int>(sites.Blocks.Count);
        for (int i = 0; i < sites.Blocks.Count; i++) blockIdByOffset.Add(sites.Blocks[i].Start, i);
        var irRegions = ImmutableArray.CreateBuilder<IrExceptionRegion>(body.ExceptionRegions.Length);
        var exceptionEntryBlocks = new HashSet<int>();

        for (var r = 0; r < body.ExceptionRegions.Length; r++)
        {
            var region = body.ExceptionRegions[r];
            // ILSpy 可整体删除不可达的 try 和处理器。异常计划只关心仍在树中的条款。
            if (!blockIdByOffset.TryGetValue(region.HandlerOffset, out var handlerBlockId)) continue;
            var filterBlockId = region.Kind == ExceptionRegionKind.Filter ? blockIdByOffset[region.FilterOffset] : -1;
            var filterOffset = region.Kind == ExceptionRegionKind.Filter ? region.FilterOffset : -1;
            string? catchTypeTag = null;
            if (region.Kind == ExceptionRegionKind.Catch && !region.CatchType.IsNil)
            {
                var catchInfo = TokenResolver.TypeOf(ownerAssembly, region.CatchType, formatter, inst);
                // CIL 的 catch-all 使用 Object，C# 的异步构建器用 Exception 接管所有未处理异常。
                // JS 还可抛出未登记的 Error、null 或 undefined。根异常处理器必须接管原值，
                // 否则 MoveNext 会把拒绝传播给无人观察的 then，使外层 Task 永远停留在 pending。
                // 此规则只适用于异常捕获，不赋予这些值托管类型身份。具体派生异常仍须校验标签。
                if (!FrameworkTypeInfo.IsObject(set, ownerAssembly, catchInfo) &&
                    !FrameworkTypeInfo.IsCoreIdentity(set, ownerAssembly, catchInfo, typeof(Exception).FullName!))
                    catchTypeTag = TypeFacts.RuntimeTypeTag(catchInfo);
            }
            irRegions.Add(new IrExceptionRegion(irRegions.Count, region.Kind, region.TryOffset, region.TryLength, region.HandlerOffset, region.HandlerLength, handlerBlockId, filterBlockId, filterOffset, catchTypeTag));

            if (region.Kind is ExceptionRegionKind.Catch or ExceptionRegionKind.Filter) exceptionEntryBlocks.Add(handlerBlockId);
            if (filterBlockId >= 0) exceptionEntryBlocks.Add(filterBlockId);
        }

        var points = scope.Symbols?.Read(ownerAssembly, handle);
        var irBlocks = ImmutableArray.CreateBuilder<IrBlock>(sites.Blocks.Count);
        var maxStackSlots = body.ExceptionRegions.Length > 0 ? 1 : 0;
        var jsName = ownerModule is not null && !isConstructor && !isStaticCtor
            && method.GetDeclaringType() == ownerModule.TypeHandle
            ? ownerModule.Symbols.Method(handle, inst.MethodArgs)
            : frontend.Session.MemberNames.Slot(ownerAssembly, handle, inst);

        var machine = StateMachineDeclaration.Read(ownerAssembly, handle, formatter);
        var inputs = sites.Inputs.Count == 0 ? null : new BlockInputs(sites.Inputs);
        LowerContext Context() => new(set, ownerModule, members, scope,
            display, isInstance, paramList, localList, [], ImmutableArray.CreateBuilder<IrOp>(), blockIdByOffset,
            maxStackSlots) { Session = frontend.Session, IsConstructor = isConstructor,
                StateMachine = machine, RuntimeAsync = asyncResult != null,
                ReturnsValue = (asyncResult ?? signature.ReturnType) != TypeInfo.Void };

        foreach (var (start, end) in sites.Blocks)
        {
            var instructions = body.BlockInstructions(irBlocks.Count);
            if (instructions.IsEmpty || instructions[0].Offset != start || instructions[^1].NextOffset != end)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                    $"{display} 无法关联 ILSpy 的指令范围 IL_{start:X4}..IL_{end:X4}。"));
                return null;
            }
            var ctx = Context();
            var block = LowerBlock(ref ctx, irBlocks.Count, instructions, erasedExport,
                exceptionEntryBlocks.Contains(irBlocks.Count), points, input, inputs, recovered);
            if (block is null) return null;
            irBlocks.Add(block);
            machine = ctx.StateMachine;
            maxStackSlots = ctx.MaxStackSlots;
        }

        var treeOperations = BindTreeSites(tree.Dependencies, set, ownerModule, members, scope, frontend.Session, display, points);
        if (treeOperations == null) return null;
        var result = new IrMethod
        {
            Assembly = ownerAssembly,
            Context = set,
            Symbols = points,
            MethodHandle = handle,
            StateMachine = machine,
            AsyncResult = asyncResult,
            Iterator = IteratorResult(set, ownerAssembly, formatter, scope, machine, signature.ReturnType),
            Instantiation = inst,
            DisplayName = display,
            JsName = jsName,
            OwnerModule = ownerModule,
            IsInstance = isInstance,
            IsConstructor = isConstructor,
            GenericParameterCount = genericCount,
            ReturnType = signature.ReturnType,
            ReturnMarshal = ownerModule == null && asyncResult == null ? MarshallingTable.For(signature.ReturnType)
                : MarshallingTable.Boundary(signature.ReturnType, formatter, structs),
            Parameters = paramList,
            Locals = localList,
            MaxStackSlots = maxStackSlots,
            Blocks = irBlocks.MoveToImmutable(),
            TreeOperations = treeOperations,
            ExceptionRegions = irRegions.DrainToImmutable(),
        };
        return (result, tree);
    }

    /// <summary>按本次闭合实例补充跨块值的精确类型和地址信息。多来源或尚未访问的回边沿用 ILSpy 的合并类型。</summary>
    private sealed class BlockInputs
    {
        private readonly Dictionary<int, List<ILAstSites.Input>> consumers = [];
        private readonly Dictionary<int, SlotState?> values = [];

        internal BlockInputs(List<ILAstSites.Input> inputs)
        {
            foreach (var input in inputs)
            {
                if (!consumers.TryGetValue(input.Consumer, out var operands))
                    consumers.Add(input.Consumer, operands = []);
                operands.Add(input);
                if (input.Producer >= 0) values.TryAdd(input.Producer, null);
            }
        }

        internal void Record(int offset, List<SlotState> stack)
        {
            if (stack.Count != 0 && values.ContainsKey(offset)) values[offset] = stack[^1];
        }

        internal void Supply(int offset, ref LowerContext ctx)
        {
            if (!consumers.TryGetValue(offset, out var operands)) return;
            // 本块后来压入的参数位于跨块输入上方。这里只关联表示，求值顺序仍由树决定。
            int position = 0;
            foreach (var input in operands)
            {
                var value = values.GetValueOrDefault(input.Producer) ??
                    new SlotState(ILAstTranslation.Representation(input.Type), input.Type == ICSharpCode.Decompiler.IL.StackType.F4,
                        input.Type == ICSharpCode.Decompiler.IL.StackType.VT);
                ctx.Stack.Insert(position++, value);
            }
            ctx.MaxStackSlots = Math.Max(ctx.MaxStackSlots, ctx.Stack.Count);
        }
    }

    /// <summary>擦除导出只有一份函数体。需要具体类型表示的站点在绑定时报告，闭合实例不受此限制。</summary>
    internal static Diagnostic? CheckErasure(string display, IlInstruction instruction) => instruction.OpCode switch
    {
        ILOpCode.Ldtoken or ILOpCode.Box or ILOpCode.Unbox or ILOpCode.Unbox_any or ILOpCode.Initobj or ILOpCode.Constrained or
        ILOpCode.Newobj or ILOpCode.Isinst or ILOpCode.Castclass or ILOpCode.Sizeof or ILOpCode.Ldobj or ILOpCode.Stobj or ILOpCode.Cpobj or
        ILOpCode.Mkrefany or ILOpCode.Refanytype or ILOpCode.Refanyval =>
            new(DiagnosticIds.UnsupportedGenericExport, DiagnosticSeverity.Error,
                $"{display} 依赖具体泛型参数语义（IL_{instruction.Offset:X4} {instruction.Mnemonic}），无法按类型擦除导出。"),
        _ => null
    };

    private static IrBlock? LowerBlock(ref LowerContext ctx, int blockId, ReadOnlySpan<IlInstruction> instructions,
        bool erasedExport, bool exceptionEntry, SourceSymbols.MethodPoints? points, ILAstSession.MethodInput input,
        BlockInputs? inputs, RecoveredStateMachine.Region? recovered)
    {
        var display = ctx.Display;
        var diagnostics = ctx.Diagnostics;
        var ops = ctx.Ops;
        List<SourcePosition?>? origins = points is null ? null : [];
        SourcePosition? terminatorOrigin = null;
        var offsets = new int[instructions.Length + 1];
        int? terminatorOffset = null;
        if (exceptionEntry)
        {
            ops.Add(new IrLoadException(ctx.Push(StackType.Object)));
            offsets[0] = -1; // synthetic handler input, no corresponding instruction
            origins?.Add(null);
        }
        IrTerminator? terminator = null;

        foreach (var insn in instructions)
        {
            if (erasedExport && CheckErasure(display, insn) is { } error)
            {
                diagnostics.Add(error);
                return null;
            }
            if (insn.OpCode == ILOpCode.Constrained) continue;
            ctx.ConstrainedType = ctx.Members.TypeOperand(insn.Constraint);

            inputs?.Supply(insn.NextOffset, ref ctx);
            var origin = points?.At(insn.Offset);
            ctx.Origin = origin;
            var previous = ops.Count;
            var diagnosticCount = diagnostics.Count;
            IrTerminator? branchTerminator;
            try
            {
                // 异步迭代器的合成调度器与用户正文共享 MoveNext。ILSpy 恢复并核对的站点必须走完整
                // 验证。已被恢复掉的调度调用只影响原始 CIL 栈，不应绑定或导入其实现。
                if (recovered != null && insn.OpCode is ILOpCode.Call or ILOpCode.Callvirt &&
                    !recovered.Offsets.Contains(insn.Offset))
                {
                    var call = ctx.Members.Method(insn.Entity).Signature;
                    ctx.PopArguments(ArgumentCount(call));
                    if (call.ReturnType != TypeInfo.Void)
                    {
                        var copy = TypeFacts.NeedsValueCopy(ctx.Set, call.ReturnType, ctx.Formatter);
                        ctx.Push(StorageStack(ctx.Formatter, call.ReturnType, copy), isStruct: copy, exactType: call.ReturnType);
                    }
                    branchTerminator = null;
                }
                else if (!TryLowerInstruction(ref ctx, insn, input, out branchTerminator))
                {
                    if (diagnostics.Count == diagnosticCount)
                        ctx.Error(DiagnosticIds.UnsupportedIL, $"{display} 的 IL_{insn.Offset:X4} ({insn.Mnemonic}) 未能转换。");
                    return null;
                }
            }
            catch (BadImageFormatException errorAtSite)
            {
                ctx.Error(DiagnosticIds.InvalidIL, $"{display} 在 IL_{insn.Offset:X4} ({insn.Mnemonic}) {errorAtSite.Message}");
                return null;
            }
            inputs?.Record(insn.NextOffset, ctx.Stack);
            // Join transformed ILAst with verified operations independently of
            // debug symbols. One CIL instruction can have several operations.
            if (ops.Count > offsets.Length) Array.Resize(ref offsets, ops.Count + 4);
            for (int index = previous; index < ops.Count; index++)
                offsets[index] = insn.Offset;
            if (origins is not null)
                while (origins.Count < ops.Count) origins.Add(origin);

            if (branchTerminator is not null)
            {
                terminator = branchTerminator;
                terminatorOrigin = origin;
                terminatorOffset = insn.Offset;
                break;
            }
        }

        if (terminator is null)
        {
            if (blockId + 1 >= ctx.BlockIdByOffset.Count)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 基本块 B{blockId} 未以控制流指令结束。"));
                return null;
            }
            terminator = new IrJump(blockId + 1);
        }

        return new IrBlock(blockId, instructions[0].Offset, ops.ToImmutable(), terminator)
        {
            InstructionOffsets = offsets,
            TerminatorOffset = terminatorOffset,
            Origins = origins?.ToArray(),
            TerminatorOrigin = terminatorOrigin,
        };
    }
}
