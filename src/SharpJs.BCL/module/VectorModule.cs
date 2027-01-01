using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>ES2022 的逐值运算没有原生向量指令。TensorPrimitives 的 Wasm 批量内核独立探测能力。</summary>
[Chunk("bcl/VectorModule.js")]
internal static partial class VectorModule
{
    [Jazor(Op.Inline, "bool System.Numerics.Vector::get_IsHardwareAccelerated()", "false", DifferentialCase = "VectorCapabilities.Validate")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.Vector64::get_IsHardwareAccelerated()", "false", DifferentialCase = "VectorCapabilities.Validate")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.Vector128::get_IsHardwareAccelerated()", "false", DifferentialCase = "VectorCapabilities.Validate")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.Vector256::get_IsHardwareAccelerated()", "false", DifferentialCase = "VectorCapabilities.Validate")]
    [Jazor(Op.Inline, "bool System.Runtime.Intrinsics.Vector512::get_IsHardwareAccelerated()", "false", DifferentialCase = "VectorCapabilities.Validate")]
    public static extern bool IsHardwareAccelerated();

    // 这些叶子类型的框架实现按 ulong 做按位运算。按两个 32 位字操作可保留
    // NaN 载荷、非正规数和不同通道的全部位。其他算术和更宽的向量继续执行框架 CIL。
    private enum Operation { And, Or, Xor, Not }

    [Jazor(Op.Import, "System.Runtime.Intrinsics.Vector64<T> System.Runtime.Intrinsics.Vector64<T>::op_BitwiseAnd(System.Runtime.Intrinsics.Vector64<T>, System.Runtime.Intrinsics.Vector64<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Masks")]
    [Jazor(Op.Import, "System.Numerics.Vector<T> System.Numerics.Vector<T>::op_BitwiseAnd(System.Numerics.Vector<T>, System.Numerics.Vector<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.NumericsMasks")]
    public static object And(object left, object right, string tag, BinaryLayout vector, BinaryLayout element)
        => Combine(left, right, Operation.And, tag, vector, element);

    [Jazor(Op.Import, "System.Runtime.Intrinsics.Vector64<T> System.Runtime.Intrinsics.Vector64<T>::op_BitwiseOr(System.Runtime.Intrinsics.Vector64<T>, System.Runtime.Intrinsics.Vector64<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Masks")]
    [Jazor(Op.Import, "System.Numerics.Vector<T> System.Numerics.Vector<T>::op_BitwiseOr(System.Numerics.Vector<T>, System.Numerics.Vector<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.NumericsMasks")]
    public static object Or(object left, object right, string tag, BinaryLayout vector, BinaryLayout element)
        => Combine(left, right, Operation.Or, tag, vector, element);

    [Jazor(Op.Import, "System.Runtime.Intrinsics.Vector64<T> System.Runtime.Intrinsics.Vector64<T>::op_ExclusiveOr(System.Runtime.Intrinsics.Vector64<T>, System.Runtime.Intrinsics.Vector64<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Masks")]
    [Jazor(Op.Import, "System.Numerics.Vector<T> System.Numerics.Vector<T>::op_ExclusiveOr(System.Numerics.Vector<T>, System.Numerics.Vector<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.NumericsMasks")]
    public static object Xor(object left, object right, string tag, BinaryLayout vector, BinaryLayout element)
        => Combine(left, right, Operation.Xor, tag, vector, element);

    [Jazor(Op.Import, "System.Runtime.Intrinsics.Vector64<T> System.Runtime.Intrinsics.Vector64<T>::op_OnesComplement(System.Runtime.Intrinsics.Vector64<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Masks")]
    [Jazor(Op.Import, "System.Numerics.Vector<T> System.Numerics.Vector<T>::op_OnesComplement(System.Numerics.Vector<T>)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.NumericsMasks")]
    public static object Not(object value, string tag, BinaryLayout vector, BinaryLayout element)
        => Combine(value, value, Operation.Not, tag, vector, element);

    private static object Combine(object left, object right, Operation operation, string tag, BinaryLayout vector, BinaryLayout element)
    {
        CheckElement(tag, element);
        var result = JsRuntime.Invoke1(vector.Create, null)!;
        var words = vector.Fields!;
        for (int i = 0; i < words.Length; i++)
        {
            string name = words[i].Name;
            int a = JsRuntime.GetInt32(left, name);
            int b = JsRuntime.GetInt32(right, name);
            int word = operation == Operation.And ? a & b : operation == Operation.Or ? a | b :
                operation == Operation.Xor ? a ^ b : ~a;
            JsRuntime.SetInt32(result, name, word);
        }
        return result;
    }

    private static void CheckElement(string tag, BinaryLayout element)
    {
        if (element.Format == null || element.Boolean || JsRuntime.Equal(tag, "System.Char") ||
            NumericModule.IntegerWidth(tag) == 0 && !JsRuntime.Equal(tag, "System.Single") && !JsRuntime.Equal(tag, "System.Double"))
            throw new NotSupportedException();
    }

    [Jazor(Op.Import, "instance string System.Numerics.Vector<T>::ToString(string, System.IFormatProvider)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "NumericText.Vector")]
    [Jazor(Op.Import, "instance string System.Runtime.Intrinsics.Vector64<T>::ToString(string, System.IFormatProvider)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Text")]
    [Jazor(Op.Import, "instance string System.Runtime.Intrinsics.Vector128<T>::ToString(string, System.IFormatProvider)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Text")]
    [Jazor(Op.Import, "instance string System.Runtime.Intrinsics.Vector256<T>::ToString(string, System.IFormatProvider)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Text")]
    [Jazor(Op.Import, "instance string System.Runtime.Intrinsics.Vector512<T>::ToString(string, System.IFormatProvider)",
        Context = ImportContext.DeclaringStorage, DifferentialCase = "VectorCapabilities.Text")]
    public static string Format(object receiver, string? format, object? provider, string tag, BinaryLayout vector, BinaryLayout element)
    {
        CultureInfoModule.RequireInvariant(provider);
        CheckElement(tag, element);
        var bytes = JsRuntime.BufferWindow(JsRuntime.AllocateBytes(vector.Size));
        UnsafeModule.WriteStorage(bytes, 0, vector, RuntimeModule.Deref(receiver));
        string result = "<";
        for (int i = 0; i < vector.Size; i += element.Size)
        {
            if (i != 0) result = JsRuntime.Concat2(result, ", ");
            var value = UnsafeModule.ReadStorage(bytes, i, element);
            result = JsRuntime.Concat2(result, NumericModule.FormatNumber(value, format, tag));
        }
        return JsRuntime.Concat2(result, ">");
    }
}
