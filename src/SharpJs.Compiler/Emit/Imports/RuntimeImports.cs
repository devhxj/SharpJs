using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Emit;

/// <summary>Close the runtime over the final program. Inlining, optional access
/// and native state machines can remove helper calls after dependency discovery.</summary>
internal static class RuntimeImports
{
    // Recovery is decided only after all managed calls and delegate escapes
    // have been seen. Drop a private state machine only when no other body
    // uses its class and class evaluation cannot run a static initializer.
    internal static void RemoveRecoveredMachines(List<ModuleDocument> documents, string types, IEnumerable<string> names)
    {
        var unused = names.ToHashSet(StringComparer.Ordinal);
        if (unused.Count == 0) return;
        var classes = new Dictionary<Statement, string>(ReferenceEqualityComparer.Instance);
        var pending = new Stack<Node>();
        foreach (var document in documents)
        {
            foreach (var statement in document.Program.Body)
            {
                if (statement is ImportDeclaration import)
                {
                    if (import.Source.Value == JsNaming.RelativeSpecifier(document.Path, types))
                        foreach (var binding in import.Specifiers)
                            if (binding is ImportSpecifier { Imported: Identifier symbol } && symbol.Name != binding.Local.Name)
                                unused.Remove(symbol.Name);
                    continue;
                }
                string? self = null;
                if (document.Path == types && statement is ExportNamedDeclaration
                    { Declaration: ClassDeclaration { Id: { } id, SuperClass: null } declaration } && unused.Contains(id.Name))
                {
                    if (declaration.Body.Body.Any(n => n is StaticBlock or PropertyDefinition { Static: true }))
                        unused.Remove(id.Name);
                    else classes.Add(statement, self = id.Name);
                }
                pending.Push(statement);
                while (pending.TryPop(out var node))
                {
                    if (node is Identifier identifier && identifier.Name != self) unused.Remove(identifier.Name);
                    foreach (var child in node.ChildNodes) pending.Push(child);
                }
            }
        }
        unused.IntersectWith(classes.Values);
        if (unused.Count == 0) return;
        for (int i = documents.Count - 1; i >= 0; i--)
        {
            var doc = documents[i];
            var specifier = JsNaming.RelativeSpecifier(doc.Path, types);
            var body = doc.Program.Body;
            List<Statement> next = [];
            Dictionary<int, string>? trivia = null;
            for (var index = 0; index < body.Count; index++)
            {
                var statement = body[index];
                if (classes.TryGetValue(statement, out var name) && unused.Contains(name)) continue;
                if (statement is ImportDeclaration import && import.Source.Value == specifier)
                {
                    var kept = import.Specifiers.Where(s => !unused.Contains(s.Local.Name)).ToArray();
                    if (kept.Length == 0) continue;
                    statement = new ImportDeclaration(NodeList.From(kept), import.Source, import.Attributes);
                }
                if (doc.LeadingTrivia?.TryGetValue(index, out var prefix) == true)
                    (trivia ??= [])[next.Count] = next.Count == 0 ? prefix.TrimStart('\n') : prefix;
                next.Add(statement);
            }
            if (doc.Path == types && next.All(s => s is ImportDeclaration)) documents.RemoveAt(i);
            else documents[i] = doc with { Program = new Module(NodeList.From(next)), LeadingTrivia = trivia };
        }
    }

    internal static void Prune(List<ModuleDocument> documents, string runtime,
        SortedSet<string> helpers, IEnumerable<BindingEntry> assets)
    {
        if (helpers.Count == 0) return;
        var required = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in assets)
            if (entry.HelperDependencies is { Length: > 0 } dependencies)
                required.UnionWith(dependencies);

        var pending = new Stack<Node>();
        for (int i = 0; i < documents.Count; i++)
        {
            var document = documents[i];
            var specifier = JsNaming.RelativeSpecifier(document.Path, runtime);
            var body = document.Program.Body;
            for (int index = 0; index < body.Count; index++)
            {
                if (body[index] is not ImportDeclaration import || import.Source.Value != specifier) continue;
                // Keep externally supplied assets and all peer-module imports.
                // Only compiler-owned helper names can be pruned. Counting every
                // identifier, including shadowing declarations, is conservative.
                var remaining = new HashSet<string>(StringComparer.Ordinal);
                foreach (var binding in import.Specifiers)
                    if (binding is ImportSpecifier { Imported: Identifier name } && helpers.Contains(name.Name))
                        remaining.Add(binding.Local.Name);
                if (remaining.Count == 0) continue;
                foreach (var statement in body)
                    if (statement is not ImportDeclaration) pending.Push(statement);
                while (pending.TryPop(out var node))
                {
                    if (node is Identifier identifier && remaining.Remove(identifier.Name) && remaining.Count == 0)
                    {
                        pending.Clear();
                        break;
                    }
                    foreach (var child in node.ChildNodes) pending.Push(child);
                }
                foreach (var binding in import.Specifiers)
                    if (!remaining.Contains(binding.Local.Name) && binding is ImportSpecifier { Imported: Identifier name })
                        required.Add(name.Name);
                if (remaining.Count == 0) continue;

                var kept = import.Specifiers.Where(s => !remaining.Contains(s.Local.Name)).ToArray();
                var statements = body.ToArray();
                if (kept.Length > 0)
                {
                    statements[index] = new ImportDeclaration(NodeList.From(kept), import.Source, import.Attributes);
                    documents[i] = document with { Program = new Module(NodeList.From(statements)) };
                }
                else
                {
                    // The generated helper module has no initialization side effects.
                    // Preserve trivia offsets, including source-level JSDoc.
                    var trivia = document.LeadingTrivia?.Where(p => p.Key != index)
                        .ToDictionary(p => p.Key > index ? p.Key - 1 : p.Key, p => p.Value);
                    if (index == 0 && trivia?.TryGetValue(0, out var prefix) == true)
                        trivia[0] = prefix.TrimStart('\n');
                    documents[i] = document with { Program = new Module(NodeList.From(
                        statements.Where((_, j) => j != index).ToArray())), LeadingTrivia = trivia };
                }
                break;
            }
        }
        helpers.IntersectWith(required);
    }
}
