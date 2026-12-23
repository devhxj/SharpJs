using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

/// <summary>
/// Pipeline stage [4] (GOAL §5.2): decodes a method body into typed stack-slot IR + explicit CFG with
/// merge-point stack depth and slot-type verification. Supports full M2 numerics, struct clone, two-tier
/// <c>byref</c>, boxing, virtual/<c>constrained.</c> calls, <c>switch</c>, and internal types.
/// </summary>
public static class IrBuilder
{
    public static StackType StackTypeOf(TypeInfo type)
    {
        if (type.Source is TypeSource.GenericMethodParameter or TypeSource.GenericParameter)
            return StackType.Object;
        if (type.Display.EndsWith('&')) return StackType.ManagedRef;
        return TypeNameFormatter.SignatureName(type.Display) switch
        {
            "bool" or "char" or "int8" or "uint8" or "int16" or "uint16" or "int32" or "uint32" => StackType.Int32,
            "int64" or "uint64" => StackType.Int64,
            "native int" or "native uint" => StackType.NativeInt,
            "float32" or "float64" => StackType.Float64,
            _ => StackType.Object,
        };
    }

    public static bool ValidateErasedGenericBody(LoadedAssembly assembly, MethodDefinitionHandle handle, IlMethodBody body, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var display = assembly.MethodDisplayName(handle, formatter, Instantiation.Empty);
        foreach (var instruction in body.Instructions)
        {
            switch (instruction.OpCode.Mnemonic)
            {
                case "ldtoken" or "box" or "unbox" or "unbox.any" or "initobj" or "constrained." or
                     "newobj" or "isinst" or "castclass" or "sizeof" or "ldobj" or "stobj" or "cpobj" or
                     "mkrefany" or "refanytype" or "refanyval":
                    diagnostics.Add(new Diagnostic(
                        DiagnosticIds.UnsupportedGenericExport,
                        DiagnosticSeverity.Error,
                        $"{display} 依赖具体泛型参数语义（IL_{instruction.Offset:X4} {instruction.OpCode.Mnemonic}），无法按类型擦除导出。"));
                    return false;
            }
        }
        return true;
    }

    public static IrMethod? Build(
        AssemblySet set,
        ModuleRecord? ownerModule,
        LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        Instantiation? instantiation = null)
        => BuildInScope(set, ownerModule, ownerAssembly, moduleByType, handle, formatter, bindings, diagnostics,
            new LoweringScope(emittingInternalTypes: ownerModule is null), instantiation);

    // Only immutable parsed templates are shared. Slot substitutions belong to individual calls.
    internal sealed class LoweringScope(IReadOnlySet<string>? moduleNames = null, bool emittingInternalTypes = false,
        SourceSymbols? symbols = null)
    {
        public SourceSymbols? Symbols { get; } = symbols;
        public IReadOnlySet<string>? ModuleNames { get; } = moduleNames;
        // A self-hosted binding has no user module owner, but still needs imports from __types.js.
        public bool NeedsTypeImports { get; } = !emittingInternalTypes;
        private Dictionary<(string Source, int Arity, bool Alias), InlineTemplate>? _templates;

        public bool TryGetTemplate(string source, int arity, bool alias, out InlineTemplate template, out string error)
        {
            var key = (source, arity, alias);
            _templates ??= [];
            if (_templates.TryGetValue(key, out template!))
            {
                error = string.Empty;
                return true;
            }
            if (!InlineTemplate.TryParse(source, arity, out template, out error, alias)) return false;
            _templates.Add(key, template);
            return true;
        }
    }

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
        var declaringTypeHandle = method.GetDeclaringType();
        var display = ownerAssembly.MethodDisplayName(handle, formatter, inst);
        var isConstructor = methodName == ".ctor";
        var isStaticCtor = methodName == ".cctor";

