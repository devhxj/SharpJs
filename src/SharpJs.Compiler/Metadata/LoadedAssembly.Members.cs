using System.Collections.Concurrent;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

public sealed partial class LoadedAssembly
{
    // 查询键保留调用方的引用身份。被调方的 TypeRef 可能通过另一层门面指向同一定义，
    // 因此候选验证使用已解析的类型等价性，不能用显示文本或直接比较两张表的行号。
    private readonly ConcurrentDictionary<(TypeDefinitionHandle, Instantiation, string, SignatureIdentity), MethodDefinitionHandle>
        _methodLookups = new(1, 8);
    private readonly ConcurrentDictionary<(TypeDefinitionHandle, Instantiation, string, TypeInfo), FieldDefinitionHandle>
        _fieldLookups = new(1, 8);

    /// <summary>匹配指定声明上的方法。MemberRef 按开放定义查找，接口映射按实现方的闭合实参查找。</summary>
    public MethodDefinitionHandle? FindMethod(TypeDefinitionHandle declaring, string name, MethodSignature<TypeInfo> signature,
        Instantiation declaringInstantiation, TypeNameFormatter formatter)
    {
        var key = (declaring, declaringInstantiation, name, new SignatureIdentity(signature));
        if (_methodLookups.TryGetValue(key, out var cached)) return cached;
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetMethods())
        {
            var method = Metadata.GetMethodDefinition(handle);
            if (Metadata.StringComparer.Equals(method.Name, name) &&
                FrameworkTypeInfo.SameMethod(formatter.Assemblies, this, method.DecodeSignature(formatter, declaringInstantiation), signature))
                return _methodLookups.GetOrAdd(key, handle);
        }
        // 尚未载入的依赖可由后续 LoadFile 补齐，失败结果不应遮蔽新解析到的定义。
        return null;
    }

    /// <summary>字段和方法使用相同的跨映像类型等价规则，保留数组、指针和泛型参数的声明范围。</summary>
    public FieldDefinitionHandle? FindField(TypeDefinitionHandle declaring, string name, TypeInfo fieldType,
        TypeNameFormatter formatter, Instantiation declaringInstantiation)
    {
        var key = (declaring, declaringInstantiation, name, fieldType);
        if (_fieldLookups.TryGetValue(key, out var cached)) return cached;
        foreach (var handle in Metadata.GetTypeDefinition(declaring).GetFields())
        {
            var field = Metadata.GetFieldDefinition(handle);
            if (Metadata.StringComparer.Equals(field.Name, name) &&
                FrameworkTypeInfo.SameType(formatter.Assemblies, this, field.DecodeSignature(formatter, declaringInstantiation), fieldType))
                return _fieldLookups.GetOrAdd(key, handle);
        }
        return null;
    }
}
