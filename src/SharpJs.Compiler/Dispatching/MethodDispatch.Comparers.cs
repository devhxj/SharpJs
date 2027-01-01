using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Dispatching;

internal static partial class MethodDispatch
{
    /// <summary>只有直接读取 Default 才证明该实例一定是内建工厂的结果。集合属性仍可能返回用户比较器。</summary>
    internal static TypeInfo? DefaultComparerElement(AssemblySet set, LoadedAssembly from, TypeInfo owner,
        string name, MethodSignature<TypeInfo> signature, string? factory) =>
        (factory == typeof(EqualityComparer<>).FullName || factory == typeof(Comparer<>).FullName) &&
        name == "get_" + nameof(EqualityComparer<int>.Default) && !signature.Header.IsInstance &&
        signature.GenericParameterCount == 0 && signature.ParameterTypes.IsEmpty &&
        signature.ReturnType.Args is [var element] &&
        FrameworkTypeInfo.IsCoreIdentity(set, from, owner, factory!) &&
        FrameworkTypeInfo.SameType(set, from, owner, signature.ReturnType) ? element : null;

    /// <summary>存储显式比较器的导入与普通接口调用共用的闭合槽。实现位置可以由不同类提供。</summary>
    internal readonly record struct ComparerSlots(Method Equality, Method Hash);

    /// <summary>排序中显式比较器以原始 T 为参数。默认比较跳过 null 后按可空值的载荷选择 CompareTo。</summary>
    /// <remarks>闭包和调用验证共同解析接口。只读取已绑定的接口槽，不能让用户类型上碰巧同名的
    /// Compare 或 CompareTo 方法接管调用。数值枚举依底层存储确定比较时的符号。</remarks>
    internal static (string Tag, Method? Comparable, Method? Comparer) ResolveOrdering(AssemblySet set,
        TypeNameFormatter formatter, LoadedAssembly from, TypeInfo element, TypeInfo? comparer)
    {
        Method? compare = null, compareTo = null;
        if (comparer != null && TypeFacts.TryResolve(set, from, comparer, out var assembly, out var type))
            compare = ImplicitCallback(set, formatter, new(assembly, type, new(comparer.Args, [])),
                typeof(IComparer<>), nameof(IComparer<int>.Compare), element, virtualDispatch: true);
        if (NullableTypeInfo.TryGetUnderlying(set, element, out var payload)) element = payload;
        if (TypeFacts.TryResolve(set, from, element, out var image, out var definition) && !FrameworkAssembly.IsFramework(image))
            compareTo = ImplicitCallback(set, formatter, new(image, definition, new(element.Args, [])),
                typeof(IComparable<>), nameof(IComparable<int>.CompareTo), element, virtualDispatch: true);
        return (TypeFacts.RuntimeTypeTag(formatter.EnumStorage(element) ?? element), compareTo, compare);
    }

    /// <summary>非泛型入口以 object 接收实参。实际应调用的比较和散列由工厂闭合实参确定。</summary>
    internal static RuntimeOp? ObjectComparerOperation(AssemblySet set, LoadedAssembly from, TypeInfo owner,
        string name, MethodSignature<TypeInfo> signature)
    {
        if (!FrameworkTypeInfo.IsCoreIdentity(set, from, owner, typeof(System.Collections.IEqualityComparer).FullName!) &&
            !FrameworkTypeInfo.IsCoreIdentity(set, from, owner, typeof(StringComparer).FullName!)) return null;
        return ComparerOperation(set, from, name, signature, PrimitiveSignature.Decode(PrimitiveTypeCode.Object));
    }

    private static RuntimeOp? ComparerOperation(AssemblySet set, LoadedAssembly from, string name,
        MethodSignature<TypeInfo> signature, TypeInfo key)
    {
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0) return null;
        if (name == nameof(IEqualityComparer<int>.Equals) && TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Boolean) &&
            signature.ParameterTypes is [var left, var right] &&
            FrameworkTypeInfo.SameType(set, from, left, key) && FrameworkTypeInfo.SameType(set, from, right, key))
            return RuntimeOp.ValueEquals;
        if (name == nameof(IEqualityComparer<int>.GetHashCode) && TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Int32) &&
            signature.ParameterTypes is [var value] && FrameworkTypeInfo.SameType(set, from, value, key))
            return RuntimeOp.ValueHash;
        return null;
    }

    /// <summary>从已经匹配的形参取得两个声明。不能用同名业务接口或仅凭成员名登记隐式回调。</summary>
    internal static ComparerSlots? ResolveComparerSlots(AssemblySet set, TypeNameFormatter formatter,
        LoadedAssembly from, TypeInfo comparer)
    {
        if (comparer.Args is not [var key] ||
            !FrameworkTypeInfo.IsCoreIdentity(set, from, comparer, typeof(IEqualityComparer<>).FullName!) ||
            !TypeFacts.TryResolve(set, from, comparer, out var assembly, out var type)) return null;
        var owner = new Owner(assembly, type, new(comparer.Args, []));
        Method? equality = null, hash = null;
        foreach (var handle in owner.Definition.GetMethods())
        {
            var method = new Method(owner, handle);
            if (!method.IsVirtual) continue;
            switch (ComparerOperation(set, from, method.Name, method.Definition.DecodeSignature(formatter, owner.Inst), key))
            {
                case RuntimeOp.ValueEquals: equality = method; break;
                case RuntimeOp.ValueHash: hash = method; break;
            }
        }
        return equality.HasValue && hash.HasValue ? new(equality.Value, hash.Value) : null;
    }

    /// <summary>识别按分量实现的对象槽。构造、读取字段和比较其他接口均不要求生成分量回调。</summary>
    internal static RuntimeOp? ComponentOperation(AssemblySet set, LoadedAssembly from, TypeInfo receiver,
        string name, MethodSignature<TypeInfo> signature)
    {
        if (!signature.Header.IsInstance || signature.GenericParameterCount != 0 ||
            !FrameworkTypeInfo.IsComponentValue(set, from, receiver)) return null;
        if (name == nameof(object.Equals) && signature.ParameterTypes is [var operand] &&
            TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Boolean))
        {
            if (FrameworkTypeInfo.IsObject(set, from, operand)) return RuntimeOp.ValueEqualsObject;
            if (FrameworkTypeInfo.IsValueTuple(receiver) && FrameworkTypeInfo.SameType(set, from, operand, receiver))
                return RuntimeOp.ValueEquals;
        }
        if (!signature.ParameterTypes.IsEmpty) return null;
        if (name == nameof(object.GetHashCode) && TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Int32))
            return RuntimeOp.ValueHash;
        if (name == nameof(object.ToString) && FrameworkTypeInfo.IsString(set, from, signature.ReturnType))
            return RuntimeOp.ValueToString;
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
