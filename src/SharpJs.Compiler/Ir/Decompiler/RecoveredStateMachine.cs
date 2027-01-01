using System.Collections.Immutable;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>关联 ILSpy 恢复的异步方法或迭代器正文和保留下来的原始站点。</summary>
/// <remarks>检查视图和执行视图使用独立树。ILSpy 把清理函数的正文移入 finally，保留其原始范围。
/// 只有整块的来源、调用范围和成员都能核实时才共享绑定。状态机合成的释放协议不会成为应用依赖。</remarks>
internal sealed record RecoveredStateMachine(ILAstMethodResult Body, MethodDefinitionHandle MoveNext,
    IReadOnlyList<RecoveredStateMachine.Region> Regions)
{
    internal sealed record Region(MethodDefinitionHandle Method, IL.ILInstruction? Cleanup,
        IReadOnlyDictionary<IL.ILInstruction, IlInstruction> Sites,
        IReadOnlyDictionary<IL.MatchInstruction, IL.ILInstruction[]> Patterns)
    {
        internal IReadOnlySet<int> Offsets { get; } = Sites.Values.Select(s => s.Offset).ToHashSet();
    }

    internal static RecoveredStateMachine? Read(ILAstSession session, LoadedAssembly assembly, MethodDefinitionHandle entry,
        StateMachineDeclaration machine)
    {
        var body = session.Read(assembly, entry, recoverStateMachine: true);
        if (!body.TryMoveNext(assembly, machine, out var move)) return null;
        // ILSpy 将状态机的 !0 还原为入口的 !!0。使用实际 MoveNext 的替换，保留声明类型、
        // 参数次序和方法自己的泛型实参，不能只对照 MethodDef。
        var substitution = body.Function!.MoveNextMethod!.Substitution;
        RestoreHoistedStorage(body.Function);
        var regions = new List<Region>();
        ILAstSession.MethodInput? original = null;
        ILAstSession.MethodInput[]? cleanups = null;
        // 即便清理块只含赋值，它的偏移也属于单独的方法。把块本身纳入分组以便按原方法查 PDB。
        foreach (var group in body.Function!.Descendants.Where(n =>
            IsOperation(n) && body.Dependencies.TreeIndex(n) == null || IsRelocatedCleanup(n))
            .GroupBy(CleanupOf))
        {
            original ??= session.BorrowInput(assembly, move);
            Region? region = null;
            if (group.Key == null) region = Match(original, null, group, substitution);
            else
            {
                // YieldReturnDecompiler 直接复用清理函数的 BlockContainer。先比较其完整范围，
                // 同一成员同一偏移仍有多个来源时，再由 ILSpy 比较整条调用及其参数。
                var sites = group.Where(n => n != group.Key).ToArray();
                cleanups ??= CleanupMethods(session, assembly, machine, original).ToArray();
                var candidates = cleanups.Where(c => c.Tree.Function?.CodeSize == group.Key.EndILOffset)
                    .Select(c => (Input: c, Region: Match(c, group.Key, sites, substitution))).Where(x => x.Region != null).ToArray();
                if (candidates.Length > 1)
                {
                    var matching = candidates.Where(x => MatchesExpressions(x.Input, sites)).ToArray();
                    if (matching.Length != 0) candidates = matching;
                    if (candidates.Length > 1)
                    {
                        var calls = ExitCalls(assembly, original.Tree, body.Function, group.Key);
                        var exits = candidates.Where(x => calls.Contains(x.Input.Tree.Method)).ToArray();
                        if (exits.Length != 0) candidates = exits;
                    }
                    if (candidates.Length > 1)
                    {
                        var handlers = CleanupCalls(assembly, cleanups, group.Key);
                        var nested = candidates.Where(x => handlers.Contains(x.Input.Tree.Method)).ToArray();
                        if (nested.Length != 0) candidates = nested;
                    }
                }
                // 空清理块没有操作可投影。缺少唯一符号来源时不借用 MoveNext 的同偏移。
                if (candidates.Length != 1 && sites.Length == 0) continue;
                if (candidates.Length != 1) return null;
                region = candidates[0].Region;
            }
            if (region == null) return null;
            regions.Add(region);
        }
        return new(body, move, regions);
    }

    /// <summary>ILSpy 还原状态机字段时可能保留一次间接访问。只消去同类型捕获槽的即时解引用，
    /// 使其使用与同步迭代器相同的参数和局部存储。真正传出的地址和原位构造保留原始站点。</summary>
    private static void RestoreHoistedStorage(IL.ILFunction body)
    {
        foreach (var address in body.Descendants.OfType<IL.LdLoca>().ToArray())
        {
            var variable = address.Variable;
            if (variable.StateMachineField == null && variable.Kind != IL.VariableKind.Parameter) continue;
            var access = address.Parent;
            IL.ILInstruction? replacement = access switch
            {
                // 入口签名可能带可空注解，状态机字段上的同一 CLR 类型没有注解。
                // 两者在 CIL 中使用同一存储，泛型形参的实际身份仍须相同。
                IL.LdObj read when read.Type.Equals(variable.Type.ChangeNullability(read.Type.Nullability)) => new IL.LdLoc(variable),
                IL.StObj write when write.Target == address && write.Type.Equals(variable.Type.ChangeNullability(write.Type.Nullability)) &&
                    write.Value is not IL.NewObj { ILRangeIsEmpty: true } => new IL.StLoc(variable, write.Value),
                _ => null
            };
            if (replacement == null) continue;
            replacement.AddILRange(access!);
            access!.ReplaceWith(replacement);
        }
    }

    // 移入的清理方法从自身的 IL_0000 开始。普通 finally（包括嵌套在清理方法内的 finally）
    // 的前面有 try，仍在外围方法的偏移空间内，不能因此切换 PDB 和绑定表。
    private static bool IsRelocatedCleanup(IL.ILInstruction node) =>
        node.Parent is IL.TryFinally parent && parent.FinallyBlock == node && !node.ILRangeIsEmpty && node.StartILOffset == 0;

    // 局部变量和参数在恢复后可能原本是状态机字段。它们的存储由变量身份决定。
    // 其余有值的表达式以及有副作用的写入使用原方法的站点，控制流由 ILSpy 的恢复树提供。
    private static bool IsOperation(IL.ILInstruction node) =>
        node is IL.CallInstruction or IL.Throw or IL.StObj or IL.TryCatchHandler ||
        node.ResultType != IL.StackType.Void && node is not (IL.LdLoc or IL.LdLoca or IL.StLoc
            or IL.ILFunction or IL.BlockContainer or IL.Block or IL.LdcI4 or IL.LdcI8 or IL.LdcF4 or IL.LdcF8
            or IL.LdNull or IL.LdStr);

    internal static IL.ILInstruction? CleanupOf(IL.ILInstruction instruction) =>
        IsRelocatedCleanup(instruction) ? instruction : instruction.Ancestors.FirstOrDefault(IsRelocatedCleanup);

    private static bool MatchesExpressions(ILAstSession.MethodInput input, IEnumerable<IL.ILInstruction> group)
    {
        var original = input.Tree.Function!.Descendants.ToLookup(n => n.EndILOffset);
        return group.All(node => node.ILRangeIsEmpty || original[node.EndILOffset].Any(n => node.Match(n).Success));
    }

    /// <summary>核对 MoveNext 中从最后一次挂起到下个挂起点之间的实际调用边。</summary>
    /// <remarks>分支可能直接包含 try，合成的 leave 也可能没有范围。用原方法中 yield 的位置划界，
    /// 不依赖恢复树的块顺序。抛错路径可能没有正常出口，此时保留其余证据。</remarks>
    private static HashSet<MethodDefinitionHandle> ExitCalls(LoadedAssembly assembly, ILAstMethodResult move,
        IL.ILFunction body, IL.ILInstruction cleanup)
    {
        if (cleanup.Parent is not IL.TryFinally scope) return [];
        var start = scope.TryBlock.Descendants.OfType<IL.YieldReturn>().Where(y => !y.ILRangeIsEmpty)
            .Select(y => y.EndILOffset).DefaultIfEmpty(-1).Max();
        if (start < 0) return [];
        var end = body.Descendants.OfType<IL.YieldReturn>()
            .Where(y => !y.ILRangeIsEmpty && y.StartILOffset >= start)
            .Select(y => y.StartILOffset).DefaultIfEmpty(move.Function!.CodeSize).Min();
        return move.OriginalMembers.Where(pair => pair.Key >= start && pair.Key < end)
            .Select(pair => pair.Value).OfType<IMethod>().Select(method => LocalMethod(assembly, method)).ToHashSet();
    }

    /// <summary>多个 finally 可从同一个 yield 出口连续调用。释放树的处理块提供独立的嵌套证据。</summary>
    private static HashSet<MethodDefinitionHandle> CleanupCalls(LoadedAssembly assembly,
        IEnumerable<ILAstSession.MethodInput> cleanups, IL.ILInstruction cleanup)
    {
        var depth = cleanup.Ancestors.OfType<IL.TryFinally>().Count(t => IsRelocatedCleanup(t.FinallyBlock));
        var result = new HashSet<MethodDefinitionHandle>();
        foreach (var input in cleanups)
        {
            if (input.Tree.Function == null) continue;
            foreach (var call in input.Tree.Function.Descendants.OfType<IL.CallInstruction>())
            {
                var handlers = call.Ancestors.OfType<IL.TryFinally>().ToArray();
                if (handlers.Length == depth && call.Ancestors.Contains(handlers[0].FinallyBlock))
                    result.Add(LocalMethod(assembly, call.Method));
            }
        }
        return result;
    }

    private static MethodDefinitionHandle LocalMethod(LoadedAssembly assembly, IMethod method) =>
        method.MetadataToken.Kind == HandleKind.MethodDefinition &&
        ILSpyImageResolver.Matches(method.ParentModule?.MetadataFile, assembly)
            ? (MethodDefinitionHandle)method.MetadataToken : default;

    private static IEnumerable<ILAstSession.MethodInput> CleanupMethods(ILAstSession session, LoadedAssembly assembly,
        StateMachineDeclaration machine, ILAstSession.MethodInput move)
    {
        // 只抛错或提前退出的路径可能经 Dispose 才能到达清理方法。复用 ILSpy 已解析的同一
        // 状态机的实例调用边，不从生成名猜测来源，也不把这些合成方法本身加入发射闭包。
        var seen = new HashSet<MethodDefinitionHandle> { move.Tree.Method };
        var pending = new Stack<ILAstSession.MethodInput>();
        pending.Push(move);
        while (pending.TryPop(out var input))
        {
            foreach (var member in input.Tree.OriginalMembers.Values)
            {
                if (member is not IMethod { IsStatic: false, IsConstructor: false, Parameters.Count: 0 } method ||
                    !method.ReturnType.IsKnownType(KnownTypeCode.Void)) continue;
                var handle = LocalMethod(assembly, method);
                if (handle.IsNil || !seen.Add(handle)) continue;
                var definition = assembly.Metadata.GetMethodDefinition(handle);
                if (definition.GetDeclaringType() != machine.Type || definition.RelativeVirtualAddress == 0) continue;
                var part = session.BorrowInput(assembly, handle);
                pending.Push(part);
                yield return part;
            }
        }
    }

    private static Region? Match(ILAstSession.MethodInput input, IL.ILInstruction? cleanup,
        IEnumerable<IL.ILInstruction> group, TypeParameterSubstitution substitution)
    {
        var sites = new Dictionary<IL.ILInstruction, IlInstruction>(ReferenceEqualityComparer.Instance);
        var patterns = new Dictionary<IL.MatchInstruction, IL.ILInstruction[]>(ReferenceEqualityComparer.Instance);
        // 每个节点通常只覆盖一条指令。按起点和种类索引，避免对循环展开或大量 yield
        // 的方法反复扫描同类操作。仅内联扩大范围时需要查询其中的其他起点。
        var original = input.Tree.OriginalRanges.ToLookup(pair => (pair.Key.OpCode, pair.Value.Start), pair => pair.Value.End);
        foreach (var node in group)
        {
            // 合成模式本身没有对应的 CIL。保留原节点身份以便多个同类型模式共享站点，
            // 并让可达性、异步方法的站点筛选和闭合验证看到同一批类型操作。
            if (node is IL.MatchInstruction { CheckType: true } pattern)
            {
                var matches = input.Tree.PatternSites(pattern, substitution).ToArray();
                if (matches.Length == 0) return null;
                foreach (var match in matches)
                {
                    if (input.Body.InstructionEndingAt(match.End) is not { } instruction) return null;
                    sites.TryAdd(match.Node, instruction);
                }
                patterns.Add(pattern, [.. matches.Select(match => match.Node)]);
                continue;
            }
            // ILSpy 将值类型的原位构造写成 stobj(address, newobj(...))，将 initobj 写成
            // stobj(address, default)。子值没有独立范围，被内联后范围也可能归 stloc 或 yield 所有。
            var owner = node is IL.NewObj or IL.DefaultValue && node.ILRangeIsEmpty &&
                node.Parent is IL.StObj or IL.StLoc or IL.YieldReturn ? node.Parent : node;
            if (owner.ILRangeIsEmpty)
            {
                if (node is IL.CallInstruction or IL.Throw) return null;
                continue;
            }
            var member = ILAstMethodResult.ReferencedMember(node);
            // 变换会把尾部的 stloc、stfld 或 pop 合入生产者的范围。按原节点种类和成员身份
            // 选择范围内的生产者，不能直接取末条指令。constrained. 的成员记录在前缀起点。
            var code = node is IL.NewObj { ILRangeIsEmpty: true } ? IL.OpCode.StObj : node.OpCode;
            IlInstruction? site = null;
            for (int offset = owner.StartILOffset; offset < owner.EndILOffset; offset++)
            foreach (var end in original[(code, offset)])
            {
                if (end > owner.EndILOffset) continue;
                if (member != null)
                {
                    if (input.Tree.OriginalMembers.TryGetValue(offset, out var target))
                    {
                        if (!target.Equals(member) && !target.Specialize(substitution).Equals(member)) continue;
                    }
                    else if (node is IL.CallInstruction) continue;
                }
                if (input.Body.InstructionEndingAt(end) is not { } candidate) continue;
                if (site != null && site.Offset != candidate.Offset) return null;
                site = candidate;
            }
            if (site != null) sites.Add(node, site);
            // 清理方法可能与 Dispose 等长。只要实际成员访问缺失，就不能把它归给该候选。
            // ILSpy 合成的无范围地址在上方已跳过，其成员由外层读写核对。
            else if (member != null || node is IL.Throw) return null;
        }
        return new(input.Tree.Method, cleanup, sites, patterns);
    }
}

