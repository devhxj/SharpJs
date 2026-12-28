using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Analyzer;

/// <summary>把 Roslyn 的成员身份投影为元数据读取器使用的规范 CIL 签名。</summary>
/// <remarks>匹配调用点的实际参数。嵌套类型和方法的泛型变量分别编号。</remarks>
internal static class CilSignature
{
    internal static string Method(IMethodSymbol method)
    {
        if (method.ReducedFrom is { } extension)
            method = extension.IsGenericMethod ? extension.Construct(method.TypeArguments.ToArray()) : extension;
        var owner = Named(method.ContainingType);
        var prefix = method.Arity == 0 ? "" : $"generic<{method.Arity}> ";
        if (!method.IsStatic) prefix += "instance ";
        var result = Parameter(method.ReturnType, method.RefKind);
        var args = string.Join(", ", method.Parameters.Select(static p => Parameter(p.Type, p.RefKind)));
        return $"{prefix}{result} {owner}::{method.MetadataName}({args})";
    }

    internal static string Field(IFieldSymbol field, bool write, bool address)
    {
        var operation = FieldBindings.Operation(field.IsStatic, write, address);
        return $"{operation} {Type(field.Type)} {Named(field.ContainingType)}::{field.MetadataName}";
    }

    internal static string Definition(INamedTypeSymbol type)
    {
        if (type.ContainingType is { } parent) return Definition(parent) + "/" + type.MetadataName;
        var name = type.MetadataName;
        for (var ns = type.ContainingNamespace; ns is { IsGlobalNamespace: false }; ns = ns.ContainingNamespace)
            name = ns.MetadataName + "." + name;
        return name;
    }

    private static string Parameter(ITypeSymbol type, RefKind kind) =>
        Type(type) + (kind == RefKind.None ? "" : "&");

    private static string Type(ITypeSymbol type)
    {
        if (type is IDynamicTypeSymbol) return WhiteList.PrimitiveNames[nameof(Object)];
        if (type is IArrayTypeSymbol array) return Type(array.ElementType) + "[" + new string(',', array.Rank - 1) + "]";
        if (type is IPointerTypeSymbol pointer) return Type(pointer.PointedAtType) + "*";
        if (type is ITypeParameterSymbol parameter)
        {
            if (parameter.TypeParameterKind == TypeParameterKind.Method) return "!!" + parameter.Ordinal;
            var index = parameter.Ordinal;
            for (var parent = parameter.ContainingType?.ContainingType; parent != null; parent = parent.ContainingType)
                index += parent.Arity;
            return "!" + index;
        }
        // 仅返回值和实参使用原语关键字；成员所属类型始终是 System.Int32 等元数据名。
        if (type.SpecialType != SpecialType.None && WhiteList.PrimitiveNames.TryGetValue(type.MetadataName, out var keyword))
            return keyword;
        return type is INamedTypeSymbol named ? Named(named) : type.MetadataName;
    }

    private static string Named(INamedTypeSymbol type)
    {
        type = type.TupleUnderlyingType ?? type;
        var name = Definition(type);
        if (!type.IsGenericType) return name;
        // 嵌套类型在 CIL 中拥有外层的全部形参，Roslyn 则将它们分布在各级 ContainingType。
        var arguments = new List<string>();
        AppendArguments(type, arguments);
        return SignatureSyntax.StripArity(name) + "<" + string.Join(", ", arguments) + ">";

        static void AppendArguments(INamedTypeSymbol current, List<string> target)
        {
            if (current.ContainingType is { } parent) AppendArguments(parent, target);
            foreach (var arg in current.TypeArguments) target.Add(Type(arg));
        }
    }
}
