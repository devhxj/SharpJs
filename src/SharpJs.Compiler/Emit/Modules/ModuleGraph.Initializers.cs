using SharpJs.Compiler.Modules;
using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

internal static partial class ModuleGraph
{
    /// <summary>从最终模块的可执行语句开始追踪初始化读边。导入与再导出的真实目标由链接检查提供。</summary>
    /// <remarks>函数声明在链接时已经可用。只有调用它时才访问函数体，生成器则要等迭代。
    /// 类声明需要求值父类、计算键、静态字段和静态块。对未知宿主调用不猜测回调是否同步执行。</remarks>
    private sealed class InitializerTrace
    {
        private readonly Dictionary<ModuleSymbol, ModuleSymbol> _imports;
        private readonly Dictionary<ModuleSymbol, Node> _declarations = [];
        private readonly HashSet<ModuleSymbol> _lexical = [];
        private readonly Dictionary<ModuleSymbol, VariableDeclaration> _defaults = [];
        private readonly Dictionary<string, EarlyStorage> _early = new(ModuleOutputPath.Comparer);

        internal InitializerTrace(IReadOnlyList<ModuleDocument> documents, Dictionary<ModuleSymbol, ModuleSymbol> imports)
        {
            _imports = imports;
            foreach (var document in documents)
                foreach (var statement in document.Program.Body)
                {
                    var path = document.Path;
                    switch (Declaration(statement))
                    {
                        case FunctionDeclaration { Id: { } id } function:
                            _declarations[new(path, id.Name)] = function;
                            break;
                        case ClassDeclaration { Id: { } id } type:
                            _declarations[new(path, id.Name)] = type;
                            _lexical.Add(new(path, id.Name));
                            break;
                        case VariableDeclaration variables:
                            foreach (var variable in variables.Declarations)
                                foreach (var name in DeclaredNames(variable.Id))
                                {
                                    var symbol = new ModuleSymbol(path, name);
                                    if (variables.Kind != VariableDeclarationKind.Var) _lexical.Add(symbol);
                                    if (variable.Init != null) _declarations[symbol] = variable.Init;
                                    if (document.PrivateDefaults?.Contains(name) == true && variables.Declarations.Count == 1 &&
                                        variable.Init is Literal) _defaults.Add(symbol, variables);
                                }
                            break;
                    }
                }
        }

        private static Node? Declaration(Node node) => node switch
        {
            ExportNamedDeclaration named => named.Declaration,
            ExportDefaultDeclaration export => export.Declaration,
            ImportDeclaration or ExportAllDeclaration => null,
            _ => node
        };

        private sealed record Scope(string Path, Dictionary<string, Node?>? Locals = null, FunctionBody? Function = null)
        {
            internal Scope Nested() => new(Path, Locals == null ? new(StringComparer.Ordinal) : new(Locals), Function);

            internal void Bind(Node pattern, Node? value)
            {
                foreach (var name in DeclaredNames(pattern)) Locals![name] = value;
            }
        }

