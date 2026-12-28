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
    /// <summary>在发射作用域内验证方法，按入口和异常处理入口遍历可达块。</summary>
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
        Instantiation? instantiation = null)
    {
        var inst = instantiation ?? Instantiation.Empty;
        var metadata = ownerAssembly.Metadata;
        var method = metadata.GetMethodDefinition(handle);
        var methodName = metadata.GetString(method.Name);
        var display = ownerAssembly.MethodDisplayName(handle, formatter, inst);
        var isConstructor = methodName == ".ctor";
        var isStaticCtor = methodName == ".cctor";

        var body = ReadVerifiedBody(ownerAssembly, handle, method, formatter, display, diagnostics);
        if (body is null) return null;
        var genericCount = method.GetGenericParameters().Count;
        if (ownerModule is not null && genericCount > 0 && inst.MethodArgs.IsDefaultOrEmpty && !ValidateErasedGenericBody(ownerAssembly, handle, body, formatter, diagnostics))
            return null;

        var signature = method.DecodeSignature(formatter, inst);
        var isInstance = signature.Header.IsInstance;
        var paramList = ReadParameters(set, ownerAssembly, ownerModule, method, signature, inst, formatter, scope);
        var localList = ReadLocals(set, ownerAssembly, body, inst, formatter, display, diagnostics, scope);
        if (localList.IsDefault) return null;

        var instructions = body.Instructions;
        if (instructions.Length == 0)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 方法体为空。"));
            return null;
        }

        var offsetToIndex = new Dictionary<int, int>(instructions.Length);
        for (var i = 0; i < instructions.Length; i++) offsetToIndex[instructions[i].Offset] = i;

        var leaders = ComputeLeaders(instructions, body.ExceptionRegions, offsetToIndex, display, diagnostics);
        if (leaders is null) return null;

        var orderedLeaders = leaders.Order().ToArray();
        var blockIdByOffset = new Dictionary<int, int>(orderedLeaders.Length);
        for (var i = 0; i < orderedLeaders.Length; i++) blockIdByOffset[orderedLeaders[i]] = i;

        var irRegions = ImmutableArray.CreateBuilder<IrExceptionRegion>(body.ExceptionRegions.Length);
        var exceptionEntryBlocks = new HashSet<int>();
        var entryStacks = new SlotState[]?[orderedLeaders.Length];
        entryStacks[0] = [];
        var worklist = new Queue<int>();
        worklist.Enqueue(0);

        // 处理程序可以没有普通前驱。catch 和 filter 入口的异常对象由运行时提供，
        // 因此验证时预置一个槽，生成 IR 时由 IrLoadException 显式定义。
        void EnqueueHandler(int id, bool receivesException)
        {
            entryStacks[id] = receivesException ? [new SlotState(StackType.Object)] : [];
            if (receivesException) exceptionEntryBlocks.Add(id);
            worklist.Enqueue(id);
        }

        for (var r = 0; r < body.ExceptionRegions.Length; r++)
        {
            var region = body.ExceptionRegions[r];
            var handlerBlockId = blockIdByOffset[region.HandlerOffset];
            var filterBlockId = region.Kind == ExceptionRegionKind.Filter ? blockIdByOffset[region.FilterOffset] : -1;
            var filterOffset = region.Kind == ExceptionRegionKind.Filter ? region.FilterOffset : -1;
            string? catchTypeTag = null;
            if (region.Kind == ExceptionRegionKind.Catch && region.CatchTypeToken != 0)
            {
                var catchInfo = TokenResolver.TypeOf(ownerAssembly, MetadataTokens.EntityHandle(region.CatchTypeToken), formatter, inst);
                catchTypeTag = TypeFacts.RuntimeTypeTag(catchInfo);
            }
            irRegions.Add(new IrExceptionRegion(r, region.Kind, region.TryOffset, region.TryLength, region.HandlerOffset, region.HandlerLength, handlerBlockId, filterBlockId, filterOffset, catchTypeTag));

            EnqueueHandler(handlerBlockId, region.Kind is ExceptionRegionKind.Catch or ExceptionRegionKind.Filter);
            if (region.Kind == ExceptionRegionKind.Filter) EnqueueHandler(filterBlockId, true);
        }

        var points = scope.Symbols?.Read(ownerAssembly, handle);
        var irBlocks = new IrBlock?[orderedLeaders.Length];
        var maxStackSlots = body.ExceptionRegions.Length > 0 ? 1 : 0;
        var jsName = ownerModule is not null && !isConstructor && !isStaticCtor
            ? TypePlan.ModuleMethodName(ownerModule, handle, methodName, inst.MethodArgs, formatter)
            : MethodDispatch.SlotName(set, ownerAssembly, handle, methodName, signature, inst, formatter);

        while (worklist.Count > 0)
        {
            var blockId = worklist.Dequeue();
            if (irBlocks[blockId] is not null) continue;

            var startOffset = orderedLeaders[blockId];
            var startIndex = offsetToIndex[startOffset];
            var endExclusive = blockId + 1 < orderedLeaders.Length ? offsetToIndex[orderedLeaders[blockId + 1]] : instructions.Length;
            var stack = new List<SlotState>(entryStacks[blockId]!);
            var ops = ImmutableArray.CreateBuilder<IrOp>();
            var ctx = new LowerContext(
                set, ownerModule, ownerAssembly, moduleByType, formatter, bindings, scope, inst,
                display, isInstance, paramList, localList, stack, ops, blockIdByOffset,
                maxStackSlots, diagnostics) { IsConstructor = isConstructor };
            var block = LowerBlock(ref ctx, blockId, instructions, startIndex, endExclusive,
                entryStacks[blockId]!, exceptionEntryBlocks.Contains(blockId), points);
            if (block is null) return null;
            irBlocks[blockId] = block;
            maxStackSlots = ctx.MaxStackSlots;

            foreach (var targetBlock in SuccessorsOf(block.Terminator))
            {
                if (!MergeEntryStack(entryStacks, targetBlock, stack, display, orderedLeaders[targetBlock], diagnostics))
                    return null;
                if (irBlocks[targetBlock] is null) worklist.Enqueue(targetBlock);
            }
        }

        var finalBlocks = irBlocks.Where(static b => b is not null).Select(static b => b!).ToImmutableArray();
        return new IrMethod
        {
            Assembly = ownerAssembly,
            Context = set,
            Symbols = points,
            MethodHandle = handle,
            Instantiation = inst,
            DisplayName = display,
            JsName = jsName,
            IsInstance = isInstance,
            IsConstructor = isConstructor,
            GenericParameterCount = genericCount,
            ReturnType = signature.ReturnType,
            ReturnMarshal = MarshallingTable.For(signature.ReturnType),
            Parameters = paramList,
            Locals = localList,
            MaxStackSlots = maxStackSlots,
            Blocks = finalBlocks,
            ExceptionRegions = irRegions.MoveToImmutable(),
        };
    }

    private static IrBlock? LowerBlock(ref LowerContext ctx, int blockId, ImmutableArray<IlInstruction> instructions,
        int startIndex, int endExclusive, SlotState[] entry, bool exceptionEntry, SourceSymbols.MethodPoints? points)
    {
        var display = ctx.Display;
        var diagnostics = ctx.Diagnostics;
        var ops = ctx.Ops;
        List<SourcePosition?>? origins = points is null ? null : [];
        SourcePosition? terminatorOrigin = null;
        var offsets = new int[endExclusive - startIndex + 1];
        int? terminatorOffset = null;
        if (exceptionEntry)
        {
            ops.Add(new IrLoadException(0));
            offsets[0] = -1; // synthetic handler input, no corresponding instruction
            origins?.Add(null);
        }
        IrTerminator? terminator = null;
        TypeInfo? pendingConstrained = null;

        for (var i = startIndex; i < endExclusive; i++)
        {
            var insn = instructions[i];
            // constrained. 只修饰紧随的调用，不能泄漏到后续指令或其他块。
            if (insn.OpCode.Mnemonic == "constrained.")
            {
                pendingConstrained = OperandType(ref ctx, insn);
                continue;
            }
            ctx.ConstrainedType = pendingConstrained;
            pendingConstrained = null;
            ctx.NextInstruction = i + 1 < endExclusive ? instructions[i + 1] : null;

            var origin = points?.At(insn.Offset);
            ctx.Origin = origin;
            var previous = ops.Count;
            var diagnosticCount = diagnostics.Count;
            if (!TryLowerInstruction(ref ctx, insn, out var branchTerminator))
            {
                if (diagnostics.Count == diagnosticCount)
                    ctx.Error(DiagnosticIds.UnsupportedIL, $"{display} 的 IL_{insn.Offset:X4} ({insn.OpCode.Mnemonic}) 未能转换。");
                return null;
            }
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

        return new IrBlock(blockId, instructions[startIndex].Offset, ops.ToImmutable(), terminator)
        {
            EntryStack = exceptionEntry ? [] : [.. entry.Select(s => s.Type)],
            ExitDepth = terminator is IrReturn ? 0 : ctx.Stack.Count,
            InstructionOffsets = offsets,
            TerminatorOffset = terminatorOffset,
            Origins = origins?.ToArray(),
            TerminatorOrigin = terminatorOrigin,
        };
    }
}
