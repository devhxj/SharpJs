using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

internal enum MemoryProtocol
{
    None,
    SpanFromPointer,
    TaskReferenceSpan,
    GetPinnableReference,
    ArgIteratorCreate,
    ArgIteratorNext,
    ArgIteratorRemainingCount
}

internal readonly record struct MemoryCallMatch(MemoryProtocol Protocol, TypeInfo? Element = null)
{
    internal static MemoryCallMatch None => new(MemoryProtocol.None);
}

/// <summary>用程序集身份、声明类型和完整签名识别内存、Span 与 ArgIterator 协议。</summary>
/// <remarks>
/// 仅比较方法名和形参个数会把用户同名类型或框架重载误判为内建操作。
/// 不匹配时返回 None，由后续协议或未映射 API 诊断处理。
/// </remarks>
internal static class MemoryCallMatcher
{
    internal static MemoryCallMatch Match(TypeInfo parent, string name,
        MethodSignature<TypeInfo> signature)
    {
        if (!IsFrameworkMemoryType(parent)) return MemoryCallMatch.None;
        var definition = parent.DefinitionName;
        if (IsSpan(definition) && parent.Args is [var element])
            return MatchSpan(element, name, signature);
        if (definition == typeof(ArgIterator).FullName)
            return MatchArgIterator(name, signature);
        return MemoryCallMatch.None;
    }

    private static MemoryCallMatch MatchSpan(TypeInfo element, string name, MethodSignature<TypeInfo> signature)
    {
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0)
            return MemoryCallMatch.None;
        if (name == ".ctor" && IsVoid(signature.ReturnType))
        {
            var parameters = signature.ParameterTypes;
            if (parameters.Length == 1 && IsByRefOf(parameters[0], element) && SuspensionShape.Classify(element).IsTask)
                return new(MemoryProtocol.TaskReferenceSpan, element);
            if (parameters.Length == 2 && IsVoidPointer(parameters[0]) && IsInt32(parameters[1]))
                return new(MemoryProtocol.SpanFromPointer, element);
            return MemoryCallMatch.None;
        }
        if (name == nameof(Span<int>.GetPinnableReference) && signature.ParameterTypes.IsEmpty &&
            IsByRefOf(signature.ReturnType, element))
            return new(MemoryProtocol.GetPinnableReference, element);
        return MemoryCallMatch.None;
    }

    private static MemoryCallMatch MatchArgIterator(string name, MethodSignature<TypeInfo> signature)
    {
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0)
            return MemoryCallMatch.None;
        var parameters = signature.ParameterTypes;
        if (name == ".ctor" && IsVoid(signature.ReturnType) && parameters.Length == 1 &&
            parameters[0].DefinitionName == typeof(RuntimeArgumentHandle).FullName &&
            FrameworkAssembly.IsCoreScope(parameters[0]))
            return new(MemoryProtocol.ArgIteratorCreate);
        // typedref 既能直接编码为 ELEMENT_TYPE_TYPEDBYREF，也可通过核心库 TypeRef 引用。
        if (name == nameof(ArgIterator.GetNextArg) && parameters.IsEmpty &&
            (TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.TypedReference) ||
             signature.ReturnType.DefinitionName == typeof(TypedReference).FullName &&
             FrameworkAssembly.IsCoreScope(signature.ReturnType)))
            return new(MemoryProtocol.ArgIteratorNext);
        if (name == nameof(ArgIterator.GetRemainingCount) && parameters.IsEmpty && IsInt32(signature.ReturnType))
            return new(MemoryProtocol.ArgIteratorRemainingCount);
        return MemoryCallMatch.None;
    }

    private static bool IsFrameworkMemoryType(TypeInfo type) =>
        FrameworkAssembly.IsCoreScope(type) || type.DeclaredAssemblyName == "System.Memory";

    private static bool IsSpan(string definition) =>
        definition == typeof(Span<>).FullName || definition == typeof(ReadOnlySpan<>).FullName;

    private static bool IsByRefOf(TypeInfo type, TypeInfo element) =>
        TypeShapeInfo.IsByReference(type, out var item) && TypeShapeInfo.SameSignature(item, element);

    private static bool IsVoidPointer(TypeInfo type) =>
        TypeShapeInfo.IsPointer(type) && type.Args is [var element] && IsVoid(element);

    private static bool IsVoid(TypeInfo type) => TypeShapeInfo.PrimitiveCode(type) == PrimitiveTypeCode.Void;

    private static bool IsInt32(TypeInfo type) => TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Int32);
}
