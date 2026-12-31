using System.Numerics.Tensors;
using SharpJs.Web;

/// <summary>从 CIL 直接调用标准包。相同的计算分别覆盖非泛型和两种闭合泛型签名。</summary>
[Chunk("tensors.js")]
public static class Tensors
{
    public static float Single(int length)
    {
        float[] x = [3, 6, 9, 12, 15, 18, 21, 24, 27];
        float[] y = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        float[] buffer = [-1, 0, 0, 0, 0, 0, 0, 0, 0, 0, -2];
        var a = x.AsSpan(0, length);
        var b = y.AsSpan(0, length);
        var dst = buffer.AsSpan(1, length);
        TensorPrimitives.Add(a, b, dst);
        TensorPrimitives.Subtract(dst, b, dst);
        TensorPrimitives.Multiply(a, dst, dst);
        TensorPrimitives.Divide(dst, b, dst);
        TensorPrimitives.Multiply(dst, 0.5f, dst);
        float total = 0;
        foreach (var value in buffer) total += value;
        return total;
    }

    public static float GenericSingle(int length)
    {
        float[] x = [7, 5, 3, 1, -1];
        float[] y = [2, 4, 6, 8, 10];
        var a = x.AsSpan(0, length);
        var b = y.AsSpan(0, length);
        TensorPrimitives.Add<float>(a, b, a);
        TensorPrimitives.Subtract<float>(b, a, a);
        TensorPrimitives.Multiply<float>(a, b, a);
        TensorPrimitives.Divide<float>(a, b, b);
        TensorPrimitives.Multiply<float>(b, -3, b);
        return y[0] + y[1] + y[2] + y[3] + y[4];
    }

    public static double Double(int length)
    {
        double[] x = [1.0000000001, -3.5, 10.125, -12, 15];
        double[] y = [0.25, 0.125, -1, -2, 0.5];
        var a = x.AsSpan(0, length);
        var b = y.AsSpan(0, length);
        TensorPrimitives.Add<double>(a, b, a);
        TensorPrimitives.Subtract<double>(b, a, a);
        TensorPrimitives.Multiply<double>(a, b, a);
        TensorPrimitives.Divide<double>(a, b, b);
        TensorPrimitives.Multiply<double>(b, -3, b);
        return y[0] + y[1] + y[2] + y[3] + y[4];
    }

    public static string Overlap(int secondLength, int start, int capacity)
    {
        float[] a = [1, 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024];
        try
        {
            TensorPrimitives.Multiply(a.AsSpan(0, 3), a.AsSpan(8, secondLength), a.AsSpan(start, capacity));
            return "ok/" + (int)a[start];
        }
        catch (ArgumentException ex)
        {
            return ex.Message + "/" + ex.ParamName + "/" + (int)a[start];
        }
    }

    private static float[] Observe(ref int order, int id, float[] values)
    {
        order = order * 10 + id;
        return values;
    }

    public static int Evaluation()
    {
        int order = 0;
        float[] values = [1, 2, 3];
        TensorPrimitives.Add(Observe(ref order, 1, values), Observe(ref order, 2, values), Observe(ref order, 3, values));
        return order * 10 + (int)values[2];
    }
}
