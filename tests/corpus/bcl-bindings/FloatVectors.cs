using System.Numerics;
using SharpJs.Web;

[Chunk("float-vectors.js")]
public static class FloatVectors
{
    private static int order;
    private static Vector2 Next(float x, float y, int id)
    {
        order = order * 10 + id;
        return Vector2.Create(x, y);
    }

    public static string Arithmetic(float a, float b)
    {
        order = 0;
        var left = Next(a, b, 1) + Next(b, -a, 2);
        var right = Next(b, a, 3) - Next(-a, b, 4);
        var scaled = -(left * right) * 2f / 4f;
        var ratio = (2f * scaled) / Vector2.Create(b);
        var copy = ratio;
        copy.X++;
        return $"{order}/{Bits(left)}/{Bits(right)}/{Bits(scaled)}/{Bits(ratio)}/{Bits(copy)}/{left == right}/{left != right}";
    }

    public static string Geometry(float x, float y)
    {
        var point = new Vector2(x, y);
        var other = new Vector2(3, 4);
        var matrix = new Matrix3x2(2, -3, -4, 5, 11, -13);
        var mapped = Vector2.Transform(point, matrix);
        var normal = Vector2.Normalize(point);
        return $"{Bits(mapped)}/{Bits(normal)}/{Bits(Vector2.Min(point, other))}/{Bits(Vector2.Max(point, other))}/" +
            $"{Bits(Vector2.Dot(point, other))}/{Bits(Vector2.DistanceSquared(point, other))}/{Bits(Vector2.Sum(point))}/" +
            $"{Bits(point.Length())}/{Bits(point.LengthSquared())}";
    }

    public static string Exceptional()
    {
        Vector2 nan = new(float.NaN, -0f);
        Vector2 other = new(float.NaN, +0f);
        return $"{nan == other}/{nan != other}/{nan.Equals(other)}/{Bits(Vector2.Min(nan, other))}/" +
            $"{Bits(Vector2.Max(nan, other))}/{Bits(Vector2.Normalize(Vector2.Zero))}/" +
            $"{Bits(Vector2.CreateScalar(-0f))}/{Bits(Vector2.UnitX)}/{Bits(Vector2.UnitY)}/{Bits(Vector2.One)}";
    }

    public static string Wider(float x, float y)
    {
        var a = Vector3.Create(x, y, 3f);
        var b = Vector3.Create(y);
        var c = Vector4.Create(x, y, 5f, 7f);
        var d = Vector4.Create(y);
        var e = -((a + b) * (a - b)) / b + a * 3f / 2f + 2f * b;
        var f = -((c + d) * (c - d)) / d + c * 3f / 2f + 2f * d;
        var min = Vector3.Min(a, Vector3.One);
        var max = Vector4.Max(c, Vector4.One);
        return $"{Bits(e.X)}/{Bits(e.Y)}/{Bits(e.Z)}/{Bits(f.X)}/{Bits(f.Y)}/{Bits(f.Z)}/{Bits(f.W)}/" +
            $"{Bits(min.Y)}/{Bits(max.W)}/{Bits(Vector3.Max(a, b).Z)}/{Bits(Vector4.Min(c, d).X)}/" +
            $"{a == b}/{a != b}/{c == d}/{c != d}";
    }

    public static string Matrices(float x, float y)
    {
        var left = Matrix3x2.Create(x, y, -3, 4, 7, 11);
        var right = Matrix3x2.Create(new Vector2(-2, 3), new Vector2(5, 2), new Vector2(-7, -9));
        var a = left * right;
        var b = right * left;
        var shifted = Matrix3x2.CreateTranslation(x, y) * Matrix3x2.CreateScale(y, x);
        return $"{MatrixBits(a)}/{MatrixBits(b)}/{MatrixBits(shifted)}/{MatrixBits(Matrix3x2.CreateScale(y))}/" +
            $"{MatrixBits(left)}/{MatrixBits(right)}/{MatrixBits(Matrix3x2.Identity)}";
    }

    private static string MatrixBits(Matrix3x2 m) =>
        $"{Bits(m.M11)},{Bits(m.M12)},{Bits(m.M21)},{Bits(m.M22)},{Bits(m.M31)},{Bits(m.M32)}";

    public static string Constructors(float x)
    {
        var a = new Vector2(x);
        var b = new Vector3(x);
        var c = new Vector4(x);
        var d = new Vector3(x, -x, 1f);
        var e = new Vector4(x, 1f, -x, 3f);
        return $"{Bits(a)}/{Bits(b.Y)}/{Bits(b.Z)}/{Bits(c.W)}/{Bits(d.Y)}/{Bits(e.Z)}/{Bits(e.W)}";
    }

    private static string Bits(Vector2 value) => Bits(value.X) + "," + Bits(value.Y);
    private static string Bits(float value) => float.IsNaN(value) ? "NaN" : BitConverter.SingleToInt32Bits(value).ToString();
}