        internal HashSet<string> Reads(ModuleDocument root, Func<string, bool> sameComponent)
        {
            var reads = new HashSet<string>(ModuleOutputPath.Comparer);
            var visited = new HashSet<Node>(ReferenceEqualityComparer.Instance);
            var pending = new Stack<(Scope Scope, Node Node)>();
            var top = new Scope(root.Path);
            foreach (var statement in root.Program.Body)
                if (Declaration(statement) is { } code) pending.Push((top, code));
            while (pending.TryPop(out var work))
            {
                var (scope, node) = work;
                switch (node)
                {
                    case IFunction: continue;
                    case Identifier name:
                        ResolveName(scope, name.Name);
                        continue;
                    case VariableDeclarator local:
                        if (local.Init != null) pending.Push((scope, local.Init));
                        continue;
                    case BlockStatement block:
                        // 闭包可以捕获块内函数，且局部同名声明会遮蔽导入。
                        var inner = scope.Nested();
                        foreach (var statement in block.Body)
                        {
                            if (statement is FunctionDeclaration { Id: { } id } function)
                                inner.Bind(id, function);
                            if (statement is VariableDeclaration list)
                                foreach (var variable in list.Declarations) inner.Bind(variable.Id, variable.Init);
                            pending.Push((inner, statement));
                        }
                        continue;
                    case CatchClause handler:
                        var caught = scope.Nested();
                        if (handler.Param != null) caught.Bind(handler.Param, null);
                        pending.Push((caught, handler.Body));
                        continue;
                    case CallExpression call:
                        Invoke(scope, call.Callee);
                        break;
                    case NewExpression { Callee: Identifier name }:
                        var (owner, ctor) = ResolveName(scope, name.Name);
                        if (ctor is ClassDeclaration type && visited.Add(type))
                            foreach (var item in type.Body.Body)
                            {
                                if (item is MethodDefinition { Kind: PropertyKind.Constructor } method)
                                    Invoke(owner, method.Value);
                                if (item is PropertyDefinition { Static: false, Value: { } value })
                                    pending.Push((owner, value));
                            }
                        break;
                    case ClassProperty member:
                        if (member.Computed) pending.Push((scope, member.Key));
                        if (member is PropertyDefinition { Static: true, Value: { } init }) pending.Push((scope, init));
                        continue;
                    case MemberExpression member:
                        FollowMember(scope, member, isCall: false);
                        pending.Push((scope, member.Object));
                        if (member.Computed) pending.Push((scope, member.Property));
                        continue;
                    case Property property:
                        if (property.Computed) pending.Push((scope, property.Key));
                        pending.Push((scope, property.Value));
                        continue;
                }
                foreach (var child in node.ChildNodes) pending.Push((scope, child));
            }
            return reads;

            (Scope Scope, Node? Target) ResolveName(Scope scope, string name)
            {
                if (scope.Locals != null && scope.Locals.TryGetValue(name, out var local)) return (scope, local);
                var symbol = new ModuleSymbol(scope.Path, name);
                symbol = _imports.GetValueOrDefault(symbol, symbol);
                if (symbol.Module != root.Path && _lexical.Contains(symbol) && sameComponent(symbol.Module))
                {
                    if (scope.Path == symbol.Module && scope.Function is { } function &&
                        _defaults.TryGetValue(symbol, out var field))
                    {
                        if (!_early.TryGetValue(scope.Path, out var storage)) _early.Add(scope.Path, storage = new());
                        storage.Require(field, function);
                    }
                    else reads.Add(symbol.Module);
                }
                return (new Scope(symbol.Module), _declarations.GetValueOrDefault(symbol));
            }

            void Invoke(Scope scope, Node? callee)
            {
                if (callee is Identifier id) (scope, callee) = ResolveName(scope, id.Name);
                if (callee is MemberExpression member) FollowMember(scope, member, isCall: true);
                if (callee is not IFunction { Generator: false } function || !visited.Add(callee)) return;
                var body = scope.Nested() with { Function = function.Body as FunctionBody };
                foreach (var parameter in function.Params)
                {
                    body.Bind(parameter, null);
                    if (parameter is AssignmentPattern assignment) pending.Push((body, assignment.Right));
                }
                pending.Push((body, function.Body));
            }

            void FollowMember(Scope scope, MemberExpression member, bool isCall)
            {
                if (member is not { Computed: false, Object: Identifier owner, Property: Identifier key }) return;
                var (declaring, target) = ResolveName(scope, owner.Name);
                if (target is not ClassDeclaration type) return;
                foreach (var item in type.Body.Body)
                    if (item is MethodDefinition { Static: true, Computed: false, Key: Identifier name } method &&
                        name.Name == key.Name && (isCall ? method.Kind == PropertyKind.Method : method.Kind == PropertyKind.Get))
                        Invoke(declaring, method.Value);
            }
        }

        internal void InitializeEarlyStorage(List<ModuleDocument> documents)
        {
            if (_early.Count == 0) return;
            for (int i = 0; i < documents.Count; i++)
            {
                var document = documents[i];
                if (_early.TryGetValue(document.Path, out var storage))
                    documents[i] = document with { Program = (Module)storage.Visit(document.Program) };
            }
        }
    }

    /// <summary>ESM 链接已建立函数和 var，但 let 的默认值要到模块求值才可读。
    /// 仅当环内另一模块提前调用函数时，在该函数入口建立私有字段的 CLR 零值。
    /// 模块随后求值须保留函数已经写入的值。公开字段及有副作用的初值仍由 SJS0012 检查。</summary>
    private sealed class EarlyStorage : AstRewriter
    {
        private readonly HashSet<VariableDeclaration> fields = [];
        private readonly Dictionary<FunctionBody, SortedDictionary<string, Expression>> guards = [];

        internal void Require(VariableDeclaration field, FunctionBody function)
        {
            fields.Add(field);
            var variable = field.Declarations[0];
            if (!guards.TryGetValue(function, out var values)) guards.Add(function, values = new(StringComparer.Ordinal));
            values[((Identifier)variable.Id).Name] = variable.Init!;
        }

        public override object Visit(Node node)
        {
            if (node is VariableDeclaration declaration && fields.Contains(declaration))
            {
                var variable = declaration.Declarations[0];
                var init = new LogicalExpression(Operator.NullishCoalescing, (Identifier)variable.Id, variable.Init!);
                return new VariableDeclaration(VariableDeclarationKind.Var,
                    NodeList.From(new[] { new VariableDeclarator(variable.Id, init) }));
            }
            var visited = (Node)base.Visit(node)!;
            if (node is FunctionBody original && guards.TryGetValue(original, out var values))
            {
                var body = (FunctionBody)visited;
                var prefix = values.Select(p => new NonSpecialExpressionStatement(new AssignmentExpression(
                    Operator.NullishCoalescingAssignment, new Identifier(p.Key), p.Value)));
                return new FunctionBody(NodeList.From<Statement>([.. prefix, .. body.Body]), body.Strict);
            }
            return visited;
        }
    }
}