        if (method.RelativeVirtualAddress != 0 && BindingScanner.TryReadInlineAttribute(ownerAssembly, handle, formatter, out _))
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidInlineTemplate, DiagnosticSeverity.Error,
                $"{display} 的 [ESInline] 只能标在 extern 成员上。"));
            return null;
        }

        if (method.RelativeVirtualAddress == 0)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"{display} 没有 IL 方法体且未命中绑定活表。"));
            return null;
        }

        IlMethodBody body;
        try
        {
            body = IlReader.Read(ownerAssembly.PE.GetMethodBody(method.RelativeVirtualAddress));
        }
        catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
        {
            diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display}：{exception.Message}"));
            return null;
        }

        var genericCount = method.GetGenericParameters().Count;
        if (ownerModule is not null && genericCount > 0 && inst.MethodArgs.IsDefaultOrEmpty && !ValidateErasedGenericBody(ownerAssembly, handle, body, formatter, diagnostics))
            return null;

        var signature = method.DecodeSignature(formatter, inst);
        var isInstance = signature.Header.IsInstance;
        var paramNames = ReadParameterNames(metadata, method, ownerModule);

        var paramCount = signature.ParameterTypes.Length + (isInstance ? 1 : 0);
        var parameters = ImmutableArray.CreateBuilder<IrParameter>(paramCount);
        var usedNames = new HashSet<string>(StringComparer.Ordinal);
        if (isInstance)
        {
            var thisTypeInfo = new TypeInfo(ownerAssembly.TypeName(declaringTypeHandle), TypeSource.Definition, declaringTypeHandle, ownerAssembly, inst.TypeArgs);
            var thisIsStruct = TypePlan.IsStructType(set, thisTypeInfo, formatter);
            parameters.Add(new IrParameter(0, "this", thisTypeInfo, thisIsStruct ? StackType.ManagedRef : StackType.Object, MarshallingTable.For(thisTypeInfo), thisIsStruct, thisIsStruct, false));
            usedNames.Add("this");
        }
        for (var i = 0; i < signature.ParameterTypes.Length; i++)
        {
            var rawName = i < paramNames.Length && !string.IsNullOrEmpty(paramNames[i]) ? paramNames[i] : "arg" + (i + (isInstance ? 1 : 0)).ToString(CultureInfo.InvariantCulture);
            var paramJsName = JsNaming.AllocateParameter(rawName, usedNames, scope.ModuleNames);
            var pType = signature.ParameterTypes[i];
            var isByRef = pType.Display.EndsWith('&');
            var isStruct = !isByRef && TypePlan.IsStructType(set, pType, formatter);
            var isF32 = pType.Display == "float32";
            var st = isStruct ? StackType.ValueType : StackTypeOf(pType);
            parameters.Add(new IrParameter(i + (isInstance ? 1 : 0), paramJsName, pType, st, MarshallingTable.For(pType), isStruct, isByRef, isF32));
        }

        var locals = ImmutableArray.CreateBuilder<IrLocal>();
        if (body.LocalSignatureToken != 0)
        {
            try
            {
                var localTypes = metadata.GetStandaloneSignature((StandaloneSignatureHandle)MetadataTokens.EntityHandle(body.LocalSignatureToken)).DecodeLocalSignature(formatter, inst);
                for (var i = 0; i < localTypes.Length; i++)
                {
                    var lt = localTypes[i];
                    var isByRef = lt.Display.EndsWith('&');
                    var isStruct = !isByRef && TypePlan.IsStructType(set, lt, formatter);
                    var isF32 = lt.Display == "float32";
                    string? initType = null;
                    if (isStruct && TypePlan.TryResolve(set, ownerAssembly, lt, out var sAsm, out var sDef))
                        initType = TypePlan.InternalTypeJsName(sAsm, sDef, lt.Args);
                    var st = isStruct ? StackType.ValueType : StackTypeOf(lt);
                    locals.Add(new IrLocal(i, lt, st, MarshallingTable.For(lt), isStruct, isByRef, isF32, initType));
                }
            }
            catch (BadImageFormatException exception)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 局部变量签名解码失败：{exception.Message}"));
                return null;
            }
        }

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
                catchTypeTag = TypePlan.RuntimeTypeTag(catchInfo);
            }
            irRegions.Add(new IrExceptionRegion(r, region.Kind, region.TryOffset, region.TryLength, region.HandlerOffset, region.HandlerLength, handlerBlockId, filterBlockId, filterOffset, catchTypeTag));

            if (region.Kind is ExceptionRegionKind.Catch or ExceptionRegionKind.Filter)
            {
                entryStacks[handlerBlockId] = [new SlotState(StackType.Object)];
                exceptionEntryBlocks.Add(handlerBlockId);
                worklist.Enqueue(handlerBlockId);
                if (region.Kind == ExceptionRegionKind.Filter)
                {
                    entryStacks[filterBlockId] = [new SlotState(StackType.Object)];
                    exceptionEntryBlocks.Add(filterBlockId);
                    worklist.Enqueue(filterBlockId);
                }
            }
            else
            {
                entryStacks[handlerBlockId] = [];
                worklist.Enqueue(handlerBlockId);
            }
        }

        var points = scope.Symbols?.Read(ownerAssembly, handle);
        var irBlocks = new IrBlock?[orderedLeaders.Length];
        var maxStackSlots = body.ExceptionRegions.Length > 0 ? 1 : 0;
        var paramList = parameters.ToImmutable();
        var localList = locals.ToImmutable();
        var jsName = ownerModule is not null && !isConstructor && !isStaticCtor
            ? TypePlan.ModuleMethodName(ownerModule, handle, methodName, inst.MethodArgs, formatter)
            : TypePlan.MangledMethodName(methodName, signature, inst.MethodArgs);

        while (worklist.Count > 0)
        {
            var blockId = worklist.Dequeue();
            if (irBlocks[blockId] is not null) continue;

            var startOffset = orderedLeaders[blockId];
            var startIndex = offsetToIndex[startOffset];
            var endExclusive = blockId + 1 < orderedLeaders.Length ? offsetToIndex[orderedLeaders[blockId + 1]] : instructions.Length;
            var stack = new List<SlotState>(entryStacks[blockId]!);
            var ops = ImmutableArray.CreateBuilder<IrOp>();
            List<SourcePosition?>? origins = points is null ? null : [];
            SourcePosition? terminatorOrigin = null;
            if (exceptionEntryBlocks.Contains(blockId))
            {
                ops.Add(new IrLoadException(0));
                origins?.Add(null);
            }
            IrTerminator? terminator = null;
            TypeInfo? pendingConstrained = null;

            for (var i = startIndex; i < endExclusive; i++)
            {
                var insn = instructions[i];
                var nextInsn = i + 1 < endExclusive ? instructions[i + 1] : null;
                if (insn.OpCode.Mnemonic == "constrained.")
                {
                    pendingConstrained = TokenResolver.TypeOf(ownerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), formatter, inst);
                    continue;
                }

                var constrainedForThis = pendingConstrained;
                pendingConstrained = null;

                var ctx = new LowerContext(
                    set, ownerModule, ownerAssembly, moduleByType, formatter, bindings, scope, inst,
                    display, isInstance, isConstructor, paramList, localList, stack, ops, blockIdByOffset,
                    maxStackSlots, constrainedForThis, nextInsn, diagnostics);

                var origin = points?.At(insn.Offset);
                ctx.Origin = origin;
                if (!TryLowerInstruction(ref ctx, insn, out var branchTerminator))
                    return null;
                if (origins is not null)
                    while (origins.Count < ops.Count) origins.Add(origin);

                maxStackSlots = ctx.MaxStackSlots;
                if (branchTerminator is not null)
                {
                    terminator = branchTerminator;
                    terminatorOrigin = origin;
                    break;
                }
            }

            if (terminator is null)
            {
                if (blockId + 1 >= orderedLeaders.Length)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 基本块 B{blockId} 未以控制流指令结束。"));
                    return null;
                }
                terminator = new IrJump(blockId + 1);
            }

            irBlocks[blockId] = new IrBlock(blockId, startOffset, ops.ToImmutable(), terminator)
            {
                Origins = origins?.ToArray(),
                TerminatorOrigin = terminatorOrigin,
            };

            foreach (var targetBlock in SuccessorsOf(terminator))
            {
                if (!MergeEntryStack(entryStacks, targetBlock, stack, display, orderedLeaders[targetBlock], diagnostics))
                    return null;
                if (irBlocks[targetBlock] is null) worklist.Enqueue(targetBlock);
            }
        }

        var finalBlocks = irBlocks.Where(static b => b is not null).Select(static b => b!).ToImmutableArray();
        return new IrMethod
        {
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

    private readonly record struct SlotState(
        StackType Type,
        bool IsFloat32 = false,
        bool IsStruct = false,
        bool IsDirectRef = false,
        TypeInfo? ExactType = null);

    private struct LowerContext(
        AssemblySet set,
        ModuleRecord? ownerModule,
        LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        TypeNameFormatter formatter,
        BindingTable bindings,
        LoweringScope scope,
        Instantiation inst,
        string display,
        bool isInstance,
        bool isConstructor,
        ImmutableArray<IrParameter> parameters,
        ImmutableArray<IrLocal> locals,
        List<SlotState> stack,
        ImmutableArray<IrOp>.Builder ops,
        Dictionary<int, int> blockIdByOffset,
        int maxStackSlots,
        TypeInfo? constrainedType,
        IlInstruction? nextInstruction,
        List<Diagnostic> diagnostics)
    {
        public AssemblySet Set = set;
        public ModuleRecord? OwnerModule = ownerModule;
        public LoadedAssembly OwnerAssembly = ownerAssembly;
        public IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> ModuleByType = moduleByType;
        public TypeNameFormatter Formatter = formatter;
        public BindingTable Bindings = bindings;
        public LoweringScope Scope = scope;
        public SourcePosition? Origin;
        public Instantiation Inst = inst;
        public string Display = display;
        public bool IsInstance = isInstance;
        public bool IsConstructor = isConstructor;
        public ImmutableArray<IrParameter> Parameters = parameters;
        public ImmutableArray<IrLocal> Locals = locals;
        public List<SlotState> Stack = stack;
        public ImmutableArray<IrOp>.Builder Ops = ops;
        public Dictionary<int, int> BlockIdByOffset = blockIdByOffset;
        public int MaxStackSlots = maxStackSlots;
        public TypeInfo? ConstrainedType = constrainedType;
        public IlInstruction? NextInstruction = nextInstruction;
        public List<Diagnostic> Diagnostics = diagnostics;

        public int Push(SlotState state)
        {
            var slot = Stack.Count;
            Stack.Add(state);
            if (Stack.Count > MaxStackSlots) MaxStackSlots = Stack.Count;
            return slot;
        }

        public int Push(StackType type, bool isFloat32 = false, bool isStruct = false, bool isDirectRef = false, TypeInfo? exactType = null)
            => Push(new SlotState(type, isFloat32, isStruct, isDirectRef, exactType));

        public bool TryPop(IlInstruction insn, out int slot, out SlotState state)
        {
            if (Stack.Count == 0)
            {
                Diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{Display} 在 IL_{insn.Offset:X4} ({insn.OpCode.Mnemonic}) 发生求值栈下溢。"));
                slot = -1;
                state = default;
                return false;
            }
            slot = Stack.Count - 1;
            state = Stack[slot];
            Stack.RemoveAt(slot);
            return true;
        }

        public bool Error(string id, string message)
        {
            if (Origin is { } source)
                message = $"{source.Document}({source.Line},{source.Column}): {message}";
            Diagnostics.Add(new Diagnostic(id, DiagnosticSeverity.Error, message));
            return false;
        }
    }

    private static IEnumerable<int> SuccessorsOf(IrTerminator terminator) => terminator switch
    {
        IrJump j => [j.TargetBlockId],
        IrLeave l => [l.TargetBlockId],
        IrBranchIf b => [b.TrueBlockId, b.FalseBlockId],
        IrBranchCmp b => [b.TrueBlockId, b.FalseBlockId],
        IrSwitch sw => [.. sw.TargetBlockIds, sw.FallthroughBlockId],
        _ => [],
    };

    private static bool MergeEntryStack(SlotState[]?[] entryStacks, int targetBlock, List<SlotState> outgoing, string display, int targetOffset, List<Diagnostic> diagnostics)
    {
        if (entryStacks[targetBlock] is null)
        {
            entryStacks[targetBlock] = [.. outgoing];
            return true;
        }
        var existing = entryStacks[targetBlock]!;
        if (existing.Length != outgoing.Count)
        {
            diagnostics.Add(new Diagnostic(
                DiagnosticIds.InvalidIL,
                DiagnosticSeverity.Error,
                $"{display} 在 IL_{targetOffset:X4} 合并点栈深度不一致（已有 {existing.Length}，传入 {outgoing.Count}）。"));
            return false;
        }
        for (var i = 0; i < existing.Length; i++)
        {
            if (existing[i].Type == outgoing[i].Type) continue;
            diagnostics.Add(new Diagnostic(
                DiagnosticIds.InvalidIL,
                DiagnosticSeverity.Error,
                $"{display} 在 IL_{targetOffset:X4} 合并点栈槽 s{i} 类型冲突（已有 {existing[i].Type}，传入 {outgoing[i].Type}）。"));
            return false;
        }
        return true;
    }

    private static HashSet<int>? ComputeLeaders(ImmutableArray<IlInstruction> instructions, ImmutableArray<IlExceptionRegion> regions, Dictionary<int, int> offsetToIndex, string display, List<Diagnostic> diagnostics)
    {
        var leaders = new HashSet<int> { instructions[0].Offset };
        foreach (var region in regions)
        {
            if (offsetToIndex.ContainsKey(region.TryOffset)) leaders.Add(region.TryOffset);
            var tryEnd = region.TryOffset + region.TryLength;
            if (offsetToIndex.ContainsKey(tryEnd)) leaders.Add(tryEnd);
            if (!offsetToIndex.ContainsKey(region.HandlerOffset))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 异常处理器入口 IL_{region.HandlerOffset:X4} 不存在。"));
                return null;
            }
            leaders.Add(region.HandlerOffset);
            var handlerEnd = region.HandlerOffset + region.HandlerLength;
            if (offsetToIndex.ContainsKey(handlerEnd)) leaders.Add(handlerEnd);
            if (region.Kind == ExceptionRegionKind.Filter)
            {
                if (!offsetToIndex.ContainsKey(region.FilterOffset))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} filter 入口 IL_{region.FilterOffset:X4} 不存在。"));
                    return null;
                }
                leaders.Add(region.FilterOffset);
            }
        }
        for (var i = 0; i < instructions.Length; i++)
        {
            var insn = instructions[i];
            var m = insn.OpCode.Mnemonic;
            if (IsBranchMnemonic(m) || m is "leave" or "leave.s")
            {
                var target = (int)insn.Operand.Integer;
                if (!offsetToIndex.ContainsKey(target))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 分支目标 IL_{target:X4} 不存在。"));
                    return null;
                }
                leaders.Add(target);
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
            else if (m == "switch")
            {
                foreach (var target in insn.Operand.Targets)
                {
                    if (!offsetToIndex.ContainsKey(target))
                    {
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} switch 目标 IL_{target:X4} 不存在。"));
                        return null;
                    }
                    leaders.Add(target);
                }
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
            else if (m is "ret" or "throw" or "rethrow" or "endfinally" or "endfilter")
            {
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
        }
        return leaders;
    }

    private static bool IsBranchMnemonic(string m) => m is
        "br" or "br.s" or "brtrue" or "brtrue.s" or "brfalse" or "brfalse.s" or
        "beq" or "beq.s" or "bne.un" or "bne.un.s" or
        "bge" or "bge.s" or "bge.un" or "bge.un.s" or
        "bgt" or "bgt.s" or "bgt.un" or "bgt.un.s" or
        "ble" or "ble.s" or "ble.un" or "ble.un.s" or
        "blt" or "blt.s" or "blt.un" or "blt.un.s";

    private static bool TryLowerInstruction(ref LowerContext ctx, IlInstruction insn, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode.Mnemonic;

        switch (m)
        {
            case "nop":
            case "volatile.":
            case "readonly.":
            case "tail.":
                return true;

            case "ldnull":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, null));
                return true;

            case "ldstr":
            {
                var value = ctx.OwnerAssembly.Metadata.GetUserString(MetadataTokens.UserStringHandle(insn.Operand.Token));
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Object), StackType.Object, value));
                return true;
            }

            case "ldc.i4.m1":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, -1));
                return true;
            case "ldc.i4.0" or "ldc.i4.1" or "ldc.i4.2" or "ldc.i4.3" or "ldc.i4.4" or "ldc.i4.5" or "ldc.i4.6" or "ldc.i4.7" or "ldc.i4.8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, m[^1] - '0'));
                return true;
            case "ldc.i4.s" or "ldc.i4":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int32), StackType.Int32, (int)insn.Operand.Integer));
                return true;
            case "ldc.i8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Int64), StackType.Int64, insn.Operand.Integer));
                return true;
            case "ldc.r4":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: true), StackType.Float64, (float)insn.Operand.Float));
                return true;
            case "ldc.r8":
                ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.Float64, isFloat32: false), StackType.Float64, insn.Operand.Float));
                return true;

            case "ldarg.0" or "ldarg.1" or "ldarg.2" or "ldarg.3":
                return LowerLoadArg(ref ctx, m[^1] - '0', insn);
            case "ldarg.s" or "ldarg":
                return LowerLoadArg(ref ctx, (int)insn.Operand.Integer, insn);

            case "ldarga.s" or "ldarga":
                return LowerLoadArgAddr(ref ctx, (int)insn.Operand.Integer, insn);

            case "starg.s" or "starg":
            {
                var index = (int)insn.Operand.Integer;
                if (index < 0 || index >= ctx.Parameters.Length)
                    return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
                if (!ctx.TryPop(insn, out var src, out var srcState)) return false;
                var p = ctx.Parameters[index];
                ctx.Ops.Add(new IrStoreArg(index, p.Name, src, srcState.Type, p.IsValueType));
                return true;
            }

            case "ldloc.0" or "ldloc.1" or "ldloc.2" or "ldloc.3":
                return LowerLoadLocal(ref ctx, m[^1] - '0', insn);
            case "ldloc.s" or "ldloc":
                return LowerLoadLocal(ref ctx, (int)insn.Operand.Integer, insn);

            case "ldloca.s" or "ldloca":
                return LowerLoadLocalAddr(ref ctx, (int)insn.Operand.Integer, insn);

            case "stloc.0" or "stloc.1" or "stloc.2" or "stloc.3":
                return LowerStoreLocal(ref ctx, m[^1] - '0', insn);
            case "stloc.s" or "stloc":
                return LowerStoreLocal(ref ctx, (int)insn.Operand.Integer, insn);

            case "pop":
                return ctx.TryPop(insn, out _, out _);

            case "dup":
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var first = ctx.Push(st);
                var second = ctx.Push(st);
                if (first != src) ctx.Ops.Add(new IrCopy(first, st.Type, src));
                ctx.Ops.Add(new IrCopy(second, st.Type, first));
                return true;
            }

            case "add" or "sub" or "mul" or "div" or "div.un" or "rem" or "rem.un" or
                 "add.ovf" or "add.ovf.un" or "sub.ovf" or "sub.ovf.un" or "mul.ovf" or "mul.ovf.un" or
                 "and" or "or" or "xor":
                return LowerBinary(ref ctx, insn, ParseBinaryOp(m));

            case "shl" or "shr" or "shr.un":
                return LowerShift(ref ctx, insn, ParseBinaryOp(m));

            case "ceq" or "cgt" or "cgt.un" or "clt" or "clt.un":
                return LowerCompare(ref ctx, insn, ParseBinaryOp(m));

            case "neg" or "not":
            {
                if (!ctx.TryPop(insn, out var src, out var st)) return false;
                var uop = m == "neg" ? IrUnaryOp.Neg : IrUnaryOp.Not;
                ctx.Ops.Add(new IrUnary(ctx.Push(st.Type, st.IsFloat32), st.Type, uop, src, st.IsFloat32));
                return true;
            }

            case "conv.i1" or "conv.u1" or "conv.i2" or "conv.u2" or "conv.i4" or "conv.u4" or
                 "conv.i8" or "conv.u8" or "conv.i" or "conv.u" or "conv.r4" or "conv.r8" or "conv.r.un" or
                 "conv.ovf.i1" or "conv.ovf.u1" or "conv.ovf.i2" or "conv.ovf.u2" or "conv.ovf.i4" or "conv.ovf.u4" or
                 "conv.ovf.i8" or "conv.ovf.u8" or "conv.ovf.i" or "conv.ovf.u" or
                 "conv.ovf.i1.un" or "conv.ovf.u1.un" or "conv.ovf.i2.un" or "conv.ovf.u2.un" or
                 "conv.ovf.i4.un" or "conv.ovf.u4.un" or "conv.ovf.i8.un" or "conv.ovf.u8.un" or
                 "conv.ovf.i.un" or "conv.ovf.u.un":
                return LowerConv(ref ctx, insn, m);

            case "ldind.i1" or "ldind.u1" or "ldind.i2" or "ldind.u2" or "ldind.i4" or "ldind.u4" or
                 "ldind.i8" or "ldind.i" or "ldind.r4" or "ldind.r8" or "ldind.ref":
            {
                if (!ctx.TryPop(insn, out var refSlot, out _)) return false;
                var (st, isF32) = m switch
                {
                    "ldind.i8" => (StackType.Int64, false),
                    "ldind.i" => (StackType.NativeInt, false),
                    "ldind.r4" => (StackType.Float64, true),
                    "ldind.r8" => (StackType.Float64, false),
                    "ldind.ref" => (StackType.Object, false),
                    _ => (StackType.Int32, false),
                };
                ctx.Ops.Add(new IrLoadIndirect(ctx.Push(st, isF32), st, refSlot, NeedsClone: false));
                return true;
            }

            case "stind.i1" or "stind.i2" or "stind.i4" or "stind.i8" or "stind.i" or "stind.r4" or "stind.r8" or "stind.ref":
            {
                if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var refSlot, out var reference)) return false;
                var marshal = m switch
                {
                    "stind.i1" when reference.ExactType?.Display is "bool" or "bool&" or "System.Boolean" or "System.Boolean&"
                        => new MarshalSpec(ValueKind.Boolean, "boolean"),
                    "stind.i8" => new MarshalSpec(ValueKind.Int64, "bigint"),
                    "stind.i" => new MarshalSpec(ValueKind.NativeInt, "bigint"),
                    "stind.r4" => new MarshalSpec(ValueKind.Float32, "number"),
                    "stind.r8" => new MarshalSpec(ValueKind.Float64, "number"),
                    "stind.ref" => new MarshalSpec(ValueKind.Object, "unknown"),
                    _ => new MarshalSpec(ValueKind.Int32, "number"),
                };
                ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, NeedsClone: false, marshal));
                return true;
            }

            case "ldobj":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var refSlot, out var refState)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                var st = isStruct ? StackType.ValueType : StackTypeOf(typeInfo);
                var resultSlot = ctx.Push(st, typeInfo.Display == "float32", isStruct, exactType: typeInfo);
                if (refState.IsDirectRef)
                    ctx.Ops.Add(new IrCopy(resultSlot, st, refSlot));
                else
                    ctx.Ops.Add(new IrLoadIndirect(resultSlot, st, refSlot, isStruct));
                return true;
            }

            case "stobj":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var refSlot, out _)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, isStruct, MarshallingTable.For(typeInfo)));
                return true;
            }

            case "ldsfld":
                return LowerLoadStaticField(ref ctx, insn);
            case "stsfld":
                return LowerStoreStaticField(ref ctx, insn);
            case "ldsflda":
                return LowerLoadStaticFieldAddr(ref ctx, insn);
            case "ldfld":
                return LowerLoadField(ref ctx, insn);
            case "stfld":
                return LowerStoreField(ref ctx, insn);
            case "ldflda":
                return LowerLoadFieldAddr(ref ctx, insn);
            case "newobj":
                return LowerNewObj(ref ctx, insn);
            case "initobj":
                return LowerInitObj(ref ctx, insn);
            case "newarr":
                return LowerNewArr(ref ctx, insn);
            case "ldlen":
            {
                if (!ctx.TryPop(insn, out var arrSlot, out _)) return false;
                ctx.Ops.Add(new IrArrayLength(ctx.Push(StackType.NativeInt), arrSlot));
                return true;
            }
            case "ldelem.i1" or "ldelem.u1" or "ldelem.i2" or "ldelem.u2" or "ldelem.i4" or "ldelem.u4" or
                 "ldelem.i8" or "ldelem.i" or "ldelem.r4" or "ldelem.r8" or "ldelem.ref":
            {
                if (!ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return false;
                var (st, isF32, coerce) = m switch
                {
                    "ldelem.i1" => (StackType.Int32, false, "i1"),
                    "ldelem.u1" => (StackType.Int32, false, "u1"),
                    "ldelem.i2" => (StackType.Int32, false, "i2"),
                    "ldelem.u2" => (StackType.Int32, false, "u2"),
                    "ldelem.i4" or "ldelem.u4" => (StackType.Int32, false, "i4"),
                    "ldelem.i8" => (StackType.Int64, false, "i64"),
                    "ldelem.i" => (StackType.NativeInt, false, "i64"),
                    "ldelem.r4" => (StackType.Float64, true, "f32"),
                    "ldelem.r8" => (StackType.Float64, false, "f64"),
                    _ => (StackType.Object, false, "ref"),
                };
                ctx.Ops.Add(new IrLoadElem(ctx.Push(st, isF32), st, arrSlot, idxSlot, CloneStruct: false, coerce));
                return true;
            }
            case "ldelem":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                var st = isStruct ? StackType.ValueType : StackTypeOf(typeInfo);
                var elemTag = TypePlan.RuntimeTypeTag(typeInfo);
                var coerce = elemTag switch
                {
                    "System.SByte" => "i1", "System.Byte" or "System.Boolean" => "u1",
                    "System.Int16" => "i2", "System.UInt16" or "System.Char" => "u2",
                    "System.Int32" or "System.UInt32" => "i4",
                    "System.Int64" or "System.UInt64" or "System.IntPtr" or "System.UIntPtr" => "i64",
                    "System.Single" => "f32", "System.Double" => "f64", _ => "ref",
                };
                ctx.Ops.Add(new IrLoadElem(ctx.Push(st, elemTag == "System.Single", isStruct, exactType: typeInfo), st, arrSlot, idxSlot, isStruct, coerce));
                return true;
            }
            case "stelem.i1" or "stelem.i2" or "stelem.i4" or "stelem.i8" or "stelem.i" or "stelem.r4" or "stelem.r8" or "stelem.ref":
            {
                if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out var array)) return false;
                var marshal = m switch
                {
                    "stelem.i1" when array.ExactType?.Display is "bool[]" or "System.Boolean[]"
                        => new MarshalSpec(ValueKind.Boolean, "boolean"),
                    "stelem.i8" => new MarshalSpec(ValueKind.Int64, "bigint"),
                    "stelem.i" => new MarshalSpec(ValueKind.NativeInt, "bigint"),
                    "stelem.r4" => new MarshalSpec(ValueKind.Float32, "number"),
                    "stelem.r8" => new MarshalSpec(ValueKind.Float64, "number"),
                    "stelem.ref" => new MarshalSpec(ValueKind.Object, "unknown"),
                    _ => new MarshalSpec(ValueKind.Int32, "number"),
                };
                ctx.Ops.Add(new IrStoreElem(arrSlot, idxSlot, valSlot, CloneStruct: false, marshal));
                return true;
            }
            case "stelem":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                ctx.Ops.Add(new IrStoreElem(arrSlot, idxSlot, valSlot, isStruct, MarshallingTable.For(typeInfo)));
                return true;
            }
            case "ldelema":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var idxSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                ctx.Ops.Add(new IrArrayElemRef(ctx.Push(StackType.ManagedRef, exactType: typeInfo), arrSlot, idxSlot, isStruct));
                return true;
            }
            case "box":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                var isVt = TypePlan.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
                ctx.Ops.Add(new IrBox(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(typeInfo), isVt));
                return true;
            }
            case "unbox.any":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                var isVt = TypePlan.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
                var isStruct = isVt && !TypePlan.IsPrimitiveValueType(typeInfo);
                var st = isStruct ? StackType.ValueType : StackTypeOf(typeInfo);
                ctx.Ops.Add(new IrUnboxAny(ctx.Push(st, typeInfo.Display == "float32", isStruct, exactType: typeInfo), st, src, TypePlan.RuntimeTypeTag(typeInfo), isVt));
                return true;
            }
            case "isinst":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                ctx.Ops.Add(new IrIsInst(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(typeInfo)));
                return true;
            }
            case "castclass":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                ctx.Ops.Add(new IrCastClass(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(typeInfo)));
                return true;
            }

            case "call":
                return LowerCall(ref ctx, insn, isVirtual: false);
            case "callvirt":
                return LowerCall(ref ctx, insn, isVirtual: true);
            case "ldftn":
                return LowerLoadFunction(ref ctx, insn, isVirtual: false);
            case "ldvirtftn":
                return LowerLoadFunction(ref ctx, insn, isVirtual: true);

            case "throw":
            {
                if (!ctx.TryPop(insn, out var exSlot, out _)) return false;
                // CIL throw null raises NullReferenceException before handler search.
                // A freshly constructed exception is already known to be non-null.
                if (ctx.Ops.Count == 0 || ctx.Ops[^1] is not IrNewException created || created.Slot != exSlot)
                    ctx.Ops.Add(new IrRuntimeCall(exSlot, StackType.Object, "__sjs_nullCheck", [exSlot]));
                ctx.Ops.Add(new IrThrow(exSlot));
                terminator = new IrReturn(null);
                return true;
            }

            case "rethrow":
                ctx.Ops.Add(new IrRethrow());
                terminator = new IrReturn(null);
                return true;

            case "endfinally":
                ctx.Stack.Clear();
                ctx.Ops.Add(new IrEndFinally());
                terminator = new IrReturn(null);
                return true;

            case "endfilter":
            {
                if (!ctx.TryPop(insn, out var valSlot, out _)) return false;
                ctx.Stack.Clear();
                ctx.Ops.Add(new IrEndFilter(valSlot));
                terminator = new IrReturn(null);
                return true;
            }

            case "leave" or "leave.s":
                ctx.Stack.Clear();
                terminator = new IrLeave(ctx.BlockIdByOffset[(int)insn.Operand.Integer], insn.Offset);
                return true;

            case "ret":
                if (ctx.Stack.Count == 0)
                {
                    terminator = new IrReturn(null);
                    return true;
                }
                if (!ctx.TryPop(insn, out var retSlot, out _)) return false;
                terminator = new IrReturn(retSlot);
                return true;

            case "br" or "br.s":
                terminator = new IrJump(ctx.BlockIdByOffset[(int)insn.Operand.Integer]);
                return true;

            case "brtrue" or "brtrue.s" or "brfalse" or "brfalse.s":
            {
                if (!ctx.TryPop(insn, out var cond, out var condState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Operand.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchIf(cond, m.StartsWith("brtrue", StringComparison.Ordinal), target, fallthrough, condState.Type);
                return true;
            }

            case "beq" or "beq.s" or "bne.un" or "bne.un.s" or
                 "bge" or "bge.s" or "bge.un" or "bge.un.s" or
                 "bgt" or "bgt.s" or "bgt.un" or "bgt.un.s" or
                 "ble" or "ble.s" or "ble.un" or "ble.un.s" or
                 "blt" or "blt.s" or "blt.un" or "blt.un.s":
            {
                if (!ctx.TryPop(insn, out var right, out var rightState) || !ctx.TryPop(insn, out var left, out var leftState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Operand.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchCmp(left, right, leftState.Type == rightState.Type ? leftState.Type : StackType.Object, ParseCmpKind(m), target, fallthrough);
                return true;
            }

            case "switch":
            {
                if (!ctx.TryPop(insn, out var valueSlot, out _)) return false;
                var targetIds = ImmutableArray.CreateBuilder<int>(insn.Operand.Targets.Length);
                foreach (var targetOffset in insn.Operand.Targets)
                    targetIds.Add(ctx.BlockIdByOffset[targetOffset]);
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrSwitch(valueSlot, targetIds.MoveToImmutable(), fallthrough);
                return true;
            }

            default:
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 使用了尚未支持的指令：{m}。");
        }
    }

    private static bool LowerLoadArg(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Parameters.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
        var p = ctx.Parameters[index];
        var clone = p.IsValueType && !(ctx.IsInstance && index == 0);
        ctx.Ops.Add(new IrLoadArg(ctx.Push(p.StackType, p.IsFloat32, p.IsValueType, isDirectRef: ctx.IsInstance && index == 0 && p.IsValueType, exactType: p.Type), p.StackType, index, p.Name, clone));
        return true;
    }

    private static bool LowerLoadLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        var l = ctx.Locals[index];
        ctx.Ops.Add(new IrLoadLocal(ctx.Push(l.StackType, l.IsFloat32, l.IsValueType, exactType: l.Type), l.StackType, index, l.IsValueType));
        return true;
    }

    private static bool LowerStoreLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        if (!ctx.TryPop(insn, out var src, out _)) return false;
        var l = ctx.Locals[index];
        ctx.Ops.Add(new IrStoreLocal(index, src, l.StackType, l.IsValueType));
        return true;
    }

    private static bool LowerLoadArgAddr(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Parameters.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 参数索引 {index} 越界。");
        var p = ctx.Parameters[index];
        if (p.IsValueType && IsDirectStructReceiverConsumer(ctx.NextInstruction))
        {
            ctx.Ops.Add(new IrLoadArg(ctx.Push(StackType.ManagedRef, isDirectRef: true, exactType: p.Type), StackType.ManagedRef, index, p.Name, NeedsClone: false));
            return true;
        }
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, exactType: p.Type), new IrNamedReferenceTarget(p.Name), p.Marshal) { NeedsClone = p.IsValueType });
        return true;
    }

    private static bool LowerLoadLocalAddr(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        var l = ctx.Locals[index];
        if (l.IsValueType && IsDirectStructReceiverConsumer(ctx.NextInstruction))
        {
            ctx.Ops.Add(new IrLoadLocal(ctx.Push(StackType.ManagedRef, isDirectRef: true, exactType: l.Type), StackType.ManagedRef, index, NeedsClone: false));
            return true;
        }
        var varName = "l" + index.ToString(CultureInfo.InvariantCulture);
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, exactType: l.Type), new IrNamedReferenceTarget(varName), l.Marshal) { NeedsClone = l.IsValueType });
        return true;
    }

    private static bool IsDirectStructReceiverConsumer(IlInstruction? next)
        => next is not null && next.OpCode.Mnemonic is "initobj" or "ldfld" or "stfld" or "call" or "constrained.";

    private static bool LowerBinary(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var right, out var rState) || !ctx.TryPop(insn, out var left, out var lState)) return false;
        if (lState.Type != rState.Type)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} ({insn.OpCode.Mnemonic}) 操作数栈类型不兼容（{lState.Type}, {rState.Type}）。");
        var isF32 = lState.Type == StackType.Float64 && (lState.IsFloat32 || rState.IsFloat32);
        ctx.Ops.Add(new IrBinary(ctx.Push(lState.Type, isF32), lState.Type, op, left, right, isF32));
        return true;
    }

    private static bool LowerShift(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var amount, out _) || !ctx.TryPop(insn, out var value, out var vState)) return false;
        ctx.Ops.Add(new IrBinary(ctx.Push(vState.Type), vState.Type, op, value, amount));
        return true;
    }

    private static bool LowerCompare(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var right, out _) || !ctx.TryPop(insn, out var left, out var lState)) return false;
        ctx.Ops.Add(new IrBinary(ctx.Push(StackType.Int32), lState.Type, op, left, right));
        return true;
    }

    private static bool LowerConv(ref LowerContext ctx, IlInstruction insn, string mnemonic)
    {
        if (!ctx.TryPop(insn, out var src, out var sState)) return false;
        var kind = mnemonic switch
        {
            "conv.i1" => IrConvKind.I1, "conv.u1" => IrConvKind.U1,
            "conv.i2" => IrConvKind.I2, "conv.u2" => IrConvKind.U2,
            "conv.i4" => IrConvKind.I4, "conv.u4" => IrConvKind.U4,
            "conv.i8" => IrConvKind.I8, "conv.u8" => IrConvKind.U8,
            "conv.i" => IrConvKind.I, "conv.u" => IrConvKind.U,
            "conv.r4" => IrConvKind.R4, "conv.r8" => IrConvKind.R8, "conv.r.un" => IrConvKind.RUn,
            "conv.ovf.i1" => IrConvKind.OvfI1, "conv.ovf.u1" => IrConvKind.OvfU1,
            "conv.ovf.i2" => IrConvKind.OvfI2, "conv.ovf.u2" => IrConvKind.OvfU2,
            "conv.ovf.i4" => IrConvKind.OvfI4, "conv.ovf.u4" => IrConvKind.OvfU4,
            "conv.ovf.i8" => IrConvKind.OvfI8, "conv.ovf.u8" => IrConvKind.OvfU8,
            "conv.ovf.i" => IrConvKind.OvfI, "conv.ovf.u" => IrConvKind.OvfU,
            "conv.ovf.i1.un" => IrConvKind.OvfI1Un, "conv.ovf.u1.un" => IrConvKind.OvfU1Un,
            "conv.ovf.i2.un" => IrConvKind.OvfI2Un, "conv.ovf.u2.un" => IrConvKind.OvfU2Un,
            "conv.ovf.i4.un" => IrConvKind.OvfI4Un, "conv.ovf.u4.un" => IrConvKind.OvfU4Un,
            "conv.ovf.i8.un" => IrConvKind.OvfI8Un, "conv.ovf.u8.un" => IrConvKind.OvfU8Un,
            "conv.ovf.i.un" => IrConvKind.OvfIUn, _ => IrConvKind.OvfUUn,
        };
        var (targetType, isF32) = kind switch
        {
            IrConvKind.I8 or IrConvKind.U8 or IrConvKind.OvfI8 or IrConvKind.OvfU8 or IrConvKind.OvfI8Un or IrConvKind.OvfU8Un => (StackType.Int64, false),
            IrConvKind.I or IrConvKind.U or IrConvKind.OvfI or IrConvKind.OvfU or IrConvKind.OvfIUn or IrConvKind.OvfUUn => (StackType.NativeInt, false),
            IrConvKind.R4 => (StackType.Float64, true),
            IrConvKind.R8 or IrConvKind.RUn => (StackType.Float64, false),
            _ => (StackType.Int32, false),
        };
        ctx.Ops.Add(new IrConv(ctx.Push(targetType, isF32), targetType, kind, src, sState.Type));
        return true;
    }

    private static bool LowerLoadStaticField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out var fieldAsm, out var fieldHandle, out var fieldName, out var fieldType, out var declaringType, out var declaringTypeArgs))
            return false;

        if (BindingTable.IsDecimalRuntimeType(fieldAsm.TypeName(declaringType)))
        {
            BigInteger? decConst = fieldName switch
            {
                "Zero" => BigInteger.Zero,
                "One" => BigInteger.One,
                "MinusOne" => BigInteger.MinusOne,
                "MaxValue" => new BigInteger(decimal.MaxValue),
                "MinValue" => new BigInteger(decimal.MinValue),
                _ => null,
            };
            if (decConst is { } coefficient)
            {
                var vSlot = ctx.Push(StackType.Int64);
                var sSlot = ctx.Push(StackType.Int32);
                ctx.Ops.Add(new IrLoadConst(vSlot, StackType.Int64, coefficient));
                ctx.Ops.Add(new IrLoadConst(sSlot, StackType.Int32, 0));
                ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
                ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: fieldType), StackType.Object, "__sjs_decMake", [vSlot, sSlot]));
                return true;
            }
        }

        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackTypeOf(fieldType);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
            fieldName = targetModule.NameOf(fieldHandle, fieldName);
            ctx.Ops.Add(new IrLoadStaticField(ctx.Push(st, fieldType.Display == "float32", isStruct, exactType: fieldType), st, JsNaming.EscapeModuleMember(fieldName), isCross ? targetModule.OutputPath : null, isCross, false, null, isStruct));
            return true;
        }
        var typeJs = TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        ctx.Ops.Add(new IrLoadStaticField(ctx.Push(st, fieldType.Display == "float32", isStruct, exactType: fieldType), st, TypePlan.MangledStaticFieldName(fieldName), null, false, true, typeJs, isStruct));
        return true;
    }

    private static bool LowerStoreStaticField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out var fieldAsm, out var fieldHandle, out var fieldName, out var fieldType, out var declaringType, out var declaringTypeArgs))
            return false;
        if (!ctx.TryPop(insn, out var src, out var srcState)) return false;

        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
            fieldName = targetModule.NameOf(fieldHandle, fieldName);
            ctx.Ops.Add(new IrStoreStaticField(JsNaming.EscapeModuleMember(fieldName), fieldName, isCross ? targetModule.OutputPath : null, isCross, false, null, src, srcState.Type, MarshallingTable.For(fieldType), isStruct));
            return true;
        }
        var typeJs = TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        ctx.Ops.Add(new IrStoreStaticField(TypePlan.MangledStaticFieldName(fieldName), fieldName, null, false, true, typeJs, src, srcState.Type, MarshallingTable.For(fieldType), isStruct));
        return true;
    }

    private static bool LowerLoadStaticFieldAddr(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out var fieldAsm, out var fieldHandle, out var fieldName, out var fieldType, out var declaringType, out var declaringTypeArgs))
            return false;
        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var fieldMarshal = MarshallingTable.For(fieldType);
        var slot = ctx.Push(StackType.ManagedRef, exactType: fieldType);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            fieldName = targetModule.NameOf(fieldHandle, fieldName);
            var jsField = JsNaming.EscapeModuleMember(fieldName);
            if (targetModule != ctx.OwnerModule)
            {
                var attrs = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes;
                var readOnly = (attrs & (System.Reflection.FieldAttributes.InitOnly | System.Reflection.FieldAttributes.Literal)) != 0;
                ctx.Ops.Add(new IrMakeModuleFieldRef(slot, targetModule.OutputPath, jsField, readOnly ? null : JsNaming.SetterName(fieldName)));
                return true;
            }
            ctx.Ops.Add(new IrMakeRef(slot, new IrNamedReferenceTarget(jsField), fieldMarshal) { NeedsClone = isStruct });
            return true;
        }
        var typeJs = TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        var sf = TypePlan.MangledStaticFieldName(fieldName);
        ctx.Ops.Add(new IrMakeRef(slot,
            new IrMemberReferenceTarget(typeJs, sf),
            fieldMarshal, NeedsTypesImport: ctx.Scope.NeedsTypeImports, TypeJsName: typeJs) { NeedsClone = isStruct });
        return true;
    }

    private static bool LowerLoadField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out _, out _, out var fieldName, out var fieldType, out _, out _))
            return false;
        if (!ctx.TryPop(insn, out var objSlot, out var objState)) return false;
        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackTypeOf(fieldType);
        var isByRefCell = objState.Type == StackType.ManagedRef && !objState.IsDirectRef;
        var recvIsVt = objState.IsStruct || objState.IsDirectRef;
        ctx.Ops.Add(new IrLoadField(ctx.Push(st, fieldType.Display == "float32", isStruct, exactType: fieldType), st, objSlot, TypePlan.MangledInstanceFieldName(fieldName), isByRefCell, recvIsVt, isStruct));
        return true;
    }

    private static bool LowerStoreField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out _, out _, out var fieldName, out var fieldType, out _, out _))
            return false;
        if (!ctx.TryPop(insn, out var valSlot, out _) || !ctx.TryPop(insn, out var objSlot, out var objState)) return false;
        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var isByRefCell = objState.Type == StackType.ManagedRef && !objState.IsDirectRef;
        var recvIsVt = objState.IsStruct || objState.IsDirectRef;
        ctx.Ops.Add(new IrStoreField(objSlot, TypePlan.MangledInstanceFieldName(fieldName), valSlot, isByRefCell, recvIsVt, isStruct, MarshallingTable.For(fieldType)));
        return true;
    }

    private static bool LowerLoadFieldAddr(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out _, out _, out var fieldName, out var fieldType, out _, out _))
            return false;
        if (!ctx.TryPop(insn, out var objSlot, out var objState)) return false;
        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var marshal = MarshallingTable.For(fieldType);
        var fname = TypePlan.MangledInstanceFieldName(fieldName);
        var isByRefCell = objState.Type == StackType.ManagedRef && !objState.IsDirectRef;
        ctx.Ops.Add(new IrMakeFieldRef(ctx.Push(StackType.ManagedRef, exactType: fieldType), objSlot, fname, isByRefCell, objState.IsStruct || objState.IsDirectRef, isStruct, marshal));
        return true;
    }

    private static bool LowerLoadFunction(ref LowerContext ctx, IlInstruction insn, bool isVirtual)
    {
        int? virtRecvSlot = null;
        if (isVirtual)
        {
            if (!ctx.TryPop(insn, out var recvSlot, out _)) return false;
            virtRecvSlot = recvSlot;
        }

        if (!TryResolveMethod(ref ctx, insn.Operand.Token, insn.Offset, out var targetAsm, out var targetHandle, out var methodName, out var sig, out var declaringType, out var targetInst, out var fullSig))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了未解析的方法指针（0x{insn.Operand.Token:X8}）。");

        if (TypePlan.IsFrameworkAssembly(targetAsm.Name))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 不支持对框架方法取委托指针：{fullSig}。");

        var methodKey = $"{ctx.Set.IndexOf(targetAsm)}:{MetadataTokens.GetToken(targetHandle)}:{targetInst.Key}";
        if (!sig.Header.IsInstance && ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(targetAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
            var jsName = TypePlan.ModuleMethodName(targetModule, targetHandle, methodName, targetInst.MethodArgs, ctx.Formatter);
            ctx.Ops.Add(new IrLoadFunction(
                ctx.Push(StackType.NativeInt),
                IsInstance: false,
                methodKey,
                IsVirtual: false,
                VirtualReceiverSlot: null,
                isCross ? targetModule.OutputPath : null,
                isCross,
                jsName,
                InternalTypeJsName: null,
                NeedsTypesImport: false));
            return true;
        }

        var typeJs = TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs);
        var mangled = TypePlan.MangledMethodName(methodName, sig, targetInst.MethodArgs);
        ctx.Ops.Add(new IrLoadFunction(
            ctx.Push(StackType.NativeInt),
            sig.Header.IsInstance,
            methodKey,
            isVirtual,
            virtRecvSlot,
            FromModulePath: null,
            IsCrossModule: false,
            mangled,
            typeJs,
            NeedsTypesImport: ctx.Scope.NeedsTypeImports && (!isVirtual || !sig.Header.IsInstance)));
        return true;
    }

    private static bool LowerNewObj(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveMethod(ref ctx, insn.Operand.Token, insn.Offset, out var targetAsm, out var targetHandle, out _, out var sig, out var declaringType, out var targetInst, out var fullSig))
        {
            if (ctx.OwnerAssembly.Metadata.EntityHandleOrNull(insn.Operand.Token) is { Kind: HandleKind.MemberReference } mh)
            {
                var mr = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)mh);
                var mName = ctx.OwnerAssembly.Metadata.GetString(mr.Name);
                var pType = TokenResolver.TypeOf(ctx.OwnerAssembly, mr.Parent, ctx.Formatter, ctx.Inst);
                var mSig = mr.DecodeMethodSignature(ctx.Formatter, ctx.Inst);
                var mFull = Naming.MethodSignatureText(mSig, pType.Display + "::" + mName);
                if (BindingTable.IsDelegateRuntimeType(pType.Display) && mSig.ParameterTypes.Length == 2)
                {
                    if (!ctx.TryPop(insn, out var fnSlot, out _) || !ctx.TryPop(insn, out var targetSlot, out _)) return false;
                    ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: pType), targetSlot, fnSlot, TypePlan.RuntimeTypeTag(pType)));
                    return true;
                }
                if (ctx.Bindings.TryGet(mFull, out var ctorBinding))
                    return LowerBindingCall(ref ctx, insn, ctorBinding, mFull, mSig.ParameterTypes.Length, pType, isConstructor: true);
                if (TryLowerStandardExceptionCtor(ref ctx, insn, pType.Display, mSig, out var exOk))
                    return exOk;
                if (TryLowerDecimalCtor(ref ctx, insn, pType, mSig, out var decOk))
                    return decOk;
                if (TryLowerValueTaskCtor(ref ctx, insn, pType, mSig, out var vtOk))
                    return vtOk;
                if (TryLowerSpanCtor(ref ctx, insn, pType, mSig, out var spanOk))
                    return spanOk;
                if (TryLowerRangeCtor(ref ctx, insn, pType, mSig, out var rangeOk))
                    return rangeOk;
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的外部类型：{mFull}。");
            }
            return false;
        }

        if (TypePlan.IsDelegateDefinition(ctx.Set, targetAsm, declaringType, ctx.Formatter) && sig.ParameterTypes.Length == 2)
        {
            if (!ctx.TryPop(insn, out var fnSlot, out _) || !ctx.TryPop(insn, out var targetSlot, out _)) return false;
            var delType = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: delType), targetSlot, fnSlot, TypePlan.RuntimeTypeTag(delType)));
            return true;
        }

        if (ctx.Bindings.TryGet(fullSig, out var resolvedCtorBinding))
        {
            var boundType = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            return LowerBindingCall(ref ctx, insn, resolvedCtorBinding, fullSig, sig.ParameterTypes.Length, boundType, isConstructor: true);
        }

        if (BindingScanner.TryReadInlineAttribute(targetAsm, targetHandle, ctx.Formatter, out var inlineCtorTemplate))
        {
            if (targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress != 0)
                return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{fullSig} 的 [ESInline] 只能标在 extern 构造函数上。");
            var cArgs = new int[sig.ParameterTypes.Length];
            for (var i = cArgs.Length - 1; i >= 0; i--)
                if (!ctx.TryPop(insn, out cArgs[i], out _)) return false;
            var hostType = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            return LowerInline(ref ctx, insn, fullSig, inlineCtorTemplate, cArgs, hostType, isConstructor: true);
        }

        if (TypePlan.IsFrameworkAssembly(targetAsm.Name) || ctx.Bindings.IsRuntimeInterceptedType(targetAsm.TypeName(declaringType)))
        {
            var typeFullName = targetAsm.TypeName(declaringType);
            var fwTypeInfo = new TypeInfo(typeFullName, TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            if (TryLowerStandardExceptionCtor(ref ctx, insn, typeFullName, sig, out var exOk))
                return exOk;
            if (TryLowerDecimalCtor(ref ctx, insn, fwTypeInfo, sig, out var decOk))
                return decOk;
            if (TryLowerValueTaskCtor(ref ctx, insn, fwTypeInfo, sig, out var vtOk))
                return vtOk;
            if (TryLowerSpanCtor(ref ctx, insn, fwTypeInfo, sig, out var spanOk))
                return spanOk;
            if (TryLowerRangeCtor(ref ctx, insn, fwTypeInfo, sig, out var rangeOk))
                return rangeOk;
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的框架类型：{fullSig}。");
        }

        var args = new int[sig.ParameterTypes.Length];
        for (var i = args.Length - 1; i >= 0; i--)
        {
            if (!ctx.TryPop(insn, out var a, out _)) return false;
            args[i] = a;
        }
        var typeInfo = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
        var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StackType.Object;
        ctx.Ops.Add(new IrNewObj(ctx.Push(st, isStruct: isStruct, exactType: typeInfo), TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs), TypePlan.MangledFactoryName(sig), [.. args], isStruct));
        return true;
    }

    private static bool TryLowerStandardExceptionCtor(ref LowerContext ctx, IlInstruction insn, string typeFullName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!BindingTable.IsStandardExceptionType(typeFullName)) return false;
        if (sig.ParameterTypes.Length > 2) return false;
        if (sig.ParameterTypes.Length == 1 && sig.ParameterTypes[0].Display != "string") return false;
        if (sig.ParameterTypes.Length == 2 && (sig.ParameterTypes[0].Display != "string" || sig.ParameterTypes[1].Display != "System.Exception")) return false;

        int? msgSlot = null;
        int? innerSlot = null;
        if (sig.ParameterTypes.Length == 2)
        {
            if (!ctx.TryPop(insn, out var s2, out _) || !ctx.TryPop(insn, out var s1, out _)) return true;
            msgSlot = s1;
            innerSlot = s2;
        }
        else if (sig.ParameterTypes.Length == 1)
        {
            if (!ctx.TryPop(insn, out var s1, out _)) return true;
            msgSlot = s1;
        }
        ctx.Ops.Add(new IrNewException(ctx.Push(StackType.Object), typeFullName, msgSlot, innerSlot));
        ok = true;
        return true;
    }

    private static bool LowerNewArr(ref LowerContext ctx, IlInstruction insn)
    {
        var elemType = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
        if (!ctx.TryPop(insn, out var lenSlot, out _)) return false;

        var elemTag = TypePlan.RuntimeTypeTag(elemType);
        string? typedCtor = elemTag switch
        {
            "System.SByte" => "Int8Array",
            "System.Byte" => "Uint8Array",
            "System.Int16" => "Int16Array",
            "System.UInt16" or "System.Char" => "Uint16Array",
            "System.Int32" => "Int32Array",
            "System.UInt32" => "Uint32Array",
            "System.Int64" or "System.IntPtr" => "BigInt64Array",
            "System.UInt64" or "System.UIntPtr" => "BigUint64Array",
            "System.Single" => "Float32Array",
            "System.Double" => "Float64Array",
            _ => null,
        };
        var isStruct = typedCtor is null && TypePlan.IsStructType(ctx.Set, elemType, ctx.Formatter);
        string? structTypeJs = null;
        if (isStruct)
        {
            if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, elemType, out var sAsm, out var sDef))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} newarr 未解析值类型：{elemType.Display}。");
            structTypeJs = TypePlan.InternalTypeJsName(sAsm, sDef, elemType.Args);
        }

        var arrTypeInfo = new TypeInfo(elemType.Display + "[]", TypeSource.Other, null, null, [elemType]);
        ctx.Ops.Add(new IrNewArray(ctx.Push(StackType.Object, exactType: arrTypeInfo), lenSlot, typedCtor, elemTag, structTypeJs));
        return true;
    }

    private static bool LowerInitObj(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
        if (ctx.Stack.Count == 0) return ctx.TryPop(insn, out _, out _);
        var targetSlot = ctx.Stack.Count - 1;
        var targetState = ctx.Stack[targetSlot];
        if (TypePlan.IsPrimitiveValueType(typeInfo))
        {
            object zero = MarshallingTable.For(typeInfo).Kind switch
            {
                ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt => 0L,
                ValueKind.Boolean => false,
                _ => 0,
            };
            var tmpSlot = ctx.Push(StackTypeOf(typeInfo));
            ctx.Ops.Add(new IrLoadConst(tmpSlot, StackTypeOf(typeInfo), zero));
            ctx.Ops.Add(new IrStoreIndirect(targetSlot, tmpSlot, NeedsClone: false, MarshallingTable.For(typeInfo)));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            return true;
        }
        if (BindingTable.IsAsyncRuntimeType(typeInfo.Display) || BindingTable.IsDecimalRuntimeType(typeInfo.Display) || BindingTable.IsSpanRuntimeType(typeInfo.Display) || BindingTable.IsRangeRuntimeType(typeInfo.Display))
        {
            var tmpSlot = ctx.Push(StackType.Object);
            if (typeInfo.Display.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal) &&
                typeInfo.Args is [{ Display: "bool" or "System.Boolean" }])
            {
                ctx.Ops.Add(new IrLoadConst(tmpSlot, StackType.Int32, false));
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_taskFromResult", [tmpSlot]));
            }
            else if (typeInfo.Display.StartsWith("System.Threading.Tasks.ValueTask", StringComparison.Ordinal))
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_taskCompleted", []));
            else if (typeInfo.Display.StartsWith("System.Runtime.CompilerServices.InlineArray", StringComparison.Ordinal))
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_inlineArrNew", []));
            else if (IsSpanType(typeInfo.Display))
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_spanEmpty", []));
            else if (typeInfo.Display == "System.Index")
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_indexDefault", []));
            else if (typeInfo.Display == "System.Range")
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_rangeDefault", []));
            else if (BindingTable.IsDecimalRuntimeType(typeInfo.Display))
            {
                var valueSlot = ctx.Push(StackType.Int64);
                var scaleSlot = ctx.Push(StackType.Int32);
                ctx.Ops.Add(new IrLoadConst(valueSlot, StackType.Int64, 0L));
                ctx.Ops.Add(new IrLoadConst(scaleSlot, StackType.Int32, 0));
                ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
                ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
                ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, "__sjs_decMake", [valueSlot, scaleSlot]));
            }
            else
                ctx.Ops.Add(new IrLoadConst(tmpSlot, StackType.Object, null));
            ctx.Ops.Add(new IrStoreIndirect(targetSlot, tmpSlot, NeedsClone: false, MarshallingTable.For(typeInfo)));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            return true;
        }
        ctx.Stack.RemoveAt(targetSlot);
        if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out var asm, out var def))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} initobj 未解析类型：{typeInfo.Display}。");
        ctx.Ops.Add(new IrInitObj(targetSlot, TypePlan.InternalTypeJsName(asm, def, typeInfo.Args), !targetState.IsDirectRef));
        return true;
    }

    private static bool LowerCall(ref LowerContext ctx, IlInstruction insn, bool isVirtual)
    {
        if (!TryResolveMethod(ref ctx, insn.Operand.Token, insn.Offset, out var targetAsm, out var targetHandle, out var methodName, out var sig, out var declaringType, out var targetInst, out var fullSig))
        {
            // Check binding table and M3/M4 runtime intrinsics for unresolved external MemberRefs / MethodSpecs.
            var rawHandle = ctx.OwnerAssembly.Metadata.EntityHandleOrNull(insn.Operand.Token);
            ImmutableArray<TypeInfo> methodArgs = ImmutableArray<TypeInfo>.Empty;
            if (rawHandle is { Kind: HandleKind.MethodSpecification } msh)
            {
                var spec = ctx.OwnerAssembly.Metadata.GetMethodSpecification((MethodSpecificationHandle)msh);
                methodArgs = spec.DecodeSignature(ctx.Formatter, ctx.Inst);
                rawHandle = spec.Method;
            }
            if (rawHandle is { Kind: HandleKind.MemberReference } mh)
            {
                var mr = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)mh);
                var mName = ctx.OwnerAssembly.Metadata.GetString(mr.Name);
                var pType = TokenResolver.TypeOf(ctx.OwnerAssembly, mr.Parent, ctx.Formatter, ctx.Inst);
                var sigCtx = new Instantiation(pType.Args, methodArgs);
                var mSig = mr.DecodeMethodSignature(ctx.Formatter, sigCtx);
                var mFull = Naming.MethodSignatureText(mSig, pType.Display + "::" + mName);
                if (ctx.Bindings.TryGet(mFull, out var extBinding))
                    return LowerBindingCall(ref ctx, insn, extBinding, mFull, mSig.ParameterTypes.Length + (mSig.Header.IsInstance ? 1 : 0), mSig.ReturnType, isConstructor: false);
                if (mFull == "instance string System.Object::ToString()" &&
                    ctx.Stack.Count > 0 &&
                    ctx.Stack[^1].ExactType?.Display is { } extRecvType &&
                    ctx.Bindings.TryGet($"instance string {extRecvType}::ToString()", out var extToStrBinding))
                {
                    if (!ctx.TryPop(insn, out var recvSlot, out _)) return false;
                    ctx.Ops.Add(new IrCall(ctx.Push(StackType.Object, exactType: mSig.ReturnType), StackType.Object, new IrBoundCallTarget(extToStrBinding), [recvSlot]));
                    return true;
                }
                if (mFull == "instance void System.Object::.ctor()")
                    return ctx.TryPop(insn, out _, out _);
                if (TryLowerDelegateRuntimeCall(ref ctx, insn, pType, mName, mSig, out var delOk))
                    return delOk;
                if (TryLowerAsyncRuntimeCall(ref ctx, insn, pType.Display, mName, mSig, out var asyncOk))
                    return asyncOk;
                if (TryLowerDecimalCall(ref ctx, insn, pType.Display, mName, mSig, out var decOk))
                    return decOk;
                if (TryLowerSpanOrInlineArrayCall(ref ctx, insn, pType.Display, mName, mSig, out var spanOk))
                    return spanOk;
                if (TryLowerRangeCall(ref ctx, insn, pType.Display, mName, mSig, out var rangeOk))
                    return rangeOk;
                if (mSig.Header.IsInstance && mSig.ParameterTypes.Length == 0 && BindingTable.IsStandardExceptionType(pType.Display))
                {
                    if (mName == "get_Message" && mSig.ReturnType.Display == "string")
                    {
                        if (!ctx.TryPop(insn, out var exSlot, out _)) return false;
                        ctx.Ops.Add(new IrGetExceptionMessage(ctx.Push(StackType.Object), exSlot));
                        return true;
                    }
                    if (mName == "get_InnerException" && mSig.ReturnType.Display == "System.Exception")
                    {
                        if (!ctx.TryPop(insn, out var exSlot, out _)) return false;
                        ctx.Ops.Add(new IrGetExceptionInner(ctx.Push(StackType.Object), exSlot));
                        return true;
                    }
                }
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的 API：{mFull}。");
            }
            return false;
        }

        if (BindingScanner.TryReadInlineAttribute(targetAsm, targetHandle, ctx.Formatter, out var inlineTemplate))
        {
            if (targetAsm.Metadata.GetMethodDefinition(targetHandle).RelativeVirtualAddress != 0)
                return ctx.Error(DiagnosticIds.InvalidInlineTemplate, $"{fullSig} 的 [ESInline] 只能标在 extern 成员上。");
            var iArgCount = sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0);
            var iArgs = new int[iArgCount];
            for (var i = iArgs.Length - 1; i >= 0; i--)
                if (!ctx.TryPop(insn, out iArgs[i], out _)) return false;
            return LowerInline(ref ctx, insn, fullSig, inlineTemplate, iArgs, sig.ReturnType, isConstructor: false);
        }

        if (ctx.Bindings.TryGet(fullSig, out var bound) &&
            (bound.SelfHosted is not { } selfSh || !ReferenceEquals(selfSh.Assembly, targetAsm) || selfSh.Handle != targetHandle))
            return LowerBindingCall(ref ctx, insn, bound, fullSig, sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0), sig.ReturnType, isConstructor: false);
        if (fullSig == "instance string System.Object::ToString()" &&
            ctx.Stack.Count > 0 &&
            ctx.Stack[^1].ExactType?.Display is { } resolvedRecvType &&
            ctx.Bindings.TryGet($"instance string {resolvedRecvType}::ToString()", out var resolvedToStrBinding))
        {
            if (!ctx.TryPop(insn, out var recvSlot, out _)) return false;
            ctx.Ops.Add(new IrCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, new IrBoundCallTarget(resolvedToStrBinding), [recvSlot]));
            return true;
        }

        var declInfo = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
        if (TryLowerDelegateRuntimeCall(ref ctx, insn, declInfo, methodName, sig, out var delResolvedOk))
            return delResolvedOk;
        if (TryLowerAsyncRuntimeCall(ref ctx, insn, declInfo.Display, methodName, sig, out var asyncResolvedOk))
            return asyncResolvedOk;
        if (TryLowerDecimalCall(ref ctx, insn, declInfo.Display, methodName, sig, out var decResolvedOk))
            return decResolvedOk;
        if (TryLowerSpanOrInlineArrayCall(ref ctx, insn, declInfo.Display, methodName, sig, out var spanResolvedOk))
            return spanResolvedOk;
        if (TryLowerRangeCall(ref ctx, insn, declInfo.Display, methodName, sig, out var rangeResolvedOk))
            return rangeResolvedOk;

        var isInstanceCall = sig.Header.IsInstance;
        var totalArgs = sig.ParameterTypes.Length + (isInstanceCall ? 1 : 0);
        var argSlots = new int[totalArgs];
        var argStates = new SlotState[totalArgs];
        for (var i = totalArgs - 1; i >= 0; i--)
        {
            if (!ctx.TryPop(insn, out argSlots[i], out argStates[i])) return false;
        }

        IrCallTarget target;
        if (!isInstanceCall)
        {
            if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(targetAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
            {
                var isCross = ctx.OwnerModule is null || targetModule != ctx.OwnerModule;
                var jsName = TypePlan.ModuleMethodName(targetModule, targetHandle, methodName, targetInst.MethodArgs, ctx.Formatter);
                target = new IrModuleCallTarget(targetAsm, targetHandle, jsName, isCross ? targetModule.OutputPath : null, isCross, MarshallingTable.For(sig.ReturnType), [.. sig.ParameterTypes.Select(MarshallingTable.For)]);
            }
            else if (!TypePlan.IsFrameworkAssembly(targetAsm.Name))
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
            var declIsVt = TypePlan.IsStructType(ctx.Set, declInfo, ctx.Formatter);
            var recvState = argStates[0];
            var recvIsByRefCell = recvState.Type == StackType.ManagedRef && !recvState.IsDirectRef;
            var declTypeJs = TypePlan.InternalTypeJsName(targetAsm, declaringType, targetInst.TypeArgs);
            var mangled = TypePlan.MangledMethodName(methodName, sig, targetInst.MethodArgs);
            var constrainedNeedsBox = false;
            string? constrainedTag = null;
            var effectiveVirtual = isVirtual;

            if (ctx.ConstrainedType is { } ct)
            {
                var ctIsVt = TypePlan.IsValueType(ctx.Set, ct, ctx.Formatter);
                if (ctIsVt && TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, ct, out var ctAsm, out var ctDef))
                {
                    var sigText = Naming.MethodSignatureText(sig, methodName);
                    var direct = ctAsm.FindMethod(ctDef, methodName, sigText, ctx.Inst, ctx.Formatter);
                    if (direct is { } dm)
                    {
                        targetAsm = ctAsm;
                        declaringType = ctDef;
                        targetHandle = dm;
                        declTypeJs = TypePlan.InternalTypeJsName(ctAsm, ctDef, ct.Args);
                        declIsVt = true;
                        effectiveVirtual = false;
                    }
                    else
                    {
                        constrainedNeedsBox = true;
                        constrainedTag = TypePlan.RuntimeTypeTag(ct);
                    }
                }
            }

            if (fullSig == "instance void System.Object::.ctor()")
                return true;

            if (sig.ParameterTypes.Length == 0 && BindingTable.IsStandardExceptionType(targetAsm.TypeName(declaringType)))
            {
                if (methodName == "get_Message" && sig.ReturnType.Display == "string")
                {
                    ctx.Ops.Add(new IrGetExceptionMessage(ctx.Push(StackType.Object), argSlots[0]));
                    return true;
                }
                if (methodName == "get_InnerException" && sig.ReturnType.Display == "System.Exception")
                {
                    ctx.Ops.Add(new IrGetExceptionInner(ctx.Push(StackType.Object), argSlots[0]));
                    return true;
                }
            }

            if (TypePlan.IsFrameworkAssembly(targetAsm.Name) && !constrainedNeedsBox)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了未映射的框架实例方法：{fullSig}。");

            target = new IrInstanceCallTarget(
                targetAsm, targetHandle, declTypeJs, mangled,
                effectiveVirtual, declIsVt || recvState.IsStruct, recvIsByRefCell,
                constrainedNeedsBox, constrainedTag, methodName == ".ctor", ctx.Scope.NeedsTypeImports);
        }

        if (sig.ReturnType.Display == "void")
        {
            ctx.Ops.Add(new IrCall(null, null, target, [.. argSlots]));
            return true;
        }
        var retIsStruct = TypePlan.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
        var retSt = retIsStruct ? StackType.ValueType : StackTypeOf(sig.ReturnType);
        ctx.Ops.Add(new IrCall(ctx.Push(retSt, sig.ReturnType.Display == "float32", retIsStruct, exactType: sig.ReturnType), retSt, target, [.. argSlots], CloneReturn: retIsStruct));
        return true;
    }

    private static bool LowerBindingCall(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string fullSig, int argCount, TypeInfo returnType, bool isConstructor)
    {
        if (binding.Status == BindingStatus.Refused || binding.Kind == BindingKind.Discard)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了被明确拒绝的 API：{fullSig}（{binding.FidelityNote}）。");

        var args = new int[argCount];
        for (var i = args.Length - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out args[i], out _)) return false;

        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        var target = new IrBoundCallTarget(binding);

        if (!isConstructor && returnType.Display == "void")
        {
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
            return true;
        }
        var rt = isConstructor ? StackType.Object : StackTypeOf(returnType);
        ctx.Ops.Add(new IrCall(ctx.Push(rt, !isConstructor && returnType.Display == "float32", exactType: returnType), rt, target, [.. args]));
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
            var rt = isConstructor ? StackType.Object : StackTypeOf(returnType);
            ctx.Ops.Add(new IrCall(ctx.Push(rt, returnType.Display == "float32", exactType: returnType), rt, target, [.. args]));
        }
        return true;
    }

    private static bool TryLowerDelegateRuntimeCall(ref LowerContext ctx, IlInstruction insn, TypeInfo declaringType, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!sig.Header.IsInstance && declaringType.Display == "System.Delegate")
        {
            if (methodName == "Combine" && sig.ParameterTypes.Length == 2)
            {
                if (!ctx.TryPop(insn, out var b, out _) || !ctx.TryPop(insn, out var a, out _)) return true;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, "__sjs_delCombine", [a, b]));
                ok = true;
                return true;
            }
            if (methodName == "Remove" && sig.ParameterTypes.Length == 2)
            {
                if (!ctx.TryPop(insn, out var v, out _) || !ctx.TryPop(insn, out var s, out _)) return true;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, "__sjs_delRemove", [s, v]));
                ok = true;
                return true;
            }
        }
        if (sig.Header.IsInstance && methodName == "Invoke" && TypePlan.IsDelegateType(ctx.Set, ctx.OwnerAssembly, declaringType, ctx.Formatter))
        {
            var args = new int[sig.ParameterTypes.Length];
            for (var i = args.Length - 1; i >= 0; i--)
                if (!ctx.TryPop(insn, out args[i], out _)) return true;
            if (!ctx.TryPop(insn, out var delSlot, out _)) return true;
            if (sig.ReturnType.Display == "void")
            {
                ctx.Ops.Add(new IrInvokeDelegate(null, null, delSlot, [.. args]));
                ok = true;
                return true;
            }
            var retIsStruct = TypePlan.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
            var retSt = retIsStruct ? StackType.ValueType : StackTypeOf(sig.ReturnType);
            ctx.Ops.Add(new IrInvokeDelegate(ctx.Push(retSt, sig.ReturnType.Display == "float32", retIsStruct, exactType: sig.ReturnType), retSt, delSlot, [.. args], CloneReturn: retIsStruct));
            ok = true;
            return true;
        }
        return false;
    }

    private static bool TryLowerAsyncRuntimeCall(ref LowerContext ctx, IlInstruction insn, string typeDisplay, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!BindingTable.IsAsyncRuntimeType(typeDisplay)) return false;

        var totalArgs = sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0);
        string? helper = (methodName, sig.Header.IsInstance, sig.ParameterTypes.Length) switch
        {
            ("Create", false, 0) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncCreate",
            ("Start", true, 1) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncStart",
            ("get_Task", true, 0) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncGetTask",
            ("SetResult", true, 0 or 1) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncSetResult",
            ("SetException", true, 1) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncSetException",
            ("AwaitUnsafeOnCompleted" or "AwaitOnCompleted", true, 2) when IsAsyncBuilder(typeDisplay) => "__sjs_asyncAwait",
            ("get_CompletedTask", false, 0) when typeDisplay is "System.Threading.Tasks.Task" or "System.Threading.Tasks.ValueTask" => "__sjs_taskCompleted",
            ("FromResult", false, 1) when typeDisplay is "System.Threading.Tasks.Task" or "System.Threading.Tasks.ValueTask" => "__sjs_taskFromResult",
            ("Delay", false, 1) when typeDisplay == "System.Threading.Tasks.Task" && sig.ParameterTypes[0].Display == "int32" => "__sjs_taskDelay",
            ("WhenAll", false, 1) when typeDisplay == "System.Threading.Tasks.Task" && sig.ParameterTypes[0].Display.EndsWith("[]", StringComparison.Ordinal) => "__sjs_taskWhenAll",
            ("Yield", false, 0) when typeDisplay == "System.Threading.Tasks.Task" => "__sjs_yield",
            ("ConfigureAwait", true, 1) when typeDisplay.StartsWith("System.Threading.Tasks.Task", StringComparison.Ordinal) || typeDisplay.StartsWith("System.Threading.Tasks.ValueTask", StringComparison.Ordinal) => "__sjs_configureAwait",
            ("GetAwaiter", true, 0) when typeDisplay.StartsWith("System.Threading.Tasks.Task", StringComparison.Ordinal) || typeDisplay.StartsWith("System.Threading.Tasks.ValueTask", StringComparison.Ordinal) || typeDisplay.StartsWith("System.Runtime.CompilerServices.Configured", StringComparison.Ordinal) || typeDisplay == "System.Runtime.CompilerServices.YieldAwaitable" => "__sjs_getAwaiter",
            ("get_IsCompleted", true, 0) when IsAsyncAwaiter(typeDisplay) => "__sjs_awaiterIsCompleted",
            ("GetResult", true, 0) when IsAsyncAwaiter(typeDisplay) => "__sjs_awaiterGetResult",
            _ => null,
        };

        if (methodName == "SetStateMachine" && sig.Header.IsInstance && IsAsyncBuilder(typeDisplay))
        {
            for (var i = 0; i < totalArgs; i++)
                if (!ctx.TryPop(insn, out _, out _)) return true;
            ok = true;
            return true;
        }

        if (helper is null) return false;
        var slots = new int[totalArgs];
        for (var i = totalArgs - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out slots[i], out _)) return true;

        // Normalize the value before resolving the original Promise. Chaining .then()
        // at an export would change task identity and discard the awaiter's status.
        if (methodName is "SetResult" or "FromResult" && sig.ParameterTypes is [{ Display: "bool" or "System.Boolean" }])
            ctx.Ops.Add(new IrUnary(slots[^1], StackType.Int32, IrUnaryOp.ToBoolean, slots[^1]));

        if (sig.ReturnType.Display == "void")
        {
            ctx.Ops.Add(new IrRuntimeCall(null, null, helper, [.. slots]));
            ok = true;
            return true;
        }
        var retIsStruct = TypePlan.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
        var retSt = retIsStruct ? StackType.ValueType : StackTypeOf(sig.ReturnType);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(retSt, sig.ReturnType.Display == "float32", retIsStruct, exactType: sig.ReturnType), retSt, helper, [.. slots], CloneReturn: retIsStruct));
        ok = true;
        return true;
    }

    private static bool IsAsyncBuilder(string typeDisplay)
        => typeDisplay.StartsWith("System.Runtime.CompilerServices.AsyncTaskMethodBuilder", StringComparison.Ordinal) ||
           typeDisplay.StartsWith("System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder", StringComparison.Ordinal);

    private static bool IsAsyncAwaiter(string typeDisplay)
        => typeDisplay.StartsWith("System.Runtime.CompilerServices.TaskAwaiter", StringComparison.Ordinal) ||
           typeDisplay.StartsWith("System.Runtime.CompilerServices.ValueTaskAwaiter", StringComparison.Ordinal) ||
           typeDisplay.EndsWith("ConfiguredTaskAwaiter", StringComparison.Ordinal) ||
           typeDisplay.EndsWith("ConfiguredValueTaskAwaiter", StringComparison.Ordinal) ||
           typeDisplay.EndsWith("YieldAwaiter", StringComparison.Ordinal);

    private static bool IsSpanType(string fullTypeName)
    {
        var genericIdx = fullTypeName.IndexOf('<');
        var baseName = genericIdx >= 0 ? fullTypeName[..genericIdx] : fullTypeName;
        var tick = baseName.IndexOf('`');
        if (tick >= 0) baseName = baseName[..tick];
        return baseName is "System.Span" or "System.ReadOnlySpan";
    }

    private static bool TryLowerSpanCtor(ref LowerContext ctx, IlInstruction insn, TypeInfo pType, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (pType.Display is "System.String" or "string" &&
            sig.ParameterTypes.Length == 1 &&
            IsCharSpanType(sig.ParameterTypes[0]))
        {
            if (!ctx.TryPop(insn, out var spanSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_spanToString", [spanSlot]));
            ok = true;
            return true;
        }
        if (!IsSpanType(pType.Display)) return false;
        if (sig.ParameterTypes.Length == 0)
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_spanEmpty", []));
            ok = true;
            return true;
        }
        if (sig.ParameterTypes.Length == 1 && sig.ParameterTypes[0].Display.EndsWith("[]", StringComparison.Ordinal))
        {
            if (!ctx.TryPop(insn, out var arrSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_spanFromArray", [arrSlot]));
            ok = true;
            return true;
        }
        if (sig.ParameterTypes.Length == 3 &&
            sig.ParameterTypes[0].Display.EndsWith("[]", StringComparison.Ordinal) &&
            sig.ParameterTypes[1].Display == "int32" &&
            sig.ParameterTypes[2].Display == "int32")
        {
            if (!ctx.TryPop(insn, out var lenSlot, out _) || !ctx.TryPop(insn, out var startSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _))
                return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_spanFromSlice", [arrSlot, startSlot, lenSlot]));
            ok = true;
            return true;
        }
        return false;
    }

    private static bool IsCharSpanType(TypeInfo type)
        => IsSpanType(type.Display) && type.Args.Length == 1 && type.Args[0].Display is "char" or "System.Char";

    private static bool IsCharSpanType(string fullTypeName)
        => IsSpanType(fullTypeName) && (fullTypeName.EndsWith("<char>", StringComparison.Ordinal) || fullTypeName.EndsWith("<System.Char>", StringComparison.Ordinal));

    private static bool TryLowerRangeCtor(ref LowerContext ctx, IlInstruction insn, TypeInfo pType, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (pType.Display == "System.Index" &&
            sig.ParameterTypes.Length == 2 &&
            sig.ParameterTypes[0].Display == "int32" &&
            sig.ParameterTypes[1].Display == "bool")
        {
            if (!ctx.TryPop(insn, out var fromEndSlot, out _) || !ctx.TryPop(insn, out var valSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_indexNew", [valSlot, fromEndSlot]));
            ok = true;
            return true;
        }
        if (pType.Display == "System.Range" &&
            sig.ParameterTypes.Length == 2 &&
            sig.ParameterTypes[0].Display == "System.Index" &&
            sig.ParameterTypes[1].Display == "System.Index")
        {
            if (!ctx.TryPop(insn, out var endSlot, out _) || !ctx.TryPop(insn, out var startSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_rangeNew", [startSlot, endSlot]));
            ok = true;
            return true;
        }
        return false;
    }

    private static bool TryLowerRangeCall(ref LowerContext ctx, IlInstruction insn, string typeDisplay, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (typeDisplay == "System.Runtime.CompilerServices.RuntimeHelpers" &&
            !sig.Header.IsInstance &&
            methodName == "GetSubArray" &&
            sig.ParameterTypes.Length == 2 &&
            sig.ParameterTypes[1].Display == "System.Range")
        {
            if (!ctx.TryPop(insn, out var rangeSlot, out _) || !ctx.TryPop(insn, out var arrSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, "__sjs_getSubArray", [arrSlot, rangeSlot]));
            ok = true;
            return true;
        }

        if (!BindingTable.IsRangeRuntimeType(typeDisplay)) return false;

        if (sig.Header.IsInstance && methodName == ".ctor")
        {
            string? ctorHelper = (typeDisplay, sig.ParameterTypes.Length) switch
            {
                ("System.Index", 2) when sig.ParameterTypes[0].Display == "int32" && sig.ParameterTypes[1].Display == "bool" => "__sjs_indexNew",
                ("System.Range", 2) when sig.ParameterTypes[0].Display == "System.Index" && sig.ParameterTypes[1].Display == "System.Index" => "__sjs_rangeNew",
                _ => null,
            };
            if (ctorHelper is null) return false;
            var argSlots = new int[2];
            if (!ctx.TryPop(insn, out argSlots[1], out _) || !ctx.TryPop(insn, out argSlots[0], out _)) return true;
            if (ctx.Stack.Count == 0) return !ctx.TryPop(insn, out _, out _);
            var thisRefSlot = ctx.Stack.Count - 1;
            var tmpSlot = ctx.Push(StackType.Object);
            ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, ctorHelper, [.. argSlots]));
            ctx.Ops.Add(new IrStoreIndirect(thisRefSlot, tmpSlot, NeedsClone: false, new MarshalSpec(ValueKind.Object, "unknown")));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ok = true;
            return true;
        }

        var helper = (typeDisplay, methodName, sig.Header.IsInstance, sig.ParameterTypes.Length) switch
        {
            ("System.Index", "op_Implicit", false, 1) when sig.ParameterTypes[0].Display == "int32" => ("__sjs_indexFromStart", StackType.Object),
            ("System.Index", "get_Start", false, 0) => ("__sjs_indexDefault", StackType.Object),
            ("System.Index", "get_End", false, 0) => ("__sjs_indexEnd", StackType.Object),
            ("System.Index", "get_Value", true, 0) => ("__sjs_indexValue", StackType.Int32),
            ("System.Index", "get_IsFromEnd", true, 0) => ("__sjs_indexIsFromEnd", StackType.Int32),
            ("System.Index", "GetOffset", true, 1) when sig.ParameterTypes[0].Display == "int32" => ("__sjs_indexGetOffset", StackType.Int32),
            ("System.Range", "get_All", false, 0) => ("__sjs_rangeAll", StackType.Object),
            ("System.Range", "get_Start", true, 0) => ("__sjs_rangeStart", StackType.Object),
            ("System.Range", "get_End", true, 0) => ("__sjs_rangeEnd", StackType.Object),
            _ => ((string?)null, StackType.Object),
        };
        if (helper.Item1 is null) return false;

        var totalArgs = sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0);
        var slots = new int[totalArgs];
        for (var i = totalArgs - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out slots[i], out _)) return true;
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(helper.Item2, exactType: sig.ReturnType), helper.Item2, helper.Item1, [.. slots]));
        ok = true;
        return true;
    }

    private static bool TryLowerSpanOrInlineArrayCall(ref LowerContext ctx, IlInstruction insn, string typeDisplay, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (sig.Header.IsInstance && methodName == "ToString" && sig.ParameterTypes.Length == 0 &&
            (IsCharSpanType(typeDisplay) || (ctx.ConstrainedType is { } ct && IsCharSpanType(ct.Display))))
        {
            if (!ctx.TryPop(insn, out var spanSlot, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, "__sjs_spanToString", [spanSlot]));
            ok = true;
            return true;
        }
        if (typeDisplay == "System.MemoryExtensions" && !sig.Header.IsInstance && methodName == "AsSpan" &&
            sig.ParameterTypes.Length >= 1 && sig.ParameterTypes[0].Display == "string")
        {
            string? asSpanHelper = sig.ParameterTypes.Length switch
            {
                1 => "__sjs_strAsSpan",
                2 when sig.ParameterTypes[1].Display == "int32" => "__sjs_strAsSpan1",
                3 when sig.ParameterTypes[1].Display == "int32" && sig.ParameterTypes[2].Display == "int32" => "__sjs_strAsSpan2",
                _ => null,
            };
            if (asSpanHelper is not null)
            {
                var asSpanSlots = new int[sig.ParameterTypes.Length];
                for (var i = asSpanSlots.Length - 1; i >= 0; i--)
                    if (!ctx.TryPop(insn, out asSpanSlots[i], out _)) return true;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, asSpanHelper, [.. asSpanSlots]));
                ok = true;
                return true;
            }
        }
        if (!sig.Header.IsInstance && methodName is "InlineArrayElementRef" or "InlineArrayAsReadOnlySpan" && sig.ParameterTypes.Length == 2)
        {
            if (!ctx.TryPop(insn, out var secondSlot, out _) || !ctx.TryPop(insn, out var bufSlot, out _)) return true;
            if (methodName == "InlineArrayElementRef")
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.ManagedRef, exactType: sig.ReturnType), StackType.ManagedRef, "__sjs_inlineArrElemRef", [bufSlot, secondSlot]));
            else
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, "__sjs_inlineArrAsReadOnlySpan", [bufSlot, secondSlot]));
            ok = true;
            return true;
        }

        if (!IsSpanType(typeDisplay)) return false;

        if (sig.Header.IsInstance && methodName == ".ctor")
        {
            string? helper;
            if (sig.ParameterTypes.Length == 0)
                helper = "__sjs_spanEmpty";
            else if (sig.ParameterTypes.Length == 1 && sig.ParameterTypes[0].Display.EndsWith("[]", StringComparison.Ordinal))
                helper = "__sjs_spanFromArray";
            else if (sig.ParameterTypes.Length == 3 &&
                     sig.ParameterTypes[0].Display.EndsWith("[]", StringComparison.Ordinal) &&
                     sig.ParameterTypes[1].Display == "int32" &&
                     sig.ParameterTypes[2].Display == "int32")
                helper = "__sjs_spanFromSlice";
            else
                return false;

            var argSlots = new int[sig.ParameterTypes.Length];
            for (var i = argSlots.Length - 1; i >= 0; i--)
                if (!ctx.TryPop(insn, out argSlots[i], out _)) return true;
            if (ctx.Stack.Count == 0) return !ctx.TryPop(insn, out _, out _);
            var thisRefSlot = ctx.Stack.Count - 1;
            var tmpSlot = ctx.Push(StackType.Object);
            ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, helper, [.. argSlots]));
            ctx.Ops.Add(new IrStoreIndirect(thisRefSlot, tmpSlot, NeedsClone: false, new MarshalSpec(ValueKind.Object, "unknown")));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ok = true;
            return true;
        }

        if (!sig.Header.IsInstance && methodName == "op_Implicit" && sig.ParameterTypes.Length == 1)
        {
            var paramDisplay = sig.ParameterTypes[0].Display;
            if (paramDisplay.EndsWith("[]", StringComparison.Ordinal))
            {
                if (!ctx.TryPop(insn, out var arrSlot, out _)) return true;
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: sig.ReturnType), StackType.Object, "__sjs_spanFromArray", [arrSlot]));
                ok = true;
                return true;
            }
            if (paramDisplay.StartsWith("System.Span", StringComparison.Ordinal))
            {
                if (!ctx.TryPop(insn, out var srcSlot, out _)) return true;
                var dstSlot = ctx.Push(StackType.Object, exactType: sig.ReturnType);
                if (dstSlot != srcSlot)
                    ctx.Ops.Add(new IrCopy(dstSlot, StackType.Object, srcSlot));
                ok = true;
                return true;
            }
            return false;
        }

        var spanHelper = (methodName, sig.Header.IsInstance, sig.ParameterTypes.Length) switch
        {
            ("get_Length", true, 0) => ("__sjs_spanLen", StackType.Int32),
            ("get_IsEmpty", true, 0) => ("__sjs_spanIsEmpty", StackType.Int32),
            ("Slice", true, 1) when sig.ParameterTypes[0].Display == "int32" => ("__sjs_spanSlice1", StackType.Object),
            ("Slice", true, 2) when sig.ParameterTypes[0].Display == "int32" && sig.ParameterTypes[1].Display == "int32" => ("__sjs_spanSlice2", StackType.Object),
            ("get_Item", true, 1) when sig.ParameterTypes[0].Display == "int32" => ("__sjs_spanItemRef", StackType.ManagedRef),
            ("ToArray", true, 0) => ("__sjs_spanToArray", StackType.Object),
            _ => ((string?)null, StackType.Object),
        };
        if (spanHelper.Item1 is null) return false;

        var totalArgs = sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0);
        var slots = new int[totalArgs];
        for (var i = totalArgs - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out slots[i], out _)) return true;
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(spanHelper.Item2, exactType: sig.ReturnType), spanHelper.Item2, spanHelper.Item1, [.. slots]));
        ok = true;
        return true;
    }

    private static bool TryLowerValueTaskCtor(ref LowerContext ctx, IlInstruction insn, TypeInfo pType, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!pType.Display.StartsWith("System.Threading.Tasks.ValueTask", StringComparison.Ordinal)) return false;
        if (sig.ParameterTypes.Length == 0)
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_taskCompleted", []));
            ok = true;
            return true;
        }
        if (sig.ParameterTypes.Length == 1)
        {
            if (!ctx.TryPop(insn, out var argSlot, out _)) return true;
            if (sig.ParameterTypes[0].Display is "bool" or "System.Boolean")
                ctx.Ops.Add(new IrUnary(argSlot, StackType.Int32, IrUnaryOp.ToBoolean, argSlot));
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_valueTaskWrap", [argSlot]));
            ok = true;
            return true;
        }
        return false;
    }

    private static bool TryLowerDecimalCtor(ref LowerContext ctx, IlInstruction insn, TypeInfo pType, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!BindingTable.IsDecimalRuntimeType(pType.Display)) return false;
        if (sig.ParameterTypes.Length == 5)
        {
            var slots = new int[5];
            for (var i = 4; i >= 0; i--)
                if (!ctx.TryPop(insn, out slots[i], out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, "__sjs_decFromParts", [.. slots]));
            ok = true;
            return true;
        }
        if (sig.ParameterTypes.Length == 1)
        {
            var helper = sig.ParameterTypes[0].Display switch
            {
                "int32" or "int64" => "__sjs_decFromInt",
                "uint32" => "__sjs_decFromU32",
                "uint64" => "__sjs_decFromU64",
                _ => null,
            };
            if (helper is null) return false;
            if (!ctx.TryPop(insn, out var s, out _)) return true;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, helper, [s]));
            ok = true;
            return true;
        }
        return false;
    }

    private static bool TryLowerDecimalCall(ref LowerContext ctx, IlInstruction insn, string typeDisplay, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
        if (!BindingTable.IsDecimalRuntimeType(typeDisplay)) return false;

        // Roslyn emits `ldloca; ...; call Decimal::.ctor(...)` for decimal literals/inits.
        if (sig.Header.IsInstance && methodName == ".ctor")
        {
            string? ctorHelper = sig.ParameterTypes.Length switch
            {
                5 => "__sjs_decFromParts",
                1 => sig.ParameterTypes[0].Display switch
                {
                    "int32" or "int64" => "__sjs_decFromInt",
                    "uint32" => "__sjs_decFromU32",
                    "uint64" => "__sjs_decFromU64",
                    _ => null,
                },
                _ => null,
            };
            if (ctorHelper is null) return false;
            var argSlots = new int[sig.ParameterTypes.Length];
            for (var i = argSlots.Length - 1; i >= 0; i--)
                if (!ctx.TryPop(insn, out argSlots[i], out _)) return true;
            if (ctx.Stack.Count == 0) return !ctx.TryPop(insn, out _, out _);
            var thisRefSlot = ctx.Stack.Count - 1;
            var tmpSlot = ctx.Push(StackType.Object);
            ctx.Ops.Add(new IrRuntimeCall(tmpSlot, StackType.Object, ctorHelper, [.. argSlots]));
            ctx.Ops.Add(new IrStoreIndirect(thisRefSlot, tmpSlot, NeedsClone: false, new MarshalSpec(ValueKind.Object, "unknown")));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            ok = true;
            return true;
        }

        string? helper = (methodName, sig.Header.IsInstance, sig.ParameterTypes.Length) switch
        {
            ("op_Addition", false, 2) => "__sjs_decAdd",
            ("op_Subtraction", false, 2) => "__sjs_decSub",
            ("op_Multiply", false, 2) => "__sjs_decMul",
            ("op_Division", false, 2) => "__sjs_decDiv",
            ("op_UnaryNegation", false, 1) => "__sjs_decNeg",
            ("op_Equality", false, 2) => "__sjs_decEq",
            ("op_Inequality", false, 2) => "__sjs_decNe",
            ("op_LessThan", false, 2) => "__sjs_decLt",
            ("op_GreaterThan", false, 2) => "__sjs_decGt",
            ("op_LessThanOrEqual", false, 2) => "__sjs_decLe",
            ("op_GreaterThanOrEqual", false, 2) => "__sjs_decGe",
            ("op_Implicit", false, 1) when sig.ParameterTypes[0].Display is "int32" or "int64" => "__sjs_decFromInt",
            ("op_Implicit", false, 1) when sig.ParameterTypes[0].Display == "uint32" => "__sjs_decFromU32",
            ("op_Implicit", false, 1) when sig.ParameterTypes[0].Display == "uint64" => "__sjs_decFromU64",
            ("op_Explicit", false, 1) when sig.ReturnType.Display == "int32" => "__sjs_decToI32",
            ("op_Explicit", false, 1) when sig.ReturnType.Display == "int64" => "__sjs_decToI64",
            ("op_Explicit", false, 1) when sig.ReturnType.Display == "float64" => "__sjs_decToF64",
            ("ToString", true, 0) => "__sjs_decStr",
            _ => null,
        };
        if (helper is null) return false;
        var totalArgs = sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0);
        var slots = new int[totalArgs];
        for (var i = totalArgs - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out slots[i], out _)) return true;
        var retSt = StackTypeOf(sig.ReturnType);
        ctx.Ops.Add(new IrRuntimeCall(ctx.Push(retSt, sig.ReturnType.Display == "float32", exactType: sig.ReturnType), retSt, helper, [.. slots]));
        ok = true;
        return true;
    }

    private static bool TryResolveField(
        ref LowerContext ctx,
        int token,
        int offset,
        out LoadedAssembly fieldAssembly,
        out FieldDefinitionHandle fieldHandle,
        out string fieldName,
        out TypeInfo fieldType,
        out TypeDefinitionHandle declaringType,
        out ImmutableArray<TypeInfo> declaringTypeArgs)
    {
        fieldAssembly = null!;
        fieldHandle = default;
        fieldName = string.Empty;
        fieldType = TypeInfo.Void;
        declaringType = default;
        declaringTypeArgs = ImmutableArray<TypeInfo>.Empty;

        var handle = MetadataTokens.EntityHandle(token);
        switch (handle.Kind)
        {
            case HandleKind.FieldDefinition:
            {
                fieldAssembly = ctx.OwnerAssembly;
                fieldHandle = (FieldDefinitionHandle)handle;
                var def = ctx.OwnerAssembly.Metadata.GetFieldDefinition(fieldHandle);
                fieldName = ctx.OwnerAssembly.Metadata.GetString(def.Name);
                fieldType = def.DecodeSignature(ctx.Formatter, ctx.Inst);
                declaringType = def.GetDeclaringType();
                var count = ctx.OwnerAssembly.Metadata.GetTypeDefinition(declaringType).GetGenericParameters().Count;
                if (count > 0 && !ctx.Inst.TypeArgs.IsDefaultOrEmpty && ctx.Inst.TypeArgs.Length >= count)
                    declaringTypeArgs = ctx.Inst.TypeArgs.Length == count ? ctx.Inst.TypeArgs : [.. ctx.Inst.TypeArgs.Take(count)];
                return true;
            }
            case HandleKind.MemberReference:
            {
                var reference = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)handle);
                var name = ctx.OwnerAssembly.Metadata.GetString(reference.Name);
                var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, reference.Parent, ctx.Formatter, ctx.Inst);
                var declInst = new Instantiation(parent.Args, ctx.Inst.MethodArgs);
                var typeInfo = reference.DecodeFieldSignature(ctx.Formatter, declInst);
                if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, parent, out fieldAssembly, out declaringType))
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{offset:X4} 引用了未解析字段 {parent.Display}::{name}。");
                if (fieldAssembly.FindField(declaringType, name, typeInfo.Display, ctx.Formatter, declInst) is not { } match)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{offset:X4} 未找到字段 {parent.Display}::{name} : {typeInfo.Display}。");
                fieldHandle = match;
                fieldName = name;
                fieldType = typeInfo;
                declaringTypeArgs = parent.Args;
                return true;
            }
            default:
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{offset:X4} 使用了不支持的字段 token 0x{token:X8}。");
        }
    }

    private static bool TryResolveMethod(
        ref LowerContext ctx,
        int token,
        int offset,
        out LoadedAssembly targetAsm,
        out MethodDefinitionHandle targetHandle,
        out string methodName,
        out MethodSignature<TypeInfo> signature,
        out TypeDefinitionHandle declaringType,
        out Instantiation targetInst,
        out string fullSig)
        => TryResolveMethodHandle(ref ctx, MetadataTokens.EntityHandle(token), offset, methodArguments: null, out targetAsm, out targetHandle, out methodName, out signature, out declaringType, out targetInst, out fullSig);

    private static bool TryResolveMethodHandle(
        ref LowerContext ctx,
        EntityHandle handle,
        int offset,
        ImmutableArray<TypeInfo>? methodArguments,
        out LoadedAssembly targetAsm,
        out MethodDefinitionHandle targetHandle,
        out string methodName,
        out MethodSignature<TypeInfo> signature,
        out TypeDefinitionHandle declaringType,
        out Instantiation targetInst,
        out string fullSig)
    {
        targetAsm = null!;
        targetHandle = default;
        methodName = string.Empty;
        signature = default;
        declaringType = default;
        targetInst = Instantiation.Empty;
        fullSig = string.Empty;

        switch (handle.Kind)
        {
            case HandleKind.MethodDefinition:
            {
                targetAsm = ctx.OwnerAssembly;
                targetHandle = (MethodDefinitionHandle)handle;
                var def = targetAsm.Metadata.GetMethodDefinition(targetHandle);
                methodName = targetAsm.Metadata.GetString(def.Name);
                declaringType = def.GetDeclaringType();
                var typeCount = targetAsm.Metadata.GetTypeDefinition(declaringType).GetGenericParameters().Count;
                var enclosingArgs = typeCount > 0 && !ctx.Inst.TypeArgs.IsDefaultOrEmpty && ctx.Inst.TypeArgs.Length >= typeCount
                    ? (ctx.Inst.TypeArgs.Length == typeCount ? ctx.Inst.TypeArgs : [.. ctx.Inst.TypeArgs.Take(typeCount)])
                    : ImmutableArray<TypeInfo>.Empty;
                targetInst = new Instantiation(enclosingArgs, methodArguments ?? ImmutableArray<TypeInfo>.Empty);
                signature = def.DecodeSignature(ctx.Formatter, targetInst);
                fullSig = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(targetAsm.TypeName(declaringType), enclosingArgs) + "::" + methodName);
                return true;
            }
            case HandleKind.MethodSpecification:
            {
                var spec = ctx.OwnerAssembly.Metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
                var mArgs = spec.DecodeSignature(ctx.Formatter, ctx.Inst);
                return TryResolveMethodHandle(ref ctx, spec.Method, offset, mArgs, out targetAsm, out targetHandle, out methodName, out signature, out declaringType, out targetInst, out fullSig);
            }
            case HandleKind.MemberReference:
            {
                var reference = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)handle);
                methodName = ctx.OwnerAssembly.Metadata.GetString(reference.Name);
                var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, reference.Parent, ctx.Formatter, ctx.Inst);
                var sigCtx = new Instantiation(parent.Args, methodArguments ?? ImmutableArray<TypeInfo>.Empty);
                signature = reference.DecodeMethodSignature(ctx.Formatter, sigCtx);
                targetInst = sigCtx;
                fullSig = Naming.MethodSignatureText(signature, parent.Display + "::" + methodName);
                if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, parent, out targetAsm, out declaringType))
                    return false;
                var resolvedSig = Naming.MethodSignatureText(signature, Naming.TypeWithArgs(targetAsm.TypeName(declaringType), parent.Args) + "::" + methodName);
                fullSig = resolvedSig;
                if (targetAsm.FindMethod(declaringType, methodName, Naming.MethodSignatureText(signature, methodName), sigCtx, ctx.Formatter) is not { } match)
                    return false;
                targetHandle = match;
                return true;
            }
            default:
                ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{offset:X4} 使用了不支持的调用 token 0x{MetadataTokens.GetToken(handle):X8}。");
                return false;
        }
    }

    private static EntityHandle? EntityHandleOrNull(this MetadataReader _, int token)
        => (token & 0xFF000000) == 0x70000000 ? null : MetadataTokens.EntityHandle(token);

    private static IrBinaryOp ParseBinaryOp(string m) => m switch
    {
        "add" => IrBinaryOp.Add, "sub" => IrBinaryOp.Sub, "mul" => IrBinaryOp.Mul,
        "div" => IrBinaryOp.Div, "div.un" => IrBinaryOp.DivUn, "rem" => IrBinaryOp.Rem, "rem.un" => IrBinaryOp.RemUn,
        "add.ovf" => IrBinaryOp.AddOvf, "add.ovf.un" => IrBinaryOp.AddOvfUn,
        "sub.ovf" => IrBinaryOp.SubOvf, "sub.ovf.un" => IrBinaryOp.SubOvfUn,
        "mul.ovf" => IrBinaryOp.MulOvf, "mul.ovf.un" => IrBinaryOp.MulOvfUn,
        "and" => IrBinaryOp.And, "or" => IrBinaryOp.Or, "xor" => IrBinaryOp.Xor,
        "shl" => IrBinaryOp.Shl, "shr" => IrBinaryOp.Shr, "shr.un" => IrBinaryOp.ShrUn,
        "ceq" => IrBinaryOp.Ceq, "cgt" => IrBinaryOp.Cgt, "cgt.un" => IrBinaryOp.CgtUn,
        "clt" => IrBinaryOp.Clt, _ => IrBinaryOp.CltUn,
    };

    private static IrCmpKind ParseCmpKind(string m) => m switch
    {
        "beq" or "beq.s" => IrCmpKind.Eq,
        "bne.un" or "bne.un.s" => IrCmpKind.NeUn,
        "bge" or "bge.s" => IrCmpKind.Ge,
        "bge.un" or "bge.un.s" => IrCmpKind.GeUn,
        "bgt" or "bgt.s" => IrCmpKind.Gt,
        "bgt.un" or "bgt.un.s" => IrCmpKind.GtUn,
        "ble" or "ble.s" => IrCmpKind.Le,
        "ble.un" or "ble.un.s" => IrCmpKind.LeUn,
        "blt" or "blt.s" => IrCmpKind.Lt,
        _ => IrCmpKind.LtUn,
    };

    private static string[] ReadParameterNames(MetadataReader metadata, MethodDefinition method, ModuleRecord? module)
    {
        var list = new List<(int Sequence, string Name)>();
        foreach (var handle in method.GetParameters())
        {
            var p = metadata.GetParameter(handle);
            if (p.SequenceNumber > 0)
            {
                var raw = metadata.GetString(p.Name);
                list.Add((p.SequenceNumber, module?.NameOf(handle, raw) ?? raw));
            }
        }
        if (list.Count == 0) return [];
        var max = list.Max(static p => p.Sequence);
        var names = new string[max];
        foreach (var (seq, name) in list) names[seq - 1] = name;
        return names;
    }
}
