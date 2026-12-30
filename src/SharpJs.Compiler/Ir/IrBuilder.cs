using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 恢复的可达块内绑定原始指令的闭合类型、复制、地址与调用语义。</summary>
/// <remarks>栈合并与跨块值身份由 ILSpy 提供。一个 IL 偏移可以对应多个目标操作。</remarks>
public static partial class IrBuilder
{
    /// <summary>返回签名类型的 CIL 栈类别。需要程序集上下文的枚举和结构体由验证阶段再细分。</summary>
    public static StackType StackTypeOf(TypeInfo type)
    {
        if (type.Source is TypeSource.GenericMethodParameter or TypeSource.GenericParameter)
            return StackType.Object;
        if (TypeShapeInfo.HasByReferenceShape(type)) return StackType.ManagedRef;
        if (TypeShapeInfo.IsPointer(type) || TypeShapeInfo.IsFunctionPointer(type)) return StackType.NativeInt;
        return TypeShapeInfo.PrimitiveCode(type) switch
        {
            PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Char or PrimitiveTypeCode.SByte or PrimitiveTypeCode.Byte
                or PrimitiveTypeCode.Int16 or PrimitiveTypeCode.UInt16 or PrimitiveTypeCode.Int32 or PrimitiveTypeCode.UInt32
                => StackType.Int32,
            PrimitiveTypeCode.Int64 or PrimitiveTypeCode.UInt64 => StackType.Int64,
            PrimitiveTypeCode.IntPtr or PrimitiveTypeCode.UIntPtr => StackType.NativeInt,
            PrimitiveTypeCode.Single or PrimitiveTypeCode.Double => StackType.Float64,
            PrimitiveTypeCode.TypedReference => StackType.ValueType,
            _ => StackType.Object
        };
    }

    /// <summary>验证单个方法并构造可达基本块。验证失败时向调用方的诊断列表追加错误并返回 null。</summary>
    public static IrMethod? Build(
        AssemblySet set,
        ModuleRecord? ownerModule,
        LoadedAssembly ownerAssembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType,
        MethodDefinitionHandle handle,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        Instantiation? instantiation = null)
    {
        using var frontend = new StructuredMethodPipeline(set, bindings);
        var scope = new LoweringScope(new ExternalMembers(formatter, diagnostics), moduleByType, bindings, diagnostics);
        return BuildInScope(set, ownerModule, ownerAssembly, handle, formatter, scope, frontend, instantiation);
    }

    /// <summary>在同一次发射中共享名称、源位置和已解析的内联模板。参数槽替换只属于当前调用。</summary>
    internal sealed class LoweringScope(ExternalMembers external,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> moduleByType, BindingTable bindings,
        List<Diagnostic> diagnostics, IReadOnlySet<string>? moduleNames = null, SourceSymbols? symbols = null)
    {
        internal IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> ModuleByType { get; } = moduleByType;
        internal BindingTable Bindings { get; } = bindings;
        internal List<Diagnostic> Diagnostics { get; } = diagnostics;
        public SourceSymbols? Symbols { get; } = symbols;
        public IReadOnlySet<string>? ModuleNames { get; } = moduleNames;
        /// <summary>
        /// 每个槽实际生成转发桥的类型。为 null 表示没有闭包信息，接口调用只按声明位置决定是否分派。
        /// </summary>
        public ILookup<string, ReceiverLimit>? DispatchBridges { get; init; }
        internal IReadOnlyDictionary<string, TypeInfo>? TypeTests { get; init; }
        internal Reachability.FrameworkBodies? FrameworkBodies { get; init; }
        internal ExternalMembers External { get; } = external;
        private Dictionary<(string Source, int Arity, bool Alias), InlineTemplate>? _templates;
        private Dictionary<(LoadedAssembly, TypeDefinitionHandle, string), EnumDescriptor>? _enums;

        internal EnumDescriptor EnumTable(TypeNameFormatter formatter,
            (LoadedAssembly Assembly, TypeDefinitionHandle Definition, TypeInfo Storage) definition, TypeInfo type)
        {
            var tag = TypeFacts.RuntimeTypeTag(type);
            var key = (definition.Assembly, definition.Definition, tag);
            _enums ??= [];
            if (!_enums.TryGetValue(key, out var table))
                _enums.Add(key, table = EnumMetadata(formatter, definition, tag));
            return table;
        }

        public bool TryGetTemplate(string source, int arity, bool alias, out InlineTemplate template, out string error)
        {
            var key = (source, arity, alias);
            _templates ??= [];
            if (_templates.TryGetValue(key, out template!))
            {
                error = string.Empty;
                return true;
            }
            if (!InlineTemplate.TryParse(source, arity, out template, out error, alias)) return false;
            _templates.Add(key, template);
            return true;
        }
    }
}
