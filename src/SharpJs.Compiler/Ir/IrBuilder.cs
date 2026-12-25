using FieldAttributes = System.Reflection.FieldAttributes;
using System.Collections.Immutable;
using System.Globalization;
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
public static partial class IrBuilder
{
    public static StackType StackTypeOf(TypeInfo type)
    {
        if (type.Source is TypeSource.GenericMethodParameter or TypeSource.GenericParameter)
            return StackType.Object;
        if (type.Display.EndsWith('&')) return StackType.ManagedRef;
        if (type.Display.EndsWith('*')) return StackType.NativeInt;
        return TypeNameFormatter.SignatureName(type.Display) switch
        {
            "bool" or "char" or "int8" or "uint8" or "int16" or "uint16" or "int32" or "uint32" => StackType.Int32,
            "int64" or "uint64" => StackType.Int64,
            "native int" or "native uint" => StackType.NativeInt,
            "float32" or "float64" => StackType.Float64,
            "typedref" => StackType.ValueType,
            _ => StackType.Object,
        };
    }

    private static StackType StorageStack(AssemblySet set, TypeNameFormatter formatter, TypeInfo type)
        => StackTypeOf(TypePlan.EnumStorage(set, type, formatter) ?? type);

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
        // A self-hosted binding has no user module owner, but still needs imports from types.mjs.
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
            body = ownerAssembly.ReadBody(handle);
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
            var st = isStruct ? StackType.ValueType : StorageStack(set, formatter, pType);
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
                    var scalarClone = false;
                    if (isStruct && TypePlan.TryResolve(set, ownerAssembly, lt, out var sAsm, out var sDef) &&
                        !TypePlan.IsFrameworkAssembly(sAsm.Name))
                    {
                        initType = TypePlan.InternalTypeJsName(sAsm, sDef, lt.Args);
                        var definition = sAsm.Metadata.GetTypeDefinition(sDef);
                        scalarClone = lt.Args.IsDefaultOrEmpty && definition.GetFields().All(field =>
                        {
                            var member = sAsm.Metadata.GetFieldDefinition(field);
                            return (member.Attributes & FieldAttributes.Static) != 0 ||
                                TypePlan.IsPrimitiveValueType(member.DecodeSignature(formatter, Instantiation.Empty));
                        });
                    }
                    var st = isStruct ? StackType.ValueType : StorageStack(set, formatter, lt);
                    locals.Add(new IrLocal(i, lt, st, MarshallingTable.For(lt), isStruct, isByRef, isF32, initType) { HasScalarClone = scalarClone });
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
            List<SourcePosition?>? origins = points is null ? null : [];
            SourcePosition? terminatorOrigin = null;
            var offsets = new int[endExclusive - startIndex + 1];
            int? terminatorOffset = null;
            if (exceptionEntryBlocks.Contains(blockId))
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

