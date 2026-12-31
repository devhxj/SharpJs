using System.Numerics.Tensors;
using SharpJs.Web;

/// <summary>只使用 NuGet 包提供的标准调用。外部测试从同一数组的不同窗口传入输入与目标。</summary>
[Chunk("tensors.mjs")]
public static class TensorProbe
{
    public static void Add32(float[] x, float[] y, float[] destination) => TensorPrimitives.Add(x, y, destination);
    public static void Subtract32(float[] x, float[] y, float[] destination) => TensorPrimitives.Subtract(x, y, destination);
    public static void Multiply32(float[] x, float[] y, float[] destination) => TensorPrimitives.Multiply(x, y, destination);
    public static void Divide32(float[] x, float[] y, float[] destination) => TensorPrimitives.Divide(x, y, destination);
    public static void Scale32(float[] x, float k, float[] destination) => TensorPrimitives.Multiply(x, k, destination);

    public static void Add64(double[] x, double[] y, double[] destination) => TensorPrimitives.Add<double>(x, y, destination);
    public static void Subtract64(double[] x, double[] y, double[] destination) => TensorPrimitives.Subtract<double>(x, y, destination);
    public static void Multiply64(double[] x, double[] y, double[] destination) => TensorPrimitives.Multiply<double>(x, y, destination);
    public static void Divide64(double[] x, double[] y, double[] destination) => TensorPrimitives.Divide<double>(x, y, destination);
    public static void Scale64(double[] x, double k, double[] destination) => TensorPrimitives.Multiply<double>(x, k, destination);

    /// <summary>按原算式逐步执行。调用方复用暂存区，便于区分计算、跨界和分配三种成本。</summary>
    public static void Mix32(float[] x, float[] y, float k, float[] delta, float[] destination)
    {
        TensorPrimitives.Subtract(y, x, delta);
        TensorPrimitives.Multiply(delta, k, delta);
        TensorPrimitives.Add(x, delta, destination);
    }
}
