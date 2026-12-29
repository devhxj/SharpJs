using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>将构建期生成的白名单连接到本次编译打开的内部映像。应用程序集不提供规则。</summary>
public static partial class BindingScanner
{
    // 声明对象对应唯一 MVID。跨编译只保留声明身份和与读取器无关的条目。
    private readonly record struct PreparedMember(BindingEntry Entry, ModuleExport? Export);
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BindingDeclarations, PreparedMember[]> Prepared = new();
    public const string InlineAttributeFullName = ContractNames.ESInlineAttribute;
    public const string CoreWebAssemblyFileName = ContractNames.WebAssembly + ".dll";
    public const string BclAssemblyFileName = WhiteList.AssemblyName + ".dll";

    /// <summary>只读取与生成表的程序集名和 MVID 一致的映像。拒绝把应用中的同名类型作为实现。</summary>
    public static BindingTable LoadBuiltIns(AssemblySet set, List<Diagnostic> diagnostics)
    {
        var entries = new List<BindingEntry>();
        var sources = new Dictionary<LoadedAssembly, BindingDeclarations>();
        var operations = new Dictionary<Ir.RuntimeOp, SelfHostedBinding>();
        foreach (var (assembly, source) in LoadAssemblies(set, diagnostics))
        {
            sources.Add(assembly, source);
            try
            {
                entries.AddRange(Attach(assembly, source, operations));
            }
            catch (InvalidDataException ex)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, ex.Message));
            }
        }
        return new BindingTable(entries) { Sources = sources, Operations = operations };
    }

    internal static void ValidateDefaultFactories(BindingTable table, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var defaults = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in table.Entries)
        {
            if (entry.DefaultValueFor is not { } type || entry.SelfHosted is not { } implementation) continue;
            // 简单程序集名忽略大小写，类型名保持元数据中的大小写。
            var scope = entry.TargetAssembly ?? string.Empty;
            if (!defaults.TryGetValue(scope, out var types)) defaults[scope] = types = new(StringComparer.Ordinal);
            var method = implementation.Assembly.Metadata.GetMethodDefinition(implementation.Handle);
            var signature = method.DecodeSignature(formatter, Instantiation.Empty);
            if (!BindingDeclarations.IsDefaultFactory(type, entry.FullSignature, signature))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 需要无参工厂或按泛型参数顺序逐项构造的工厂：{implementation.SourceName}。"));
            else if (!types.Add(type))
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                    $"DefaultValueFor 重复声明类型 {type} 的默认值工厂。"));
        }
    }

    /// <summary>将声明令牌连接到当前读取器。同名导出在使用方分配局部别名。</summary>
    internal static List<BindingEntry> Attach(LoadedAssembly assembly, BindingDeclarations source,
        Dictionary<Ir.RuntimeOp, SelfHostedBinding>? operations = null)
    {
        var implementations = new Dictionary<ModuleExport, SelfHostedBinding>();
        SelfHostedBinding Resolve(ModuleExport export)
        {
            if (implementations.TryGetValue(export, out var known)) return known;
            var handle = (MethodDefinitionHandle)MetadataTokens.EntityHandle(export.Token);
            var method = assembly.Metadata.GetMethodDefinition(handle);
            var name = $"{assembly.Name}::{assembly.TypeName(method.GetDeclaringType())}.{assembly.Metadata.GetString(method.Name)}";
            if (!JsIdentifier.CanBindImport(export.ExportName))
                throw new InvalidDataException($"Invalid Import export '{export.ExportName}' for {name}.");
            return implementations[export] = new(assembly, handle, export.Token, export.ExportName, export.ModulePath, name);
        }

        // 两个索引共用当前编译的实现对象。跨编译缓存仅含不可变的声明，不持有映像或读取器。
        if (operations != null)
            foreach (var (key, export) in source.Operations)
                operations.Add(key, Resolve(export));
        var members = Prepared.GetValue(source, Prepare);
        var entries = new List<BindingEntry>(members.Length);
        foreach (var (entry, export) in members)
            entries.Add(export == null ? entry : entry with { SelfHosted = Resolve(export) });
        return entries;
    }

    private static PreparedMember[] Prepare(BindingDeclarations source)
    {
        var members = new PreparedMember[source.Members.Count];
        int index = 0;
        foreach (var row in source.Members)
        {
            var export = row.Implementation?.ExportName ?? string.Empty;
            var target = row.InlineTemplate;
            // 短别名只从当前声明程序集补足宿主对象，已限定的目标保持原样。
            if (row.Kind == BindingKind.Alias && target != null && !target.Contains('.') &&
                SignatureTemplate.TryParse(row.Signature, true, out var signature) && !signature.IsInstance &&
                FindTypeAlias(source.Types, signature.DeclaringTypeBase) is { } owner)
                target = owner + "." + target;
            var entry = new BindingEntry(row.Signature, export,
                row.Note ?? string.Empty, row.DifferentialCase ?? string.Empty,
                Kind: row.Kind, InlineTemplate: target)
            {
                Scope = row.CompilerGenerated ? BindingScope.CompilerGenerated :
                    row.TargetAssembly != null ? BindingScope.Explicit : BindingScope.Framework,
                TargetAssembly = row.TargetAssembly,
                ExtraArguments = row.ExtraArguments,
                ResultDefinition = row.ResultDefinition,
                Comparison = row.Comparison,
                OutDefault = row.OutDefault,
                RawStack = row.RawStack,
                DefaultValueFor = row.DefaultValueFor,
                RuntimeOperation = row.Operation,
                ExceptionConstructor = row.Operation == Ir.RuntimeOp.NewException
                    ? WhiteList.Exceptions.GetValueOrDefault(row.Signature) : null
            };
            members[index++] = new(entry, row.Implementation);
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
