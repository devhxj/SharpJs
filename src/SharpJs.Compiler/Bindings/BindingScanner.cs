using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Metadata-driven scanner for declarative <c>[Jazor(Op.*)]</c> (<c>Discard</c>/<c>Allowed</c>/<c>Alias</c>/<c>Import</c>/<c>Inline</c>/<c>Compile</c>)
/// and host contracts from framework or explicitly supplied binding assemblies.
/// Never loads or executes binding assemblies (GOAL D3, D8, §8).
/// </summary>
public static partial class BindingScanner
{
    // 声明对象对应唯一 MVID。跨编译只保留导出名前缀和与读取器无关的条目。
    private readonly record struct PreparedMember(BindingEntry Entry, int Token, string SourceName);
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BindingDeclarations, PreparedMember[]> Prepared = new();
    public const string BindingAttributeFullName = BindingDeclarations.JazorAttribute;
    public const string BindingTypeAttributeFullName = BindingDeclarations.JazorAttribute;
    public const string InlineAttributeFullName = ContractNames.ESInlineAttribute;
    public const string HostAttributeFullName = BindingDeclarations.HostAttribute;
    public const string CoreWebAssemblyFileName = ContractNames.WebAssembly + ".dll";
    public const string CoreBindingsAssemblyFileName = ContractNames.CoreBindingsAssembly + ".dll";
    public const string CoreRuntimeAssemblyFileName = RuntimeModuleCatalog.AssemblyName + ".dll";

