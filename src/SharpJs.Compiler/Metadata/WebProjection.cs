using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;

namespace SharpJs.Compiler.Metadata;

/// <summary>按已解析的 Web 声明解释 JS 原生类型和宿主访问。元数据句柄只在所属映像内有效。</summary>
/// <remarks>IL 中的扩展调用已是静态方法。接收者、成员名和访问方式来自声明，不能从调用处的拼写推断。</remarks>
internal static class WebProjection
{
    private sealed class Cache
    {
        internal readonly ConcurrentDictionary<TypeDefinitionHandle, bool> Hosts = new();
        internal readonly ConcurrentDictionary<MethodDefinitionHandle, HostMember?> Members = new();
    }

    private static readonly ConditionalWeakTable<LoadedAssembly, Cache> Images = new();

    internal static bool IsPlatform(LoadedAssembly assembly) => IsPlatform(assembly.Name, assembly.Metadata);

    internal static bool IsPlatform(string name, MetadataReader metadata) =>
        name == ContractNames.WebAssembly && metadata.GetGuid(metadata.GetModuleDefinition().Mvid) == WebPlatform.ModuleId;

    internal static bool IsHost(LoadedAssembly assembly, TypeDefinitionHandle handle) =>
        IsPlatform(assembly) && Images.GetOrCreateValue(assembly).Hosts.GetOrAdd(handle, static (type, image) =>
            image.Metadata.GetTypeDefinition(type).GetCustomAttributes().Any(attribute =>
                image.AttributeTypeName(image.Metadata.GetCustomAttribute(attribute).Constructor) == ContractNames.ESHostAttribute),
            assembly);

    /// <summary>宿主身份只确定值的表示。普通托管方法仍然要进入同一条 ILSpy 管线。</summary>
    internal static bool IsNativeMember(LoadedAssembly image, TypeDefinitionHandle type, MethodDefinitionHandle method) =>
        IsHost(image, type) && image.Metadata.GetMethodDefinition(method).RelativeVirtualAddress == 0;

    /// <summary>按虚槽和接收者确定实际的 Web 重写，供可达性与调用绑定共用。接口调用保留原有协议。</summary>
    internal static MethodDispatch.Method? ResolveOverride(AssemblySet set, LoadedAssembly from, RawCall call,
        TypeDefinitionHandle receiver, TypeInfo? constraint, TypeNameFormatter formatter)
    {
        MethodDispatch.Owner candidate;
        if (constraint != null)
        {
            if (!TypeFacts.TryResolve(set, from, constraint, out var image, out var type) || !IsHost(image, type)) return null;
            candidate = new(image, type, new(constraint.Args, call.MethodArgs));
        }
        else
        {
            if (receiver.IsNil || set.ResolveImage(ContractNames.WebAssembly, null) is not { } image || !IsHost(image, receiver))
                return null;
            // 入口参数可以是整个模块对平台的唯一引用。此时 ILSpy 已借用映像，闭包尚未登记它。
            if (set.Find(image.Name) == null) set.LoadFile(image.Path);
            candidate = new(image, receiver, new([], call.MethodArgs));
        }
        if (!TypeFacts.TryResolve(set, from, call.Parent, out var owner, out var declaring) ||
            TypeFacts.IsInterfaceDefinition(owner, declaring) ||
            call.Resolve(owner, declaring, formatter) is not { } method) return null;
        var slot = new MethodDispatch.Method(new(owner, declaring, call.Context), method);
        return slot.IsVirtual && MethodDispatch.Resolve(set, formatter, candidate, slot) is { } target &&
            IsHost(target.Owner.Assembly, target.Owner.Type) ? target : null;
    }

    /// <summary>只解释已核实的宿主成员。调用者先处理显式的 extern 表达式模板。</summary>
    internal static HostMember? Resolve(LoadedAssembly assembly, MethodDefinitionHandle handle, TypeNameFormatter formatter,
        Instantiation? instantiation = null)
    {
        if (!IsPlatform(assembly)) return null;
        var member = Images.GetOrCreateValue(assembly).Members.GetOrAdd(handle,
            static (method, context) => Read(context.assembly, method, context.formatter), (assembly, formatter));
        // MethodDef 缓存只含形参索引。闭合类型随调用点而变，不能把首个具体数组缓存到后续调用。
        if (member?.SelfTypeParameter is not int index) return member;
        if (instantiation == null || instantiation.TypeArgs.IsDefaultOrEmpty || index >= instantiation.TypeArgs.Length ||
            formatter.ResolveDefinition(instantiation.TypeArgs[index]) is not
                { Owner: { } owner, Handle: { Kind: HandleKind.TypeDefinition } concrete } ||
            !IsHost(owner, (TypeDefinitionHandle)concrete) ||
            HostNames.Path(owner, (TypeDefinitionHandle)concrete, formatter) is not { } path) return null;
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
        if (!IsNativeMember(assembly, type, handle) ||
            (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) return null;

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
            global = HostNames.Path(assembly, type, formatter);
            if (global == null) parameterIndex = SelfTypeParameter(assembly, type, formatter);
            if (global == null && parameterIndex == null || constructor && global == "globalThis") return null;
            if (global == "globalThis" && name.LastIndexOf('.') is > 0 and var separator)
            {
                var receiver = name[..separator];
                global = receiver == "this" ? null : receiver;
                name = name[(separator + 1)..];
            }
        }

        var spread = false;
        var optional = 0;
        foreach (var parameterHandle in method.GetParameters())
        {
            var parameter = reader.GetParameter(parameterHandle);
            if (parameter.SequenceNumber == 0) continue;
            var attributes = parameter.GetCustomAttributes();
            // 只有末尾 params 可展开。ESPreserve 表示宿主接收的是整个可迭代对象。
            spread = AttributeDecoder.Decode(assembly, attributes, formatter, typeof(ParamArrayAttribute).FullName).Any() &&
                !AttributeDecoder.Decode(assembly, attributes, formatter, ContractNames.ESPreserveAttribute).Any();
            optional = parameter.Attributes.HasFlag(ParameterAttributes.Optional) ? optional + 1 : 0;
        }
        return new(operation, global, name, computed, spread, optional, parameterIndex);

        string? Name(EntityHandle member) =>
            HostNames.Name(assembly, member, formatter) is { Length: > 0 } value ? value : null;
    }
}
