using System.Collections.Immutable;
using System.Reflection.Metadata;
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
    /// <summary>使用同一次 ILSpy 读取的原始块绑定站点，并把变换后的树交给翻译管线。</summary>
    internal static IrMethod? BuildInScope(
        AssemblySet set,
        ModuleRecord? ownerModule,
        LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        LoweringScope scope,
        StructuredMethodPipeline frontend,
        Instantiation? instantiation = null)
    {
        var inst = instantiation ?? Instantiation.Empty;
        if (BindMethod(set, ownerModule, ownerAssembly, moduleByType, handle, formatter, bindings, diagnostics, scope,
            frontend, inst) is not { } entry) return null;
        IteratorBindings? projection = null;
        if (entry.Method is { StateMachine: { Kind: StateMachineKind.Iterator } machine, IsInstance: false } &&
            machine.CloseIterator(entry.Input.Body, frontend.Session.Members(ownerAssembly,
                ownerAssembly.Metadata.GetMethodDefinition(handle).GetDeclaringType(), inst, formatter)) is { } state &&
            frontend.Session.Iterator(ownerAssembly, handle, machine) is { } iterator)
        {
            // MoveNext 与清理方法按普通方法绑定，保留签名替换、实参转换和显式禁项。
            // 只投影恢复正文所用的站点。被还原的变量按其原始存储签名重新编号。
            projection = BindIteratorStorage(set, ownerAssembly, formatter, state, scope, frontend, entry.Method,
                machine, iterator);
            foreach (var region in iterator.Regions)
            {
                if (region.Sites.Count == 0) continue;
                if (BindMethod(set, ownerModule, ownerAssembly, moduleByType, region.Method, formatter, bindings,
                    diagnostics, scope, frontend, state) is not { } part) return null;
                projection.Include(region, part.Method);
            }
        }
        frontend.Register(entry.Method, entry.Input.Tree, projection);
        return entry.Method;
    }

    private static (IrMethod Method, ILAstSession.MethodInput Input)? BindMethod(
        AssemblySet set, ModuleRecord? ownerModule, LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        MethodDefinitionHandle handle, TypeNameFormatter formatter, BindingTable bindings,
        List<Diagnostic> diagnostics, LoweringScope scope, StructuredMethodPipeline frontend, Instantiation inst)
    {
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
        var isInstance = signature.Header.IsInstance;
        var paramList = ReadParameters(set, ownerAssembly, ownerModule, method, signature, inst, formatter, scope);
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
                // CIL 用核心库 Object 表示无类型限制的 catch。宿主能抛出 null 和 undefined，
                // 对它们执行 isinst 会漏掉清理。两种异常搜索路径都以空标签表示无条件匹配。
                if (!FrameworkTypeInfo.IsObject(set, ownerAssembly, catchInfo))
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
            ? TypePlan.ModuleMethodName(ownerModule, handle, methodName, inst.MethodArgs, formatter)
            : MethodDispatch.SlotName(set, ownerAssembly, handle, methodName, signature, inst, formatter);

        var inputs = sites.Inputs.Count == 0 ? null : new BlockInputs(sites.Inputs);
        foreach (var (start, end) in sites.Blocks)
        {
            var instructions = body.BlockInstructions(irBlocks.Count);
            if (instructions.IsEmpty || instructions[0].Offset != start || instructions[^1].NextOffset != end)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                    $"{display} 无法关联 ILSpy 的指令范围 IL_{start:X4}..IL_{end:X4}。"));
                return null;
            }
            var ctx = new LowerContext(
                set, ownerModule, members, moduleByType, bindings, scope,
                display, isInstance, paramList, localList, [], ImmutableArray.CreateBuilder<IrOp>(), blockIdByOffset,
                maxStackSlots, diagnostics) { Session = frontend.Session, IsConstructor = isConstructor, ReturnsValue = signature.ReturnType != TypeInfo.Void };
            var block = LowerBlock(ref ctx, irBlocks.Count, instructions, erasedExport,
                exceptionEntryBlocks.Contains(irBlocks.Count), points, input, inputs);
            if (block is null) return null;
            irBlocks.Add(block);
            maxStackSlots = ctx.MaxStackSlots;
        }

        var result = new IrMethod
        {
            Assembly = ownerAssembly,
            Context = set,
            Symbols = points,
            MethodHandle = handle,
            StateMachine = StateMachineDeclaration.Read(ownerAssembly, handle, formatter),
            Instantiation = inst,
            DisplayName = display,
            JsName = jsName,
            IsInstance = isInstance,
            IsConstructor = isConstructor,
            GenericParameterCount = genericCount,
            ReturnType = signature.ReturnType,
            ReturnMarshal = ownerModule == null ? MarshallingTable.For(signature.ReturnType) : MarshallingTable.Boundary(signature.ReturnType, formatter),
            Parameters = paramList,
            Locals = localList,
            MaxStackSlots = maxStackSlots,
            Blocks = irBlocks.MoveToImmutable(),
            ExceptionRegions = irRegions.DrainToImmutable(),
        };
        return (result, input);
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
        BlockInputs? inputs)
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
            if (!TryLowerInstruction(ref ctx, insn, input, out var branchTerminator))
            {
                if (diagnostics.Count == diagnosticCount)
                    ctx.Error(DiagnosticIds.UnsupportedIL, $"{display} 的 IL_{insn.Offset:X4} ({insn.Mnemonic}) 未能转换。");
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
