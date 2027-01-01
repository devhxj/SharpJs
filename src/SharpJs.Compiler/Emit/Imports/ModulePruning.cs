using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Ir;
using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>以实际 ESTree 中的读取和模块求值为根，裁剪已被内联或恢复的调用依赖。</summary>
internal static class ModulePruning
{
    /// <summary>所有观察者的声明均已移除时，可以使用省去登记的原构造体。空构造器交由 JS 隐式提供。</summary>
    internal sealed record Registration(ModuleSymbol[] Observers, MethodDefinition? WithoutRegistration);

    /// <summary>从最终的模块求值和入口沿引用保留内部类，回收已内联的托管叶方法和未使用的缓存槽。</summary>
    /// <remarks>只有编译器分配了归属的类才是候选。内部类的 export 只用于模块间链接。
    /// 以实际引用为根，避免自引用、互相引用以及未使用的导入保活整组声明。</remarks>
    internal static void PruneTypes(List<ModuleDocument> documents, IReadOnlySet<ModuleSymbol> owners,
        IReadOnlySet<(ModuleSymbol Owner, string Member)> rewritten,
        IReadOnlySet<ModuleSymbol>? pureCaches = null,
        IReadOnlyDictionary<MethodDefinition, Registration>? registrations = null)
    {
        if (owners.Count == 0) return;
        var unusedTypes = new Dictionary<ModuleSymbol, ClassDeclaration>();
        var aliases = new Dictionary<ModuleSymbol, ModuleSymbol>();
        var unusedMembers = rewritten.ToHashSet();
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
                    if (ModuleGraph.Resolve(document.Path, import.Source.Value) is not { } path) continue;
                    foreach (var spec in import.Specifiers.OfType<ImportSpecifier>())
                    {
                        var target = new ModuleSymbol(path, ModuleGraph.Name(spec.Imported));
                        if (owners.Contains(target)) aliases.Add(new(document.Path, spec.Local.Name), target);
                    }
                    continue;
                }
                if (statement is ExportAllDeclaration or ExportNamedDeclaration { Source: not null }) return;
                // 无状态委托缓存的静态块只构造自身。任一身份读取都会保留缓存类及仍有引用的成员。
                if (Class(statement) is { Id: { } id } type && owners.Contains(new(document.Path, id.Name)) &&
                    CanElide(type, pureCaches?.Contains(new(document.Path, id.Name)) == true))
                    unusedTypes.Add(new(document.Path, id.Name), type);
                else
                {
                    if (RequiresEvaluation(statement)) effects.Add(document.Path);
                    roots.Push((document.Path, statement));
                }
            }
        }

        var pending = new Stack<Node>();
        while (roots.TryPop(out var root))
        {
            ModuleSymbol Resolve(string name)
            {
                var local = new ModuleSymbol(root.Path, name);
                return aliases.GetValueOrDefault(local, local);
            }
            pending.Push(root.Value);
            while (pending.TryPop(out var node))
            {
                if (node is Identifier id)
                {
                    var reference = Resolve(id.Name);
                    if (unusedTypes.Remove(reference, out var type)) roots.Push((reference.Module, type.Body));
                }
                if (unusedMembers.Count != 0 && node is MemberExpression { Object: Identifier target } member)
                {
                    var owner = Resolve(target.Name);
                    if (member is { Property: Identifier name, Computed: false }) unusedMembers.Remove((owner, name.Name));
                    else if (member.Property is StringLiteral key) unusedMembers.Remove((owner, key.Value));
                    else unusedMembers.RemoveWhere(m => m.Owner == owner);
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
                    !owners.Contains(new(doc.Path, id.Name))) return statement;
                if (unusedTypes.ContainsKey(new(doc.Path, id.Name))) return null;
                if (unusedMembers.Count == 0 && registrations is not { Count: > 0 }) return statement;
                var owner = new ModuleSymbol(doc.Path, id.Name);
                var singleton = pureCaches?.Contains(owner) == true;
                // 静态初始化可能有可观察行为。字段仅限已核对身份且初值为空的生成缓存。
                // 只有单例回调的实例方法另外核对过最终的取址和调用，普通实例方法不能按类名裁剪。
                List<Node>? kept = null;
                for (int index = 0; index < type.Body.Body.Count; index++)
                {
                    var member = type.Body.Body[index];
                    Node? next = member switch
                    {
                        MethodDefinition { Kind: PropertyKind.Constructor } constructor
                            when registrations?.TryGetValue(constructor, out var plan) == true &&
                                plan.Observers.All(unusedTypes.ContainsKey) => plan.WithoutRegistration,
                        MethodDefinition { Computed: false, Key: Identifier method, Decorators.Count: 0 } definition
                            when (definition.Static || singleton) && unusedMembers.Contains((owner, method.Name)) => null,
                        PropertyDefinition { Static: true, Computed: false, Key: Identifier field,
                            Decorators.Count: 0, Value: null or NullLiteral }
                            when unusedMembers.Contains((owner, field.Name)) => null,
                        _ => member
                    };
                    if (kept == null && next != member) kept = [.. type.Body.Body.Take(index)];
                    if (next != null) kept?.Add(next);
                }
                if (kept == null) return statement;
                var updated = new ClassDeclaration(id, null, new ClassBody(NodeList.From(kept)), type.Decorators);
                return statement is ExportNamedDeclaration export
                    ? new ExportNamedDeclaration(updated, export.Specifiers, export.Source, export.Attributes) : updated;
            });
        }
        foreach (var group in rewritten.Select(r => r.Owner).Concat(unusedTypes.Keys).Distinct().GroupBy(n => n.Module, n => n.Name))
            Prune(documents, group.Key, new SortedSet<string>(group, StringComparer.Ordinal), effects.Contains(group.Key));

        static ClassDeclaration? Class(Statement statement) =>
            (statement is ExportNamedDeclaration export ? export.Declaration : statement) as ClassDeclaration;
    }

    // 实例字段只在构造时读取，静态字段与计算键会在声明时求值。即使没有调用，
    // extends、静态块和装饰器也能执行用户代码。只接受生成器能证明安全的常量形式。
    private static bool CanElide(ClassDeclaration type, bool pureCache = false) =>
        type is { SuperClass: null, Decorators.Count: 0 } && type.Body.Body.All(member =>
            pureCache && member is StaticBlock ||
            member is MethodDefinition { Computed: false, Decorators.Count: 0 } ||
            member is PropertyDefinition { Computed: false, Decorators.Count: 0 } field &&
                (!field.Static || field.Value == null || Constant(field.Value)));

    // 普通方法体不会在模块加载时执行。把类声明本身标为副作用会通过依赖环
    // 保留已内联调用的所有导入。计算键、基类求值和静态初始化仍是求值根。
    private static bool RequiresEvaluation(Statement statement) =>
        (statement is ExportNamedDeclaration export ? export.Declaration : statement) switch
        {
            // 本地 export { field } 只建立 ESM 绑定，不读取字段，也不触发初始化。
            null when statement is ExportNamedDeclaration { Source: null } => false,
            FunctionDeclaration => false,
            ClassDeclaration type => !CanElide(type),
            VariableDeclaration variables => variables.Declarations.Any(d =>
                d.Id is not Identifier || d.Init != null && !Constant(d.Init)),
            _ => true
        };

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

    /// <summary>在移除被恢复的 MoveNext 类之后，按仍存活的调用判断是否需要托管枚举接口。</summary>
    /// <remarks>只裁剪本文件中未导出的生成器。每个读取点必须由 ILAst 证明只使用原生迭代协议。
    /// 另有取址、跨模块导出、作为值传出或重名遮蔽时保留适配器。</remarks>
    private static ModuleDocument TrimIteratorAdapters(ModuleDocument document)
    {
        Dictionary<string, FunctionDeclaration>? candidates = null;
        foreach (var statement in document.Program.Body)
            if (statement is FunctionDeclaration { Id: { } id, Body: FunctionBody { Body:
                [.., ReturnStatement { Argument: CallExpression { UserData: RuntimeOp.AsyncIterable or RuntimeOp.IteratorCursor } }] } } factory)
                (candidates ??= new(StringComparer.Ordinal)).Add(id.Name, factory);
        if (candidates == null) return document;

        var consumed = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<Node>();
        pending.Push(document.Program);
        while (pending.TryPop(out var node))
        {
            if (node is Identifier name && candidates.TryGetValue(name.Name, out var factory) && factory.Id != name)
            {
                if (name.UserData is IrModuleCallTarget { NativeIteration: true }) consumed.Add(name.Name);
                else candidates.Remove(name.Name);
                if (candidates.Count == 0) return document;
            }
            PushUses(pending, node);
        }
        return Filter(document, statement =>
        {
            if (statement is not FunctionDeclaration { Id: { } id, Body: FunctionBody body } function ||
                !candidates.ContainsKey(id.Name) || !consumed.Contains(id.Name) || body.Body[^1] is not ReturnStatement
                    { Argument: CallExpression { Arguments: [ObjectExpression iterable, ..] } } result) return statement;
            var statements = body.Body.ToArray();
            statements[^1] = new ReturnStatement(iterable) { UserData = result.UserData };
            return new FunctionDeclaration(id, function.Params, new FunctionBody(NodeList.From(statements), body.Strict),
                function.Generator, function.Async) { UserData = function.UserData };
        });
    }

    /// <summary>从入口沿最终的局部名和导入别名标记存活的自举声明。跨文件递归本身不会形成根。</summary>
    /// <remarks>模块求值可以有可观察行为。即使没有读取最后一个具名导出，仍需按原顺序执行
    /// 可达的初始化器及其传递依赖。只有函数和已证明无副作用的常量初始化可以随引用消失。</remarks>
    internal static void PruneDependencies(List<ModuleDocument> documents, IReadOnlySet<string> entries)
    {
        if (entries.Count == documents.Count) return;
        for (int i = 0; i < documents.Count; i++)
            if (entries.Contains(documents[i].Path)) documents[i] = TrimIteratorAdapters(documents[i]);
        var paths = documents.Select(d => d.Path).ToHashSet(StringComparer.Ordinal);
        var definitions = new Dictionary<(string Path, string Name), Node>();
        var imports = new Dictionary<(string Path, string Local), (string Path, string Export)>();
        var importers = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var effects = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<(string Path, Node Node)>();
        bool synchronous = true;
        foreach (var document in documents)
        {
            var path = document.Path;
            if (document.HasTopLevelAwait)
            {
                synchronous = false;
                effects.Add(path);
            }
            foreach (var statement in document.Program.Body)
            {
                if (statement is ImportDeclaration import)
                {
                    // 外部模块和命名空间的使用方不能由当前闭包完整描述。
                    if (ModuleGraph.Resolve(path, import.Source.Value) is not { } target || !paths.Contains(target))
                    {
                        effects.Add(path);
                        synchronous = false;
                        continue;
                    }
                    if (!importers.TryGetValue(target, out var sources)) importers[target] = sources = new(StringComparer.Ordinal);
                    sources.Add(path);
                    if (import.Specifiers.Count == 0) effects.Add(path);
                    foreach (var specifier in import.Specifiers)
                    {
                        if (specifier is not ImportSpecifier item) return;
                        imports.Add((path, item.Local.Name), (target, ModuleGraph.Name(item.Imported)));
                    }
                    continue;
                }
                if (statement is ExportAllDeclaration or ExportNamedDeclaration { Source: not null }) return;
                if (!entries.Contains(path) && statement is ExportNamedDeclaration { Declaration: null } list)
                {
                    // 自举模块通过同名列表公开跨模块字段。只有实际读取它的导入方才能保活字段。
                    // 转发或改名需要独立的导出解析，不能把外部名直接当成本地名。
                    if (list.Specifiers.Any(s => ModuleGraph.Name(s.Local) != ModuleGraph.Name(s.Exported))) return;
                    continue;
                }
                if (!entries.Contains(path) && Definition(statement) is { } definition)
                    definitions.Add((path, definition.Name), definition.Body);
                else
                {
                    // 公开入口、类、可执行初始化器和字段导出可能观察到其他声明。
                    pending.Push((path, statement));
                    if (RequiresEvaluation(statement)) effects.Add(path);
                }
            }
        }

        // 导入链可以成环。按边传播一次，避免用文件名顺序决定能否裁剪。
        var queue = new Queue<string>(effects);
        while (queue.TryDequeue(out var path))
            if (importers.TryGetValue(path, out var sources))
                foreach (var source in sources)
                    if (effects.Add(source)) queue.Enqueue(source);

        var used = new HashSet<(string Path, string Name)>();
        var exports = new HashSet<(string Path, string Name)>();
        var nodes = new Stack<Node>();
        while (pending.TryPop(out var current))
        {
            nodes.Push(current.Node);
            while (nodes.TryPop(out var node))
            {
                if (node is Identifier identifier)
                {
                    var key = (current.Path, identifier.Name);
                    // export { x } 的 x 也可能来自本模块的导入。逐跳跟踪同名转发，
                    // 不把未被访问的转发列表或环本身当作使用方。
                    while (imports.TryGetValue(key, out var target) && used.Add(key))
                    {
                        exports.Add(target);
                        key = target;
                    }
                    if (definitions.TryGetValue(key, out var body) && used.Add(key))
                        pending.Push((key.Item1, body));
                }
                PushUses(nodes, node);
            }
        }

        List<ModuleDocument>? forwarders = null;
        for (int index = 0; index < documents.Count; index++)
        {
            var path = documents[index].Path;
            documents[index] = Filter(documents[index], statement =>
            {
                if (statement is ImportDeclaration { Specifiers.Count: > 0 } import &&
                    imports.TryGetValue((path, import.Specifiers[0].Local.Name), out var target))
                {
                    var kept = import.Specifiers.Where(s => used.Contains((path, s.Local.Name))).ToArray();
                    if (kept.Length == import.Specifiers.Count) return statement;
                    if (kept.Length == 0 && !effects.Contains(target.Path)) return null;
                    return new ImportDeclaration(NodeList.From(kept), import.Source, import.Attributes);
                }
                if (entries.Contains(path)) return statement;
                if (statement is ExportNamedDeclaration { Declaration: null } list)
                {
                    var kept = list.Specifiers.Where(s => exports.Contains((path, ModuleGraph.Name(s.Exported)))).ToArray();
                    if (kept.Length == list.Specifiers.Count) return statement;
                    return kept.Length == 0 ? null : new ExportNamedDeclaration(null, NodeList.From(kept), null, list.Attributes);
                }
                if (Definition(statement) is not { } definition) return statement;
                if (!used.Contains((path, definition.Name))) return null;
                return statement is ExportNamedDeclaration export && !exports.Contains((path, definition.Name))
                    ? export.Declaration : statement;
            });
            var body = documents[index].Program.Body;
            if (synchronous && !entries.Contains(path) && body.Count > 0 &&
                body.All(s => s is ImportDeclaration { Specifiers.Count: 0 }))
                (forwarders ??= []).Add(documents[index]);
        }
        if (forwarders != null) PruneForwarders(documents, paths, importers, forwarders);

        static (string Name, Node Body)? Definition(Statement statement) =>
            (statement is ExportNamedDeclaration export ? export.Declaration : statement) switch
            {
                FunctionDeclaration { Id: { } id } function => (id.Name, function),
                ClassDeclaration { Id: { } id } type when CanElide(type) => (id.Name, type.Body),
                VariableDeclaration { Declarations: [{ Id: Identifier id, Init: { } value }] } when Constant(value) =>
                    (id.Name, value),
                _ => null
            };
    }

    /// <summary>移除裁剪后仅重复加载先前依赖的内部模块。保留首次求值的位置和所有环上的边。</summary>
    /// <remarks>仅用于封闭同步图。异步依赖经由中间模块传播完成信号，删边可能改变恢复顺序。
    /// 使用裁剪前的图保守排除环，最终由链接器按实际剩余的导入决定哪些文件可以丢弃。</remarks>
    private static void PruneForwarders(List<ModuleDocument> documents, HashSet<string> paths,
        Dictionary<string, HashSet<string>> importers, List<ModuleDocument> forwarders)
    {
        var components = ModuleGraph.Components(paths,
            importers.SelectMany(p => p.Value.Select(source => (source, p.Key))), StringComparer.Ordinal);
        var targets = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var callers = new HashSet<string>(StringComparer.Ordinal);
        foreach (var doc in forwarders)
        {
            if (components[doc.Path].Count != 1 || !importers.TryGetValue(doc.Path, out var sources) ||
                sources.Contains(doc.Path)) continue;
            var dependencies = doc.Program.Body.Cast<ImportDeclaration>().Select(i => Target(doc.Path, i)).OfType<string>().ToArray();
            if (dependencies.Length != doc.Program.Body.Count) continue;
            targets.Add(doc.Path, dependencies);
            callers.UnionWith(sources);
        }
        for (int i = 0; i < documents.Count; i++)
        {
            var doc = documents[i];
            if (!callers.Contains(doc.Path)) continue;
            var earlier = new HashSet<string>(StringComparer.Ordinal);
            documents[i] = Filter(doc, statement =>
            {
                if (statement is not ImportDeclaration import || Target(doc.Path, import) is not { } target) return statement;
                if (import.Specifiers.Count == 0 && targets.TryGetValue(target, out var dependencies) &&
                    dependencies.All(earlier.Contains)) return null;
                earlier.Add(target);
                return statement;
            });
        }

        // 带查询、片段、不同转义或导入属性的 URL 可以实例化另一份模块。
        static string? Target(string from, ImportDeclaration import) =>
            import.Attributes.Count == 0 && ModuleGraph.Resolve(from, import.Source.Value) is { } target &&
            import.Source.Value == JsNaming.RelativeSpecifier(from, target) ? target : null;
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
    internal static void Prune(List<ModuleDocument> documents, string sourcePath,
        SortedSet<string> helpers, bool preserveEvaluation = false)
    {
        if (helpers.Count == 0) return;
        var required = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<Node>();
        for (int i = 0; i < documents.Count; i++)
        {
            var document = documents[i];
            var specifier = JsNaming.RelativeSpecifier(document.Path, sourcePath);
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
