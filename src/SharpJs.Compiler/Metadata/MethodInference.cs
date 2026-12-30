using System.Collections.Immutable;
using System.Reflection.Metadata;
using Variance = System.Reflection.GenericParameterAttributes;

namespace SharpJs.Compiler.Metadata;

/// <summary>从动态调用的实参收集方法类型参数的界。仅在所有界都有唯一解后才实例化方法。</summary>
/// <remarks>同一参数可以出现多次。固定顺序不能影响结果，例如 (int, long) 与 (long, int)
/// 都为 (T, T) 推断 long。无类型的 null 不提供界，闭合后仍须检查它能否传入形参。</remarks>
internal sealed class MethodInference(AssemblySet set, TypeNameFormatter formatter, LoadedAssembly owner, int arity)
{
    private enum Bound { Lower, Exact, Upper }

    private readonly List<(TypeInfo Type, Bound Kind)>[] bounds =
        Enumerable.Range(0, arity).Select(_ => new List<(TypeInfo, Bound)>()).ToArray();

    internal static bool Participate(TypeInfo parameter) =>
        parameter.Source == TypeSource.GenericMethodParameter || TypeFacts.IsOpenGeneric(parameter.Args);

    internal ImmutableArray<TypeInfo> Infer(ImmutableArray<TypeInfo> parameters, ImmutableArray<TypeInfo?> sources)
    {
        for (int i = 0; i < sources.Length; i++)
            if (sources[i] is { } source) Collect(parameters[i], source, Bound.Lower);

        var result = ImmutableArray.CreateBuilder<TypeInfo>(arity);
        foreach (var group in bounds)
        {
            var candidates = group.Select(b => b.Type).Distinct().Where(t => group.All(b => b.Kind switch
            {
                Bound.Exact => FrameworkTypeInfo.SameType(set, owner, t, b.Type),
                Bound.Upper => Converts(t, b.Type),
                _ => Converts(b.Type, t)
            })).ToArray();
            var chosen = candidates.FirstOrDefault(t => candidates.All(other => Converts(other, t)));
            if (chosen == null) return [];
            result.Add(chosen);
        }
        return result.MoveToImmutable();
    }

    private bool Converts(TypeInfo from, TypeInfo to) =>
        TypeVariance.ImplicitArgument(set, formatter, owner, from, to);

    private void Collect(TypeInfo parameter, TypeInfo source, Bound kind)
    {
        if (parameter.Source == TypeSource.GenericMethodParameter)
        {
            bounds[parameter.GenericParameterIndex].Add((source, kind));
            return;
        }
        if (!TypeFacts.IsOpenGeneric(parameter.Args)) return;
        if (TypeShapeInfo.TryGetArray(source, out var item, out int rank))
        {
            if (TypeShapeInfo.TryGetArray(parameter, out var element, out int dimension) && dimension == rank)
                Collect(element, item, ElementBound(item, kind));
            else if (rank == 1 && kind == Bound.Lower && TypeVariance.IsVectorInterface(set, owner, parameter))
                Collect(parameter.Args[0], item, ElementBound(item, kind));
            return;
        }
        if (!TypeFacts.TryResolve(set, owner, parameter, out var image, out var definition)) return;
        if (!TypeFacts.TryResolve(set, owner, source, out var actual, out var handle) &&
            (TypeShapeInfo.PrimitiveCode(source) == default ||
             !FrameworkTypeInfo.TryFindCoreType(set, TypeFacts.RuntimeTypeTag(source), out actual, out handle))) return;

        if (image != actual || definition != handle)
        {
            if (kind != Bound.Lower) return;
            // 可从基类或实现的接口推断。两个不同的 I<T> 实现不能凭遍历顺序任选一个。
            var matches = TypeFacts.AssignableTypes(set, actual, handle, formatter, source.Args)
                .Where(t => t.Owner == image && t.Handle == definition).Take(2).ToArray();
            if (matches.Length != 1) return;
            source = matches[0];
        }
        var metadata = image.Metadata;
        foreach (var token in metadata.GetTypeDefinition(definition).GetGenericParameters())
        {
            var formal = metadata.GetGenericParameter(token);
            int index = formal.Index;
            var argument = source.Args[index];
            var variance = formal.Attributes & Variance.VarianceMask;
            var nested = variance switch
            {
                Variance.Covariant => kind,
                Variance.Contravariant when kind != Bound.Exact => kind == Bound.Lower ? Bound.Upper : Bound.Lower,
                _ => Bound.Exact
            };
            Collect(parameter.Args[index], argument, ElementBound(argument, nested));
        }
    }

    private Bound ElementBound(TypeInfo type, Bound kind) =>
        TypeFacts.IsValueType(set, type, formatter) ? Bound.Exact : kind;
}
