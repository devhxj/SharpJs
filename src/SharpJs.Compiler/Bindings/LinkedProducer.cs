using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>本次编译已连接的自举声明。映像路径和元数据句柄只在所属 AssemblySet 中使用。</summary>
internal sealed class LinkedProducer(bool isBuiltIn)
{
    internal bool IsBuiltIn { get; } = isBuiltIn;
    internal List<ModuleDeclaration> Modules { get; } = [];
    internal List<BindingEntry> Entries { get; } = [];
    internal Dictionary<RuntimeOp, SelfHostedBinding> Operations { get; } = [];
    internal required IReadOnlyDictionary<RuntimeOp, (InlineTemplate Template, int Arity)> InlineOperations { get; init; }

    /// <summary>按类型和完整签名建立本地方法索引。相同声明的重排不会改变查找结果。</summary>
    internal Dictionary<ProducerMethod, (ModuleDeclaration, MethodDefinitionHandle)> ResolveModules(
        LoadedAssembly image, IEnumerable<ProducerType> types, TypeNameFormatter formatter)
    {
        var targets = new Dictionary<ProducerMethod, (ModuleDeclaration, MethodDefinitionHandle)>();
        foreach (var (name, path) in types)
        {
            if (!image.TryFindType(name, out var handle))
                throw new InvalidDataException($"找不到自举模块 {image.Name}::{name}。");
            var type = image.Metadata.GetTypeDefinition(handle);
            const TypeAttributes required = TypeAttributes.Abstract | TypeAttributes.Sealed;
            if ((type.Attributes & required) != required || type.GetGenericParameters().Count != 0 ||
                ModuleDeclaration.ProducerPath(image, handle, formatter) is { } declared && declared != path)
                throw new InvalidDataException($"自举模块 {image.Name}::{name} 与 {path} 的声明不一致。");

            var module = ModuleDeclaration.Read(image, handle, path, formatter);
            Modules.Add(module);
            foreach (var member in type.GetMethods())
            {
                var method = image.Metadata.GetMethodDefinition(member);
                if ((method.Attributes & MethodAttributes.Static) == 0 || !image.HasManagedBody(method) ||
                    method.GetGenericParameters().Count > 0) continue;
                var identity = ProducerMethod.Read(image, method, formatter);
                if (!targets.TryAdd(identity, (module, member)))
                    throw new InvalidDataException($"自举实现签名不唯一 {identity}。");
            }
        }
        return targets;
    }
}
