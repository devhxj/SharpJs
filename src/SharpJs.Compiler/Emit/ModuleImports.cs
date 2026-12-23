using System.Globalization;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

internal sealed class ModuleImports(string fromModulePath)
{
    private readonly SortedDictionary<string, SortedSet<string>> _imports = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SortedSet<string>> _peerExports = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Specifier, string Export), string> _locals = new();
    private readonly HashSet<string> _usedNames = new(StringComparer.Ordinal);

    public bool HasImports => _imports.Count > 0;

    public void Reserve(string name) => _usedNames.Add(name);

    public void AddNamed(string specifier, string symbol)
    {
        if (!_imports.TryGetValue(specifier, out var symbols))
            _imports[specifier] = symbols = new SortedSet<string>(StringComparer.Ordinal);
        symbols.Add(symbol);
    }

    // Allocate only after declarations and parameters have been reserved.
    public string Local(string specifier, string symbol)
    {
        if (_locals.TryGetValue((specifier, symbol), out var existing)) return existing;
        // Keep ordinary imports readable. A short hash is needed only when the
        // imported export would collide with a declaration or another import.
        if (JsIdentifier.CanBindImport(symbol) && _usedNames.Add(symbol))
        {
            _locals.Add((specifier, symbol), symbol);
            return symbol;
        }
        var stem = JsNaming.HashName(specifier + "\0" + symbol);
        var alias = stem;
        for (var suffix = 1; !_usedNames.Add(alias); suffix++)
            alias = stem + "$" + suffix.ToString(CultureInfo.InvariantCulture);
        _locals.Add((specifier, symbol), alias);
        return alias;
    }

    public string ModuleMember(string? target, string symbol) => target is null || target == fromModulePath
        ? symbol : Local(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);

    public void AddPeer(string target, string symbol)
    {
        if (target == fromModulePath) return;
        AddNamed(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);
        if (!_peerExports.TryGetValue(target, out var exports))
            _peerExports[target] = exports = new SortedSet<string>(StringComparer.Ordinal);
        exports.Add(symbol);
    }

    public void CollectRequiredExports(Dictionary<string, SortedSet<string>> required)
    {
        foreach (var (path, symbols) in _peerExports)
        {
            if (!required.TryGetValue(path, out var exports))
                required[path] = exports = new SortedSet<string>(StringComparer.Ordinal);
            exports.UnionWith(symbols);
        }
    }

    public IEnumerable<(string Specifier, IEnumerable<ImportSpecifier> Names)> Declarations()
    {
        foreach (var (specifier, symbols) in _imports)
        {
            var named = symbols.Select(exported =>
            {
                Expression exportName = exported.Length > 0 && !char.IsAsciiDigit(exported[0]) &&
                    exported.All(static c => char.IsAsciiLetterOrDigit(c) || c is '_' or '$')
                    ? new Identifier(exported)
                    : JsEmitter.Literal(exported);
                var local = Local(specifier, exported);
                return local == exported && exportName is Identifier identifier
                    ? new ImportSpecifier(identifier)
                    : new ImportSpecifier(exportName, new Identifier(local));
            });
            yield return (specifier, named);
        }
    }
}
