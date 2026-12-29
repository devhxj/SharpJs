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

    internal static bool ReferenceConversion(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner,
        TypeInfo from, TypeInfo to)
    {
        if (TypeFacts.IsValueType(set, from, formatter) || TypeFacts.IsValueType(set, to, formatter)) return false;
        if (FrameworkTypeInfo.IsObject(set, owner, to)) return true;
        if (TypeShapeInfo.TryGetArray(from, out var source, out var rank) &&
            TypeShapeInfo.TryGetArray(to, out var target, out var targetRank))
            return rank == targetRank && ReferenceConversion(set, formatter, owner, source, target);
        if (!TypeFacts.TryResolve(set, from.Owner ?? owner, from, out var assembly, out var handle) &&
            !(FrameworkTypeInfo.IsString(set, owner, from) &&
              FrameworkTypeInfo.TryFindCoreType(set, typeof(string).FullName!, out assembly, out handle))) return false;
        foreach (var type in TypeFacts.AssignableTypes(set, assembly, handle, formatter, from.Args))
        {
            if (FrameworkTypeInfo.SameType(set, assembly, type, to)) return true;
            if (!type.Args.IsEmpty && type.Owner is { } image && type.Handle is { Kind: HandleKind.TypeDefinition } definition &&
                Accepts(set, formatter, image, (TypeDefinitionHandle)definition, type.Args, to)) return true;
        }
        return false;
    }
}
