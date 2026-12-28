using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>Close the runtime over the final program. Inlining, optional access
/// and native state machines can remove helper calls after dependency discovery.</summary>
internal static class RuntimeImports
{
    /// <summary>按实际归属回收被原生挂起恢复取代的状态机和已内联的托管叶方法。</summary>
    /// <remarks>类声明可能与调用者处于同一文件。无论本地引用还是导入的引用都须检查。
    /// 删除候选前保留有初始化副作用的类，以及被委托或其他调用继续使用的成员。</remarks>
    internal static void PruneTypes(List<ModuleDocument> documents, IReadOnlyDictionary<string, string> owners,
        IReadOnlySet<string> entries, IEnumerable<string> machines, IReadOnlySet<(string Owner, string Method)> rewritten)
    {
        var unusedTypes = machines.ToHashSet(StringComparer.Ordinal);
        if (unusedTypes.Count == 0 && rewritten.Count == 0) return;
        var unusedMethods = rewritten.ToHashSet();
        var pending = new Stack<Node>();
        foreach (var document in documents)
        {
            foreach (var statement in document.Program.Body)
            {
                if (statement is ImportDeclaration) continue;
                var self = Class(statement)?.Id?.Name;
                pending.Push(statement);
                while (pending.TryPop(out var node))
                {
                    if (node is Identifier id && id.Name != self) unusedTypes.Remove(id.Name);
                    if (node is MemberExpression { Object: Identifier type, Property: Identifier method, Computed: false })
                        unusedMethods.Remove((type.Name, method.Name));
                    PushUses(pending, node);
                }
            }
        }

        var removed = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < documents.Count; i++)
        {
            var doc = documents[i];
            documents[i] = Filter(doc, statement =>
            {
                if (Class(statement) is not { Id: { } id, SuperClass: null, Decorators.Count: 0 } type ||
                    owners.GetValueOrDefault(id.Name) != doc.Path) return statement;
                if (unusedTypes.Contains(id.Name) && !type.Body.Body.Any(n => n is StaticBlock or PropertyDefinition { Static: true }))
                {
                    removed.Add(id.Name);
                    return null;
                }
                if (unusedMethods.Count == 0) return statement;
                var kept = type.Body.Body.Where(member => member is not MethodDefinition
                    { Static: true, Computed: false, Key: Identifier method } || !unusedMethods.Contains((id.Name, method.Name))).ToArray();
                if (kept.Length == type.Body.Body.Count) return statement;
                if (kept.Length == 0)
                {
                    removed.Add(id.Name);
                    return null;
                }
                var updated = new ClassDeclaration(id, null, new ClassBody(NodeList.From(kept)), type.Decorators);
                return statement is ExportNamedDeclaration export
                    ? new ExportNamedDeclaration(updated, export.Specifiers, export.Source, export.Attributes) : updated;
            });
        }
        foreach (var group in rewritten.Select(r => r.Owner).Concat(removed).Distinct().Where(owners.ContainsKey).GroupBy(n => owners[n]))
            Prune(documents, group.Key, new SortedSet<string>(group, StringComparer.Ordinal));
        documents.RemoveAll(doc => !entries.Contains(doc.Path) && doc.Program.Body.All(s => s is ImportDeclaration));

