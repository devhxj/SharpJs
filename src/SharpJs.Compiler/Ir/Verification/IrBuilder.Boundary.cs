using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>直接调用、取址和动态登记共用模块的真实入口。私有函数及自举实现只接收托管值。</summary>
    internal static IrModuleCallTarget ModuleCall(ModuleRecord module, MethodDefinitionHandle handle, Instantiation instance,
        MethodSignature<TypeInfo> signature, TypeNameFormatter formatter, StructProjection structures, bool producer, bool cross)
    {
        var method = module.Assembly.Metadata.GetMethodDefinition(handle);
        var name = module.Symbols.ManagedEntry(handle) ?? module.Symbols.Method(handle, instance.MethodArgs);
        var exported = !producer && ModuleRecord.IsExport(method);
        // 擦除的泛型导出只有一个 JS 入口。闭合调用方不能为这个入口凭空增加结构体转换。
        var structs = exported && method.GetGenericParameters().Count == 0 ? structures : null;
        var result = MarshallingTable.Boundary(signature.ReturnType, formatter, structs);
        var parameters = signature.ParameterTypes.Select(p => MarshallingTable.Boundary(p, formatter, structs)).ToImmutableArray();
        return new(module.Assembly, handle, name, cross ? module.OutputPath : null, cross, result, parameters)
        {
            IsBoundary = exported,
            Web = exported && parameters.Any(p => p.StructLayout != null) ? new WebSignature(parameters, result, 0)
                : exported && result.NeedsBoundaryWrapper ? new WebSignature([], result, 0) : null
        };
    }

    /// <summary>从闭合类型计算边界转换。JS 调用托管回调时，参数和返回值的转换方向与托管调用宿主相反。</summary>
    /// <remarks>只有入站数组需要创建托管布局。桥接方法与委托也必须登记该布局和元素的值复制规则。</remarks>
    internal readonly record struct BoundaryContext(AssemblySet Set, ILAstSession Session, LoadedAssembly OwnerAssembly,
        TypeNameFormatter Formatter, BindingTable Bindings, LoweringScope Scope)
    {
        internal MarshalSpec Inbound(TypeInfo type, MarshalSpec spec)
        {
            if (!TypeShapeInfo.IsSZArray(type, out var element)) return spec;
            return InboundArray(this, element, spec, out var error) ??
                throw new StructuredMethodPipeline.TranslationFailure($"{type.Display} {error}");
        }

        private MarshalSpec Outbound(TypeInfo type) => MarshallingTable.Boundary(type, Formatter, Session.Structs);
        private MarshalSpec Inbound(TypeInfo type) => Inbound(type, Outbound(type));

        internal WebSignature Call(MethodSignature<TypeInfo> signature, int offset = 0,
            ImmutableArray<HostArgument> arguments = default) =>
            new([.. signature.ParameterTypes.Select(Outbound)], Inbound(signature.ReturnType), offset, arguments);

        internal WebSignature Callback(MethodSignature<TypeInfo> signature) =>
            new([.. signature.ParameterTypes.Select(Inbound)], Outbound(signature.ReturnType), 0);
    }
}
