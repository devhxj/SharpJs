using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>从已验证的托管布局得到按字节读写的字段树。根的工厂使用普通 default(T) 规划。</summary>
/// <remarks>只有数值、枚举和无托管引用的可分离字段可以投影。自动布局、字段重叠、内联数组和
/// 宿主载体需要各自的存储规则。字段名必须来自与普通 ldfld 相同的名称分配器。</remarks>
internal sealed record BinaryStorage(TypeInfo Type, int Size, string? Format, bool Boolean, ImmutableArray<BinaryField> Fields,
    bool Tuple = false)
{
    internal static BinaryStorage? Describe(AssemblySet set, LoadedAssembly owner, TypeNameFormatter formatter,
        TypeMemberNames names, BindingTable bindings, TypeInfo type, int depth = 0)
    {
        var scalar = PrimitiveStorage.FromType(formatter.EnumStorage(type) ?? type);
        if (scalar.IsPrimitive) return new(type, scalar.Width, scalar.MemoryFormat, PrimitiveStorage.IsBoolean(type), []);
        if (depth >= MemoryLayout.MaxLayoutDepth) return null;
        var fields = ImmutableArray.CreateBuilder<BinaryField>();
        if (FrameworkTypeInfo.IsValueTuple(type))
        {
            var tuple = MemoryLayout.PrimitiveTuple(set, owner, type, formatter, (index, offset) =>
            {
                var child = Describe(set, owner, formatter, names, bindings, type.Args[index], depth + 1)!;
                fields.Add(new(index.ToString(System.Globalization.CultureInfo.InvariantCulture), offset, child));
            });
            return tuple == null ? null : new(type, tuple.Value.Size, null, false, fields.ToImmutable(), Tuple: true);
        }
        if (!TypeFacts.IsStructType(set, type, formatter) ||
            DefaultValuePlan.Resolve(set, formatter, bindings, type).Layout == null) return null;
        bool supported = true;
        var layout = MemoryLayout.Resolve(set, owner, type, formatter, depth, (image, field, storage, offset) =>
        {
            if (!supported) return;
            var name = names.Field(image, field, type.Args);
            if (VectorStorage.IsWordPair(image, image.Metadata.GetFieldDefinition(field).GetDeclaringType(), storage))
            {
                var (low, high) = VectorStorage.Words(name);
                var word = Describe(set, image, formatter, names, bindings, formatter.GetPrimitiveType(PrimitiveTypeCode.Int32), depth + 1)!;
                fields.Add(new(low, offset, word));
                fields.Add(new(high, offset + word.Size, word));
                return;
            }
            var child = Describe(set, image, formatter, names, bindings, storage, depth + 1);
            if (child == null || fields.Any(other => offset < other.Offset + other.Storage.Size &&
                other.Offset < offset + child.Size))
            {
                supported = false;
                return;
            }
            fields.Add(new(name, offset, child));
        });
        return supported && layout is { } shape ? new(type, shape.Size, null, false, fields.ToImmutable()) : null;
    }
}

/// <summary>相对于所属结构体起点的字节偏移，不受外部窗口起始地址和对齐方式影响。</summary>
internal sealed record BinaryField(string Name, int Offset, BinaryStorage Storage);
