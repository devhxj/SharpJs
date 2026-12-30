using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>动态调用按源码顺序求值和选择重载，命中后才按声明顺序取值、补缺省值并构造 params 数组。</summary>
/// <remarks>普通位置调用直接使用原签名。展开形式只记录固定参数，末尾的实参共用数组元素类型。
/// 泛型推断和运行时登记必须投影同一份布局，否则换序或省略参数会改变推断依据。</remarks>
internal sealed record DynamicCallLayout(string? Names, ImmutableArray<DynamicCallLayout.Parameter> Fixed, int RestCount)
{
    internal readonly record struct Parameter(int Argument, object? Default = null);

    internal bool Expanded => RestCount >= 0;
    internal bool Omitted => Fixed.Any(p => p.Argument < 0);

    public bool Equals(DynamicCallLayout? other) => ReferenceEquals(this, other) ||
        other != null && Names == other.Names && RestCount == other.RestCount &&
        Fixed.AsSpan().SequenceEqual(other.Fixed.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Names);
        hash.Add(RestCount);
        foreach (var item in Fixed) hash.Add(item);
        return hash.ToHashCode();
    }

    internal ImmutableArray<TypeInfo> Project(ImmutableArray<TypeInfo> signature)
    {
        int count = Fixed.Count(p => p.Argument >= 0);
        var types = new TypeInfo[count + Math.Max(RestCount, 0)];
        for (int i = 0; i < Fixed.Length; i++)
            if (Fixed[i].Argument >= 0) types[Fixed[i].Argument] = signature[i];
        if (Expanded) Array.Fill(types, signature[^1].Args[0], count, RestCount);
        return [.. types];
    }

    /// <summary>同一声明可接受一个数组或多个元素。两种形式均保留到运行时，由实际参数决定。</summary>
    internal static IEnumerable<DynamicCallLayout?> Bind(LoadedAssembly image, TypeNameFormatter formatter,
        MethodDefinition method, ImmutableArray<TypeInfo> types, int arity, string? names)
    {
        var metadata = image.Metadata;
        var rows = new ParameterHandle[types.Length];
        foreach (var handle in method.GetParameters())
        {
            int index = metadata.GetParameter(handle).SequenceNumber - 1;
            if ((uint)index < (uint)types.Length) rows[index] = handle;
        }
        bool variadic = types.Length != 0 && TypeShapeInfo.IsSZArray(types[^1], out _) && !rows[^1].IsNil &&
            AttributeDecoder.Decode(image, metadata.GetParameter(rows[^1]).GetCustomAttributes(), formatter,
                typeof(ParamArrayAttribute).FullName).Any();
        if (names == null && arity == types.Length) yield return null;
        else if (arity <= types.Length && TryBind(types.Length, false) is { } normal) yield return normal;
        if (variadic && TryBind(types.Length - 1, true) is { } expanded) yield return expanded;

        DynamicCallLayout? TryBind(int count, bool expand)
        {
            var labels = names?.Split('\0');
            var arguments = new Parameter[count];
            Array.Fill(arguments, new Parameter(-1));
            int rest = 0;
            bool reordered = false;
            for (int i = 0; i < arity; i++)
            {
                int index = i;
                if (labels?[i] is { Length: > 0 } label)
                {
                    index = Array.FindIndex(rows, h => !h.IsNil && metadata.StringComparer.Equals(metadata.GetParameter(h).Name, label));
                    if (index < 0 || index >= count) return null;
                    reordered |= index != i;
                }
                else if (reordered) return null;
                else if (i >= count) { rest++; continue; }
                if (arguments[index].Argument >= 0) return null;
                arguments[index] = new(i);
            }
            for (int i = 0; i < count; i++)
            {
                if (arguments[i].Argument >= 0) continue;
                if (rows[i].IsNil) return null;
                var parameter = metadata.GetParameter(rows[i]);
                var value = parameter.GetDefaultValue();
                if (!parameter.Attributes.HasFlag(ParameterAttributes.Optional) || value.IsNil) return null;
                arguments[i] = new(-1, ConstantValue.Read(metadata, value));
            }
            return new(names, [.. arguments], expand ? rest : -1);
        }
    }
}
