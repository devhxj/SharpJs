using System.Globalization;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>按模块路径记录跨模块导出请求，按 ES 模块说明符合并导入并分配局部别名。</summary>
/// <remarks>别名只在导入方有效。回传给声明方的名称必须保持原始导出拼写。</remarks>
internal sealed class ModuleImports(string fromModulePath)
{
    private readonly SortedDictionary<string, SortedSet<string>> _imports = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SortedSet<string>> _peerExports = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Specifier, string Export), string> _locals = new();
    private readonly HashSet<string> _usedNames = new(StringComparer.Ordinal);

    // 类在归属确定前仍通过模块契约引用字段和私有函数。合并后保留本地依赖，
    // 特别是 stsfld 和 ldsflda 共享的 setter，但不暴露这些名字给其他模块。
    internal HashSet<string> LocalReferences { get; } = new(StringComparer.Ordinal);
    public bool HasImports => _imports.Count > 0;

    public bool Reserved(string name) => _usedNames.Contains(name) || _imports.Values.Any(set => set.Contains(name));

    public void Reserve(string name) => _usedNames.Add(name);

    private void AddNamed(string specifier, string symbol)
    {
        if (!_imports.TryGetValue(specifier, out var symbols))
            _imports[specifier] = symbols = new SortedSet<string>(StringComparer.Ordinal);
        symbols.Add(symbol);
    }

    // Allocate only after declarations and parameters have been reserved.
    public string Local(string specifier, string symbol)
    {
        if (_locals.TryGetValue((specifier, symbol), out var existing)) return existing;
        // Only the export's spelling and the local scope determine its alias.
        var stem = JsIdentifier.CanBindImport(symbol) ? symbol : JsIdentifier.ModuleMember(symbol);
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
        if (target == fromModulePath)
        {
            // 同一模块中的自举调用和合并后的类都依赖本地声明，不能被恢复为另一函数的局部函数。
            LocalReferences.Add(symbol);
            return;
        }
        AddNamed(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);
        if (!_peerExports.TryGetValue(target, out var exports))
            _peerExports[target] = exports = new SortedSet<string>(StringComparer.Ordinal);
        exports.Add(symbol);
    }

    // 类型尚未分配到文件时只记录目标路径。合并后再计算相对地址和本地别名。
    public void Include(ModuleImports source)
    {
        _usedNames.UnionWith(source._usedNames);
        foreach (var (path, names) in source._peerExports)
            foreach (var name in names)
                AddPeer(path, name);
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
