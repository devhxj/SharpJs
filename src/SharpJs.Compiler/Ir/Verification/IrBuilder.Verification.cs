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
        var metadata = ownerAssembly.Metadata;
        var method = metadata.GetMethodDefinition(handle);
        var methodName = metadata.GetString(method.Name);
        var display = ownerAssembly.MethodDisplayName(handle, formatter, inst);
        var isConstructor = methodName == ".ctor";
        var isStaticCtor = methodName == ".cctor";

        if (ReadInput(frontend.Session, ownerAssembly, handle, method, formatter, display, diagnostics)
            is not (var body, var sites, var tree)) return null;
        var genericCount = method.GetGenericParameters().Count;
        if (ownerModule is not null && genericCount > 0 && inst.MethodArgs.IsDefaultOrEmpty && !ValidateErasedGenericBody(ownerAssembly, handle, body, formatter, diagnostics))
            return null;

        var signature = method.DecodeSignature(formatter, inst);
        var isInstance = signature.Header.IsInstance;
        var paramList = ReadParameters(set, ownerAssembly, ownerModule, method, signature, inst, formatter, scope);
        var localList = ReadLocals(set, ownerAssembly, body, inst, formatter, display, diagnostics, scope);
        if (localList.IsDefault) return null;

        var instructions = body.Instructions;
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

        var members = new MemberContext(ownerAssembly, method.GetDeclaringType(), inst, formatter);
        var inputs = sites.Inputs.ToLookup(input => input.Consumer);
        var producers = sites.Inputs.Where(input => input.Producer >= 0).Select(input => input.Producer).ToHashSet();
        var values = new Dictionary<int, SlotState>();
        int index = 0;
        foreach (var (start, end) in sites.Blocks)
        {
            while (index < instructions.Length && instructions[index].Offset < start) index++;
            int first = index;
            while (index < instructions.Length && instructions[index].Offset < end) index++;
            if (first == index || instructions[first].Offset != start || instructions[index - 1].NextOffset != end)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error,
                    $"{display} 无法关联 ILSpy 的指令范围 IL_{start:X4}..IL_{end:X4}。"));
                return null;
            }
            var ctx = new LowerContext(
                set, ownerModule, members, moduleByType, bindings, scope,
                display, isInstance, paramList, localList, [], ImmutableArray.CreateBuilder<IrOp>(), blockIdByOffset,
                maxStackSlots, diagnostics) { IsConstructor = isConstructor, ReturnsValue = signature.ReturnType != TypeInfo.Void };
            var block = LowerBlock(ref ctx, irBlocks.Count, instructions, first, index,
                exceptionEntryBlocks.Contains(irBlocks.Count), points, sites, inputs, producers, values);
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
            ReturnMarshal = MarshallingTable.For(signature.ReturnType),
            Parameters = paramList,
            Locals = localList,
            MaxStackSlots = maxStackSlots,
            Blocks = irBlocks.MoveToImmutable(),
            ExceptionRegions = irRegions.DrainToImmutable(),
        };
        frontend.Register(result, tree);
        return result;
    }

    private static IrBlock? LowerBlock(ref LowerContext ctx, int blockId, ImmutableArray<IlInstruction> instructions,
        int startIndex, int endExclusive, bool exceptionEntry, SourceSymbols.MethodPoints? points, ILAstSites sites,
        ILookup<int, (int Consumer, int Producer, ICSharpCode.Decompiler.IL.StackType Type)> inputs,
        HashSet<int> producers, Dictionary<int, SlotState> values)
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
            ops.Add(new IrLoadException(ctx.Push(StackType.Object)));
            offsets[0] = -1; // synthetic handler input, no corresponding instruction
            origins?.Add(null);
        }
        IrTerminator? terminator = null;
        TypeInfo? pendingConstrained = null;

        for (var i = startIndex; i < endExclusive; i++)
        {
            var insn = instructions[i];
            // constrained. 只修饰紧随的调用，不能泄漏到后续指令或其他块。
            if (insn.OpCode == ILOpCode.Constrained)
            {
                pendingConstrained = OperandType(ref ctx, insn);
                continue;
            }
            ctx.ConstrainedType = pendingConstrained;
            pendingConstrained = null;
            ctx.NextInstruction = i + 1 < endExclusive ? instructions[i + 1] : null;

            // 跨块值只在实际消费处进入绑定。原始指令按从左至右的顺序取这些输入，
            // 本块后来压入的参数位于它们上方。控制流上的值传递与求值仍由 ILSpy 树描述。
            int position = 0;
            foreach (var input in inputs[insn.NextOffset])
            {
                var value = values.TryGetValue(input.Producer, out var exact) ? exact :
                    new SlotState(ILAstTranslation.Representation(input.Type), input.Type == ICSharpCode.Decompiler.IL.StackType.F4,
                        input.Type == ICSharpCode.Decompiler.IL.StackType.VT);
                ctx.Stack.Insert(position++, value);
                ctx.MaxStackSlots = Math.Max(ctx.MaxStackSlots, ctx.Stack.Count);
            }
            var origin = points?.At(insn.Offset);
            ctx.Origin = origin;
            var previous = ops.Count;
            var diagnosticCount = diagnostics.Count;
            if (!TryLowerInstruction(ref ctx, insn, sites, out var branchTerminator))
            {
                if (diagnostics.Count == diagnosticCount)
                    ctx.Error(DiagnosticIds.UnsupportedIL, $"{display} 的 IL_{insn.Offset:X4} ({insn.Mnemonic}) 未能转换。");
                return null;
            }
            if (producers.Contains(insn.NextOffset) && ctx.Stack.Count != 0) values.Add(insn.NextOffset, ctx.Stack[^1]);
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
            InstructionOffsets = offsets,
            TerminatorOffset = terminatorOffset,
            Origins = origins?.ToArray(),
            TerminatorOrigin = terminatorOrigin,
        };
    }
}
