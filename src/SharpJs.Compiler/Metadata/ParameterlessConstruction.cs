using System.Reflection;
using System.Reflection.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Metadata;

/// <summary>无参构造的闭合选择。new() 约束、可达性和工厂验证共享相同的公开性与实例化规则。</summary>
/// <remarks>值类型只有在未声明无参构造器时才按 default 初始化。未解析的映像不能冒充缺失构造器。</remarks>
internal readonly record struct ParameterlessConstruction(ParameterlessConstruction.Kind Mode, RawCall Constructor = default)
{
    internal enum Kind { Unresolved, Missing, Default, Object, Constructor }

    internal bool Available => Mode is Kind.Default or Kind.Object or Kind.Constructor;

    internal static ParameterlessConstruction Resolve(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner, TypeInfo type)
    {
        if (FrameworkTypeInfo.IsObject(set, owner, type)) return new(Kind.Object);
        if (FrameworkTypeInfo.IsString(set, owner, type) || TypeShapeInfo.TryGetArray(type, out _, out _))
            return new(Kind.Missing);
        if (TypeFacts.IsPrimitiveValueType(type) || NullableTypeInfo.IsNullable(set, type)) return new(Kind.Default);
        if (!TypeFacts.TryResolve(set, type.Owner ?? owner, type, out var image, out var handle)) return default;
        var reader = image.Metadata;
        var definition = reader.GetTypeDefinition(handle);
        if (definition.Attributes.HasFlag(TypeAttributes.Abstract)) return new(Kind.Missing);
        var context = new Instantiation(type.Args, []);
        foreach (var member in definition.GetMethods())
        {
            var ctor = reader.GetMethodDefinition(member);
            if (!reader.StringComparer.Equals(ctor.Name, ConstructorInfo.ConstructorName)) continue;
            var signature = ctor.DecodeSignature(formatter, context);
            if (!signature.Header.IsInstance || !signature.ParameterTypes.IsEmpty ||
                signature.GenericParameterCount != 0 || signature.ReturnType != TypeInfo.Void) continue;
            if ((ctor.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) return new(Kind.Missing);
            var parent = new TypeInfo(Naming.TypeWithArgs(image.TypeName(handle), type.Args), TypeSource.Definition,
                handle, image, type.Args);
            return new(Kind.Constructor, new(parent, ConstructorInfo.ConstructorName, signature, context, member));
        }
        return new(TypeFacts.IsValueTypeDefinition(set, image, handle, formatter) ? Kind.Default : Kind.Missing);
    }
}