        static ClassDeclaration? Class(Statement statement) =>
            (statement is ExportNamedDeclaration export ? export.Declaration : statement) as ClassDeclaration;
    }

    // 删除顶层声明后重新关联空行，保留未改动节点上的源位置。
    private static ModuleDocument Filter(ModuleDocument doc, Func<Statement, Statement?> transform)
    {
        List<Statement> kept = [];
        Dictionary<int, string>? trivia = null;
        for (var i = 0; i < doc.Program.Body.Count; i++)
        {
            if (transform(doc.Program.Body[i]) is not { } statement) continue;
            if (doc.LeadingTrivia?.TryGetValue(i, out var prefix) == true)
                (trivia ??= [])[kept.Count] = kept.Count == 0 ? prefix.TrimStart('\n') : prefix;
            kept.Add(statement);
        }
        return doc with { Program = new Module(NodeList.From(kept)), LeadingTrivia = trivia };
    }

    /// <summary>按最终 ESTree 回收自举导出。常量分支和通用变换都可能消去调用，与是否命中白名单优化无关。</summary>
    /// <remarks>调用方已确认本模块只有函数和常量。其他依赖的求值可能有副作用，
    /// 额外的具名导出也需要保留。只裁剪至多导入运行时、仅导出函数的实现模块。</remarks>
    internal static void PruneBindings(List<ModuleDocument> documents, string path, string runtime)
    {
        var index = documents.FindIndex(document => document.Path == path);
        if (index < 0) return;
        var module = documents[index];
        var body = module.Program.Body;
        var specifier = JsNaming.RelativeSpecifier(path, runtime);
        var candidates = new HashSet<string>(StringComparer.Ordinal);
        foreach (var statement in body)
        {
            if (statement is ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } })
                candidates.Add(id.Name);
            else if (statement is ExportNamedDeclaration or ExportAllDeclaration ||
                statement is ImportDeclaration import && import.Source.Value != specifier) return;
        }
        if (candidates.Count == 0) return;
        var required = new SortedSet<string>(candidates, StringComparer.Ordinal);
        Prune(documents, path, required);
        if (required.Count == 0)
        {
            // 私有常量及函数间的相互引用不能使一个无人导入的纯模块存活。
            documents.RemoveAt(index);
            return;
        }
        if (required.Count == candidates.Count) return;
        var pending = new Stack<Node>();
        foreach (var statement in body)
        {
            // 函数定义的标识符不算引用。其异常分支仍可能调用同模块的其他实现。
            pending.Push(statement is ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } function } &&
                candidates.Contains(id.Name) ? function.Body : statement);
            while (pending.TryPop(out var node))
            {
                if (node is Identifier identifier && candidates.Contains(identifier.Name)) required.Add(identifier.Name);
                PushUses(pending, node);
            }
        }
        if (candidates.All(required.Contains)) return;
        documents[index] = Filter(module, statement => statement is ExportNamedDeclaration
            { Declaration: FunctionDeclaration { Id: { } id } } && candidates.Contains(id.Name) &&
            !required.Contains(id.Name) ? null : statement);
    }

    // 收集求值位置。obj.name、{ name: value } 和方法名都不会读取局部变量 name。
    // 简写属性的 Key 和 Value 可以是同一节点，须明确保留 Value。计算属性仍须求值。
    private static void PushUses(Stack<Node> pending, Node node)
    {
        switch (node)
        {
            case ImportDeclaration or ExportAllDeclaration or ExportNamedDeclaration { Source: not null }:
                return;
            case ExportSpecifier export:
                pending.Push(export.Local);
                return;
            case MemberExpression { Computed: false } member:
                pending.Push(member.Object);
                return;
            case Property { Computed: false } property:
                pending.Push(property.Value);
                return;
            case IProperty { Computed: false } element:
                foreach (var child in node.ChildNodes)
                    if (child != element.Key) pending.Push(child);
                return;
        }
        foreach (var child in node.ChildNodes) pending.Push(child);
    }

    /// <summary>按本地别名核对同一来源的全部导入，回传仍被引用的原始导出名。</summary>
    internal static void Prune(List<ModuleDocument> documents, string runtime,
        SortedSet<string> helpers)
    {
        if (helpers.Count == 0) return;
        var required = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<Node>();
        for (int i = 0; i < documents.Count; i++)
        {
            var document = documents[i];
            var specifier = JsNaming.RelativeSpecifier(document.Path, runtime);
            // 同一模块的类型与函数可以分属多个导入声明。先合并所有候选，再遍历一次使用方。
            var remaining = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var statement in document.Program.Body)
            {
                switch (statement)
                {
                    case ImportDeclaration import when import.Source.Value == specifier:
                        foreach (var binding in import.Specifiers)
                        {
                            if (binding is ImportNamespaceSpecifier) required.UnionWith(helpers);
                            if (binding is not ImportSpecifier item) continue;
                            var name = ModuleGraph.Name(item.Imported);
                            if (helpers.Contains(name)) remaining.Add(item.Local.Name, name);
                        }
                        break;
                    case ExportNamedDeclaration named when named.Source?.Value == specifier:
                        foreach (var export in named.Specifiers) required.Add(ModuleGraph.Name(export.Local));
                        break;
                    case ExportAllDeclaration all when all.Source.Value == specifier:
                        required.UnionWith(helpers);
                        break;
                }
            }
            if (remaining.Count == 0) continue;
            pending.Push(document.Program);
            while (pending.TryPop(out var node))
            {
                if (node is Identifier id && remaining.Remove(id.Name, out var name)) required.Add(name);
                if (remaining.Count == 0) { pending.Clear(); break; }
                PushUses(pending, node);
            }
            if (remaining.Count == 0) continue;
            documents[i] = Filter(document, statement =>
            {
                if (statement is not ImportDeclaration import || import.Source.Value != specifier) return statement;
                var kept = import.Specifiers.Where(s => !remaining.ContainsKey(s.Local.Name)).ToArray();
                if (kept.Length == import.Specifiers.Count) return statement;
                return kept.Length == 0 ? null : new ImportDeclaration(NodeList.From(kept), import.Source, import.Attributes);
            });
        }
        helpers.IntersectWith(required);
    }
}