                maxStackSlots = ctx.MaxStackSlots;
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
                if (blockId + 1 >= orderedLeaders.Length)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 基本块 B{blockId} 未以控制流指令结束。"));
                    return null;
                }
                terminator = new IrJump(blockId + 1);
            }

            irBlocks[blockId] = new IrBlock(blockId, startOffset, ops.ToImmutable(), terminator)
            {
                EntryStack = exceptionEntryBlocks.Contains(blockId) ? [] : [.. entryStacks[blockId]!.Select(s => s.Type)],
                ExitDepth = terminator is IrReturn ? 0 : stack.Count,
                InstructionOffsets = offsets,
                TerminatorOffset = terminatorOffset,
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

    internal static IEnumerable<int> SuccessorsOf(IrTerminator terminator) => terminator switch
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
        if (IsMemoryInstruction(m)) return TryLowerMemoryInstruction(ref ctx, insn, out _);

        switch (m)
        {
            case "ldtoken":
                return LoadToken(ref ctx, insn);
            case "break":
                return true;
            case "ckfinite":
                if (!ctx.TryPop(insn, out var number, out var numeric)) return false;
                if (numeric.Type != StackType.Float64)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"ckfinite requires a floating point operand at IL_{insn.Offset:X4}.");
                ctx.Ops.Add(new IrRuntimeCall(ctx.Push(numeric), StackType.Float64, RuntimeOp.CheckFinite, [number]));
                return true;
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
                if (!ctx.TryPop(insn, out var refSlot, out var pointer)) return false;
                var (st, isF32) = m switch
                {
                    "ldind.i8" => (StackType.Int64, false),
                    "ldind.i" => (StackType.NativeInt, false),
                    "ldind.r4" => (StackType.Float64, true),
                    "ldind.r8" => (StackType.Float64, false),
                    "ldind.ref" => (StackType.Object, false),
                    _ => (StackType.Int32, false),
                };
                if (pointer.Type == StackType.NativeInt && m != "ldind.ref")
                    ctx.Ops.Add(new IrRuntimeCall(ctx.Push(st, isF32), st, RuntimeOp.MemoryLoad, [refSlot])
                        { ElementTag = IndirectType(m) });
                else ctx.Ops.Add(new IrLoadIndirect(ctx.Push(st, isF32), st, refSlot, NeedsClone: false));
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
                if (reference.Type == StackType.NativeInt && m != "stind.ref")
                    ctx.Ops.Add(new IrRuntimeCall(null, null, RuntimeOp.MemoryStore, [refSlot, valSlot])
                        { ElementTag = IndirectType(m) });
                else ctx.Ops.Add(new IrStoreIndirect(refSlot, valSlot, NeedsClone: false, marshal));
                return true;
            }

            case "ldobj":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var refSlot, out var refState)) return false;
                var isStruct = TypePlan.IsStructType(ctx.Set, typeInfo, ctx.Formatter);
                var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, typeInfo);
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
            case "stsfld":
            case "ldsflda":
            case "ldfld":
            case "stfld":
            case "ldflda":
                return LowerFieldAccess(ref ctx, insn);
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
                var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, typeInfo);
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
                ctx.Ops.Add(new IrArrayElemRef(ctx.Push(StackType.ManagedRef, exactType: typeInfo), arrSlot, idxSlot, isStruct)
                {
                    ExpectedElementType = TypePlan.IsValueType(ctx.Set, typeInfo, ctx.Formatter)
                        ? null : TypePlan.RuntimeTypeTag(typeInfo)
                });
                return true;
            }
            case "box":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out var input)) return false;
                var nullable = NullableTypeInfo.TryGetUnderlying(typeInfo, out var payload);
                var isVt = nullable || TypePlan.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
                ctx.Ops.Add(new IrBox(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(nullable ? payload : typeInfo), isVt)
                {
                    Nullable = nullable,
                    ReferenceIdentity = input.Type == StackType.Object && !isVt && !typeInfo.IsGenericParameter &&
                        !TypePlan.IsOpenGeneric(typeInfo.Args) && (typeInfo.Display is "string" or "object" ||
                        typeInfo.IsNamed && TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out _, out _))
                });
                return true;
            }
            case "unbox":
            case "unbox.any":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                var nullable = NullableTypeInfo.TryGetUnderlying(typeInfo, out var payload);
                var isVt = nullable || TypePlan.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
                var isStruct = !nullable && isVt && !TypePlan.IsPrimitiveValueType(typeInfo) &&
                    TypePlan.EnumStorage(ctx.Set, typeInfo, ctx.Formatter) == null;
                if (m == "unbox")
                {
                    if (!isVt || nullable)
                        return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法取得 {typeInfo.Display} 的装箱地址。");
                    ctx.Ops.Add(new IrUnboxAny(ctx.Push(StackType.ManagedRef, exactType: typeInfo),
                        StackType.ManagedRef, src, TypePlan.RuntimeTypeTag(typeInfo), true));
                    return true;
                }
                var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, typeInfo);
                ctx.Ops.Add(new IrUnboxAny(ctx.Push(st, typeInfo.Display == "float32", isStruct, exactType: typeInfo), st, src, TypePlan.RuntimeTypeTag(nullable ? payload : typeInfo), isVt) { Nullable = nullable });
                return true;
            }
            case "isinst":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                ctx.Ops.Add(new IrIsInst(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(NullableTypeInfo.TryGetUnderlying(typeInfo, out var payload) ? payload : typeInfo)));
                return true;
            }
            case "castclass":
            {
                var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
                if (!ctx.TryPop(insn, out var src, out _)) return false;
                ctx.Ops.Add(new IrCastClass(ctx.Push(StackType.Object, exactType: typeInfo), src, TypePlan.RuntimeTypeTag(NullableTypeInfo.TryGetUnderlying(typeInfo, out var payload) ? payload : typeInfo)));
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
                    ctx.Ops.Add(new IrRuntimeCall(exSlot, StackType.Object, RuntimeOp.NullCheck, [exSlot]));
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
        var clone = (p.IsValueType || TypePlan.IsInlineArray(ctx.Set, p.Type, ctx.Formatter)) &&
                    !(ctx.IsInstance && index == 0);
        ctx.Ops.Add(new IrLoadArg(ctx.Push(p.StackType, p.IsFloat32, p.IsValueType, isDirectRef: ctx.IsInstance && index == 0 && p.IsValueType, exactType: p.Type), p.StackType, index, p.Name, clone));
        return true;
    }

    private static bool LowerLoadLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        var l = ctx.Locals[index];
        var clone = l.IsValueType || TypePlan.IsInlineArray(ctx.Set, l.Type, ctx.Formatter);
        ctx.Ops.Add(new IrLoadLocal(ctx.Push(l.StackType, l.IsFloat32, l.IsValueType, exactType: l.Type), l.StackType, index, clone));
        return true;
    }

    private static bool LowerStoreLocal(ref LowerContext ctx, int index, IlInstruction insn)
    {
        if (index < 0 || index >= ctx.Locals.Length)
            return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 局部变量索引 {index} 越界。");
        if (!ctx.TryPop(insn, out var src, out _)) return false;
        var l = ctx.Locals[index];
        ctx.Ops.Add(new IrStoreLocal(index, src, l.StackType,
            l.IsValueType || TypePlan.IsInlineArray(ctx.Set, l.Type, ctx.Formatter)));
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
        ctx.Ops.Add(new IrMakeRef(ctx.Push(StackType.ManagedRef, exactType: l.Type), new IrLocalReferenceTarget(index), l.Marshal) { NeedsClone = l.IsValueType });
        return true;
    }

    private static bool IsDirectStructReceiverConsumer(IlInstruction? next)
        // A call can consume the address as its last byref argument. Delay
        // direct receiver selection until the resolved call is available.
        => next is not null && next.OpCode.Mnemonic is "ldfld" or "stfld" or "constrained.";

    private static bool LowerBinary(ref LowerContext ctx, IlInstruction insn, IrBinaryOp op)
    {
        if (!ctx.TryPop(insn, out var right, out var rState) || !ctx.TryPop(insn, out var left, out var lState)) return false;
        if ((lState.Type, rState.Type) is (StackType.NativeInt, StackType.Int32) or (StackType.Int32, StackType.NativeInt))
        {
            ctx.Ops.Add(new IrBinary(ctx.Push(StackType.NativeInt), StackType.NativeInt, op, left, right));
            return true;
        }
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
        if (targetType == StackType.NativeInt && sState.Type == StackType.ManagedRef)
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(targetType), targetType, RuntimeOp.MemoryPinnedReference, [src]));
        else ctx.Ops.Add(new IrConv(ctx.Push(targetType, isF32), targetType, kind, src, sState.Type));
        return true;
    }

    private static bool LowerFieldAccess(ref LowerContext ctx, IlInstruction insn)
    {
        if (LanguageFieldAccess(ref ctx, insn) is bool languageField) return languageField;
        if (BclField(ref ctx, insn) is bool bclField) return bclField;
        var op = insn.OpCode.Mnemonic;
        if (ctx.Bindings.TryResolve(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token),
            ctx.Inst, ctx.Formatter, op, out var binding, out var type))
        {
            var store = op is "stsfld" or "stfld";
            var result = store ? TypeInfo.Void : op is "ldsflda" or "ldflda" ? ctx.Formatter.GetByReferenceType(type) : type;
            return LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, store ? [type] : [], result,
                hasReceiver: op is "ldfld" or "stfld" or "ldflda");
        }
        return op switch
        {
            "ldsfld" => LowerLoadStaticField(ref ctx, insn),
            "stsfld" => LowerStoreStaticField(ref ctx, insn),
            "ldsflda" => LowerLoadStaticFieldAddr(ref ctx, insn),
            "ldfld" => LowerLoadField(ref ctx, insn),
            "stfld" => LowerStoreField(ref ctx, insn),
            "ldflda" => LowerLoadFieldAddr(ref ctx, insn),
            _ => throw new InvalidOperationException(op),
        };
    }

    private static bool LowerLoadStaticField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out var fieldAsm, out var fieldHandle, out var fieldName, out var fieldType, out var declaringType, out var declaringTypeArgs))
            return false;

        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, fieldType);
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
        int rva = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).GetRelativeVirtualAddress();
        if (rva != 0 && TypePlan.TryResolve(ctx.Set, fieldAsm, fieldType, out var layout, out var definition) &&
            layout.Metadata.GetTypeDefinition(definition).GetLayout().Size is > 0 and var length)
        {
            var bytes = fieldAsm.PE.GetSectionData(rva).GetContent(0, length);
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.NativeInt), StackType.NativeInt, RuntimeOp.MemoryRvaPointer, [])
                { ElementTag = System.Text.Encoding.Latin1.GetString(bytes.AsSpan()) });
            return true;
        }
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
            new IrMemberReferenceTarget(typeJs, sf)
            {
                InitializeOnAddress = TypePlan.HasPreciseInitializer(fieldAsm.Metadata, fieldAsm.Metadata.GetTypeDefinition(declaringType))
            },
            fieldMarshal, NeedsTypesImport: ctx.Scope.NeedsTypeImports, TypeJsName: typeJs) { NeedsClone = isStruct });
        return true;
    }

    private static bool LowerLoadField(ref LowerContext ctx, IlInstruction insn)
    {
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out _, out _, out var fieldName, out var fieldType, out _, out _))
            return false;
        if (!ctx.TryPop(insn, out var objSlot, out var objState)) return false;
        var isStruct = TypePlan.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, fieldType);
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

        if (TypePlan.IsFrameworkAssembly(targetAsm.Name) &&
            !(isVirtual && MethodDispatch.IsResourceSlot(targetAsm, declaringType, methodName, sig)))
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
        var mangled = MethodDispatch.SlotName(ctx.Set, targetAsm, targetHandle, methodName, sig, targetInst, ctx.Formatter);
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

    private static bool IsDelegateConstructor(MethodSignature<TypeInfo> signature) =>
        signature.Header.IsInstance && signature.ReturnType.Display == "void" &&
        signature.ParameterTypes is [{ Display: "object" }, { Display: "native int" or "System.IntPtr" }];

    private static bool LowerNewObj(ref LowerContext ctx, IlInstruction insn)
    {
        if (MemoryCall(ref ctx, insn, true) is bool memoryCtor) return memoryCtor;
        if (AsyncCall(ref ctx, insn, true) is bool asyncCtor) return asyncCtor;
        if (CollectionCall(ref ctx, insn, true) is bool collectionCtor) return collectionCtor;
        if (BclCall(ref ctx, insn, true) is bool bclCtor) return bclCtor;
        if (LanguageCall(ref ctx, insn, true) is bool languageCtor) return languageCtor;
        if (RectangularCall(ref ctx, insn, true) is bool rectangular) return rectangular;
        if (NullableCall(ref ctx, insn, create: true) is bool lowered) return lowered;
        if (!TryResolveMethod(ref ctx, insn.Operand.Token, insn.Offset, out var targetAsm, out var targetHandle, out _, out var sig, out var declaringType, out var targetInst, out var fullSig))
        {
            if (ctx.OwnerAssembly.Metadata.EntityHandleOrNull(insn.Operand.Token) is { Kind: HandleKind.MemberReference } mh)
            {
                var mr = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)mh);
                var mName = ctx.OwnerAssembly.Metadata.GetString(mr.Name);
                var pType = TokenResolver.TypeOf(ctx.OwnerAssembly, mr.Parent, ctx.Formatter, ctx.Inst);
                var mSig = mr.DecodeMethodSignature(ctx.Formatter, new Instantiation(pType.Args, []));
                var mFull = Naming.MethodSignatureText(mSig, pType.Display + "::" + mName);
                if (mName == ".ctor" && IsDelegateConstructor(mSig) &&
                    TypePlan.IsDelegateType(ctx.Set, ctx.OwnerAssembly, pType, ctx.Formatter))
                {
                    if (!ctx.TryPop(insn, out var fnSlot, out _) || !ctx.TryPop(insn, out var targetSlot, out _)) return false;
                    ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: pType), targetSlot, fnSlot, TypePlan.RuntimeTypeTag(pType)));
                    return true;
                }
                if (ctx.Bindings.TryGet(mFull, out var ctorBinding))
                    return LowerBindingCall(ref ctx, insn, ctorBinding, mFull, mSig.ParameterTypes, pType, isConstructor: true);
                if (mFull == "instance void System.Object::.ctor()" &&
                    pType.ReferenceAssemblyName is "System.Runtime" or "System.Private.CoreLib" or "mscorlib" or "netstandard")
                {
                    ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object, exactType: pType), StackType.Object, RuntimeOp.CreateObject, []));
                    return true;
                }
                // A value type's implicit parameterless constructor has no MethodDef.
                if (mName == ".ctor" && mSig.Header.IsInstance && mSig.ParameterTypes.IsEmpty &&
                    mSig.ReturnType.Display == "void" && WhiteList.Runtime.Defaults.ContainsKey(pType.DefinitionName))
                    return PushDefault(ref ctx, insn, pType);
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 构造了未映射的外部类型：{mFull}。");
            }
            return false;
        }

        if (fullSig == "instance void System.Object::.ctor()" && TypePlan.IsFrameworkAssembly(targetAsm.Name) &&
            !ctx.Bindings.TryGet(fullSig, out _))
        {
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, RuntimeOp.CreateObject, []));
            return true;
        }
        if (IsDelegateConstructor(sig) && TypePlan.IsDelegateDefinition(ctx.Set, targetAsm, declaringType, ctx.Formatter))
        {
            if (!ctx.TryPop(insn, out var fnSlot, out _) || !ctx.TryPop(insn, out var targetSlot, out _)) return false;
            var delType = new TypeInfo(Naming.TypeWithArgs(targetAsm.TypeName(declaringType), targetInst.TypeArgs),
                TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            ctx.Ops.Add(new IrNewDelegate(ctx.Push(StackType.Object, exactType: delType), targetSlot, fnSlot, TypePlan.RuntimeTypeTag(delType)));
            return true;
        }

        if (ctx.Bindings.TryGet(fullSig, out var resolvedCtorBinding))
        {
            var boundType = new TypeInfo(Naming.TypeWithArgs(targetAsm.TypeName(declaringType), targetInst.TypeArgs),
                TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
            return LowerBindingCall(ref ctx, insn, resolvedCtorBinding, fullSig, sig.ParameterTypes, boundType, isConstructor: true);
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

        if (ctx.Bindings.Hosts.TryGet(targetAsm, targetHandle, out var hostCtor) && hostCtor.Operation == HostOperation.Construct)
            return LowerHostCall(ref ctx, insn, hostCtor, sig.ParameterTypes.Length,
                new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs));

        if (TypePlan.IsFrameworkAssembly(targetAsm.Name) || ctx.Bindings.IsRuntimeInterceptedType(targetAsm.TypeName(declaringType)))
        {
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

    internal static string? TypedArrayConstructor(string elemTag) => elemTag switch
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
    private static bool LowerNewArr(ref LowerContext ctx, IlInstruction insn)
    {
        var elemType = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
        var arrTypeInfo = new TypeInfo(elemType.Display + "[]", TypeSource.Other, null, null, [elemType]);
        if (IsValueTuple(elemType))
        {
            // Keep the length live while constructing the default tuple.
            if (!PushDefault(ref ctx, insn, elemType) || !TryPopArgs(ref ctx, insn, 2, out var args)) return false;
            AddRuntime(ref ctx, RuntimeOp.TupleArray, args, StackType.Object, arrTypeInfo);
            return true;
        }
        if (!ctx.TryPop(insn, out var lenSlot, out _)) return false;
        var elemTag = TypePlan.RuntimeTypeTag(elemType);
        var typedCtor = TypedArrayConstructor(elemTag);
        var isStruct = typedCtor is null && TypePlan.IsStructType(ctx.Set, elemType, ctx.Formatter);
        string? structTypeJs = null;
        if (isStruct)
        {
            if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, elemType, out var sAsm, out var sDef))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} newarr 未解析值类型：{elemType.Display}。");
            structTypeJs = TypePlan.InternalTypeJsName(sAsm, sDef, elemType.Args);
        }

        ctx.Ops.Add(new IrNewArray(ctx.Push(StackType.Object, exactType: arrTypeInfo), lenSlot, typedCtor, elemTag, structTypeJs)
            {
                NullableElements = NullableTypeInfo.IsNullable(elemType),
                CovariantTags = typedCtor == null && !isStruct ? CovariantArrayTags(ref ctx, elemType) : []
            });
        return true;
    }

    private static bool LowerInitObj(ref LowerContext ctx, IlInstruction insn)
    {
        var typeInfo = TokenResolver.TypeOf(ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token), ctx.Formatter, ctx.Inst);
        if (ctx.Stack.Count == 0) return ctx.TryPop(insn, out _, out _);
        var targetSlot = ctx.Stack.Count - 1;
        var targetState = ctx.Stack[targetSlot];
        if (ctx.Bindings.TryGetDefaultValue(typeInfo.Display, out var factory))
            return LowerBoundInitialization(ref ctx, insn, factory, [], typeInfo);
        if (NullableTypeInfo.IsNullable(typeInfo) || TypePlan.IsPrimitiveValueType(typeInfo) || BindingTable.IsRuntimeProjection(typeInfo.Display) ||
            TypePlan.EnumStorage(ctx.Set, typeInfo, ctx.Formatter) != null || IsValueTuple(typeInfo) ||
            TypePlan.IsInlineArray(ctx.Set, typeInfo, ctx.Formatter))
        {
            if (!PushDefault(ref ctx, insn, typeInfo) || !ctx.TryPop(insn, out var value, out _)) return false;
            ctx.Ops.Add(new IrStoreIndirect(targetSlot, value, NeedsClone: false, MarshallingTable.For(typeInfo)));
            ctx.Stack.RemoveAt(ctx.Stack.Count - 1);
            return true;
        }
        ctx.Stack.RemoveAt(targetSlot);
        if (!TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out var asm, out var def))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} initobj 未解析类型：{typeInfo.Display}。");
        ctx.Ops.Add(new IrInitObj(targetSlot, TypePlan.InternalTypeJsName(asm, def, typeInfo.Args), !targetState.IsDirectRef));
        return true;
    }

    private static bool PushDefault(ref LowerContext ctx, IlInstruction insn, TypeInfo type)
    {
        if (ctx.Bindings.TryGetDefaultValue(type.Display, out var factory))
            return LowerBindingCall(ref ctx, insn, factory, factory.FullSignature, [], type, isConstructor: true);
        if (IsValueTuple(type))
        {
            var operands = new int[10];
            operands[0] = LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(type));
            operands[1] = LiteralArgument(ref ctx, type.Args.Length);
            int pad = LiteralArgument(ref ctx, null);
            for (int i = 0; i < 8; i++)
            {
                if (i >= type.Args.Length) operands[i + 2] = pad;
                else if (!PushDefault(ref ctx, insn, type.Args[i]) ||
                    !ctx.TryPop(insn, out operands[i + 2], out _)) return false;
                else if (i + 1 < type.Args.Length)
                {
                    // Preserve this value while the next default reuses its stack slot.
                    int temp = -1 - ctx.Ops.Count;
                    ctx.Ops.Add(new IrCopy(temp, StorageStack(ctx.Set, ctx.Formatter, type.Args[i]), operands[i + 2]));
                    operands[i + 2] = temp;
                }
            }
            AddRuntime(ref ctx, RuntimeOp.TupleCreate, operands, StackType.ValueType, type);
            return true;
        }
        if (TypePlan.EnumStorage(ctx.Set, type, ctx.Formatter) is { } underlying)
            return PushDefault(ref ctx, insn, underlying);
        if (WhiteList.Runtime.Defaults.TryGetValue(type.DefinitionName, out var runtime))
        {
            ImmutableArray<int> arguments = [];
            if (runtime.ArgumentIndex >= 0)
            {
                if (runtime.ArgumentIndex >= type.Args.Length)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"默认值工厂缺少类型参数：{type.Display}。");
                if (!PushDefault(ref ctx, insn, type.Args[runtime.ArgumentIndex]) ||
                    !ctx.TryPop(insn, out var argument, out _)) return false;
                arguments = [argument];
            }
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object, runtime.Operation, arguments));
        }
        else if (TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var inlineAssembly, out var inlineDefinition) &&
                 TypeShape.TryGetInlineArrayLength(inlineAssembly, inlineDefinition, ctx.Formatter, out var inlineLength))
        {
            var lengthSlot = ctx.Push(StackType.Int32);
            ctx.Ops.Add(new IrLoadConst(lengthSlot, StackType.Int32, inlineLength));
            var elementType = type.Args.IsDefaultOrEmpty
                ? InlineArrayElementType(inlineAssembly, inlineDefinition, type, ctx.Formatter)
                : type.Args[0];
            if (elementType is null)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"无法读取内联数组元素类型：{type.Display}。");
            var cloneElements = TypePlan.IsStructType(ctx.Set, elementType, ctx.Formatter) ||
                                TypePlan.IsInlineArray(ctx.Set, elementType, ctx.Formatter);
            var cloneSlot = ctx.Push(StackType.Int32);
            ctx.Ops.Add(new IrLoadConst(cloneSlot, StackType.Int32, cloneElements));
            if (elementType is null ||
                !PushDefault(ref ctx, insn, elementType) ||
                !ctx.TryPop(insn, out var defaultValue, out _) ||
                !ctx.TryPop(insn, out _, out _) ||
                !ctx.TryPop(insn, out _, out _))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"无法生成内联数组元素默认值：{type.Display}。");
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object,
                RuntimeOp.InlineArrayCreate, [lengthSlot, defaultValue, cloneSlot]));
        }
        else if (WhiteList.FrameworkInlineArrays.TryGetValue(type.DefinitionName, out var frameworkInlineLength))
        {
            var lengthSlot = ctx.Push(StackType.Int32);
            ctx.Ops.Add(new IrLoadConst(lengthSlot, StackType.Int32, frameworkInlineLength));
            var elementType = type.Args.IsDefaultOrEmpty
                ? FrameworkInlineArrayElementType(ctx.Set, ctx.OwnerAssembly, type, ctx.Formatter)
                : type.Args[0];
            if (elementType is null)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"无法读取内联数组元素类型：{type.Display}。");
            var cloneElements = TypePlan.IsStructType(ctx.Set, elementType, ctx.Formatter) ||
                                TypePlan.IsInlineArray(ctx.Set, elementType, ctx.Formatter);
            var cloneSlot = ctx.Push(StackType.Int32);
            ctx.Ops.Add(new IrLoadConst(cloneSlot, StackType.Int32, cloneElements));
            if (elementType is null ||
                !PushDefault(ref ctx, insn, elementType) ||
                !ctx.TryPop(insn, out var defaultValue, out _) ||
                !ctx.TryPop(insn, out _, out _) ||
                !ctx.TryPop(insn, out _, out _))
                return ctx.Error(DiagnosticIds.UnmappedApi, $"无法生成内联数组元素默认值：{type.Display}。");
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.Object), StackType.Object,
                RuntimeOp.InlineArrayCreate, [lengthSlot, defaultValue, cloneSlot]));
        }
        else if (TypePlan.IsStructType(ctx.Set, type, ctx.Formatter) &&
                 TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out var asm, out var def))
            ctx.Ops.Add(new IrInitObj(ctx.Push(StackType.ValueType, isStruct: true), TypePlan.InternalTypeJsName(asm, def, type.Args), false));
        else
        {
            object? zero = MarshallingTable.For(type).Kind switch
            {
                ValueKind.Int64 or ValueKind.UInt64 or ValueKind.NativeInt or ValueKind.NativeUInt => 0L,
                ValueKind.Boolean => false,
                ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Float32 or ValueKind.Float64 => 0,
                _ => null,
            };
            var stackType = StackTypeOf(type);
            ctx.Ops.Add(new IrLoadConst(ctx.Push(stackType), stackType, zero));
        }
        return true;
    }

    private static TypeInfo? InlineArrayElementType(LoadedAssembly assembly, TypeDefinitionHandle definition,
        TypeInfo type, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var instantiation = type.Args.IsDefaultOrEmpty
            ? Instantiation.Empty
            : new Instantiation(type.Args, ImmutableArray<TypeInfo>.Empty);
        foreach (var fieldHandle in reader.GetTypeDefinition(definition).GetFields())
        {
            var field = reader.GetFieldDefinition(fieldHandle);
            if (field.Attributes.HasFlag(FieldAttributes.Static)) continue;
            return field.DecodeSignature(formatter, instantiation);
        }
        return null;
    }

    private static TypeInfo? FrameworkInlineArrayElementType(AssemblySet set, LoadedAssembly owner,
        TypeInfo type, TypeNameFormatter formatter)
    {
        if (!TypePlan.TryResolve(set, owner, type, out var assembly, out var definition)) return null;
        return InlineArrayElementType(assembly, definition, type, formatter);
    }

    private static TypeInfo? ReceiverType(ref LowerContext ctx, bool isVirtual, MethodSignature<TypeInfo> signature)
    {
        if (!isVirtual || !signature.Header.IsInstance) return null;
        var receiver = ctx.Stack.Count - signature.ParameterTypes.Length - 1;
        return ctx.ConstrainedType ?? (receiver >= 0 ? ctx.Stack[receiver].ExactType : null);
    }

    private static bool LowerCall(ref LowerContext ctx, IlInstruction insn, bool isVirtual)
    {
        if (!isVirtual && DynamicSiteFactory(ref ctx, insn) is bool dynamicSite) return dynamicSite;
        if (ExpressionFactory(ref ctx, insn) is bool expressionFactory) return expressionFactory;
        if (MemoryCall(ref ctx, insn, false) is bool memoryCall) return memoryCall;
        if (AsyncCall(ref ctx, insn, false) is bool asyncCall) return asyncCall;
        if (CollectionCall(ref ctx, insn, false) is bool collectionCall) return collectionCall;
        if (BclCall(ref ctx, insn, false) is bool bclCall) return bclCall;
        if (LanguageCall(ref ctx, insn, false) is bool languageCall) return languageCall;
        if (RectangularCall(ref ctx, insn, false) is bool rectangular) return rectangular;
        if (NullableCall(ref ctx, insn, create: false) is bool lowered) return lowered;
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
                if (ctx.Bindings.TryGetCall(mFull, mSig, mName, ReceiverType(ref ctx, isVirtual, mSig), out var extSignature, out var extBinding))
                {
                    if (mName == ".ctor" && mSig.Header.IsInstance)
                        return LowerBoundInitialization(ref ctx, insn, extBinding, mSig.ParameterTypes, pType);
                    return LowerBindingCall(ref ctx, insn, extBinding, extSignature, mSig.ParameterTypes, mSig.ReturnType, hasReceiver: mSig.Header.IsInstance);
                }
                if (mFull == "instance void System.Object::.ctor()")
                    return ctx.TryPop(insn, out _, out _);
                if (CoreOperation(ref ctx, insn, mFull, mSig, isVirtual) is bool externalCore) return externalCore;
                if (TryLowerDelegateRuntimeCall(ref ctx, insn, pType, mName, mSig, out var delOk))
                    return delOk;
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

        if (ctx.Bindings.TryGetCall(fullSig, sig, methodName, ReceiverType(ref ctx, isVirtual, sig), out var matchedSignature, out var bound) &&
            (bound.SelfHosted is not { } selfSh || !ReferenceEquals(selfSh.Assembly, targetAsm) || selfSh.Handle != targetHandle))
        {
            if (methodName == ".ctor" && sig.Header.IsInstance)
                return LowerBoundInitialization(ref ctx, insn, bound, sig.ParameterTypes,
                    new TypeInfo(Naming.TypeWithArgs(targetAsm.TypeName(declaringType), targetInst.TypeArgs),
                        TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs));
            return LowerBindingCall(ref ctx, insn, bound, matchedSignature, sig.ParameterTypes, sig.ReturnType, hasReceiver: sig.Header.IsInstance);
        }

        if (ctx.Bindings.Hosts.TryGet(targetAsm, targetHandle, out var host))
        {
            if (host.Operation == HostOperation.Construct)
                return ctx.Error(DiagnosticIds.UnmappedApi, $"不能在已有对象上调用宿主构造函数 {fullSig}。");
            return LowerHostCall(ref ctx, insn, host, sig.ParameterTypes.Length + (sig.Header.IsInstance ? 1 : 0), sig.ReturnType);
        }

        if (ctx.Bindings.Hosts.ContainsType(targetAsm, declaringType))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"宿主成员缺少映射 {fullSig}。");
        if (!sig.Header.IsInstance && ctx.ConstrainedType is { } constrainedStatic &&
            TypePlan.IsInterfaceDefinition(targetAsm, declaringType))
        {
            var slot = new MethodDispatch.Method(new(targetAsm, declaringType, targetInst), targetHandle);
            if (MethodDispatch.ResolveStatic(ctx.Set, ctx.Formatter, constrainedStatic, slot) is not { } implementation)
                return ctx.Error(DiagnosticIds.UnmappedApi,
                    $"{ctx.Display} 在 IL_{insn.Offset:X4} 没有找到 {constrainedStatic.Display} 对 {fullSig} 的唯一静态实现。");
            (targetAsm, targetHandle, declaringType, targetInst, methodName) = (implementation.Owner.Assembly,
                implementation.Handle, implementation.Owner.Type, implementation.Owner.Inst, implementation.Name);
        }
        if (TypePlan.IsFrameworkAssembly(targetAsm.Name) &&
            CoreOperation(ref ctx, insn, fullSig, sig, isVirtual) is bool core) return core;
        var declInfo = new TypeInfo(targetAsm.TypeName(declaringType), TypeSource.Definition, declaringType, targetAsm, targetInst.TypeArgs);
        if (TryLowerDelegateRuntimeCall(ref ctx, insn, declInfo, methodName, sig, out var delResolvedOk))
            return delResolvedOk;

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
            var mangled = MethodDispatch.SlotName(ctx.Set, targetAsm, targetHandle, methodName, sig, targetInst, ctx.Formatter);
            var constrainedNeedsBox = false;
            string? constrainedTag = null;
            var effectiveVirtual = isVirtual;

            if (ctx.ConstrainedType is { } ct)
            {
                var ctIsVt = TypePlan.IsValueType(ctx.Set, ct, ctx.Formatter);
                if (ctIsVt && TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, ct, out var ctAsm, out var ctDef))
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
                        constrainedTag = TypePlan.RuntimeTypeTag(ct);
                    }
                }
            }

            if (fullSig == "instance void System.Object::.ctor()")
                return true;

            if (TypePlan.IsFrameworkAssembly(targetAsm.Name) && !constrainedNeedsBox)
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
                ctx.Scope.NeedsTypeImports && !TypePlan.IsFrameworkAssembly(targetAsm.Name))
            {
                RequiresNullCheck = effectiveVirtual
            };
        }

        if (sig.ReturnType.Display == "void")
        {
            ctx.Ops.Add(new IrCall(null, null, target, [.. argSlots]));
            return true;
        }
        var retIsStruct = TypePlan.IsStructType(ctx.Set, sig.ReturnType, ctx.Formatter);
        var retSt = retIsStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, sig.ReturnType);
        ctx.Ops.Add(new IrCall(ctx.Push(retSt, sig.ReturnType.Display == "float32", retIsStruct, exactType: sig.ReturnType), retSt, target, [.. argSlots], CloneReturn: retIsStruct));
        return true;
    }


    private static bool LowerHostCall(ref LowerContext ctx, IlInstruction insn, HostMember member, int count, TypeInfo type)
    {
        var target = new IrHostCallTarget(member);
        var args = new int[count];
        for (var i = count - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out args[i], out _)) return false;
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
        if (!LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, parameters, type, isConstructor: true) ||
            !ctx.TryPop(insn, out var value, out _) || !ctx.TryPop(insn, out var address, out _)) return false;
        ctx.Ops.Add(new IrStoreIndirect(address, value, NeedsClone: false, MarshallingTable.For(type)));
        return true;
    }

    private static bool LowerBindingCall(ref LowerContext ctx, IlInstruction insn, BindingEntry binding, string fullSig,
        ImmutableArray<TypeInfo> parameters, TypeInfo returnType, bool hasReceiver = false, bool isConstructor = false)
    {
        if (binding.Status == BindingStatus.Refused || binding.Kind == BindingKind.Discard)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 调用了被明确拒绝的 API：{fullSig}（{binding.FidelityNote}）。");

        var args = new int[parameters.Length + (hasReceiver ? 1 : 0)];
        for (var i = args.Length - 1; i >= 0; i--)
            if (!ctx.TryPop(insn, out args[i], out _)) return false;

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
            for (var i = 0; i < parameters.Length; i++)
            {
                if (TypeNameFormatter.SignatureName(parameters[i].Display) != "bool") continue;
                var slot = args[i + (hasReceiver ? 1 : 0)];
                ctx.Ops.Add(new IrUnary(slot, StackType.Int32, IrUnaryOp.ToBoolean, slot));
            }
            var hasValue = isConstructor || returnType.Display != "void";
            var clone = hasValue && TypePlan.IsStructType(ctx.Set, returnType, ctx.Formatter);
            var result = clone ? StackType.ValueType :
                StorageStack(ctx.Set, ctx.Formatter, returnType);
            ctx.Ops.Add(new IrRuntimeCall(hasValue ? ctx.Push(result, returnType.Display == "float32", clone, exactType: returnType) : null,
                hasValue ? result : null, operation, [.. args], CloneReturn: clone)
            {
                TaskType = returnType.DefinitionName == "System.Threading.Tasks.Task`1"
                    ? TypePlan.RuntimeTypeTag(returnType) : null
            });
            return true;
        }
        if (binding.Kind is BindingKind.Inline or BindingKind.Alias)
        {
            var source = binding.InlineTemplate ?? string.Empty;
            return LowerInline(ref ctx, insn, fullSig, source, args, returnType, isConstructor, binding.Kind == BindingKind.Alias);
        }
        var target = new IrBoundCallTarget(binding);
        if (isConstructor && returnType.DefinitionName == "System.Collections.Generic.List`1" &&
            returnType.Args is [var element])
        {
            int list = -1 - ctx.Ops.Count;
            ctx.Ops.Add(new IrCall(list, StackType.Object, target, [.. args]));
            var tags = new List<string> { TypePlan.RuntimeTypeTag(element) };
            if (!TypePlan.IsValueType(ctx.Set, element, ctx.Formatter) && !NullableTypeInfo.IsNullable(element))
            {
                tags.Add("System.Object");
                tags.AddRange(CovariantArrayTags(ref ctx, element).Select(tag => tag[..^2]));
            }
            AddRuntime(ref ctx, RuntimeOp.TagList, [list, LiteralArgument(ref ctx, TypePlan.RuntimeTypeTag(returnType)),
                LiteralArgument(ref ctx, string.Join("|", tags.Distinct(StringComparer.Ordinal)))], StackType.Object, returnType);
            return true;
        }
        // An imported binding can retain its arguments. Copy the value at
        // the closed signature boundary even if ILSpy folded the original
        // load into an assignment expression. Never copy a byref receiver.
        for (int i = 0; i < parameters.Length; i++)
        {
            if (!TypePlan.IsStructType(ctx.Set, parameters[i], ctx.Formatter)) continue;
            int index = hasReceiver ? i + 1 : i;
            int copy = -1 - ctx.Ops.Count;
            ctx.Ops.Add(new IrRuntimeCall(copy, StackType.ValueType, RuntimeOp.CopyValue, [args[index]]));
            args[index] = copy;
        }

        if (!isConstructor && returnType.Display == "void")
        {
            ctx.Ops.Add(new IrCall(null, null, target, [.. args]));
            return true;
        }
        bool copyResult = !isConstructor && TypePlan.IsStructType(ctx.Set, returnType, ctx.Formatter);
        var rt = isConstructor ? StackType.Object : copyResult ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, returnType);
        ctx.Ops.Add(new IrCall(ctx.Push(rt, !isConstructor && returnType.Display == "float32", copyResult, exactType: returnType),
            rt, target, [.. args], CloneReturn: copyResult));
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

    private static bool TryLowerDelegateRuntimeCall(ref LowerContext ctx, IlInstruction insn, TypeInfo declaringType, string methodName, MethodSignature<TypeInfo> sig, out bool ok)
    {
        ok = false;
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
            var retSt = retIsStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, sig.ReturnType);
            ctx.Ops.Add(new IrInvokeDelegate(ctx.Push(retSt, sig.ReturnType.Display == "float32", retIsStruct, exactType: sig.ReturnType), retSt, delSlot, [.. args], CloneReturn: retIsStruct));
            ok = true;
            return true;
        }
        return false;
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
