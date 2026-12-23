using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// Metadata-driven scanner for declarative <c>[ESBinding]</c> (<c>Import</c>/<c>Inline</c>/<c>Alias</c>/<c>Discard</c>),
/// <c>[ESBindingType]</c>, <c>[ESInline]</c>, and <c>[ESImport]</c> contracts.
/// Never loads or executes binding assemblies (GOAL D3, D8, §8).
/// </summary>
public static class BindingScanner
{
    public const string BindingAttributeFullName = "SharpJs.Web.ESBindingAttribute";
    public const string BindingTypeAttributeFullName = "SharpJs.Web.ESBindingTypeAttribute";
    public const string ImportAttributeFullName = "SharpJs.Web.ESImportAttribute";
    public const string InlineAttributeFullName = "SharpJs.Web.ESInlineAttribute";
    public const string HostAttributeFullName = "SharpJs.Web.ESHostAttribute";
    public const string CoreWebAssemblyFileName = "SharpJs.Web.dll";
    public const string CoreBindingsAssemblyFileName = "SharpJs.Bindings.Core.dll";
    public const string CoreRuntimeAssemblyFileName = "SharpJs.Runtime.Core.dll";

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
        if (includeCoreBindings && FindCoreWebPath() is { } webPath)
            paths.Add(webPath);
        if (includeCoreBindings && FindCoreBindingsPath() is { } corePath)
            paths.Add(corePath);
        if (FindCoreRuntimePath() is { } runtimePath)
            paths.Add(runtimePath);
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
            if (!loaded.Contains(asm))
                loaded.Add(asm);
        }

        if (loaded.Count == 0) return baseTable;

        var discoveredEntries = new List<BindingEntry>();
        var discoveredTypes = new List<string>();
        var usedExportNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var asm in loaded)
        {
            var (entries, types) = ScanAssembly(asm, formatter, usedExportNames);
            discoveredEntries.AddRange(entries);
            discoveredTypes.AddRange(types);
        }
        return baseTable.Merge(discoveredEntries, discoveredTypes);
    }

    public static (List<BindingEntry> Entries, List<string> RuntimeTypes) ScanAssembly(
        LoadedAssembly assembly,
        TypeNameFormatter formatter,
        HashSet<string>? usedExportNames = null)
    {
        var entries = new List<BindingEntry>();
        var runtimeTypes = new List<string>();
        var metadata = assembly.Metadata;

        foreach (var attr in AttributeDecoder.Decode(assembly, metadata.GetAssemblyDefinition().GetCustomAttributes(), formatter, BindingTypeAttributeFullName))
        {
            if (attr.ArgumentsComplete && attr.Arguments.Length > 0 && attr.Arguments[0] is string fullTypeName && !string.IsNullOrEmpty(fullTypeName))
                runtimeTypes.Add(fullTypeName);
        }

        usedExportNames ??= new HashSet<string>(StringComparer.Ordinal);
        foreach (var typeHandle in metadata.TypeDefinitions)
        {
            var typeDef = metadata.GetTypeDefinition(typeHandle);
            foreach (var attr in AttributeDecoder.Decode(assembly, typeDef.GetCustomAttributes(), formatter, BindingTypeAttributeFullName))
            {
                if (attr.ArgumentsComplete && attr.Arguments.Length > 0 && attr.Arguments[0] is string fullTypeName && !string.IsNullOrEmpty(fullTypeName))
                    runtimeTypes.Add(fullTypeName);
            }

            var typeName = assembly.TypeName(typeHandle);
            if (AttributeDecoder.Decode(assembly, typeDef.GetCustomAttributes(), formatter, HostAttributeFullName).Any())
                runtimeTypes.Add(typeName);
            foreach (var methodHandle in typeDef.GetMethods())
            {
                var method = metadata.GetMethodDefinition(methodHandle);
                if (!method.Attributes.HasFlag(MethodAttributes.Static)) continue;

                foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, BindingAttributeFullName))
                {
                    if (!attr.ArgumentsComplete) continue;
                    var (kind, targetSig, targetExpr) = ParseBindingAttributeArgs(attr.Arguments);
                    if (string.IsNullOrWhiteSpace(targetSig)) continue;

                    var methodName = metadata.GetString(method.Name);
                    var fidelity = attr.Named.TryGetValue("FidelityNote", out var fn) && fn is string fs ? fs : $"Self-hosted binding ({assembly.Name}::{typeName}.{methodName}).";
                    var diffCase = attr.Named.TryGetValue("DifferentialCase", out var dc) && dc is string ds ? ds : string.Empty;

                    if (kind == BindingKind.Discard)
                    {
                        entries.Add(new BindingEntry(
                            targetSig,
                            string.Empty,
                            string.Empty,
                            fidelity,
                            diffCase,
                            BindingStatus.Refused,
                            Kind: BindingKind.Discard));
                        continue;
                    }

                    if (kind is BindingKind.Inline or BindingKind.Alias)
                    {
                        entries.Add(new BindingEntry(
                            targetSig,
                            string.Empty,
                            string.Empty,
                            fidelity,
                            diffCase,
                            BindingStatus.Bound,
                            Kind: kind,
                            InlineTemplate: targetExpr));
                        continue;
                    }

                    // BindingKind.Import requires a real IL method body compiled into __bindings.js.
                    if (method.RelativeVirtualAddress == 0) continue;

                    var sourceName = $"{assembly.Name}::{typeName}.{methodName}";
                    var baseExport = JsNaming.HashName(targetSig);
                    var exportName = baseExport;
                    var suffix = 2;
                    while (!usedExportNames.Add(exportName))
                        exportName = baseExport + "_" + (suffix++).ToString(System.Globalization.CultureInfo.InvariantCulture);

                    entries.Add(new BindingEntry(
                        targetSig,
                        exportName,
                        string.Empty,
                        fidelity,
                        diffCase,
                        BindingStatus.Bound,
                        SelfHosted: new SelfHostedBinding(assembly, methodHandle, MetadataTokens.GetToken(methodHandle), exportName, sourceName),
                        Kind: BindingKind.Import));
                }
            }
        }

        return (entries, runtimeTypes);
    }

    private static (BindingKind Kind, string? FullSignature, string? Target) ParseBindingAttributeArgs(System.Collections.Immutable.ImmutableArray<object?> args)
    {
        if (args.Length == 1 && args[0] is string singleSig)
            return (BindingKind.Import, singleSig, null);
        if (args.Length >= 2 && args[0] is int opVal && args[1] is string fullSig)
        {
            var kind = opVal is >= 0 and <= 3 ? (BindingKind)opVal : BindingKind.Import;
            var target = args.Length >= 3 ? args[2] as string : null;
            return (kind, fullSig, target);
        }
        return (BindingKind.Import, null, null);
    }

    public static bool TryReadImportAttribute(
        LoadedAssembly assembly,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        out string moduleSpecifier,
        out string exportName)
    {
        moduleSpecifier = string.Empty;
        exportName = string.Empty;
        var method = assembly.Metadata.GetMethodDefinition(handle);
        if (!method.Attributes.HasFlag(MethodAttributes.Static)) return false;

        foreach (var attr in AttributeDecoder.Decode(assembly, method.GetCustomAttributes(), formatter, ImportAttributeFullName))
        {
            if (!attr.ArgumentsComplete || attr.Arguments.Length < 2) return false;
            if (attr.Arguments[0] is not string mod || string.IsNullOrWhiteSpace(mod)) return false;
            if (attr.Arguments[1] is not string name || string.IsNullOrWhiteSpace(name)) return false;
            moduleSpecifier = mod;
            exportName = name;
            return true;
        }
        return false;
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
