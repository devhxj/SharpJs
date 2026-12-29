using System.Collections.Immutable;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>关联 ILSpy 恢复的同步迭代器正文和保留下来的原始站点。</summary>
/// <remarks>检查视图和执行视图使用独立树。ILSpy 把清理函数的正文移入 finally，保留其原始范围。
/// 只有整块的来源、调用范围和成员都能核实时才共享绑定。状态机合成的释放协议不会成为应用依赖。</remarks>
internal sealed record RecoveredIterator(ILAstMethodResult Body, MethodDefinitionHandle MoveNext,
    IReadOnlyList<RecoveredIterator.Region> Regions)
{
    internal sealed record Region(MethodDefinitionHandle Method, IL.ILInstruction? Cleanup,
        IReadOnlyDictionary<IL.ILInstruction, IlInstruction> Sites);

    internal static RecoveredIterator? Read(ILAstSession session, LoadedAssembly assembly, MethodDefinitionHandle entry,
        StateMachineDeclaration machine)
    {
        var body = session.Read(assembly, entry, recoverIterator: true);
        if (!body.TryMoveNext(assembly, machine, out var move)) return null;
        // ILSpy 将状态机的 !0 还原为入口的 !!0。使用实际 MoveNext 的替换，保留声明类型、
        // 参数次序和方法自己的泛型实参，不能只对照 MethodDef。
        var substitution = body.Function!.MoveNextMethod!.Substitution;
        var regions = new List<Region>();
        ILAstSession.MethodInput? original = null;
        ILAstSession.MethodInput[]? cleanups = null;
        // 即便清理块只含赋值，它的偏移也属于单独的方法。把块本身纳入分组以便按原方法查 PDB。
        foreach (var group in body.Function!.Descendants.Where(n => IsOperation(n) || IsCleanup(n))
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
                if (group.Key.ILRangeIsEmpty || group.Key.StartILOffset != 0)
                {
                    if (sites.Length == 0) continue;
                    return null;
                }
                cleanups ??= CleanupMethods(session, assembly, machine, original).ToArray();
                var candidates = cleanups.Where(c => c.Tree.Function?.CodeSize == group.Key.EndILOffset)
                    .Select(c => (Input: c, Region: Match(c, group.Key, sites, substitution))).Where(x => x.Region != null).ToArray();
                if (candidates.Length > 1)
                    candidates = candidates.Where(x => MatchesExpressions(x.Input, sites)).ToArray();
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

    private static bool IsCleanup(IL.ILInstruction node) =>
        node.Parent is IL.TryFinally parent && parent.FinallyBlock == node;

    // 局部变量和参数在恢复后可能原本是状态机字段。它们的存储由变量身份决定。
    // 其余有值的表达式以及有副作用的写入使用原方法的站点，控制流由 ILSpy 的恢复树提供。
    private static bool IsOperation(IL.ILInstruction node) =>
        node is IL.CallInstruction or IL.Throw or IL.StObj ||
        node.ResultType != IL.StackType.Void && node is not (IL.LdLoc or IL.LdLoca or IL.StLoc
            or IL.ILFunction or IL.BlockContainer or IL.Block or IL.LdcI4 or IL.LdcI8 or IL.LdcF4 or IL.LdcF8
            or IL.LdNull or IL.LdStr);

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

    private static Region? Match(ILAstSession.MethodInput input, IL.ILInstruction? cleanup,
        IEnumerable<IL.ILInstruction> group, TypeParameterSubstitution substitution)
    {
        var sites = new Dictionary<IL.ILInstruction, IlInstruction>(ReferenceEqualityComparer.Instance);
        var original = input.Tree.OriginalRanges.ToLookup(pair => pair.Key.OpCode);
        foreach (var node in group)
        {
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
            foreach (var (_, range) in original[code])
            {
                if (range.Start < owner.StartILOffset || range.End > owner.EndILOffset) continue;
                if (member != null)
                {
                    if (input.Tree.OriginalMembers.TryGetValue(range.Start, out var target))
                    {
                        if (!target.Equals(member) && !target.Specialize(substitution).Equals(member)) continue;
                    }
                    else if (node is IL.CallInstruction) continue;
                }
                if (input.Body.InstructionEndingAt(range.End) is not { } candidate) continue;
                if (site != null && site.Offset != candidate.Offset) return null;
                site = candidate;
            }
            if (site != null) sites.Add(node, site);
            else if (node is IL.CallInstruction or IL.Throw) return null;
        }
        return new(input.Tree.Method, cleanup, sites);
    }
}

/// <summary>将各原方法独立验证的站点投影到恢复树。节点身份在同一 ILSpy 会话内唯一，偏移只在原方法内有效。</summary>
internal sealed class IteratorBindings(RecoveredIterator iterator, SourceSymbols? symbols, LoadedAssembly assembly,
    IL.ILVariable[] variables, ImmutableArray<IrLocal> locals)
{
    internal IL.ILVariable[] Variables { get; } = variables;
    internal ILAstMethodResult Body { get; } = iterator.Body;
    internal ImmutableArray<IrLocal> Locals { get; } = locals;
    internal Dictionary<IL.ILInstruction, BoundOperation[]> Storage { get; } = new(ReferenceEqualityComparer.Instance);

    private readonly Dictionary<IL.ILInstruction, SourceSymbols.MethodPoints?>? cleanups =
        symbols?.IncludePositions == true ? iterator.Regions.Where(r => r.Cleanup != null)
            .ToDictionary(r => r.Cleanup!, r => symbols.Read(assembly, r.Method)) : null;

    internal SourceSymbols.MethodPoints? Symbols(IL.ILInstruction node, SourceSymbols.MethodPoints? main) =>
        cleanups != null && RecoveredIterator.CleanupOf(node) is { } cleanup ? cleanups.GetValueOrDefault(cleanup) : main;

    internal Dictionary<IL.ILInstruction, (BoundMethod Source, int Offset, BoundOperation[] Operations)> Sites { get; } =
        new(ReferenceEqualityComparer.Instance);

    internal IEnumerable<BoundOperation[]> Operations =>
        Sites.Values.Select(site => site.Operations).Concat(Storage.Values);

    // 恢复的变量可能原本是状态机字段。使用 ILSpy 的变量身份区分同名局部和分离的生存期，
    // 只有真正读取或写入才按值复制，取址与所有后续间接访问共享同一个存储槽。
    internal void BindStorage(IL.ILVariable variable, BoundOperation load, BoundOperation store, BoundMakeRef address)
    {
        foreach (var node in variable.LoadInstructions) Storage.Add(node, [load]);
        foreach (var node in variable.StoreInstructions)
            if (node is IL.StLoc write) Storage.Add(write, [store]);
        foreach (var node in variable.AddressInstructions) Storage.Add(node, [address]);
    }

    internal void Include(RecoveredIterator.Region region, IrMethod input)
    {
        var offsets = region.Sites.Values.Select(s => s.Offset).ToHashSet();
        foreach (var (node, site) in region.Sites)
            if (node is IL.LdLen && site.NextOffset < node.EndILOffset) offsets.Add(site.NextOffset);
        var source = new BoundMethod(input, null, offsets);
        foreach (var (node, site) in region.Sites)
        {
            if (!source.Sites.TryGetValue(site.Offset, out var operations))
            {
                // ILSpy 会把分支比较等控制流反映为表达式。它们没有独立的已绑定操作。
                if (node is not (IL.CallInstruction or IL.Throw)) continue;
                throw new StructuredMethodPipeline.TranslationFailure(
                    $"{input.DisplayName} @IL_{site.Offset:X4} — 迭代器原方法缺少已验证的 {node.GetType().Name} 绑定。");
            }
            // ILSpy 把紧随 ldlen 的宽度转换折入同一表达式。单独读取长度得到 native int，
            // 不能直接与 i4 下标运算。与普通方法一样保留相邻转换的符号和溢出约定。
            if (node is IL.LdLen && site.NextOffset < node.EndILOffset &&
                source.Sites.GetValueOrDefault(site.NextOffset) is [BoundConv conversion])
                operations = [.. operations, conversion];
            Sites.Add(node, (source, site.Offset, operations));
        }
    }
}
