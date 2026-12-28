using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>在签名表示层解释数组、引用及原语。后缀必须和解码器保留的元素节点一致。</summary>
internal static class TypeShapeInfo
{
    /// <summary>同一签名上下文内按元数据映像和结构比较。跨映像解析请使用 FrameworkTypeInfo.SameType。</summary>
    internal static bool SameSignature(TypeInfo left, TypeInfo right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left.Source != right.Source || left.Display != right.Display || left.Handle != right.Handle ||
            left.Owner != right.Owner || left.GenericParameterIndex != right.GenericParameterIndex ||
            left.Args.Length != right.Args.Length) return false;
        for (int i = 0; i < left.Args.Length; i++)
            if (!SameSignature(left.Args[i], right.Args[i])) return false;
        return true;
    }

    internal static PrimitiveTypeCode PrimitiveCode(TypeInfo type)
    {
        if (type.Source == TypeSource.Other) return PrimitiveSignature.Code(type.Display);
        var code = PrimitiveSignature.TagCode(type.Display);
        return code != default && FrameworkAssembly.IsCoreScope(type) ? code : default;
    }

    internal static bool IsPrimitive(TypeInfo type, PrimitiveTypeCode code) => PrimitiveCode(type) == code;

    // 公开 TypeInfo 允许调用方省略元素。栈分类和边界声明可读取外形，解引用必须另行取得元素。
    internal static bool HasVectorShape(TypeInfo type) =>
        type.Source == TypeSource.Other && type.Display.EndsWith("[]", StringComparison.Ordinal);

    internal static bool HasByReferenceShape(TypeInfo type) =>
        type.Source == TypeSource.Other && type.Display.EndsWith('&');

    internal static bool IsPointer(TypeInfo type) =>
        type.Source == TypeSource.Other && type.Display.EndsWith('*');

    internal static bool IsFunctionPointer(TypeInfo type) =>
        type.Source == TypeSource.Other && type.Display.StartsWith("method ", StringComparison.Ordinal);

    internal static bool IsSZArray(TypeInfo type, out TypeInfo element)
    {
        element = null!;
        if (!HasVectorShape(type) || type.Args is not [var candidate]) return false;
        element = candidate;
        return true;
    }

    internal static bool TryGetArray(TypeInfo type, out TypeInfo element, out int rank)
    {
        element = null!;
        rank = 0;
        if (type.Source != TypeSource.Other || type.Args is not [var candidate]) return false;
        var display = type.Display;
        if (display.Length < 3 || display[^1] != ']') return false;
        int bracket = display.LastIndexOf('[');
        if (bracket <= 0) return false;
        var shape = display.AsSpan(bracket + 1, display.Length - bracket - 2);
        for (int i = 0; i < shape.Length; i++)
            if (shape[i] != ',') return false;
        element = candidate;
        rank = shape.Length + 1;
        return true;
    }

    internal static bool IsByReference(TypeInfo type, out TypeInfo element)
    {
        element = null!;
        if (!HasByReferenceShape(type) || type.Args is not [var candidate]) return false;
        element = candidate;
        return true;
    }
}
