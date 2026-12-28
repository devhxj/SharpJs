using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>Close the runtime over the final program. Inlining, optional access
/// and native state machines can remove helper calls after dependency discovery.</summary>
internal static class RuntimeImports
{
    /// <summary>从最终的模块求值和入口沿引用保留内部类，回收已内联的托管叶方法。</summary>
    /// <remarks>只有编译器分配了归属的类才是候选。内部类的 export 只用于模块间链接。
    /// 以实际引用为根，避免自引用、互相引用以及未使用的导入保活整组声明。</remarks>
    internal static void PruneTypes(List<ModuleDocument> documents, IReadOnlyDictionary<string, string> owners,
        IReadOnlySet<(string Owner, string Method)> rewritten)
    {
        if (owners.Count == 0) return;
        var unusedTypes = new Dictionary<string, ClassDeclaration>(StringComparer.Ordinal);
        var aliases = new Dictionary<(string Path, string Local), string>();
        var unusedMethods = rewritten.ToHashSet();
        var effects = new HashSet<string>(StringComparer.Ordinal);
        var roots = new Stack<(string Path, Node Value)>();
        foreach (var document in documents)
        {
            foreach (var statement in document.Program.Body)
            {
                if (statement is ImportDeclaration import)
                {
                    // 命名空间和再导出允许外部按任意键访问，在没有完整使用方时保留原声明。
                    if (import.Specifiers.Any(s => s is ImportNamespaceSpecifier)) return;
                    if (import.Specifiers.Count == 0) effects.Add(document.Path);
                    foreach (var spec in import.Specifiers.OfType<ImportSpecifier>())
                    {
                        var name = ModuleGraph.Name(spec.Imported);
                        if (owners.TryGetValue(name, out var owner) && import.Source.Value == JsNaming.RelativeSpecifier(document.Path, owner))
                            aliases.Add((document.Path, spec.Local.Name), name);
                    }
                    continue;
                }
                if (statement is ExportAllDeclaration or ExportNamedDeclaration { Source: not null }) return;
                if (Class(statement) is { Id: { } id } type && owners.GetValueOrDefault(id.Name) == document.Path &&
                    CanElide(type)) unusedTypes.Add(id.Name, type);
                else
                {
                    if (statement is not (FunctionDeclaration or ExportNamedDeclaration { Declaration: FunctionDeclaration }))
                        effects.Add(document.Path);
                    roots.Push((document.Path, statement));
                }
            }
        }

        var pending = new Stack<Node>();
        while (roots.TryPop(out var root))
        {
            string Resolve(string name) => aliases.GetValueOrDefault((root.Path, name), name);
            pending.Push(root.Value);
            while (pending.TryPop(out var node))
            {
                if (node is Identifier id && unusedTypes.Remove(Resolve(id.Name), out var type))
                    roots.Push((owners[type.Id!.Name], type.Body));
                if (unusedMethods.Count != 0 && node is MemberExpression { Object: Identifier target } member)
                {
                    var owner = Resolve(target.Name);
                    if (member is { Property: Identifier method, Computed: false }) unusedMethods.Remove((owner, method.Name));
                    else if (member.Property is StringLiteral key) unusedMethods.Remove((owner, key.Value));
                    else unusedMethods.RemoveWhere(m => m.Owner == owner);
                }
                PushUses(pending, node);
            }
        }

        if (unusedTypes.Count == 0 && rewritten.Count == 0) return;
        for (var i = 0; i < documents.Count; i++)
        {
            var doc = documents[i];
            documents[i] = Filter(doc, statement =>
            {
                if (Class(statement) is not { Id: { } id, SuperClass: null, Decorators.Count: 0 } type ||
                    owners.GetValueOrDefault(id.Name) != doc.Path) return statement;
                if (unusedTypes.ContainsKey(id.Name)) return null;
                if (unusedMethods.Count == 0) return statement;
                var kept = type.Body.Body.Where(member => member is not MethodDefinition
                    { Static: true, Computed: false, Key: Identifier method } || !unusedMethods.Contains((id.Name, method.Name))).ToArray();
                if (kept.Length == type.Body.Body.Count) return statement;
                var updated = new ClassDeclaration(id, null, new ClassBody(NodeList.From(kept)), type.Decorators);
                return statement is ExportNamedDeclaration export
                    ? new ExportNamedDeclaration(updated, export.Specifiers, export.Source, export.Attributes) : updated;
            });
        }
        foreach (var group in rewritten.Select(r => r.Owner).Concat(unusedTypes.Keys).Distinct().Where(owners.ContainsKey).GroupBy(n => owners[n]))
            Prune(documents, group.Key, new SortedSet<string>(group, StringComparer.Ordinal), effects.Contains(group.Key));

        static ClassDeclaration? Class(Statement statement) =>
            (statement is ExportNamedDeclaration export ? export.Declaration : statement) as ClassDeclaration;
    }