/// <summary>将各原方法独立验证的站点投影到恢复树。节点身份在同一 ILSpy 会话内唯一，偏移只在原方法内有效。</summary>
internal sealed class StateMachineBindings(RecoveredStateMachine iterator, SourceSymbols? symbols, LoadedAssembly assembly,
    IL.ILVariable[] variables, ImmutableArray<IrLocal> locals, IrMethod entry, SourceSymbols.MethodPoints? points,
    ImmutableArray<IrOp>[] tree)
{
    internal IL.ILVariable[] Variables { get; } = variables;
    internal ILAstMethodResult Body { get; } = iterator.Body;
    /// <summary>托管调用者可以观察任务状态。即使恢复出结构化正文也必须使用运行时的完成协议。</summary>
    internal bool ManagedAsync { get; set; }

    /// <summary>ILSpy 恢复后入口和 MoveNext 可能同时有编号为 -1 的 this。
    /// 只认入口声明类型的接收者，不能把状态机本身或另一映像中的同名类型接到当前实例。</summary>
    internal int? ParameterIndex(IL.ILVariable variable)
    {
        if (variable.Kind != IL.VariableKind.Parameter || variable.Index is not int position) return null;
        int index = position + (entry.IsInstance ? 1 : 0);
        if ((uint)index >= entry.Parameters.Length) return null;
        if (position != -1) return index;
        var type = variable.Type is ByReferenceType reference ? reference.ElementType : variable.Type;
        return type.GetDefinition() is { ParentModule: { } module, MetadataToken: { Kind: HandleKind.TypeDefinition } token } &&
            (TypeDefinitionHandle)token == assembly.Metadata.GetMethodDefinition(entry.MethodHandle).GetDeclaringType() &&
            ILSpyImageResolver.Matches(module.MetadataFile, assembly) ? index : null;
    }
    internal ImmutableArray<IrLocal> Locals { get; } = locals;
    internal Dictionary<IL.Await, TaskAwaitProtocol> Awaits { get; } = new(ReferenceEqualityComparer.Instance);
    internal Dictionary<IL.ILInstruction, BoundOperation[]> Storage { get; } = new(ReferenceEqualityComparer.Instance);

    private readonly Dictionary<IL.ILInstruction, SourceSymbols.MethodPoints?>? cleanups =
        symbols?.IncludePositions == true ? iterator.Regions.Where(r => r.Cleanup != null)
            .ToDictionary(r => r.Cleanup!, r => symbols.Read(assembly, r.Method)) : null;

    internal SourceSymbols.MethodPoints? Symbols(IL.ILInstruction node, SourceSymbols.MethodPoints? main) =>
        cleanups != null && RecoveredStateMachine.CleanupOf(node) is { } cleanup ? cleanups.GetValueOrDefault(cleanup) : main;

    internal Dictionary<IL.ILInstruction, (BoundMethod Source, int Offset, BoundOperation[] Operations)> Sites { get; } =
        new(ReferenceEqualityComparer.Instance);

    internal IEnumerable<BoundOperation[]> PatternSites(IL.MatchInstruction pattern)
    {
        foreach (var region in iterator.Regions)
            if (region.Patterns.TryGetValue(pattern, out var nodes))
                foreach (var node in nodes)
                    if (Sites.TryGetValue(node, out var site)) yield return site.Operations;
    }

    internal IEnumerable<BoundOperation[]> Operations =>
        Sites.Values.Select(site => site.Operations).Concat(Storage.Values).Concat(Method.TreeOperations)
            .Concat(Awaits.Values.Select(p => new BoundOperation[] { p.Acquire, p.Completed, p.Result }));

    /// <summary>所有原方法的处理器并入后，导入规划与翻译共用同一份恢复正文和委托绑定。</summary>
    internal BoundMethod Method => field ??= BindBody();

    private BoundMethod BindBody()
    {
        // 恢复的 async 方法直接返回结果，沿用入口对 Promise 结果确定的边界表示。
        var result = entry.StateMachine is { Kind: StateMachineKind.Async } && entry.ReturnType.Args is [var value]
            ? value : TypeInfo.Void;
        var marshal = entry.ReturnMarshal.PromiseResult ?? MarshallingTable.For(result);
        var signature = new MethodSignature(entry.DisplayName, entry.IsInstance, result, marshal, entry.Parameters,
            Locals, Clauses, points);
        return new BoundMethod(signature, tree) { Types = new(entry.Context!, entry.Instantiation) };
    }

    // 恢复的变量可能原本是状态机字段。使用 ILSpy 的变量身份区分同名局部和分离的生存期，
    // 只有真正读取或写入才按值复制，取址与所有后续间接访问共享同一个存储槽。
    internal void BindStorage(IL.ILVariable variable, BoundOperation load, BoundOperation store, BoundMakeRef address)
    {
        foreach (var node in variable.LoadInstructions) Storage.Add(node, [load]);
        foreach (var node in variable.StoreInstructions)
            if (node is IL.StLoc write) Storage.Add(write, [store]);
        foreach (var node in variable.AddressInstructions) Storage.Add(node, [address]);
    }

    // MoveNext 和每个清理函数都有自己的偏移空间。只保留用户代码的处理器，舍弃状态机释放用的外层 fault。
    private readonly Dictionary<IL.TryCatchHandler, IrExceptionRegion> handlers = new(ReferenceEqualityComparer.Instance);
    internal ImmutableArray<IrExceptionRegion> Clauses => [.. handlers.Values];
    internal bool HasCleanup => Body.Function!.Descendants.Any(n => n is IL.TryFinally or IL.TryFault);
    internal IrExceptionRegion? Clause(IL.TryCatchHandler handler) => handlers.GetValueOrDefault(handler);

    /// <summary>入口块不包含迭代器的调用边，过滤器搜索应使用恢复后所在的词法区域。</summary>
    internal MethodStructurer.ExceptionPlan PlanExceptionScopes(bool hasFilters)
    {
        var filter = hasFilters || handlers.Values.Any(r => r.Kind == ExceptionRegionKind.Filter);
        return new(filter ? [.. handlers.Values.Select(r => r.Index)] : [], filter && HasCleanup);
    }

    internal void Include(RecoveredStateMachine.Region region, IrMethod input)
    {
        foreach (var handler in Body.Function!.Descendants.OfType<IL.TryCatchHandler>())
        {
            if (RecoveredStateMachine.CleanupOf(handler) != region.Cleanup) continue;
            var clause = input.ExceptionRegions.FirstOrDefault(r => r.HandlerOffset == handler.Body.StartILOffset &&
                r.Kind is ExceptionRegionKind.Catch or ExceptionRegionKind.Filter);
            if (clause != null) handlers.Add(handler, clause with { Index = handlers.Count });
        }
        var offsets = region.Sites.Values.Select(s => s.Offset).ToHashSet();
        foreach (var (node, site) in region.Sites)
            if (node is IL.LdLen && site.NextOffset < node.EndILOffset) offsets.Add(site.NextOffset);
        var source = new BoundMethod(input, null, offsets);
        foreach (var (node, site) in region.Sites)
        {
            if (!source.Sites.TryGetValue(site.Offset, out var operations))
            {
                // ILSpy 会把分支比较等控制流反映为表达式。它们没有独立的已绑定操作。
                if (node is not (IL.CallInstruction or IL.Throw) || ILAstTranslation.IsTreeCompile(node)) continue;
                throw new StructuredMethodPipeline.TranslationFailure(
                    $"{input.DisplayName} @IL_{site.Offset:X4} — 状态机原方法缺少已验证的 {node.GetType().Name} 绑定。");
            }
            // ILSpy 把紧随 ldlen 的宽度转换折入同一表达式。单独读取长度得到 native int，
            // 不能直接与 i4 下标运算。与普通方法一样保留相邻转换的符号和溢出约定。
            if (node is IL.LdLen && site.NextOffset < node.EndILOffset &&
                source.Sites.GetValueOrDefault(site.NextOffset) is [BoundConv conversion])
                operations = [.. operations, conversion];
            // 结构体 this 从状态机上的值字段恢复成托管地址。ILSpy 把 ldfld/stfld 还原为
            // ldobj(this)/stobj(this, value)，沿用该字段的值复制和写入表示，不能再解引用隐藏字段。
            if (node is IL.LdObj { Target: IL.LdLoc read } && IsReceiver(read) && operations is [BoundLoadField load])
                operations = [new BoundLoadIndirect(load.Type, load.NeedsClone)];
            if (node is IL.StObj { Target: IL.LdLoc write } && IsReceiver(write) && operations is [BoundStoreField store])
                operations = [new BoundStoreIndirect(store.NeedsClone, store.FieldMarshal)];
            Sites.Add(node, (source, site.Offset, operations));
        }

        bool IsReceiver(IL.LdLoc use) => Storage.GetValueOrDefault(use) is [BoundMakeRef { Target: IrThisReferenceTarget }];
    }
}