    /// <summary>依次合并运行时、宿主、可选的核心绑定与调用方指定的程序集，收集无效声明的诊断。</summary>
    public static BindingTable LoadAndScan(
        AssemblySet set,
        BindingTable baseTable,
        TypeNameFormatter formatter,
        List<Diagnostic> diagnostics,
        IEnumerable<string>? extraBindingAssemblyPaths = null,
        bool includeCoreBindings = true)
    {
        var loaded = LoadAssemblies(set, diagnostics, extraBindingAssemblyPaths, includeCoreBindings);
        var discoveredEntries = new List<BindingEntry>();
        var discoveredTypes = new List<string>();
        var usedExportNames = new HashSet<string>(StringComparer.Ordinal);
        var hosts = new HostBindings(baseTable.Hosts);
        foreach (var asm in loaded)
        {
            try
            {
                var (entries, types) = ScanAssembly(asm, formatter, usedExportNames, hosts);
                // Built-in runtime and core mappings are defaults. A caller may explicitly
                // refuse or replace them. Explicit extra producers still win last.
                if (RuntimeModuleCatalog.IsRuntimeAssembly(asm) || asm.Name == ContractNames.CoreBindingsAssembly)
                    discoveredEntries.AddRange(entries.Where(row => !baseTable.TryGet(row.FullSignature, out _)));
                else
                    discoveredEntries.AddRange(entries);
                discoveredTypes.AddRange(types);
            }
            catch (InvalidDataException ex)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, ex.Message));
            }
        }
        var table = baseTable.Merge(discoveredEntries, discoveredTypes, hosts);
        // 同一签名可能已经被后加载的程序集覆盖。只有合并后仍可见的工厂才参与判重。
        ValidateDefaultFactories(table, formatter, diagnostics);
        return table;
    }

    private static void ValidateDefaultFactories(BindingTable table, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var defaults = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in table.Entries)
        {
            if (entry.DefaultValueFor is not { } type || entry.SelfHosted is not { } implementation) continue;
            var method = implementation.Assembly.Metadata.GetMethodDefinition(implementation.Handle);
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            if (!BindingDeclarations.IsDefaultFactory(type, signature))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 需要有效类型名和无参、非泛型、有返回值的静态方法：{implementation.SourceName}。"));
            else if (!defaults.Add(type))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 重复声明类型 {type} 的默认值工厂。"));
        }
    }

    /// <summary>解析单个生产程序集。跨程序集共享 usedExportNames 时，按扫描顺序分配冲突后缀。</summary>
    public static (List<BindingEntry> Entries, List<string> RuntimeTypes) ScanAssembly(
        LoadedAssembly assembly,
        TypeNameFormatter formatter,
        HashSet<string>? usedExportNames = null)
        => ScanAssembly(assembly, formatter, usedExportNames, null);

    private static (List<BindingEntry> Entries, List<string> RuntimeTypes) ScanAssembly(
        LoadedAssembly assembly, TypeNameFormatter formatter, HashSet<string>? usedExportNames, HostBindings? hosts)
    {
        var source = WhiteList.Find(assembly.Name, BindingDeclarations.ModuleVersionId(assembly))
            ?? BindingDeclarations.Read(assembly, formatter);
        if (source.HostTypes.Count > 0) hosts?.Add(assembly, source);
        usedExportNames ??= new HashSet<string>(StringComparer.Ordinal);
        var members = Prepared.GetOrAdd(source, Prepare, assembly);
        var entries = new List<BindingEntry>(members.Length);
        foreach (var (entry, token, name) in members)
        {
            if (entry.Kind != BindingKind.Import)
            {
                entries.Add(entry);
                continue;
            }
            // 导出名冲突取决于扫描顺序，方法令牌也必须重新绑定到当前映像。
            var export = AllocateExport(entry.RuntimeExport, usedExportNames);
            entries.Add(entry with
            {
                RuntimeExport = export,
                SelfHosted = new(assembly, (MethodDefinitionHandle)MetadataTokens.EntityHandle(token), token, export, name)
            });
        }
        return (entries, [.. source.Types.Keys]);
    }

    private static PreparedMember[] Prepare(BindingDeclarations source, LoadedAssembly assembly)
    {
        var metadata = assembly.Metadata;
        var members = new PreparedMember[source.Members.Count];
        int index = 0;
        foreach (var row in source.Members)
        {
            var handle = (MethodDefinitionHandle)MetadataTokens.EntityHandle(row.Token);
            var method = metadata.GetMethodDefinition(handle);
            var sourceName = $"{assembly.Name}::{assembly.TypeName(method.GetDeclaringType())}.{metadata.GetString(method.Name)}";
            var export = row.Kind == BindingKind.Import ? JsNaming.HashName(row.Signature) : string.Empty;
            var target = row.Target;
            // 短别名只从当前声明程序集补足宿主对象，已限定的目标保持原样。
            if (row.Kind == BindingKind.Alias && target != null && !target.Contains('.') &&
                SignatureTemplate.TryParse(row.Signature, true, out var signature) && !signature.IsInstance &&
                FindTypeAlias(source.Types, signature.DeclaringTypeBase) is { } owner)
                target = owner + "." + target;
            var entry = new BindingEntry(row.Signature, export, string.Empty,
                row.Note ?? $"Self-hosted binding ({sourceName}).", row.DifferentialCase ?? string.Empty,
                row.Kind == BindingKind.Discard ? BindingStatus.Refused : BindingStatus.Bound,
                Kind: row.Kind, InlineTemplate: target)
            {
                DefaultValueFor = row.DefaultValueFor,
                CompileOperation = row.Operation,
                ExceptionConstructor = row.Operation == Ir.RuntimeOp.NewException
                    ? WhiteList.Exceptions.GetValueOrDefault(row.Signature) : null
            };
            members[index++] = new(entry, row.Token, sourceName);
        }
        return members;
    }

    private static string? FindTypeAlias(Dictionary<string, string?> types, string declaringTypeBase)
    {
        if (types.TryGetValue(declaringTypeBase, out var direct)) return direct;
        foreach (var (key, alias) in types)
        {
            if (alias is null) continue;
            if (BindingTable.NormalizeTypeBase(key) == declaringTypeBase) return alias;
        }
        return null;
    }

    private static string AllocateExport(string stem, HashSet<string> usedExportNames)
    {
        var export = stem;
        for (var suffix = 2; !usedExportNames.Add(export); suffix++)
            export = stem + "_" + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return export;
    }

    /// <summary>读取方法首个内联声明的模板文本。调用方在知道实参数量后再解析占位符。</summary>
    public static bool TryReadInlineAttribute(
        LoadedAssembly assembly,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        out string template)
    {
        template = string.Empty;
        var method = assembly.Metadata.GetMethodDefinition(handle);

        foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, InlineAttributeFullName))
        {
            if (!attr.ArgumentsComplete || attr.Arguments.Length < 1) return false;
            template = attr.Arguments[0] as string ?? string.Empty;
            return true;
        }
        return false;
    }
}
