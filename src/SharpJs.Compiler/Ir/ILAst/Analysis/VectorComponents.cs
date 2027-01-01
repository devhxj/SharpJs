using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics;
using SharpJs.Compiler.Metadata;
using OperatorDeclaration = ICSharpCode.Decompiler.CSharp.Syntax.OperatorDeclaration;
using OperatorType = ICSharpCode.Decompiler.CSharp.Syntax.OperatorType;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>从 CoreLib 已验证的 Vector128 单精度运算识别可以逐分量计算的直线方法。</summary>
/// <remarks>
/// 只消去在方法内部创建且不会逃逸的向量。二元运算的左右次序、单精度舍入点和水平归约顺序
/// 来自实际方法体。重载声明只允许尝试，遇到不认识的调用、初始化器或布局时保留托管方法。
/// </remarks>
internal sealed partial class VectorComponents(LoadedAssembly image, TypeDefinitionHandle owner, BinaryStorage layout,
    BindingFacts facts)
{
    internal enum Operation
    {
        None, Create, Broadcast, Scalar, One, UnitX, UnitY, Add, Subtract, Multiply, Divide, Negate,
        Equal, NotEqual, Min, Max, Sum, Dot, DistanceSquared, Length, LengthSquared, Normalize, Transform,
        MatrixCreate, MatrixMultiply
    }

    internal BinaryStorage? Matrix { get; private set; }
    private int Width => layout.Fields.Length;

    internal static bool PackedSingles(BinaryStorage value, int count)
    {
        if (value.Size != count * sizeof(float) || value.Fields.Length != count) return false;
        for (int i = 0; i < count; i++)
            if (value.Fields[i].Offset != i * sizeof(float) ||
                !TypeShapeInfo.IsPrimitive(value.Fields[i].Storage.Type, PrimitiveTypeCode.Single)) return false;
        return true;
    }

    /// <summary>构造器只有在完整转发参数并把工厂结果整体写入 this 时，才可直接初始化字段。</summary>
    internal Operation Constructor(VerifiedOperationList body)
    {
        if (body is not [BoundMakeRef { Target: IrThisReferenceTarget }, .., var create,
            BoundStoreIndirect { NeedsClone: true }] || Local(create, nameof(Vector2.Create)) is not { } factory)
            return Operation.None;
        int arguments = body.Length - 3;
        if (arguments != 1 && arguments != Width) return Operation.None;
        for (int i = 1; i <= arguments; i++)
            if (body[i] is not BoundLoadArg { Type: StackType.Float64, Index: var index } || index != i)
                return Operation.None;
        var operation = Identify(factory);
        return operation == (arguments == 1 ? Operation.Broadcast : Operation.Create) ? operation : Operation.None;
    }

    internal Operation Identify(VerifiedOperationList body)
    {
        // 读取和写回只跨越同一向量类型的低位分量。比较要求高位清零，不能消费 Unsafe 的未指定高位。
        if (body is [BoundLoadArg { Index: 0 }, var a, BoundLoadArg { Index: 1 }, var b, var comparison] &&
            Widen(a, true) && Widen(b, true))
            return LaneOperator(comparison) switch
            {
                OperatorType.Equality => Operation.Equal,
                OperatorType.Inequality => Operation.NotEqual,
                _ => Operation.None
            };
        if (Width == 2 && body is [BoundLoadArg { Index: 0 }, var widen, var broadcast, var first] &&
            Widen(widen) && Reduction(broadcast) && Static(first, typeof(Vector), nameof(Vector.ToScalar)))
            return Operation.Sum;
        if (Width == 2 && body.Length > 1 && Sum(body[body.Length - 1]))
            return Reduced(body, false);
        if (Width == 2 && body is [.., var sum, var sqrt] && Sum(sum) && Static(sqrt, typeof(float), nameof(float.Sqrt)))
            return Reduced(body, true);
        if (body.Length < 2 || !Narrow(body[body.Length - 1])) return Operation.None;

        if (body is [BoundLoadArg { Index: 0 }, var left, BoundLoadArg { Index: 1 }, var right, var binary, _] &&
            Widen(left) && Widen(right))
        {
            if (Native(binary, nameof(Vector128.Min))) return Operation.Min;
            if (Native(binary, nameof(Vector128.Max))) return Operation.Max;
            return LaneOperator(binary) switch
            {
                OperatorType.Addition => Operation.Add,
                OperatorType.Subtraction => Operation.Subtract,
                OperatorType.Multiply => Operation.Multiply,
                OperatorType.Division => Operation.Divide,
                _ => Operation.None
            };
        }
        if (body is [BoundLoadArg { Index: var i }, var vector, BoundLoadArg { Index: var j, Type: StackType.Float64 }, var scale, _]
            && Widen(vector) && (i, j) is (0, 1) or (1, 0))
            return LaneOperator(scale) switch
            {
                OperatorType.Multiply => Operation.Multiply,
                OperatorType.Division when i == 0 => Operation.Divide,
                _ => Operation.None
            };
        if (body is [BoundLoadArg { Index: 0 }, var input, var negate, _] &&
            Widen(input) && LaneOperator(negate) == OperatorType.UnaryNegation) return Operation.Negate;
        if (body is [BoundLoadArg { Index: 0, Type: StackType.Float64 }, var create, _])
        {
            if (Native(create, nameof(Vector128.Create))) return Operation.Broadcast;
            if (Native(create, nameof(Vector128.CreateScalar))) return Operation.Scalar;
        }
        if (body is [var one, _] && LaneMember(one) == "get_One") return Operation.One;
        if (body is [BoundLoadConst { Value: 1f }, var scalar, _] && Native(scalar, nameof(Vector128.CreateScalar)))
            return Operation.UnitX;
        if (body is [_, _, _, _, var pack, _] && Native(pack, nameof(Vector128.Create)))
        {
            if (body is [BoundLoadConst { Value: 0f }, BoundLoadConst { Value: 1f },
                BoundLoadConst { Value: 0f }, BoundLoadConst { Value: 0f }, _, _]) return Operation.UnitY;
            for (int lane = 0; lane < 4; lane++)
                if (lane < Width ? body[lane] is not BoundLoadArg { Type: StackType.Float64, Index: var index } || index != lane
                    : body[lane] is not BoundLoadConst { Value: 0f }) return Operation.None;
            return Operation.Create;
        }

        if (Width != 2) return Operation.None;
        if (body is [BoundLoadArg { Index: 0 }, var v, BoundCopy, BoundCopy, var square, var reduce,
            var extend, var root, var divide, _] && Widen(v) && LaneOperator(square) == OperatorType.Multiply &&
            Reduction(reduce) && Widen(extend) && Native(root, nameof(Vector128.Sqrt)) &&
            LaneOperator(divide) == OperatorType.Division) return Operation.Normalize;
        return AffineTransform(body) ? Operation.Transform : Operation.None;
    }

    private Operation Reduced(VerifiedOperationList body, bool root)
    {
        if (body is [BoundMakeRef { Target: IrThisReferenceTarget }, BoundLoadIndirect { Type: StackType.ValueType },
            var source, BoundCopy, var square, var result, ..] && body.Length == (root ? 8 : 7) && Widen(source) &&
            LaneOperator(square) == OperatorType.Multiply && Narrow(result))
            return root ? Operation.Length : Operation.LengthSquared;
        if (root || body is not [BoundLoadArg { Index: 0 }, var left, BoundLoadArg { Index: 1 }, var right, ..,
            var product, var vector, _] || !Widen(left) || !Widen(right) ||
            LaneOperator(product) != OperatorType.Multiply || !Narrow(vector)) return Operation.None;
        if (body.Length == 7) return Operation.Dot;
        return body.Length == 9 && LaneOperator(body[4]) == OperatorType.Subtraction && body[5] is BoundCopy
            ? Operation.DistanceSquared : Operation.None;
    }

    private bool Sum(BoundOperation operation) =>
        Local(operation, nameof(Vector2.Sum)) is [BoundLoadArg { Index: 0 }, var widen, var combine, var first] &&
        Widen(widen) && Reduction(combine) && Static(first, typeof(Vector), nameof(Vector.ToScalar));

    // 只有 [1, 0, 3, 2] 的交换加法能证明前两个分量均为 x + y。不能把其他掩码一并折叠。
    private bool Reduction(BoundOperation operation) =>
        Local(operation, "SumAndBroadcast") is [BoundLoadArg { Index: 0 }, BoundLoadArg { Index: 0 },
            BoundLoadConst { Value: 1 }, BoundLoadConst { Value: 0 }, BoundLoadConst { Value: 3 },
            BoundLoadConst { Value: 2 }, var mask, var shuffle, var add, var narrow] &&
        Native(mask, nameof(Vector128.Create)) && Native(shuffle, nameof(Vector128.Shuffle)) &&
        LaneOperator(add) == OperatorType.Addition && Narrow(narrow);

    // Matrix3x2 的只读别名把六个 float 分成三行。核对实际行偏移、下标和乘加顺序，避免
    // 将 Matrix4x4 或 Quaternion 重载当作相同的仿射变换，也避免在读完所有行之前修改矩阵。
    private bool AffineTransform(VerifiedOperationList body)
    {
        return body is [BoundLoadArg { Index: 0 }, var input, BoundMakeRef { Target: IrParameterReferenceTarget { Index: 1 } },
                   var alias, var transform, _] && Widen(input) && MatrixAlias(alias, read: true) is { } rows &&
               Local(transform, nameof(Vector2.Transform)) is { } inner && TransformRow(inner, rows, translate: true);
    }

    private bool TransformRow(VerifiedOperationList body, BinaryStorage rows, bool translate)
    {
        if (body is not [
            BoundLoadArg { Index: 1 }, BoundLoadField x, var wx, BoundLoadArg { Index: 0 }, BoundLoadConst { Value: 0 },
            var readX, var multiply, BoundStoreLocal { Index: 0 },
            BoundLoadArg { Index: 1 }, BoundLoadField y, var wy, BoundLoadArg { Index: 0 }, BoundLoadConst { Value: 1 },
            var readY, var create, BoundLoadLocal { Index: 0 }, var addProduct, ..] ||
            x.FieldJsName != rows.Fields[0].Name || y.FieldJsName != rows.Fields[1].Name ||
            !Widen(wx) || !Widen(wy) || !Native(readX, nameof(Vector128.GetElement)) ||
            !Native(readY, nameof(Vector128.GetElement)) || !Native(create, nameof(Vector128.Create)) ||
            LaneOperator(multiply) != OperatorType.Multiply || !Native(addProduct, nameof(Vector128.MultiplyAddEstimate))) return false;
        if (!translate) return body.Length == 17;
        return body.Length == 23 && body is [.., BoundStoreLocal { Index: 0 }, BoundLoadLocal { Index: 0 },
            BoundLoadArg { Index: 1 }, BoundLoadField z, var wz, var add] && z.FieldJsName == rows.Fields[2].Name &&
            Widen(wz) && LaneOperator(add) == OperatorType.Addition;
    }

    private bool Widen(BoundOperation operation, bool zero = false) =>
        Native(operation, nameof(Vector128.AsVector128)) ||
        !zero && Native(operation, nameof(Vector128.AsVector128Unsafe));

    private bool Narrow(BoundOperation operation) => Native(operation, Width switch
    {
        2 => nameof(Vector128.AsVector2), 3 => nameof(Vector128.AsVector3), _ => nameof(Vector128.AsVector4)
    });

    private VerifiedOperationList? Local(BoundOperation operation, string name) =>
        Target(operation, owner) is { Instance.IsEmpty: true } target &&
        image.Metadata.StringComparer.Equals(image.Metadata.GetMethodDefinition(target.Handle).Name, name)
            ? facts.CoreBody(image, target.Handle) : null;

    private bool Native(BoundOperation operation, string name) => Static(operation, typeof(Vector128), name);

    private bool Static(BoundOperation operation, Type declaring, string name) =>
        image.TryFindType(declaring.FullName!, out var type) && Target(operation, type) is { } target &&
        (target.Instance.MethodArgs.IsDefaultOrEmpty || target.Instance.MethodArgs is [var item] &&
            TypeShapeInfo.IsPrimitive(item, PrimitiveTypeCode.Single)) &&
        image.Metadata.StringComparer.Equals(image.Metadata.GetMethodDefinition(target.Handle).Name, name);

    // 先验证 CoreLib 中闭合到 Single 的 Vector128<T>，再由 ILSpy 解码运算符。
    private OperatorType? LaneOperator(BoundOperation operation) =>
        LaneMember(operation) is { } member ? OperatorDeclaration.GetOperatorType(member) : null;

    private string? LaneMember(BoundOperation operation) =>
        image.TryFindType(typeof(Vector128<>).FullName!, out var type) &&
        Target(operation, type) is { Instance.TypeArgs: [var item] } target &&
        TypeShapeInfo.IsPrimitive(item, PrimitiveTypeCode.Single)
            ? image.Metadata.GetString(image.Metadata.GetMethodDefinition(target.Handle).Name) : null;

    private IrInternalStaticCallTarget? Target(BoundOperation operation, TypeDefinitionHandle declaring) =>
        operation is BoundCall { Target: IrInternalStaticCallTarget target, DispatchSlot: null, SlotArity: 0 } &&
        target.Assembly == image && image.Metadata.GetMethodDefinition(target.Handle).GetDeclaringType() == declaring &&
        !TypeFacts.HasPreciseInitializer(image.Metadata, image.Metadata.GetTypeDefinition(declaring)) ? target : null;
}
