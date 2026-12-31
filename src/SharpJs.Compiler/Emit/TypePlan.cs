using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Emit;

/// <summary>生成模块和内部类型的稳定 JS 名称，并保留公开的类型查询接口。</summary>
/// <remarks>类型判定由各阶段共享的 TypeFacts 负责。改动名称时须同时检查声明、调用与虚分派。</remarks>
public static class TypePlan
{
    /// <summary>判断 CLR 值语义。值类型仍可能使用标量、宿主或可空表示。</summary>
    public static bool IsValueType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        TypeFacts.IsValueType(set, type, formatter);

    /// <summary>识别栈原语及其 TypeRef 拼写，排除引用、void 和 typedref。</summary>
    public static bool IsPrimitiveValueType(TypeInfo type) => TypeFacts.IsPrimitiveValueType(type);

    /// <summary>判断是否需要逐字段复制，已拥有专用运行时表示的值不再复制。</summary>
    public static bool IsStructType(AssemblySet set, TypeInfo type, TypeNameFormatter formatter) =>
        TypeFacts.IsStructType(set, type, formatter);

    /// <summary>优先解析委托定义。框架引用不可解析时按程序集范围查询生成清单。</summary>
    public static bool IsDelegateType(AssemblySet set, LoadedAssembly owner, TypeInfo type, TypeNameFormatter formatter) =>
        TypeFacts.IsDelegateType(set, owner, type, formatter);

    /// <summary>按直接基类识别委托定义。</summary>
    public static bool IsDelegateDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter) =>
        TypeFacts.IsDelegateDefinition(set, assembly, handle, formatter);

    /// <summary>递归检查类型实参中是否仍有未替换的类型或方法参数。</summary>
    public static bool IsOpenGeneric(ImmutableArray<TypeInfo> typeArgs) => TypeFacts.IsOpenGeneric(typeArgs);

    /// <summary>通过定义的继承链识别结构体和枚举。</summary>
    public static bool IsValueTypeDefinition(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter) =>
        TypeFacts.IsValueTypeDefinition(set, assembly, handle, formatter);

    /// <summary>检查定义的接口标志，供分派和调用点共享。</summary>
    public static bool IsInterfaceDefinition(LoadedAssembly assembly, TypeDefinitionHandle handle) =>
        TypeFacts.IsInterfaceDefinition(assembly, handle);

    /// <summary>返回装箱和运行时类型检查共享的闭合标签。</summary>
    public static string RuntimeTypeTag(TypeInfo type) => TypeFacts.RuntimeTypeTag(type);

    /// <summary>检查程序集是否属于编译器支持的框架集合。成员仍须单独匹配绑定。</summary>
    public static bool IsFrameworkAssembly(string name) => FrameworkAssembly.IsFramework(name);

    /// <summary>按稳定顺序列出闭合类型、基类和接口标签，重复接口仅保留一次。</summary>
    public static List<string> CollectAssignableTypeTags(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle,
        TypeNameFormatter formatter, ImmutableArray<TypeInfo> typeArgs = default) =>
        TypeFacts.CollectAssignableTypeTags(set, assembly, typeHandle, formatter, typeArgs);

    /// <summary>在持有句柄的映像中解析定义或引用。无元数据身份的签名返回 false。</summary>
    public static bool TryResolve(AssemblySet set, LoadedAssembly owner, TypeInfo info, out LoadedAssembly assembly, out TypeDefinitionHandle handle) =>
        TypeFacts.TryResolve(set, owner, info, out assembly, out handle);

    /// <summary>解析需要在同一输出中生成的直接基类，并传回替换后的类型实参。</summary>
    public static bool HasDirectBaseInSameSet(AssemblySet set, LoadedAssembly assembly, TypeDefinitionHandle typeHandle,
        TypeNameFormatter formatter, out LoadedAssembly baseAsm, out TypeDefinitionHandle baseDef,
        out ImmutableArray<TypeInfo> baseTypeArgs, ImmutableArray<TypeInfo> typeArgs = default) =>
        TypeFacts.HasDirectBaseInSameSet(set, assembly, typeHandle, formatter, out baseAsm, out baseDef, out baseTypeArgs, typeArgs);

    /// <summary>可达性、验证和依赖图引用闭合类型身份。转义和拼接 JS 片段会丢失命名空间和实参边界。</summary>
    internal static string InternalTypeKey(LoadedAssembly assembly, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> typeArgs) =>
        "[" + assembly.Name + "]" + assembly.TypeName(handle) + Instantiation.ArgumentsKey(typeArgs);

    /// <summary>仅闭合的具名定义有与托管 newobj 相同的声明身份。数组和开放参数不得按显示名猜测。</summary>
    internal static string? ClosedTypeKey(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type.IsNamed && !TypeFacts.IsOpenGeneric(type.Args) &&
        TypeFacts.TryResolve(set, owner, type, out var image, out var definition)
            ? InternalTypeKey(image, definition, type.Args) : null;

    /// <summary>类声明保留 TypeDef 的简单名称。程序集、命名空间、嵌套关系和闭合实参只参与身份与模块归属。</summary>
    public static string InternalTypeJsName(LoadedAssembly assembly, TypeDefinitionHandle handle)
    {
        var definition = assembly.Metadata.GetTypeDefinition(handle);
        var name = assembly.Metadata.GetString(definition.Name);
        if (CompilerGeneratedName.TryDecodeType(assembly.TypeName(handle), out var generated))
            name = JsNaming.GeneratedTypeName(generated) ?? name;
        return JsNaming.EscapeIdentifier(Naming.StripArity(name));
    }

}
