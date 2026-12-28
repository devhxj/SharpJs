using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    /// <summary>闭合比较器的契约。可达性按该契约保留回调，ILAst 传入同一载荷类型。</summary>
    /// <remarks>比较器单例按 T 区分，实际比较和散列按 Nullable 的底层 T 进行。</remarks>
    internal readonly record struct ComparerCall(RuntimeOp Operation, TypeInfo Element);

    /// <summary>识别元组实际调用的成员。构造、读取字段和比较其他接口均不要求生成分量回调。</summary>
    internal static RuntimeOp? TupleOperation(AssemblySet set, LoadedAssembly from, TypeInfo tuple,
        string name, MethodSignature<TypeInfo> signature)
    {
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0 ||
            !FrameworkTypeInfo.IsValueTuple(set, from, tuple, out _)) return null;
        if (name == nameof(object.Equals) && signature.ParameterTypes is [var operand] &&
            TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Boolean))
        {
            if (FrameworkTypeInfo.IsObject(set, from, operand)) return RuntimeOp.ValueEqualsObject;
            if (FrameworkTypeInfo.SameType(set, from, operand, tuple)) return RuntimeOp.ValueEquals;
        }
        if (!signature.ParameterTypes.IsEmpty) return null;
        if (name == nameof(object.GetHashCode) && TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Int32))
            return RuntimeOp.ValueHash;
        if (name == nameof(object.ToString) && FrameworkTypeInfo.IsString(set, from, signature.ReturnType))
            return RuntimeOp.ValueToString;
        return null;
    }

    internal static ComparerCall? Comparer(AssemblySet set, LoadedAssembly from, TypeInfo parent,
        string name, MethodSignature<TypeInfo> signature)
    {
        if (parent.Args is not [var type] || signature.GenericParameterCount != 0 ||
            !FrameworkTypeInfo.IsEqualityComparer(set, from, parent)) return null;
        var parameters = signature.ParameterTypes;
        if (!signature.Header.IsInstance)
            return name == "get_Default" && parameters.IsEmpty &&
                FrameworkTypeInfo.SameType(set, from, signature.ReturnType, parent)
                ? new(RuntimeOp.EqualityComparerDefault, type) : null;

        var payload = NullableTypeInfo.TryGetUnderlying(set, type, out var element) ? element : type;
        if (name == nameof(object.Equals) && parameters is [var left, var right] &&
            TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Boolean) &&
            FrameworkTypeInfo.SameType(set, from, left, type) && FrameworkTypeInfo.SameType(set, from, right, type))
            return new(RuntimeOp.EqualityComparerEquals, payload);
        if (name == nameof(object.GetHashCode) && parameters is [var value] &&
            TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Int32) &&
            FrameworkTypeInfo.SameType(set, from, value, type))
            return new(RuntimeOp.EqualityComparerHash, payload);
        return null;
    }

    /// <summary>通过实际核心库的虚方法取得默认比较器调用的对象槽，同名隐藏方法没有该身份。</summary>
    internal static Method? ObjectSlot(AssemblySet set, TypeNameFormatter formatter, RuntimeOp operation)
    {
        if (!FrameworkTypeInfo.TryFindCoreType(set, typeof(object).FullName!, out var assembly, out var type)) return null;
        var owner = new Owner(assembly, type, Instantiation.Empty);
        foreach (var method in owner.Definition.GetMethods())
        {
            var slot = new Method(owner, method);
            if (!slot.IsVirtual) continue;
            var signature = slot.Definition.DecodeSignature(formatter, owner.Inst);
            if (!signature.Header.IsInstance || signature.GenericParameterCount != 0) continue;
            if (operation == RuntimeOp.ObjectEquals && slot.Name == nameof(object.Equals) &&
                signature.ParameterTypes is [var argument] && FrameworkTypeInfo.IsObject(set, assembly, argument) &&
                TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Boolean)) return slot;
            if (operation == RuntimeOp.ObjectHash && slot.Name == nameof(object.GetHashCode) &&
                signature.ParameterTypes.IsEmpty && TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Int32))
                return slot;
            if (operation == RuntimeOp.ObjectString && slot.Name == nameof(object.ToString) &&
                signature.ParameterTypes.IsEmpty && FrameworkTypeInfo.IsString(set, assembly, signature.ReturnType))
                return slot;
        }
        return null;
    }
}
