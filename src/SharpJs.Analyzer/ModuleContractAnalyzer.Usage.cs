using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Analyzer;

public sealed partial class ModuleContractAnalyzer
{
    /// <summary>在单次 Roslyn 编译内沿源码调用边传播模块上下文。外部程序集和运行时派发留给 CIL 分析。</summary>
    /// <remarks>符号回调可并发且逆序到达。先记录边，待编译结束后求闭包，避免循环、泛型实例和多入口重复报告。</remarks>
    private sealed class ModuleUsage
    {
        internal TaskCompletionAnalysis Tasks { get; } = new();
        private readonly ConcurrentBag<(ISymbol Caller, ISymbol Target)> edges = new();
        private readonly ConcurrentBag<(ISymbol Owner, Diagnostic Error, bool RequiresCompletion)> pending = new();

        public void Reference(ISymbol caller, ISymbol target)
        {
            if (target is IMethodSymbol { ReducedFrom: { } extension }) target = extension;
            if (!SymbolEqualityComparer.Default.Equals(target.ContainingAssembly, caller.ContainingAssembly)) return;
            edges.Add((Owner(caller), Owner(target)));
        }

        public void Defer(ISymbol caller, Diagnostic diagnostic, bool requiresCompletion = false) =>
            pending.Add((Owner(caller), diagnostic, requiresCompletion));

        private static ISymbol Owner(ISymbol symbol)
        {
            // 字段、自动属性初始化器和静态构造器随所属类型的使用一起进入模块上下文。
            if (symbol is IFieldSymbol or IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.StaticConstructor })
                return symbol.ContainingType.OriginalDefinition;
            if (symbol is IMethodSymbol { PartialDefinitionPart: { } definition }) symbol = definition;
            return symbol.OriginalDefinition;
        }

        public void Report(CompilationAnalysisContext context)
        {
            if (pending.IsEmpty) return;
            var comparer = SymbolEqualityComparer.Default;
            var users = edges.ToLookup(e => e.Caller, e => e.Target, comparer);
            var reached = new HashSet<ISymbol>(comparer);
            var work = new Stack<ISymbol>();
            foreach (var edge in users)
                if (InModule(edge.Key)) work.Push(edge.Key);
            foreach (var (owner, _, _) in pending)
                if (InModule(owner)) work.Push(owner);
            while (work.Count != 0)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                var current = work.Pop();
                if (!reached.Add(current)) continue;
                if (current is not INamedTypeSymbol && current.ContainingType is { } type)
                    work.Push(type.OriginalDefinition);
                foreach (var target in users[current]) work.Push(target);
            }
            var proven = pending.Any(p => p.RequiresCompletion && reached.Contains(p.Owner))
                ? Tasks.Prove(symbol => reached.Contains(Owner(symbol)), context.CancellationToken) : null;
            foreach (var (owner, error, requiresCompletion) in pending)
                if (reached.Contains(owner) && !(requiresCompletion && proven!.Contains(error.Location)))
                    context.ReportDiagnostic(error);
        }

        private static bool InModule(ISymbol symbol)
        {
            for (var type = symbol as INamedTypeSymbol ?? symbol.ContainingType; type != null; type = type.ContainingType)
                if (type.TypeKind == TypeKind.Class &&
                    ContractMetadata.FindAttribute(type, ContractNames.ChunkAttribute) != null) return true;
            return false;
        }
    }
}
