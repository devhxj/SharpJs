using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>关联 ILSpy 恢复的同步迭代器正文和保留下来的原始站点。</summary>
/// <remarks>检查视图和执行视图使用独立树。ILSpy 把清理函数的正文移入 finally，保留其原始范围。
/// 只有整块的来源、调用范围和成员都能核实时才共享绑定。状态机合成的释放协议不会成为应用依赖。</remarks>
internal sealed record RecoveredIterator(ILAstMethodResult Body, IReadOnlyList<RecoveredIterator.Region> Regions)
{
    internal sealed record Region(MethodDefinitionHandle Method, IL.ILInstruction? Cleanup,
        IReadOnlyDictionary<IL.ILInstruction, IlInstruction> Sites);

    internal static RecoveredIterator? Read(ILAstSession session, LoadedAssembly assembly, MethodDefinitionHandle entry,
        StateMachineDeclaration machine)
    {
        var body = session.Inspect().Read(assembly, entry);
        if (!body.TryMoveNext(assembly, machine, out var move)) return null;
        var regions = new List<Region>();
        ILAstSession.MethodInput? original = null;
        ILAstSession.MethodInput[]? cleanups = null;
        // 即便清理块只含赋值，它的偏移也属于单独的方法。把块本身纳入分组以便按原方法查 PDB。
        foreach (var group in body.Function!.Descendants.Where(n => n is IL.CallInstruction or IL.Throw || IsCleanup(n))
            .GroupBy(CleanupOf))
        {
            original ??= session.BorrowInput(assembly, move);
            Region? region = null;
            if (group.Key == null) region = Match(original, null, group);
            else
            {
                // YieldReturnDecompiler 直接复用清理函数的 BlockContainer。先比较其完整范围，
                // 同一成员同一偏移仍有多个来源时，再由 ILSpy 比较整条调用及其参数。
                var sites = group.Where(n => n != group.Key).ToArray();
                if (group.Key.ILRangeIsEmpty || group.Key.StartILOffset != 0)
                {
                    if (sites.Length == 0) continue;
                    return null;
                }
                cleanups ??= CleanupMethods(session, assembly, machine, original).ToArray();
                var candidates = cleanups.Where(c => c.Tree.Function?.CodeSize == group.Key.EndILOffset)
                    .Select(c => (Input: c, Region: Match(c, group.Key, sites))).Where(x => x.Region != null).ToArray();
                if (candidates.Length > 1)
                    candidates = candidates.Where(x => MatchesExpressions(x.Input, sites)).ToArray();
                // 单纯的字段写已由恢复树验证。缺少唯一符号来源时不借用 MoveNext 的同偏移。
                if (candidates.Length != 1 && sites.Length == 0) continue;
                if (candidates.Length != 1) return null;
                region = candidates[0].Region;
            }
            if (region == null) return null;
            regions.Add(region);
        }
        return new(body, regions);
    }

    private static bool IsCleanup(IL.ILInstruction node) =>
        node.Parent is IL.TryFinally parent && parent.FinallyBlock == node;

    internal static IL.ILInstruction? CleanupOf(IL.ILInstruction instruction) =>
        IsCleanup(instruction) ? instruction : instruction.Ancestors.FirstOrDefault(IsCleanup);

    private static bool MatchesExpressions(ILAstSession.MethodInput input, IEnumerable<IL.ILInstruction> group)
    {
        var original = input.Tree.Function!.Descendants.ToLookup(n => n.EndILOffset);
        return group.All(node => original[node.EndILOffset].Any(n => node.Match(n).Success));
    }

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
                if (member is not IMethod { IsStatic: false, IsConstructor: false, Parameters.Count: 0,
                        MetadataToken: { Kind: HandleKind.MethodDefinition } token } method ||
                    !method.ReturnType.IsKnownType(KnownTypeCode.Void) ||
                    !ILSpyImageResolver.Matches(method.ParentModule?.MetadataFile, assembly)) continue;
                var handle = (MethodDefinitionHandle)token;
                var definition = assembly.Metadata.GetMethodDefinition(handle);
                if (definition.GetDeclaringType() != machine.Type || definition.RelativeVirtualAddress == 0 ||
                    !seen.Add(handle)) continue;
                var part = session.BorrowInput(assembly, handle);
                pending.Push(part);
                yield return part;
            }
        }
    }

    private static Region? Match(ILAstSession.MethodInput input, IL.ILInstruction? cleanup, IEnumerable<IL.ILInstruction> group)
    {
        var sites = new Dictionary<IL.ILInstruction, IlInstruction>(ReferenceEqualityComparer.Instance);
        foreach (var node in group)
        {
            if (node.ILRangeIsEmpty) return null;
            var site = input.Body.InstructionEndingAt(node.EndILOffset);
            // throw 的验证结果可能包含判空操作。保留完整站点，不能直接构造 JS throw。
            if (node is IL.Throw)
            {
                if (site is not { OpCode: ILOpCode.Throw } || site.Offset < node.StartILOffset) return null;
                sites.Add(node, site);
                continue;
            }
            if (node is not IL.CallInstruction call) return null;
            // ILSpy 会将丢弃返回值的 pop 合入调用范围。仅在紧邻该指令时回溯到生产者。
            if (site is { OpCode: ILOpCode.Pop }) site = input.Body.ReferenceEndingAt(site.Offset);
            if (site is not { OpCode: ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Newobj } ||
                site.Offset < call.StartILOffset ||
                !input.Tree.OriginalMembers.TryGetValue(site.Offset, out var member) || !member.Equals(call.Method))
                return null;
            sites.Add(call, site);
        }
        return new(input.Tree.Method, cleanup, sites);
    }
}

/// <summary>将各原方法独立验证的站点投影到恢复树。节点身份在同一 ILSpy 会话内唯一，偏移只在原方法内有效。</summary>
internal sealed class IteratorBindings(RecoveredIterator iterator, SourceSymbols? symbols, LoadedAssembly assembly)
{
    private readonly Dictionary<IL.ILInstruction, SourceSymbols.MethodPoints?>? cleanups =
        symbols?.IncludePositions == true ? iterator.Regions.Where(r => r.Cleanup != null)
            .ToDictionary(r => r.Cleanup!, r => symbols.Read(assembly, r.Method)) : null;

    internal SourceSymbols.MethodPoints? Symbols(IL.ILInstruction node, SourceSymbols.MethodPoints? main) =>
        cleanups != null && RecoveredIterator.CleanupOf(node) is { } cleanup ? cleanups.GetValueOrDefault(cleanup) : main;

    internal Dictionary<IL.ILInstruction, (BoundMethod Source, int Offset)> Sites { get; } =
        new(ReferenceEqualityComparer.Instance);

    internal IEnumerable<BoundOperation[]> Operations => Sites.Values.Select(site => site.Source.Sites[site.Offset]);

    internal void Include(RecoveredIterator.Region region, IrMethod input)
    {
        var source = new BoundMethod(input, null, region.Sites.Values.Select(s => s.Offset).ToHashSet());
        foreach (var (node, site) in region.Sites)
        {
            if (!source.Sites.ContainsKey(site.Offset))
                throw new StructuredMethodPipeline.TranslationFailure(
                    $"{input.DisplayName} @IL_{site.Offset:X4} — 迭代器原方法缺少已验证的 {node.GetType().Name} 绑定。");
            Sites.Add(node, (source, site.Offset));
        }
    }
}
