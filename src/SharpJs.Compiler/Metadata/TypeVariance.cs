using System.Collections.Immutable;
using System.Reflection.Metadata;
using Variance = System.Reflection.GenericParameterAttributes;

namespace SharpJs.Compiler.Metadata;

/// <summary>闭合接口的分派、类型测试和委托赋值共用的变体规则。</summary>
/// <remarks>先核实同一泛型定义。非恒等实参之间必须有引用转换，装箱不能满足变体条件。</remarks>
internal static class TypeVariance
{
    internal static bool Accepts(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly assembly,
        TypeDefinitionHandle definition, ImmutableArray<TypeInfo> source, TypeInfo target) =>
        TypeFacts.TryResolve(set, target.Owner ?? assembly, target, out var image, out var type) &&
        image == assembly && type == definition && Accepts(set, formatter, assembly, definition, source, target.Args);

    internal static bool Accepts(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly assembly,
        TypeDefinitionHandle definition, ImmutableArray<TypeInfo> source, ImmutableArray<TypeInfo> target)
    {
        if (source.Length != target.Length) return false;
        var metadata = assembly.Metadata;
        var parameters = metadata.GetTypeDefinition(definition).GetGenericParameters();
        if (parameters.Count != source.Length) return false;
        for (int i = 0; i < parameters.Count; i++)
        {
            var from = source[i];
            var to = target[i];
            if (FrameworkTypeInfo.SameType(set, assembly, from, to)) continue;
            var variance = metadata.GetGenericParameter(parameters[i]).Attributes & Variance.VarianceMask;
            if (variance == Variance.None) return false;
            // 逆变时由目标调用方向源实现传入实参，引用转换方向也随之反转。
            if (variance == Variance.Contravariant) (from, to) = (to, from);
            if (!ReferenceConversion(set, formatter, assembly, from, to)) return false;
        }
        return true;
    }

    // ECMA-335 I.8.7.1 为一维零基数组提供的接口转换也适用于不变 IList<T>。
    // 非泛型接口从 System.Array 的元数据继承，多维数组没有这组附加接口。
    internal static bool IsVectorInterface(AssemblySet set, LoadedAssembly owner, TypeInfo target) =>
        target.Args.Length == 1 &&
        (FrameworkTypeInfo.IsCoreIdentity(set, owner, target, typeof(IList<>).FullName!) ||
         FrameworkTypeInfo.IsCoreIdentity(set, owner, target, typeof(ICollection<>).FullName!) ||
         FrameworkTypeInfo.IsCoreIdentity(set, owner, target, typeof(IEnumerable<>).FullName!) ||
         FrameworkTypeInfo.IsCoreIdentity(set, owner, target, typeof(IReadOnlyList<>).FullName!) ||
         FrameworkTypeInfo.IsCoreIdentity(set, owner, target, typeof(IReadOnlyCollection<>).FullName!));

    /// <summary>动态实参可以经数值提升和可空转换传给形参。泛型约束本身只使用 Assignable。</summary>
    internal static bool ImplicitArgument(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner,
        TypeInfo source, TypeInfo target)
    {
        if (NullableTypeInfo.TryGetUnderlying(set, target, out var payload))
        {
            target = payload;
            if (NullableTypeInfo.TryGetUnderlying(set, source, out var value)) source = value;
        }
        return Ir.NumericConversion.Widens(TypeShapeInfo.PrimitiveCode(source), TypeShapeInfo.PrimitiveCode(target)) ||
            Assignable(set, formatter, owner, source, target);
    }

    /// <summary>动态站点转换与成员形参的 null 接受规则相同。可空值的有值分支按底层类型拆箱。</summary>
    internal static DynamicStorage StorageForDynamic(AssemblySet set, TypeNameFormatter formatter, TypeInfo type) =>
        NullableTypeInfo.IsNullable(set, type) ? DynamicStorage.Nullable :
        TypeFacts.IsValueType(set, type, formatter) ? DynamicStorage.Value : DynamicStorage.Reference;