    // 实例字段只在构造时读取，静态字段与计算键会在声明时求值。即使没有调用，
    // extends、静态块和装饰器也能执行用户代码。只接受生成器能证明安全的常量形式。
    private static bool CanElide(ClassDeclaration type) =>
        type is { SuperClass: null, Decorators.Count: 0 } && type.Body.Body.All(member =>
            member is MethodDefinition { Computed: false, Decorators.Count: 0 } ||
            member is PropertyDefinition { Computed: false, Decorators.Count: 0 } field &&
                (!field.Static || field.Value == null || Constant(field.Value)));

    private static bool Constant(Expression value) => value is
        NullLiteral or NumericLiteral or StringLiteral or BigIntLiteral or BooleanLiteral or
        NonUpdateUnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral or BigIntLiteral };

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
        var required = new SortedSet<string>(StringComparer.Ordinal);
        var definitions = new Dictionary<string, Node>(StringComparer.Ordinal);
        foreach (var statement in body)
        {
            switch (statement)
            {
                case ImportDeclaration import when import.Source.Value == specifier:
                    break;
                case ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } export }:
                    required.Add(id.Name);
                    definitions.Add(id.Name, export);
                    break;
                case FunctionDeclaration { Id: { } id } local:
                    definitions.Add(id.Name, local);
                    break;
                case VariableDeclaration { Kind: VariableDeclarationKind.Const,
                    Declarations: [{ Id: Identifier id, Init: { } value }] }
                    when Constant(value):
                    definitions.Add(id.Name, value);
                    break;
                default:
                    // 额外的导出形式、可执行初始化器或同级模块依赖都可能影响模块求值。
                    return;
            }
        }
        if (required.Count == 0) return;
        Prune(documents, path, required);
        // 空模块的可达性由 ModuleGraph.Link 统一决定，显式副作用导入仍须能解析。
        // 从使用方真正读取的导出开始，定义名本身不算引用。未使用的递归函数、
        // 声明特性中的常量和只被它们调用的辅助方法都不会成为根。
        var live = new HashSet<string>(required, StringComparer.Ordinal);
        var pending = new Stack<Node>();
        foreach (var name in required) pending.Push(definitions[name]);
        while (pending.TryPop(out var node))
        {
            if (node is Identifier id && definitions.TryGetValue(id.Name, out var definition) && live.Add(id.Name))
                pending.Push(definition);
            PushUses(pending, node);
        }
        documents[index] = Filter(module, statement => statement switch
        {
            ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } export } when !required.Contains(id.Name) =>
                live.Contains(id.Name) ? export : null,
            FunctionDeclaration { Id: { } id } when !live.Contains(id.Name) => null,
            VariableDeclaration { Declarations: [{ Id: Identifier id }] } when !live.Contains(id.Name) => null,
            _ => statement
        });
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
        SortedSet<string> helpers, bool preserveEvaluation = false)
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
                // 同一文件还可能有提前执行的类初始化器。最后一个具名导入消失时仍需加载模块。
                return kept.Length == 0 && !preserveEvaluation ? null :
                    new ImportDeclaration(NodeList.From(kept), import.Source, import.Attributes);
            });
        }
        helpers.IntersectWith(required);
    }
}
