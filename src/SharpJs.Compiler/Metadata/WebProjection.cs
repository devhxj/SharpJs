using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>按已解析的 Web 声明解释 JS 原生类型和宿主访问。元数据句柄只在所属映像内有效。</summary>
/// <remarks>IL 中的扩展调用已是静态方法。接收者、成员名和访问方式来自声明，不能从调用处的拼写推断。</remarks>
internal static class WebProjection
{
    private sealed class Cache(LoadedAssembly image)
    {
        internal readonly bool IsPlatform = WebPlatform.Contract.Accepts(image) && WebPlatform.Types.All(name =>
            image.TryFindType(name, out var handle) &&
            (image.Metadata.GetTypeDefinition(handle).Attributes & TypeAttributes.VisibilityMask) == TypeAttributes.Public);
        internal readonly ConcurrentDictionary<TypeDefinitionHandle, HostDeclaration?> Hosts = new();
        internal readonly ConcurrentDictionary<MethodDefinitionHandle, HostMember?> Members = new();
    }

    private static readonly ConditionalWeakTable<LoadedAssembly, Cache> Images = new();

    private static Cache For(LoadedAssembly image) => Images.GetValue(image, static assembly => new(assembly));

    internal static bool IsPlatform(LoadedAssembly assembly) =>
        assembly.Name == ContractNames.WebAssembly && For(assembly).IsPlatform;