    /// <summary>动态转换和重载选择只接受同一套隐式来源。基元没有可供运行时遍历的类层次。</summary>
    /// <remarks>引用实值仍可由运行时检查声明图。可空值装箱后仅剩底层身份或 null，单列其存储规则。</remarks>
    internal static ImmutableArray<string> ConversionSources(AssemblySet set, TypeNameFormatter formatter,
        TypeInfo target, IEnumerable<TypeInfo> sources)
    {
        if (FrameworkTypeInfo.IsObject(set, set.Main, target)) return [];
        if (TypeFacts.IsPrimitiveValueType(target) || NullableTypeInfo.IsNullable(target) ||
            TypeFacts.TryResolve(set, target.Owner ?? set.Main, target, out var image, out var definition) &&
            TypeFacts.IsInterfaceDefinition(image, definition))
            sources = sources.Concat(Enum.GetValues<PrimitiveTypeCode>()
                .Where(c => PrimitiveSignature.IsValue(c) || c == PrimitiveTypeCode.String).Select(PrimitiveSignature.Decode));
        var identity = TypeFacts.ComparisonTag(target);
        return [.. sources.Distinct().Where(t => ImplicitArgument(set, formatter, set.Main, t, target))
            .Select(TypeFacts.RuntimeTypeTag).Where(tag => tag != identity).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    /// <summary>泛型约束和动态形参允许从值类型装箱到其基类或已实现的接口。变体实参仍只允许引用转换。</summary>
    internal static bool Assignable(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner,
        TypeInfo from, TypeInfo to)
    {
        if (FrameworkTypeInfo.SameType(set, owner, from, to) || FrameworkTypeInfo.IsObject(set, owner, to)) return true;
        if (!TypeFacts.IsValueType(set, from, formatter)) return ReferenceConversion(set, formatter, owner, from, to);
        if (TypeFacts.IsValueType(set, to, formatter)) return false;
        if (FrameworkTypeInfo.IsCoreIdentity(set, owner, to, typeof(ValueType).FullName!)) return true;
        if (NullableTypeInfo.TryGetUnderlying(set, from, out var payload)) from = payload;
        if (!TypeFacts.TryResolve(set, from.Owner ?? owner, from, out var image, out var handle) &&
            !(TypeFacts.IsPrimitiveValueType(from) &&
              FrameworkTypeInfo.TryFindCoreType(set, TypeFacts.RuntimeTypeTag(from), out image, out handle))) return false;
        return Implements(set, formatter, image, handle, from, to);
    }

    internal static bool ReferenceConversion(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner,
        TypeInfo from, TypeInfo to)
    {
        if (TypeFacts.IsValueType(set, from, formatter) || TypeFacts.IsValueType(set, to, formatter)) return false;
        if (FrameworkTypeInfo.IsObject(set, owner, to)) return true;
        if (FrameworkTypeInfo.SameType(set, owner, from, to)) return true;
        if (TypeShapeInfo.TryGetArray(from, out var source, out var rank))
        {
            if (TypeShapeInfo.TryGetArray(to, out var target, out var targetRank))
                return rank == targetRank && ReferenceConversion(set, formatter, owner, source, target);
            if (rank == 1 && IsVectorInterface(set, owner, to))
                return FrameworkTypeInfo.SameType(set, owner, source, to.Args[0]) ||
                    ReferenceConversion(set, formatter, owner, source, to.Args[0]);
            if (FrameworkTypeInfo.IsCoreIdentity(set, owner, to, typeof(Array).FullName!)) return true;
            if (!FrameworkTypeInfo.TryFindCoreType(set, typeof(Array).FullName!, out var core, out var array)) return false;
            from = core.DefinitionType(array);
        }
        if (!TypeFacts.TryResolve(set, from.Owner ?? owner, from, out var assembly, out var handle) &&
            !(FrameworkTypeInfo.IsString(set, owner, from) &&
              FrameworkTypeInfo.TryFindCoreType(set, typeof(string).FullName!, out assembly, out handle))) return false;
        return Implements(set, formatter, assembly, handle, from, to);
    }

    private static bool Implements(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly assembly,
        TypeDefinitionHandle handle, TypeInfo from, TypeInfo to)
    {
        foreach (var type in TypeFacts.AssignableTypes(set, assembly, handle, formatter, from.Args))
        {
            if (FrameworkTypeInfo.SameType(set, assembly, type, to)) return true;
            if (!type.Args.IsEmpty && type.Owner is { } image && type.Handle is { Kind: HandleKind.TypeDefinition } definition &&
                Accepts(set, formatter, image, (TypeDefinitionHandle)definition, type.Args, to)) return true;
        }
        return false;
    }
}
