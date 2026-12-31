using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>只记录 ILSpy 已确认声明范围的局部函数。委托引用阻止嵌套，写入或取址阻止移除闭包帧。</summary>
internal readonly record struct LocalFunctionUseSiteProof(bool DelegateUsed, bool CapturesReadOnly, IrMethod? Parent = null);

/// <summary>按外层方法读取一次检查树，沿用 ILSpy 的局部函数、委托和显示类分析结果。</summary>
internal static class LocalFunctionUseSites
{
    internal static Dictionary<IrMethod, LocalFunctionUseSiteProof> Prove(
        IReadOnlyList<LocalFunctions.Candidate> candidates, ILAstSession session)
    {
        var proofs = new Dictionary<IrMethod, LocalFunctionUseSiteProof>();
        foreach (var group in candidates.GroupBy(c => c.Owner))
        {
            var owner = group.Key;
            var assembly = owner.Assembly!;
            var result = session.Read(assembly, owner.MethodHandle);
            if (result.Function is not { } root) continue;
            var functions = CollectLocalFunctions(root, assembly);
            var delegates = DelegateTargets(root, assembly);
            var members = group.ToDictionary(candidate => candidate.Method.MethodHandle, candidate => candidate.Method);
            foreach (var candidate in group)
            {
                var handle = candidate.Method.MethodHandle;
                if (!functions.TryGetValue(handle, out var local) || local.DeclarationScope is not { } scope ||
                    EnclosingFunction(scope) is not { } enclosing) continue;
                // Roslyn 为多层局部函数编码相同的根方法名。只有 ILSpy 还原的声明作用域
                // 能区分相邻的两次调用应共享根捕获，还是各自创建一份内层捕获。
                IrMethod? parent = null;
                if (enclosing != root && (HandleOf(enclosing.Method, assembly) is not { } parentHandle ||
                    !members.TryGetValue(parentHandle, out parent))) continue;
                proofs.Add(candidate.Method, new(local.DelegateType != null || delegates.Contains(handle),
                    CapturesReadOnly(local), parent));
            }
        }
        return proofs;
    }

    private static Dictionary<MethodDefinitionHandle, IL.ILFunction> CollectLocalFunctions(IL.ILFunction root, LoadedAssembly assembly)
    {
        var functions = new Dictionary<MethodDefinitionHandle, IL.ILFunction>();
        var seen = new HashSet<IL.ILFunction>(ReferenceEqualityComparer.Instance);
        Visit(root);
        return functions;

        // 函数可能同时出现在 LocalFunctions 和指令子树中。保持声明列表优先和首次命中顺序。
        void Visit(IL.ILFunction function)
        {
            foreach (var local in function.LocalFunctions) Collect(local);
            foreach (var nested in function.Descendants.OfType<IL.ILFunction>()) Collect(nested);
        }

        void Collect(IL.ILFunction nested)
        {
            if (!seen.Add(nested)) return;
            if (nested.Kind == IL.ILFunctionKind.LocalFunction && HandleOf(nested.Method, assembly) is { } handle)
                functions.TryAdd(handle, nested);
            Visit(nested);
        }
    }

    // 只检查当前局部函数的写入。捕获源在外层的所有写入和取址由帧验证统一检查。
    private static bool CapturesReadOnly(IL.ILFunction local)
    {
        foreach (var node in local.Descendants)
        {
            if (node is IL.StLoc store && local.CapturedVariables.Contains(store.Variable) ||
                node is IL.LdLoca address && local.CapturedVariables.Contains(address.Variable)) return false;
        }
        return true;
    }

    private static HashSet<MethodDefinitionHandle> DelegateTargets(IL.ILFunction root, LoadedAssembly assembly)
    {
        var targets = new HashSet<MethodDefinitionHandle>();
        foreach (var node in root.Descendants)
        {
            var method = node switch
            {
                IL.LdFtn ftn => ftn.Method,
                IL.LdVirtDelegate vdel => vdel.Method,
                _ => null
            };
            if (HandleOf(method, assembly) is { } handle) targets.Add(handle);
        }
        return targets;
    }

    private static IL.ILFunction? EnclosingFunction(IL.ILInstruction node)
    {
        for (var parent = node.Parent; parent is not null; parent = parent.Parent)
            if (parent is IL.ILFunction function) return function;
        return null;
    }

    private static MethodDefinitionHandle? HandleOf(IMethod? method, LoadedAssembly assembly) =>
        method?.MetadataToken is { IsNil: false, Kind: HandleKind.MethodDefinition } token &&
        ILSpyImageResolver.Matches(method.ParentModule?.MetadataFile, assembly)
            ? (MethodDefinitionHandle)token : null;
}
