using System.Numerics;
using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class VectorModule
{
    // 这里只登记允许拆分的重载。CoreLib 的软件实现、各级 Vector128 运算和依赖仍完整验证。
    // 在已求值的形参上拆分，避免将读写共享状态的实参按分量重复执行。
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Create(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern Vector2 Broadcast2(float value);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Create(float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern Vector2 Create2(float x, float y);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Addition(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Subtraction(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Multiply(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Division(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Min(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Max(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    public static extern Vector2 Combine(Vector2 left, Vector2 right);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Multiply(System.Numerics.Vector2, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Division(System.Numerics.Vector2, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern Vector2 Scale(Vector2 value, float factor);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_Multiply(float32, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern Vector2 Scale(float factor, Vector2 value);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::op_UnaryNegation(System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern Vector2 Negate(Vector2 value);

    [Jazor(Op.Inline, "bool System.Numerics.Vector2::op_Equality(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    [Jazor(Op.Inline, "bool System.Numerics.Vector2::op_Inequality(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Arithmetic")]
    public static extern bool Compare(Vector2 left, Vector2 right);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::CreateScalar(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Exceptional")]
    public static extern Vector2 CreateScalar(float value);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::get_One()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Exceptional")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::get_UnitX()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Exceptional")]
    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::get_UnitY()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Exceptional")]
    public static extern Vector2 Constant();

    [Jazor(Op.Inline, "float32 System.Numerics.Vector2::Dot(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    [Jazor(Op.Inline, "float32 System.Numerics.Vector2::DistanceSquared(System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    public static extern float Reduce(Vector2 left, Vector2 right);

    [Jazor(Op.Inline, "float32 System.Numerics.Vector2::Sum(System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    [Jazor(Op.Inline, "instance float32 System.Numerics.Vector2::Length()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    [Jazor(Op.Inline, "instance float32 System.Numerics.Vector2::LengthSquared()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    public static extern float Reduce(Vector2 value);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Normalize(System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    public static extern Vector2 Normalize(Vector2 value);

    [Jazor(Op.Inline, "System.Numerics.Vector2 System.Numerics.Vector2::Transform(System.Numerics.Vector2, System.Numerics.Matrix3x2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Geometry")]
    public static extern Vector2 Transform(Vector2 value, Matrix3x2 matrix);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::Create(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Broadcast3(float value);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::Create(float32, float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Create3(float x, float y, float z);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Addition(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Subtraction(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Multiply(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Division(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Combine(Vector3 left, Vector3 right);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Multiply(System.Numerics.Vector3, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Division(System.Numerics.Vector3, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Scale(Vector3 value, float factor);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_Multiply(float32, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Scale(float factor, Vector3 value);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::op_UnaryNegation(System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Negate(Vector3 value);

    [Jazor(Op.Inline, "bool System.Numerics.Vector3::op_Equality(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "bool System.Numerics.Vector3::op_Inequality(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern bool Compare(Vector3 left, Vector3 right);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::Create(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Broadcast4(float value);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::Create(float32, float32, float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Create4(float x, float y, float z, float w);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Addition(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Subtraction(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Multiply(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Division(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Combine(Vector4 left, Vector4 right);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Multiply(System.Numerics.Vector4, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Division(System.Numerics.Vector4, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Scale(Vector4 value, float factor);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_Multiply(float32, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Scale(float factor, Vector4 value);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::op_UnaryNegation(System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Negate(Vector4 value);

    [Jazor(Op.Inline, "bool System.Numerics.Vector4::op_Equality(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "bool System.Numerics.Vector4::op_Inequality(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern bool Compare(Vector4 left, Vector4 right);

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::get_One()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 One3();

    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::Min(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector3 System.Numerics.Vector3::Max(System.Numerics.Vector3, System.Numerics.Vector3)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector3 Extremum(Vector3 left, Vector3 right);

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::get_One()",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 One4();

    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::Min(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    [Jazor(Op.Inline, "System.Numerics.Vector4 System.Numerics.Vector4::Max(System.Numerics.Vector4, System.Numerics.Vector4)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Wider")]
    public static extern Vector4 Extremum(Vector4 left, Vector4 right);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector2::.ctor(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize2(Vector2 value, float x);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector2::.ctor(float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize2(Vector2 value, float x, float y);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector3::.ctor(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize3(Vector3 value, float x);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector3::.ctor(float32, float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize3(Vector3 value, float x, float y, float z);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector4::.ctor(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize4(Vector4 value, float x);

    [Jazor(Op.Inline, "instance void System.Numerics.Vector4::.ctor(float32, float32, float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Constructors")]
    public static extern void Initialize4(Vector4 value, float x, float y, float z, float w);

    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::op_Multiply(System.Numerics.Matrix3x2, System.Numerics.Matrix3x2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    public static extern Matrix3x2 Compose(Matrix3x2 left, Matrix3x2 right);

    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::Create(System.Numerics.Vector2, System.Numerics.Vector2, System.Numerics.Vector2)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    public static extern Matrix3x2 Rows(Vector2 x, Vector2 y, Vector2 z);

    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::Create(float32, float32, float32, float32, float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    public static extern Matrix3x2 Elements(float m11, float m12, float m21, float m22, float m31, float m32);

    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::CreateScale(float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::CreateTranslation(float32, float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    public static extern Matrix3x2 Axes(float x, float y);

    [Jazor(Op.Inline, "System.Numerics.Matrix3x2 System.Numerics.Matrix3x2::CreateScale(float32)",
        Optimize = ScalarRewrite.VectorComponents, DifferentialCase = "FloatVectors.Matrices")]
    public static extern Matrix3x2 Scale(float value);
}
