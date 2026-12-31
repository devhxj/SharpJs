using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>按 TensorPrimitives 的闭合签名选择 Rust 批量内核。公开调用保持同步，参数仍为标准 Span。</summary>
/// <remarks>显式限定包程序集和浮点类型。其他元素类型、标量位置和复合运算不能借用这里的浮点语义。</remarks>
[Chunk("bcl/TensorPrimitivesModule.js")]
internal static class TensorPrimitivesModule
{
    private const string Assembly = "System.Numerics.Tensors";

    [Jazor(Op.Import, "void System.Numerics.Tensors.TensorPrimitives::Add(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Single")]
    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Add(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.GenericSingle")]
    public static void AddSingle(object x, object y, object destination) => Binary("add_f32", 4, x, y, destination);

    [Jazor(Op.Import, "void System.Numerics.Tensors.TensorPrimitives::Subtract(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Single")]
    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Subtract(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.GenericSingle")]
    public static void SubtractSingle(object x, object y, object destination) => Binary("sub_f32", 4, x, y, destination);

    [Jazor(Op.Import, "void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Single")]
    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.GenericSingle")]
    public static void MultiplySingle(object x, object y, object destination) => Binary("mul_f32", 4, x, y, destination);

    [Jazor(Op.Import, "void System.Numerics.Tensors.TensorPrimitives::Divide(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Single")]
    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Divide(System.ReadOnlySpan<float32>, System.ReadOnlySpan<float32>, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.GenericSingle")]
    public static void DivideSingle(object x, object y, object destination) => Binary("div_f32", 4, x, y, destination);

    [Jazor(Op.Import, "void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float32>, float32, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Single")]
    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float32>, float32, System.Span<float32>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.GenericSingle")]
    public static void ScaleSingle(object x, float factor, object destination) => Apply("scale_f32", 4, x, null, factor, destination);

    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Add(System.ReadOnlySpan<float64>, System.ReadOnlySpan<float64>, System.Span<float64>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Double")]
    public static void AddDouble(object x, object y, object destination) => Binary("add_f64", 8, x, y, destination);

    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Subtract(System.ReadOnlySpan<float64>, System.ReadOnlySpan<float64>, System.Span<float64>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Double")]
    public static void SubtractDouble(object x, object y, object destination) => Binary("sub_f64", 8, x, y, destination);

    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float64>, System.ReadOnlySpan<float64>, System.Span<float64>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Double")]
    public static void MultiplyDouble(object x, object y, object destination) => Binary("mul_f64", 8, x, y, destination);

    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Divide(System.ReadOnlySpan<float64>, System.ReadOnlySpan<float64>, System.Span<float64>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Double")]
    public static void DivideDouble(object x, object y, object destination) => Binary("div_f64", 8, x, y, destination);

    [Jazor(Op.Import, "generic<1> void System.Numerics.Tensors.TensorPrimitives::Multiply(System.ReadOnlySpan<float64>, float64, System.Span<float64>)",
        TargetAssembly = Assembly, DifferentialCase = "Tensors.Double")]
    public static void ScaleDouble(object x, double factor, object destination) => Apply("scale_f64", 8, x, null, factor, destination);

    private static void Binary(string kernel, int width, object x, object y, object destination)
    {
        if (SpanModule.GetSpanLength(x) != SpanModule.GetSpanLength(y))
            throw new ArgumentException("Input span arguments must all have the same length.");
        Apply(kernel, width, x, y, 0, destination);
    }

    private static void Apply(string kernel, int width, object x, object? y, double factor, object destination)
    {
        int count = SpanModule.GetSpanLength(x);
        int capacity = SpanModule.GetSpanLength(destination);
        if (capacity < count) throw new ArgumentException("Destination is too short.", nameof(destination));
        if (count == 0) return;
        // .NET 在写入前检查整个目标窗口，包括不用写入的尾部。两个 JS 子视图可能指向同一缓冲区。
        CheckOverlap(x, count, destination, capacity, width);
        if (y != null) CheckOverlap(y, count, destination, capacity, width);
        TensorKernels.Execute(kernel, width, x, y, factor, destination, count);
    }

    private static void CheckOverlap(object input, int count, object destination, int capacity, int width)
    {
        var source = JsRuntime.Get(input, "$arr");
        var target = JsRuntime.Get(destination, "$arr");
        double distance = (double)JsRuntime.GetInt32(destination, "$start") - JsRuntime.GetInt32(input, "$start");
        if (!JsRuntime.StrictEquals(source, target))
        {
            if (!JsRuntime.IsBufferView(source) || !JsRuntime.IsBufferView(target) || !JsRuntime.SameBuffer(source, target)) return;
            // byteOffset 可以超过有符号 i32。用字节差计算相对位置，保留非对齐的 DataView 起点。
            distance += (JsRuntime.ToNumber(JsRuntime.Get(target, "byteOffset")) -
                JsRuntime.ToNumber(JsRuntime.Get(source, "byteOffset"))) / width;
        }
        if (distance != 0 && distance < count && distance > -capacity)
            throw new ArgumentException("The destination span may only overlap with an input span if the two spans start at the same memory location.", nameof(destination));
    }
}
