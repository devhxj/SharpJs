using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>JS 调用签名只比较有序形参。返回值、形参名和 CLR 方法身份不参与分组。</summary>
/// <remarks>同一签名的实现仍使用各自的边界转换和类型声明。这里不检查 JS 实参，也不按照
/// TypeScript 显示字符串分组，否则两个无法描述的托管类型会因为都写作 unknown 而被合并。</remarks>
internal readonly record struct JsCallSignature(ImmutableArray<JsParameterType> Parameters, int PrimitiveCount)
{
    internal static JsCallSignature From(MethodSignature<TypeInfo> method, TypeNameFormatter formatter)
    {
        // 组内优先让 JS 调用方直接传入基元。例如 double 和 decimal 同属 Number，
        // 后者仍有十进制载体。优先级不参与相等性和散列，否则同组会多出分派分支。
        var primitives = method.ParameterTypes.Count(type =>
            TypeShapeInfo.PrimitiveCode(NullableTypeInfo.TryGetUnderlying(type, out var value) ? value : type) != default);
        return new([.. method.ParameterTypes.Select(type => JsParameterType.From(type, formatter))], primitives);
    }

    public bool Equals(JsCallSignature other) => Parameters.AsSpan().SequenceEqual(other.Parameters.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var parameter in Parameters.AsSpan()) hash.Add(parameter);
        return hash.ToHashCode();
    }
}

/// <summary>宿主路径、框架别名和标量共享 JS 类型名。未投影的类型按带程序集范围的原始签名区分。</summary>
internal readonly record struct JsParameterType(string? Family, string? Identity = null, bool Nullable = false)
{
    internal static JsParameterType From(TypeInfo type, TypeNameFormatter formatter)
    {
        if (NullableTypeInfo.TryGetUnderlying(type, out var value))
            return From(value, formatter) with { Nullable = true };
        if (TypeShapeInfo.TryGetArray(type, out _, out _)) return new("Array");
        // 文本枚举投影为 string，其他枚举按底层定宽整数归入 number。
        if (formatter.EnumStorage(type) is { } storage)
            type = EnumProjection.Read(type, formatter) == null ? storage : PrimitiveSignature.Decode(PrimitiveTypeCode.String);
        if (TypeShapeInfo.PrimitiveCode(type) != default &&
            JsTypeFamilies.Types.TryGetValue(PrimitiveSignature.RuntimeTag(type.Display), out var primitive))
            return new(primitive.Name);
        var set = formatter.Assemblies;
        var framework = FrameworkAssembly.IsFramework(set, type);
        if (framework)
        {
            if (FrameworkTypeInfo.IsValueTuple(type)) return new("Object");
            if (WhiteList.Bcl.Types.GetValueOrDefault(type.DefinitionName) is { } native) return new(native);
        }
        var definition = formatter.ResolveDefinition(type);
        if (JsTypeFamilies.Types.TryGetValue(type.DefinitionName, out var alias) &&
            (framework || alias.Assembly != null && MatchesLibrary(definition, alias)))
            return new(alias.Name);
        if (definition is { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } token })
        {
            var handle = (TypeDefinitionHandle)token;
            if (WebProjection.Host(image, handle)?.Path(formatter) is { } path) return new(path);
            if (TypeFacts.IsDelegateDefinition(set, image, handle, formatter)) return new("Function");
            if (!framework && (ShapeProjection.IsShapeInterface(definition) ||
                ShapeProjection.DeclaresShape(image, handle, formatter))) return new("Object");
        }
        return new(null, type.SignatureIdentity);
    }

    /// <summary>独立组件按声明身份映射。未加载实现时，TypeRef 也必须有匹配的强名称引用。</summary>
    private static bool MatchesLibrary(TypeInfo definition, JsTypeFamilies.Alias alias)
    {
        if (definition.DeclaredAssemblyName != alias.Assembly) return false;
        if (definition.Source == TypeSource.Definition)
            return definition.Owner!.PublicKeyToken.SequenceEqual(alias.PublicKeyToken);
        return definition.ReferenceAssembly is { PublicKeyOrToken.IsNil: false } reference &&
            reference.GetAssemblyName().GetPublicKeyToken().AsSpan().SequenceEqual(alias.PublicKeyToken);
    }
}
