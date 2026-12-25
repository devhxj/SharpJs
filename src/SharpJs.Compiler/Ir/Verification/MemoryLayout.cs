using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Ir;

/// <summary>计算 64 位目标上托管 sizeof 和对齐。无法证明布局时返回空值。</summary>
/// <remarks>互操作布局会把 bool 扩为四字节，且需要加载目标程序集。这里仅读取元数据。</remarks>
internal readonly record struct MemoryLayout(int Size, int Alignment)
{
    // 畸形字段可能在递归时不断扩张泛型实参。仅按 TypeDef 判环会误拒绝合法的 Box<Box<int>>。
    private const int MaxLayoutDepth = 64;
    private static readonly int ReferenceSize = PrimitiveStorage.FromCode(PrimitiveTypeCode.IntPtr).Width;
    private static readonly MemoryLayout Reference = new(ReferenceSize, ReferenceSize);

    internal static int ElementSize(string tag) => PrimitiveStorage.FromTag(tag).Width;

    internal static MemoryLayout? Resolve(AssemblySet set, LoadedAssembly owner, TypeInfo type,
        TypeNameFormatter formatter, int depth = 0)
    {
        var storage = PrimitiveStorage.FromType(type);
        if (storage.IsPrimitive) return new(storage.Width, storage.Width);
        if (TypeShapeInfo.IsPointer(type) || TypeShapeInfo.IsFunctionPointer(type) ||
            TypeShapeInfo.HasByReferenceShape(type) || TypeShapeInfo.TryGetArray(type, out _, out _)) return Reference;
        if (depth >= MaxLayoutDepth || !TypeFacts.TryResolve(set, owner, type, out var assembly, out var handle)) return null;
        if (!TypeFacts.IsValueTypeDefinition(set, assembly, handle, formatter)) return Reference;
        var definition = assembly.Metadata.GetTypeDefinition(handle);
        var kind = definition.Attributes & TypeAttributes.LayoutMask;
        if (kind == TypeAttributes.AutoLayout && TypeFacts.EnumStorage(set, type, formatter) == null) return null;
        var layout = definition.GetLayout();
        // CLR 默认对齐上限是 8，显式 Pack 优先。它与引用宽度是两项独立约定。
        int pack = layout.PackingSize == 0 ? 8 : layout.PackingSize;
        int size = 0, alignment = 1;
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = assembly.Metadata.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & FieldAttributes.Static) != 0) continue;
            var fieldType = field.DecodeSignature(formatter, new Instantiation(type.Args, []));
            if (Resolve(set, assembly, fieldType, formatter, depth + 1) is not { } member) return null;
            int boundary = Math.Min(pack, member.Alignment);
            alignment = Math.Max(alignment, boundary);
            long offset = kind == TypeAttributes.ExplicitLayout ? field.GetOffset() : Align(size, boundary);
            if (offset < 0 || offset + member.Size > int.MaxValue) return null;
            size = Math.Max(size, (int)offset + member.Size);
        }
        long total = layout.Size > 0 ? Math.Max(layout.Size, size) : Align(size, alignment);
        if (TypeShape.TryGetInlineArrayLength(assembly, handle, formatter, out var length))
            total *= length;
        return total <= int.MaxValue ? new((int)Math.Max(1, total), alignment) : null;
    }

    private static long Align(int offset, int boundary) => ((long)offset + boundary - 1) / boundary * boundary;
}
