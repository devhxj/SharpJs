using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>按 C# 已写入的可空引用元数据描述类型树，供声明生成使用，不改变 CIL 运行时类型身份。</summary>
/// <remarks>属性、字段与形参上的 NullableAttribute 覆盖方法或外层类型的 NullableContextAttribute。
/// 这些名称和 0/1/2 标记是 Roslyn 的现有元数据协议，不是 SharpJs 新契约。</remarks>
internal sealed record TypeNullability(bool Nullable, ImmutableArray<TypeNullability> Arguments)
{
    private static readonly string FlagsAttribute = typeof(System.Runtime.CompilerServices.NullableAttribute).FullName!;
    private static readonly string ContextAttribute = typeof(System.Runtime.CompilerServices.NullableContextAttribute).FullName!;

    internal TypeNullability? Element(int index) => (uint)index < Arguments.Length ? Arguments[index] : null;

    internal static TypeNullability Read(AssemblySet set, TypeNameFormatter formatter, TypeInfo type,
        LoadedAssembly image, TypeDefinitionHandle owner, EntityHandle member,
        MethodDefinitionHandle method = default, TypeNullability? declaringType = null)
    {
        var reader = image.Metadata;
        var flags = ReadFlags(member, FlagsAttribute);
        byte context = 0;
        if (!method.IsNil && ReadFlags(method, ContextAttribute) is [var methodContext, ..])
            context = methodContext;
        else
        {
            for (var current = owner; !current.IsNil; current = reader.GetTypeDefinition(current).GetDeclaringType())
            {
                if (ReadFlags(current, ContextAttribute) is not [var outer, ..]) continue;
                context = outer;
                break;
            }
        }
        int index = 0;
        return Walk(type);

        byte[] ReadFlags(EntityHandle handle, string attribute)
        {
            if (handle.IsNil) return [];
            var decoded = AttributeDecoder.Decode(image, reader.GetCustomAttributes(handle), formatter, attribute).FirstOrDefault();
            return decoded?.Arguments is [byte value] ? [value] :
                decoded?.Arguments is [object?[] values] ? [.. values.OfType<byte>()] : [];
        }

        TypeNullability Walk(TypeInfo value)
        {
            // Nullable<T> 和非泛型值类型不占标记位。泛型结构体自身占一个 0，
            // 其类型实参仍须按声明顺序读取，不能让后一个引用误用前一个参数的标记。
            bool isValue = TypeFacts.IsValueType(set, value, formatter) || value == TypeInfo.Void;
            bool hasFlag = !isValue || !value.Args.IsEmpty && !NullableTypeInfo.IsNullable(value);
            byte state = hasFlag ? index < flags.Length ? flags[index++] : context : (byte)0;
            // Invoke 的泛型形参按开放签名消费标记，再代入调用方的可空树。
            if (value.Source == TypeSource.GenericParameter &&
                declaringType?.Element(value.GenericParameterIndex) is { } argument)
                return state == 2 ? argument with { Nullable = true } : argument;
            return new(!isValue && state == 2, [.. value.Args.Select(Walk)]);
        }
    }
}
