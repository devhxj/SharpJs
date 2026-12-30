using SharpJs.Compiler.Modules;
using Acornima.Ast;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Emit;

internal static partial class ModuleGraph
{
    internal static string Name(Node name) => name is Identifier id ? id.Name : ((StringLiteral)name).Value;

    // Follow indirect exports to the actual binding. Two export-star paths to
    // the same declaration agree, but distinct declarations are ambiguous.
    private static Dictionary<ModuleSymbol, ModuleSymbol> CheckLinks(IReadOnlyList<ModuleDocument> documents, Dictionary<string, string> paths,
        List<Diagnostic> diagnostics)
    {
        var localImports = new Dictionary<ModuleSymbol, ModuleSymbol>();
        var direct = new Dictionary<ModuleSymbol, ModuleSymbol>();
        var forwarded = new Dictionary<ModuleSymbol, ModuleSymbol>();
        var stars = new Dictionary<string, List<string?>>(ModuleOutputPath.Comparer);
        var requested = new List<(string From, ModuleSymbol Target)>();
        foreach (var document in documents)
        {
            var path = document.Path;
            string? Internal(string source) => Resolve(path, source) is { } resolved ? paths.GetValueOrDefault(resolved) : null;
            void Declare(string name) => direct[new(path, name)] = new(path, name);
            var imports = new Dictionary<string, ModuleSymbol>(StringComparer.Ordinal);
            var locals = new HashSet<string>(StringComparer.Ordinal);
            foreach (var import in document.Program.Body.OfType<ImportDeclaration>())
            {
                var target = Internal(import.Source.Value);
                foreach (var spec in import.Specifiers)
                {
                    locals.Add(spec.Local.Name);
                    if (target is null || spec is ImportNamespaceSpecifier) continue;
                    var symbol = new ModuleSymbol(target, spec is ImportSpecifier item ? Name(item.Imported) : "default");
                    requested.Add((path, symbol));
                    imports[spec.Local.Name] = symbol;
                    localImports[new(path, spec.Local.Name)] = symbol;
                }
            }
            // export { local } 只是引用，不能凭导出列表推断声明仍然存在。允许在声明之前导出。
            var localExports = new HashSet<string>(StringComparer.Ordinal);
            foreach (var statement in document.Program.Body)
            {
                Node? declaration = statement switch
                {
                    ExportNamedDeclaration export => export.Declaration,
                    ExportDefaultDeclaration export => export.Declaration,
                    _ => statement
                };
                void Register(string name)
                {
                    locals.Add(name);
                    if (statement is ExportNamedDeclaration) Declare(name);
                }
                switch (declaration)
                {
                    case ClassDeclaration { Id: { } id }: Register(id.Name); break;
                    case FunctionDeclaration { Id: { } id }: Register(id.Name); break;
                    case VariableDeclaration vars:
                        foreach (var variable in vars.Declarations)
                            foreach (var name in DeclaredNames(variable.Id)) Register(name);
                        break;
                }
                switch (statement)
                {
                    case ExportDefaultDeclaration:
                        Declare("default");
                        break;
                    case ExportAllDeclaration all:
                        if (all.Exported is { } ns) Declare(Name(ns));
                        else
                        {
                            if (!stars.TryGetValue(path, out var sources)) stars.Add(path, sources = []);
                            sources.Add(Internal(all.Source.Value));
                        }
                        break;
                    case ExportNamedDeclaration named:
                        foreach (var spec in named.Specifiers)
                        {
                            var exported = new ModuleSymbol(path, Name(spec.Exported));
                            var local = Name(spec.Local);
                            if (named.Source == null) localExports.Add(local);
                            if (named.Source != null && Internal(named.Source.Value) is { } target)
                            {
                                var symbol = new ModuleSymbol(target, local);
                                forwarded[exported] = symbol;
                                requested.Add((path, symbol));
                            }
                            else if (named.Source == null && imports.TryGetValue(local, out var imported))
                                forwarded[exported] = imported;
                            else direct[exported] = new(path, local);
                        }
                        break;
                }
            }
            foreach (var name in localExports.Except(locals, StringComparer.Ordinal))
                diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"模块 {path} 导出了未声明的局部符号 {name}。"));
        }
        foreach (var (from, target) in requested.Distinct())
        {
            if (direct.ContainsKey(target)) continue;
            var pending = new Stack<ModuleSymbol>();
            pending.Push(target);
            var seen = new HashSet<ModuleSymbol>();
            var matches = new HashSet<ModuleSymbol>();
            bool external = false;
            while (pending.TryPop(out var symbol))
            {
                if (!seen.Add(symbol)) continue;
                if (direct.TryGetValue(symbol, out var binding)) matches.Add(binding);
                else if (forwarded.TryGetValue(symbol, out var next)) pending.Push(next);
                else if (symbol.Name != "default" && stars.TryGetValue(symbol.Module, out var sources))
                    foreach (var source in sources)
                        if (source == null) external = true;
                        else pending.Push(new(source, symbol.Name));
            }
            if (matches.Count == 1)
            {
                direct[target] = matches.Single();
                continue;
            }
            if (matches.Count == 0 && external) continue;
            var reason = matches.Count == 0 ? "缺少" : "存在歧义的";
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                $"模块 {from} 引用了 {target.Module} 中{reason}导出 {target.Name}。"));
        }

        return localImports.Where(pair => direct.ContainsKey(pair.Value))
            .ToDictionary(pair => pair.Key, pair => direct[pair.Value]);
    }

    private static IEnumerable<string> DeclaredNames(Node node)
    {
        if (node is Identifier id) yield return id.Name;
        else if (node is AssignmentPattern assignment)
        {
            foreach (var name in DeclaredNames(assignment.Left)) yield return name;
        }
        else if (node is Property property)
        {
            foreach (var name in DeclaredNames(property.Value)) yield return name;
        }
        else foreach (var child in node.ChildNodes)
            foreach (var name in DeclaredNames(child)) yield return name;
    }
}
