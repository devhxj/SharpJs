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
    internal const int MaxLayoutDepth = 64;

    /// <summary>按闭合 CLR 存储判断是否含有 GC 引用，包括 ref struct 中的托管内部指针。</summary>
    /// <remarks>只沿值类型的实例字段展开。静态字段、非托管指针以及 JS 载体的辅助字段不影响结果。
    /// 无法解析的类型不能用于裁剪条件，也不能让 VM 的自调用占位方法进入普通翻译。</remarks>
    internal static bool? ContainsManagedReferences(AssemblySet set, LoadedAssembly owner, TypeInfo type,
        TypeNameFormatter formatter, int depth = 0)
    {
        if (type.IsGenericParameter || depth >= MaxLayoutDepth) return null;
        if (TypeShapeInfo.IsPointer(type) || TypeShapeInfo.IsFunctionPointer(type) || TypeFacts.IsPrimitiveValueType(type))
            return false;
        if (TypeShapeInfo.HasByReferenceShape(type) || TypeShapeInfo.TryGetArray(type, out _, out _) ||
            TypeShapeInfo.PrimitiveCode(type) is PrimitiveTypeCode.String or PrimitiveTypeCode.Object or PrimitiveTypeCode.TypedReference)
            return true;
        if (!TypeFacts.TryResolve(set, owner, type, out var image, out var handle)) return null;
        if (!TypeFacts.IsValueTypeDefinition(set, image, handle, formatter)) return true;
        var definition = image.Metadata.GetTypeDefinition(handle);
        if (image.IsReferenceImage || definition.GetGenericParameters().Count != type.Args.Length) return null;
        var instance = new Instantiation(type.Args, []);
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = image.Metadata.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & FieldAttributes.Static) != 0) continue;
            var nested = field.DecodeSignature(formatter, instance);
            var contains = ContainsManagedReferences(set, image, nested, formatter, depth + 1);
            if (contains != false) return contains;
        }
        return false;
    }

    private static readonly int ReferenceSize = PrimitiveStorage.FromCode(PrimitiveTypeCode.IntPtr).Width;
    private static readonly MemoryLayout Reference = new(ReferenceSize, ReferenceSize);

    internal static int ElementSize(string tag) => PrimitiveStorage.FromTag(tag).Width;

    /// <summary>CoreCLR 自动布局的纯基元元组按槽宽从大到小放置，同宽按声明次序排布。
    /// 记录偏移时仍以逻辑 Item 下标定位。含引用、嵌套聚合值或 Rest 的布局需要另行验证。</summary>
    internal static MemoryLayout? PrimitiveTuple(AssemblySet set, LoadedAssembly owner, TypeInfo type,
        TypeNameFormatter formatter, Action<int, int>? itemAt = null)
    {
        if (!FrameworkTypeInfo.IsValueTuple(set, owner, type, out var arity) || arity == 0 || arity == TupleLayout.Width)
            return null;
        Span<int> widths = stackalloc int[arity];
        int alignment = 1;
        for (int i = 0; i < arity; i++)
        {
            var item = type.Args[i];
            var slot = PrimitiveStorage.FromType(formatter.EnumStorage(item) ?? item);
            if (!slot.IsPrimitive) return null;
            widths[i] = slot.Width;
            alignment = Math.Max(alignment, slot.Width);
        }
        int size = 0;
        for (int width = alignment; width > 0; width >>= 1)
            for (int i = 0; i < arity; i++)
                if (widths[i] == width)
                {
                    itemAt?.Invoke(i, size);
                    size += width;
                }
        return new((int)Align(size, alignment), alignment);
    }

    internal static MemoryLayout? Resolve(AssemblySet set, LoadedAssembly owner, TypeInfo type,
        TypeNameFormatter formatter, int depth = 0, Action<LoadedAssembly, FieldDefinitionHandle, TypeInfo, int>? fieldAt = null)
    {
        var storage = PrimitiveStorage.FromType(type);
        if (storage.IsPrimitive) return new(storage.Width, storage.Width);
        if (TypeShapeInfo.PrimitiveCode(type) is PrimitiveTypeCode.String or PrimitiveTypeCode.Object ||
            TypeShapeInfo.IsPointer(type) || TypeShapeInfo.IsFunctionPointer(type) ||
            TypeShapeInfo.HasByReferenceShape(type) || TypeShapeInfo.TryGetArray(type, out _, out _)) return Reference;
        if (depth >= MaxLayoutDepth || !TypeFacts.TryResolve(set, owner, type, out var assembly, out var handle)) return null;
        if (!TypeFacts.IsValueTypeDefinition(set, assembly, handle, formatter)) return Reference;
        var definition = assembly.Metadata.GetTypeDefinition(handle);
        var kind = definition.Attributes & TypeAttributes.LayoutMask;
        if (kind == TypeAttributes.AutoLayout && formatter.EnumStorage(type) == null)
            return fieldAt == null ? PrimitiveTuple(set, owner, type, formatter) : null;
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
            fieldAt?.Invoke(assembly, fieldHandle, fieldType, (int)offset);
            size = Math.Max(size, (int)offset + member.Size);
        }
        long total = layout.Size > 0 ? Math.Max(layout.Size, size) : Align(size, alignment);
        if (TypeShape.TryGetInlineArrayLength(assembly, handle, formatter, out var length))
            total *= length;
        return total <= int.MaxValue ? new((int)Math.Max(1, total), alignment) : null;
    }

    private static long Align(int offset, int boundary) => ((long)offset + boundary - 1) / boundary * boundary;
}
