using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>将构建期生成的白名单连接到本次编译打开的内部映像。应用程序集不提供规则。</summary>
public static partial class BindingScanner
{
    // 跨编译只保留声明身份和与读取器无关的条目。
    private readonly record struct PreparedMember(BindingEntry Entry, ModuleExport? Export);
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BindingDeclarations, PreparedMember[]> Prepared = new();
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BindingDeclarations,
        Dictionary<RuntimeOp, (InlineTemplate, int)>> Templates = new();
    public const string InlineAttributeFullName = ContractNames.SnippetAttribute;
    public const string CoreWebAssemblyFileName = ContractNames.WebAssembly + ".dll";
    public const string BclAssemblyFileName = WhiteList.AssemblyName + ".dll";

    /// <summary>核实版本和实现签名。生产者仅从工具目录加载，应用中的同名类型不能替代实现。</summary>
    public static BindingTable LoadBuiltIns(AssemblySet set, List<Diagnostic> diagnostics)
    {
        var entries = new List<BindingEntry>();
        var sources = new Dictionary<LoadedAssembly, LinkedProducer>();
        var formatter = new TypeNameFormatter(set);
        var operations = new Dictionary<RuntimeOp, SelfHostedBinding>();
        var templates = new Dictionary<RuntimeOp, (InlineTemplate, int)>();
        foreach (var (assembly, source) in LoadAssemblies(set, formatter, diagnostics))
        {
            try
            {
                var linked = Attach(assembly, source, formatter);
                foreach (var (key, rule) in linked.InlineOperations) templates.Add(key, rule);
                sources.Add(assembly, linked);
                entries.AddRange(linked.Entries);
                foreach (var (key, method) in linked.Operations) operations.Add(key, method);
            }
            catch (InvalidDataException ex)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, ex.Message));
            }
        }
        return new BindingTable(entries) { Sources = sources, Operations = operations, InlineOperations = templates };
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

    /// <summary>绑定到当前映像。只有在整个生产者核实之后才将结果交给模块目录与操作索引。</summary>
    internal static LinkedProducer Attach(LoadedAssembly assembly, BindingDeclarations source, TypeNameFormatter formatter)
    {
        var producer = new LinkedProducer(ReferenceEquals(source, WhiteList.Bcl))
        {
            InlineOperations = Templates.GetValue(source, static s => s.InlineOperations.ToDictionary(
                p => p.Key, p => (InlineTemplate.Required(p.Value.Source, p.Value.Arity), p.Value.Arity)))
        };
        var definitions = producer.ResolveModules(assembly, source.Modules, formatter);
        var implementations = new Dictionary<ModuleExport, SelfHostedBinding>();
        SelfHostedBinding Resolve(ModuleExport export)
        {
            if (implementations.TryGetValue(export, out var known)) return known;
            if (!definitions.TryGetValue(export.Method, out var target))
                throw new InvalidDataException($"找不到自举实现 {export.Method}（{assembly.Path}）。");
            var (module, handle) = target;
            var method = assembly.Metadata.GetMethodDefinition(handle);
            var name = $"{assembly.Name}::{export.Method.Type}.{export.Method.Name}";
            if (module.Path != export.ModulePath || !JsIdentifier.IsIdentifierName(export.ExportName) ||
                module.Names.TryGetValue(handle, out var alias) && alias != export.ExportName)
                throw new InvalidDataException($"Invalid Import export '{export.ExportName}' for {name}.");
            // 自举方法可以用 Import 显式指定导出，私有方法还需固定其重载名。
            if ((method.Attributes & System.Reflection.MethodAttributes.MemberAccessMask) != System.Reflection.MethodAttributes.Public ||
                export.Method.Name != export.ExportName)
                module.Names[handle] = export.ExportName;
            return implementations[export] = new(assembly, handle, MetadataTokens.GetToken(handle), export.ExportName, export.ModulePath, name)
                { Definition = export.Method, IsBuiltIn = producer.IsBuiltIn };
        }

        foreach (var (key, export) in source.Operations)
            producer.Operations.Add(key, Resolve(export));
        foreach (var (entry, export) in Prepared.GetValue(source, Prepare))
        {
            if (export == null) producer.Entries.Add(entry);
            else
            {
                var impl = Resolve(export);
                producer.Entries.Add(entry with { SelfHosted = impl, SequenceArguments = SequenceArguments(entry, impl, formatter) });
            }
        }
        return producer;
    }

    // 按开放声明区分消费序列的 AddRange(IEnumerable<T>) 和保存序列本身的 Add(T)。
    // 保留托管接口参数的实现会自行调用 GetEnumerator，只有擦除为 object 的参数需要迭代边界。
    private static ImmutableArray<int> SequenceArguments(BindingEntry entry, SelfHostedBinding impl, TypeNameFormatter formatter)
    {
        if (!impl.IsBuiltIn || !SignatureTemplate.TryParse(entry.FullSignature, true, out var signature)) return [];
        ImmutableArray<TypeInfo> parameters = default;
        ImmutableArray<int>.Builder? result = null;
        for (int i = 0; i < signature.Parameters.Length; i++)
        {
            if (signature.Parameters[i].DefinitionName != typeof(IEnumerable<>).FullName) continue;
            if (parameters.IsDefault)
                parameters = impl.Assembly.Metadata.GetMethodDefinition(impl.Handle).DecodeSignature(formatter, Instantiation.Empty).ParameterTypes;
            int index = signature.IsInstance && signature.MethodName != ".ctor" ? i + 1 : i;
            if (index < parameters.Length && TypeShapeInfo.IsPrimitive(parameters[index], PrimitiveTypeCode.Object))
                (result ??= ImmutableArray.CreateBuilder<int>()).Add(i);
        }
        return result?.ToImmutable() ?? [];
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
                source.Types.GetValueOrDefault(signature.DeclaringType.DefinitionName) is { } owner)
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
                ExceptionConstructor = row.Operation == RuntimeOp.NewException
                    ? WhiteList.Exceptions.GetValueOrDefault(row.Signature) : null
            };
            members[index++] = new(entry, row.Implementation);
        }
        return members;
    }

    /// <summary>读取方法首个内联声明的模板文本。调用方在知道实参数量后再解析占位符。</summary>
    public static bool TryReadInlineAttribute(
        LoadedAssembly assembly,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        out string template) =>
        AttributeDecoder.TryReadSnippet(assembly, assembly.Metadata.GetMethodDefinition(handle), formatter, out template);
}
