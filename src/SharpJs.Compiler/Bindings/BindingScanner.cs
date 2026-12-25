using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Metadata-driven scanner for declarative <c>[ESBinding]</c> (<c>Import</c>/<c>Inline</c>/<c>Alias</c>/<c>Discard</c>),
/// <c>[ESBindingType]</c> and host contracts from framework or explicitly supplied binding assemblies.
/// Never loads or executes binding assemblies (GOAL D3, D8, §8).
/// </summary>
public static class BindingScanner
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<string, string> ExportStems = new();
    public const string BindingAttributeFullName = BindingDeclarations.MemberAttribute;
    public const string BindingTypeAttributeFullName = BindingDeclarations.TypeAttribute;
    public const string InlineAttributeFullName = "SharpJs.Web.ESInlineAttribute";
    public const string HostAttributeFullName = BindingDeclarations.HostAttribute;
    public const string CoreWebAssemblyFileName = "SharpJs.Web.dll";
    public const string CoreBindingsAssemblyFileName = "SharpJs.Bindings.Core.dll";
    public const string CoreRuntimeAssemblyFileName = RuntimeModuleCatalog.AssemblyName + ".dll";

    public static string? FindCoreWebPath() => FindAdjacentAssembly(CoreWebAssemblyFileName);

    public static string? FindCoreBindingsPath() => FindAdjacentAssembly(CoreBindingsAssemblyFileName);

    public static string? FindCoreRuntimePath() => FindAdjacentAssembly(CoreRuntimeAssemblyFileName);

    private static string? FindAdjacentAssembly(string fileName)
    {
        var compilerDir = Path.GetDirectoryName(typeof(BindingScanner).Assembly.Location);
        if (!string.IsNullOrEmpty(compilerDir))
        {
            var nextToCompiler = Path.Combine(compilerDir, fileName);
            if (File.Exists(nextToCompiler)) return nextToCompiler;
        }
        var inBaseDir = Path.Combine(AppContext.BaseDirectory, fileName);
        return File.Exists(inBaseDir) ? inBaseDir : null;
    }

    public static BindingTable LoadAndScan(
        AssemblySet set,
        BindingTable baseTable,
        TypeNameFormatter formatter,
        List<Diagnostic> diagnostics,
        IEnumerable<string>? extraBindingAssemblyPaths = null,
        bool includeCoreBindings = true)
    {
        var paths = new List<string>();
        // Runtime code needs the host projections even with a caller-supplied BCL table.
        if (FindCoreRuntimePath() is { } runtimePath)
            paths.Add(runtimePath);
        if (FindCoreWebPath() is { } webPath)
            paths.Add(webPath);
        if (includeCoreBindings && FindCoreBindingsPath() is { } corePath)
            paths.Add(corePath);
        if (extraBindingAssemblyPaths is not null)
            paths.AddRange(extraBindingAssemblyPaths);

        var loaded = new List<LoadedAssembly>();
        foreach (var path in paths)
        {
            if (!File.Exists(path))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, $"找不到指定的绑定程序集：{path}。"));
                continue;
            }
            var asm = set.LoadFile(path);
            // AssemblySet unifies by simple name. An input with the same assembly
            // name must not silently become the selected binding producer.
            if (!ModuleOutputPath.Comparer.Equals(asm.Path, Path.GetFullPath(path)))
            {
                using var requested = LoadedAssembly.Open(path);
                if (asm.Metadata.GetGuid(asm.Metadata.GetModuleDefinition().Mvid) !=
                    requested.Metadata.GetGuid(requested.Metadata.GetModuleDefinition().Mvid))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"绑定程序集 {path} 与已加载的同名程序集 {asm.Path} 不一致。"));
                    continue;
                }
            }
            if (!loaded.Contains(asm))
                loaded.Add(asm);
        }

        var discoveredEntries = new List<BindingEntry>();
        var discoveredTypes = new List<string>();
        var usedExportNames = new HashSet<string>(StringComparer.Ordinal);
        var hosts = new HostBindings(baseTable.Hosts);
        foreach (var asm in loaded)
        {
            try
            {
                var (entries, types) = ScanAssembly(asm, formatter, usedExportNames, hosts);
                // Built-in runtime mappings are defaults. A caller may explicitly
                // refuse or replace them. Explicit extra producers still win last.
                if (RuntimeModuleCatalog.IsRuntimeAssembly(asm))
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
        var defaults = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in table.Entries)
        {
            if (entry.DefaultValueFor is not { } type || entry.SelfHosted is not { } implementation) continue;
            var method = implementation.Assembly.Metadata.GetMethodDefinition(implementation.Handle);
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            if (string.IsNullOrWhiteSpace(type) || !signature.ParameterTypes.IsEmpty ||
                signature.GenericParameterCount != 0 || signature.ReturnType.Display == "void")
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 需要有效类型名和无参、非泛型、有返回值的静态方法：{implementation.SourceName}。"));
            else if (!defaults.Add(type))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 重复声明类型 {type} 的默认值工厂。"));
        }
        return table;
    }

    public static (List<BindingEntry> Entries, List<string> RuntimeTypes) ScanAssembly(
        LoadedAssembly assembly,
        TypeNameFormatter formatter,
        HashSet<string>? usedExportNames = null)
        => ScanAssembly(assembly, formatter, usedExportNames, null);

    private static (List<BindingEntry> Entries, List<string> RuntimeTypes) ScanAssembly(
        LoadedAssembly assembly, TypeNameFormatter formatter, HashSet<string>? usedExportNames, HostBindings? hosts)
    {
        var entries = new List<BindingEntry>();
        var metadata = assembly.Metadata;
        var source = WhiteList.Find(assembly.Name, metadata.GetGuid(metadata.GetModuleDefinition().Mvid))
            ?? BindingDeclarations.Read(assembly, formatter);
        if (source.HostTypes.Count > 0) hosts?.Add(assembly, source);
        usedExportNames ??= new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in source.Members)
        {
            var handle = (MethodDefinitionHandle)MetadataTokens.EntityHandle(row.Token);
            var method = metadata.GetMethodDefinition(handle);
            var sourceName = $"{assembly.Name}::{assembly.TypeName(method.GetDeclaringType())}.{metadata.GetString(method.Name)}";
            var export = string.Empty;
            SelfHostedBinding? implementation = null;
            var target = row.Target;
            if (row.Kind == BindingKind.Import)
            {
                var stem = ExportStems.GetValue(row.Signature, JsNaming.HashName);
                export = stem;
                for (var suffix = 2; !usedExportNames.Add(export); suffix++)
                    export = stem + "_" + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture);
                implementation = new(assembly, handle, row.Token, export, sourceName);
            }
            else if (row.Kind == BindingKind.Alias && target != null && !target.Contains('.') &&
                SignatureTemplate.TryParse(row.Signature, true, out var signature) &&
                source.Types.GetValueOrDefault(signature.DeclaringTypeBase) is { } owner)
                target = owner + "." + target;
            entries.Add(new BindingEntry(row.Signature, export, string.Empty,
                row.Note ?? $"Self-hosted binding ({sourceName}).", row.DifferentialCase ?? string.Empty,
                row.Kind == BindingKind.Discard ? BindingStatus.Refused : BindingStatus.Bound,
                SelfHosted: implementation, Kind: row.Kind, InlineTemplate: target)
            {
                DefaultValueFor = row.DefaultValueFor,
                CompileOperation = row.Operation,
                ExceptionConstructor = row.Operation == Ir.RuntimeOp.NewException
                    ? WhiteList.Exceptions.GetValueOrDefault(row.Signature) : null
            });
        }
        return (entries, [.. source.Types.Keys]);
    }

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