    /// <summary>版本验证后核对公开契约的构造器和访问器。公共 Web API 的新增与方法重排不影响这组协议。</summary>
    internal static bool HasContract(LoadedAssembly image, TypeNameFormatter formatter)
    {
        if (!IsPlatform(image)) return false;
        var remaining = WebPlatform.Members.ToHashSet();
        foreach (var name in WebPlatform.Types)
        {
            image.TryFindType(name, out var handle);
            var type = image.Metadata.GetTypeDefinition(handle);
            if (name == ContractNames.IShapeObject)
            {
                if ((type.Attributes & TypeAttributes.Interface) == 0) return false;
            }
            else if (type.BaseType.Kind != HandleKind.TypeReference ||
                Naming.TypeReferenceFullName(image.Metadata, (TypeReferenceHandle)type.BaseType) != typeof(Attribute).FullName)
                return false;
            foreach (var member in type.GetMethods())
            {
                var method = image.Metadata.GetMethodDefinition(member);
                if ((method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public)
                    remaining.Remove(ProducerMethod.Read(image, method, formatter));
            }
        }
        return remaining.Count == 0;
    }

    internal static HostDeclaration? Host(LoadedAssembly assembly, TypeDefinitionHandle handle) =>
        IsPlatform(assembly) ? For(assembly).Hosts.GetOrAdd(handle,
            static (type, image) => HostDeclaration.Resolve(image, type), assembly) : null;

    internal static bool IsHost(LoadedAssembly assembly, TypeDefinitionHandle handle) => Host(assembly, handle) != null;

    /// <summary>宿主身份只确定值的表示。普通托管方法仍然要进入同一条 ILSpy 管线。</summary>
    internal static bool IsNativeMember(LoadedAssembly image, TypeDefinitionHandle type, MethodDefinitionHandle method) =>
        IsHost(image, type) && HostDeclaration.IsNative(image.Metadata.GetMethodDefinition(method));

    /// <summary>只解释已核实的宿主成员。调用者先处理显式的 extern 表达式模板。</summary>
    internal static HostMember? Resolve(LoadedAssembly assembly, MethodDefinitionHandle handle, TypeNameFormatter formatter,
        Instantiation? instantiation = null)
    {
        if (!IsPlatform(assembly)) return null;
        var member = For(assembly).Members.GetOrAdd(handle,
            static (method, context) => Read(context.assembly, method, context.formatter), (assembly, formatter));
        // MethodDef 缓存只含形参索引。闭合类型随调用点而变，不能把首个具体数组缓存到后续调用。
        if (member?.SelfTypeParameter is not int index) return member;
        if (instantiation == null || instantiation.TypeArgs.IsDefaultOrEmpty || index >= instantiation.TypeArgs.Length ||
            formatter.ResolveDefinition(instantiation.TypeArgs[index]) is not
                { Owner: { } owner, Handle: { Kind: HandleKind.TypeDefinition } concrete } ||
            Host(owner, (TypeDefinitionHandle)concrete)?.Path(formatter) is not { } path) return null;
        return member with { Global = path };
    }

    /// <summary>从自身约束恢复匿名泛型宿主的静态接收者。例如 TypedArray 的 TArray 约束引用完整的开放基类。</summary>
    /// <remarks>只接受唯一、参数顺序一致的自身约束。元素类型也可能是命名宿主，不能按实参位置或名字猜测。</remarks>
    private static int? SelfTypeParameter(LoadedAssembly assembly, TypeDefinitionHandle type, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var parameters = reader.GetTypeDefinition(type).GetGenericParameters();
        int? index = null;
        foreach (var handle in parameters)
        {
            var parameter = reader.GetGenericParameter(handle);
            foreach (var constraint in parameter.GetConstraints())
            {
                var target = reader.GetGenericParameterConstraint(constraint).Type;
                var bound = TokenResolver.TypeOf(assembly, target, formatter, Instantiation.Empty);
                if (bound.Owner != assembly || bound.Handle != type || bound.Args.Length != parameters.Count ||
                    bound.Args.Where((arg, i) => arg.Source != TypeSource.GenericParameter || arg.GenericParameterIndex != i).Any())
                    continue;
                if (index.HasValue) return null;
                index = parameter.Index;
            }
        }
        return index;
    }

    private static HostMember? Read(LoadedAssembly assembly, MethodDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var reader = assembly.Metadata;
        var method = reader.GetMethodDefinition(handle);
        var type = method.GetDeclaringType();
        if (Host(assembly, type) is not { } host || !HostDeclaration.IsPublicNative(method)) return null;

        var constructor = reader.StringComparer.Equals(method.Name, ".ctor");
        var operation = constructor ? HostOperation.Construct : HostOperation.Invoke;
        var name = constructor ? string.Empty : Name(handle);
        var computed = false;
        if (!constructor && method.Attributes.HasFlag(MethodAttributes.SpecialName))
        {
            foreach (var propertyHandle in reader.GetTypeDefinition(type).GetProperties())
            {
                var property = reader.GetPropertyDefinition(propertyHandle);
                var accessors = property.GetAccessors();
                if (handle != accessors.Getter && handle != accessors.Setter) continue;
                operation = handle == accessors.Getter ? HostOperation.Read : HostOperation.Write;
                // JS 计算属性只接受一个键。多个键不能无损地合并成一个属性表达式。
                var keys = property.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length;
                if (keys > 1) return null;
                computed = keys == 1;
                name = computed ? string.Empty : name ?? Name(propertyHandle);
                break;
            }
        }
        if (name == null) return null;
        string? global = null;
        int? parameterIndex = null;
        if (constructor || method.Attributes.HasFlag(MethodAttributes.Static))
        {
            // 只有静态操作和 new 需要可寻址的全局对象。匿名结果对象只允许通过已有实例访问。
            global = host.Path(formatter);
            if (global == null) parameterIndex = SelfTypeParameter(assembly, type, formatter);
            if (global == null && parameterIndex == null || constructor && global == HostDeclaration.GlobalObject) return null;
            (global, name) = HostDeclaration.StaticMember(global, name);
        }

        var (spread, optional) = HostParameters(assembly, method, formatter, platform: true);
        return new(operation, global, name, computed, spread, optional, parameterIndex);

        string? Name(EntityHandle member) =>
            AttributeDecoder.WireName(assembly, member, formatter) is { Length: > 0 } value ? value : null;
    }

    /// <summary>外部模块和宿主方法共享 params 和可选实参语义。仅平台契约解释 Pack。</summary>
    internal static (bool Spread, int Optional) HostParameters(LoadedAssembly assembly, MethodDefinition method,
        TypeNameFormatter formatter, bool platform)
    {
        var spread = false;
        var optional = 0;
        foreach (var parameterHandle in method.GetParameters())
        {
            var parameter = assembly.Metadata.GetParameter(parameterHandle);
            if (parameter.SequenceNumber == 0) continue;
            var attributes = parameter.GetCustomAttributes();
            // 只有末尾 params 可展开。Pack 表示宿主接收的是整个可迭代对象。
            spread = AttributeDecoder.Decode(assembly, attributes, formatter, typeof(ParamArrayAttribute).FullName).Any() &&
                (!platform || !AttributeDecoder.Decode(assembly, attributes, formatter, ContractNames.PackAttribute).Any());
            optional = parameter.Attributes.HasFlag(ParameterAttributes.Optional) ? optional + 1 : 0;
        }
        return (spread, optional);
    }
}
