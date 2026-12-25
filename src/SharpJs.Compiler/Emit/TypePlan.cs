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

    /// <summary>Deterministic JS class name for an internal type emitted in <c>types.mjs</c>.</summary>
    public static string InternalTypeJsName(LoadedAssembly assembly, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> typeArgs = default)
    {
        var baseName = JsNaming.EscapeIdentifier("$" + assembly.Name + "_" + GeneratedNames.Type(assembly.TypeName(handle)));
        if (typeArgs.IsDefaultOrEmpty) return baseName;
        return baseName + "__" + string.Join("_", typeArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
    }

    /// <summary>
    /// Signature-mangled JS method name for internal/instance/private methods so overloads never collide while
    /// virtual overrides share the exact same name across base and derived classes.
    /// </summary>
    public static string MangledMethodName(string rawName, MethodSignature<TypeInfo> signature, ImmutableArray<TypeInfo> methodArgs = default)
    {
        var basePart = rawName switch
        {
            ".ctor" => "$ctor",
            ".cctor" => "$cctor",
            _ => JsNaming.EscapeIdentifier(GeneratedNames.Method(rawName)),
        };
        var name = signature.ParameterTypes.Length == 0
            ? basePart + "__"
            : basePart + "__" + string.Join("_", signature.ParameterTypes.Select(static p => JsNaming.EscapeIdentifier(p.Display)));
        if (!methodArgs.IsDefaultOrEmpty)
            name += "__G_" + string.Join("_", methodArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
        return name;
    }

    internal static string ModuleMethodName(ModuleRecord module, MethodDefinitionHandle handle,
        string rawName, ImmutableArray<TypeInfo> methodArgs, TypeNameFormatter formatter)
    {
        var assembly = module.Assembly;
        var metadata = assembly.Metadata;
        var method = metadata.GetMethodDefinition(handle);
        // PlanModule emits one erased declaration per public export, including for closed calls and ldftn.
        var isExport = ModuleRecord.IsExport(method);
        if (module.Names?.TryGetValue(handle, out var alias) == true)
            return isExport || methodArgs.IsDefaultOrEmpty ? alias : MangledModuleGenericMethodName(alias, methodArgs);
        if (isExport) return JsNaming.EscapeModuleMember(rawName);
        if (assembly.HasOverload(method.GetDeclaringType(), rawName))
            return JsNaming.HashName(assembly.MethodDisplayName(handle, formatter, Instantiation.Empty)
                + new Instantiation([], methodArgs).Key);
        return MangledModuleGenericMethodName(GeneratedNames.Method(rawName), methodArgs);
    }

    /// <summary>为私有泛型模块方法的不同实例分配独立名称。</summary>
    public static string MangledModuleGenericMethodName(string rawName, ImmutableArray<TypeInfo> methodArgs)
    {
        var basePart = JsNaming.EscapeModuleMember(rawName);
        if (methodArgs.IsDefaultOrEmpty) return basePart;
        return basePart + "__G_" + string.Join("_", methodArgs.Select(static a => JsNaming.EscapeIdentifier(a.Display)));
    }

    /// <summary>按构造签名生成工厂名，避免多个构造器覆盖同一个 JS 入口。</summary>
    public static string MangledFactoryName(MethodSignature<TypeInfo> signature)
    {
        if (signature.ParameterTypes.Length == 0) return "$new__";
        var suffix = string.Join("_", signature.ParameterTypes.Select(static p => JsNaming.EscapeIdentifier(p.Display)));
        return "$new__" + suffix;
    }

    /// <summary>静态字段拥有独立前缀，确保声明、访问和取地址使用相同的键。</summary>
    public static string MangledStaticFieldName(string rawName) =>
        JsNaming.StaticFieldPrefix + JsNaming.EscapeIdentifier(GeneratedNames.Field(rawName));

    /// <summary>解析生成字段的名称并转义为 JS 实例属性。</summary>
    public static string MangledInstanceFieldName(string rawName) => JsNaming.EscapeIdentifier(GeneratedNames.Field(rawName));
}
