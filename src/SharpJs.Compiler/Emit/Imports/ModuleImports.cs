using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

/// <summary>按模块路径记录跨模块导出请求，按 ES 模块说明符合并导入并分配局部别名。</summary>
/// <remarks>别名只在导入方有效。回传给声明方的名称必须保持原始导出拼写。</remarks>
internal sealed class ModuleImports(string fromModulePath)
{
    private readonly SortedDictionary<string, SortedSet<string>> _imports = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SortedSet<string>> _peerExports = new(StringComparer.Ordinal);
    private readonly HashSet<(string Source, string Name)> _external = [];
    private readonly HashSet<string> _evaluations = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Specifier, string Export), string> _locals = new();
    private readonly JsNameScope _bindings = new();
    private readonly HashSet<string> _parameters = new(StringComparer.Ordinal);
    // 类型要到文件归属确定后才有说明符，收集阶段以闭合类型键标识它。其他依赖用相对输出根的路径。
    private readonly HashSet<(string? Source, string Symbol, string Parameter)> _shadows = [];
    private IrMethod? _caller;
    private IrMethod? _outer;

    // 类在归属确定前仍通过模块契约引用字段和私有函数。合并后保留本地依赖，
    // 特别是 stsfld 和 ldsflda 共享的 setter，但不暴露这些名字给其他模块。
    internal HashSet<string> LocalReferences { get; } = new(StringComparer.Ordinal);
    public bool HasImports => _imports.Count > 0;
    internal IEnumerable<string> Dependencies => _peerExports.Keys.Concat(_evaluations);
    internal IReadOnlySet<string> DeclaredNames => _bindings.Names;

    public bool Reserved(string name) => _bindings.Contains(name);
    public bool CapturesType(string key, string name) => _shadows.Contains((null, key, name));

    public void Reserve(string name) => _bindings.Reserve(name);

    public string ReserveDeclaration(string stem) =>
        _bindings.AllocateNumbered(stem, unavailable: _parameters.Contains);

    /// <summary>只在实际使用某个依赖的词法范围内检查遮蔽。恢复的局部函数也能看到外层参数。</summary>
    internal readonly struct MethodScope : IDisposable
    {
        private readonly ModuleImports imports;

        internal MethodScope(ModuleImports imports, IrMethod method, IrMethod? outer)
        {
            this.imports = imports;
            imports._caller = method;
            imports._outer = outer;
            foreach (var parameter in method.Parameters) imports._parameters.Add(parameter.Name);
        }

        public void Dispose() => imports._caller = imports._outer = null;
    }

    public void UseType(string key) => Observe(null, key);

    private void Observe(string? source, string symbol)
    {
        if (_caller == null) return;
        foreach (var parameter in _caller.Parameters) _shadows.Add((source, symbol, parameter.Name));
        if (_outer != null)
            foreach (var parameter in _outer.Parameters) _shadows.Add((source, symbol, parameter.Name));
    }

    private void AddNamed(string specifier, string symbol)
    {
        if (!_imports.TryGetValue(specifier, out var symbols))
            _imports[specifier] = symbols = new SortedSet<string>(StringComparer.Ordinal);
        symbols.Add(symbol);
    }

    /// <summary>所有使用方合并后先保留可直用的导出名，避免先看到的别名抢占其他导入的原名。</summary>
    public void BindImports(IReadOnlyDictionary<string, ModuleSymbol> types)
    {
        var unavailable = new HashSet<(string Specifier, string Export, string Name)>();
        foreach (var (source, symbol, parameter) in _shadows)
        {
            if (source != null) unavailable.Add((Specifier(source), symbol, parameter));
            else if (types.TryGetValue(symbol, out var type) && type.Module != fromModulePath)
                unavailable.Add((JsNaming.RelativeSpecifier(fromModulePath, type.Module), type.Name, parameter));
        }
        var symbols = _imports.SelectMany(pair => pair.Value.Select(symbol => (Specifier: pair.Key, Export: symbol)))
            .OrderByDescending(static item => JsIdentifier.CanBind(item.Export));
        foreach (var (key, name) in _bindings.DeclareNumbered(symbols, static item =>
            JsIdentifier.CanBind(item.Export) ? item.Export : JsIdentifier.Escape(item.Export),
            unavailable: (item, name) => unavailable.Contains((item.Specifier, item.Export, name))))
            _locals.Add(key, name);
    }

    // 在渲染阶段创建别名会漏写 import 声明。所有使用方只能读取绑定阶段的决定。
    private string Local(string specifier, string symbol) => _locals[(specifier, symbol)];

    public string ModuleMember(string? target, string symbol) => target is null || target == fromModulePath
        ? symbol : Local(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);

    // 外部说明符不产生本地导出请求。类型移到共享文件后，相对路径需要按最终归属重新计算。
    private string Specifier(string source) => source.StartsWith("./", StringComparison.Ordinal)
        ? JsNaming.RelativeSpecifier(fromModulePath, source[2..]) : source;

    public void AddExternal(string source, string name)
    {
        Observe(source, name);
        if (_external.Add((source, name))) AddNamed(Specifier(source), name);
    }

    public string ImportedName(string source, string name) => Local(Specifier(source), name);

    // 共享类已由归属计划直接导出，无需额外请求末尾的 export 声明。
    public void AddType(string target, string symbol) => AddNamed(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);

    /// <summary>动态调用在求值时登记函数。只依赖模块初始化，不能为了制造导入而导出私有名称。</summary>
    public void Evaluate(string target)
    {
        if (target == fromModulePath || !_evaluations.Add(target)) return;
        if (fromModulePath.Length != 0)
            _imports.TryAdd(JsNaming.RelativeSpecifier(fromModulePath, target), new SortedSet<string>(StringComparer.Ordinal));
    }

    public void AddPeer(string target, string symbol)
    {
        if (target == fromModulePath)
        {
            // 同一模块中的自举调用和合并后的类都依赖本地声明，不能被恢复为另一函数的局部函数。
            LocalReferences.Add(symbol);
            return;
        }
        Observe("./" + target, symbol);
        AddNamed(JsNaming.RelativeSpecifier(fromModulePath, target), symbol);
        if (!_peerExports.TryGetValue(target, out var exports))
            _peerExports[target] = exports = new SortedSet<string>(StringComparer.Ordinal);
        exports.Add(symbol);
    }

    // 类型尚未分配到文件时只记录目标路径。合并后再计算相对地址和本地别名。
    public void Include(ModuleImports source)
    {
        foreach (var name in source._bindings.Names) Reserve(name);
        _parameters.UnionWith(source._parameters);
        _shadows.UnionWith(source._shadows);
        foreach (var path in source._evaluations) Evaluate(path);
        foreach (var (external, name) in source._external) AddExternal(external, name);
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
                Expression exportName = JsIdentifier.IsIdentifierName(exported)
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
