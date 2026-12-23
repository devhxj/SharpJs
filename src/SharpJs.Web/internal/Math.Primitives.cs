namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Math</c>.</summary>
[ESHost]
public static class Math
{
    public static extern double E
    {
        [ESInline("Math.E")]
        get;
    }

    public static extern double PI
    {
        [ESInline("Math.PI")]
        get;
    }

    [ESInline("Math.sqrt(__arg1)")]
    public static extern double Sqrt(double x);

    [ESInline("Math.pow(__arg1, __arg2)")]
    public static extern double Pow(double x, double y);

    [ESInline("Math.floor(__arg1)")]
    public static extern double Floor(double x);

    [ESInline("Math.ceil(__arg1)")]
    public static extern double Ceil(double x);

    [ESInline("Math.trunc(__arg1)")]
    public static extern double Trunc(double x);

    [ESInline("Math.abs(__arg1)")]
    public static extern double Abs(double x);

    [ESInline("Math.sin(__arg1)")]
    public static extern double Sin(double x);

    [ESInline("Math.cos(__arg1)")]
    public static extern double Cos(double x);

    [ESInline("Math.min(__arg1, __arg2)")]
    public static extern double Min(double a, double b);

    [ESInline("Math.max(__arg1, __arg2)")]
    public static extern double Max(double a, double b);

    [ESInline("Math.round(__arg1)")]
    public static extern double Round(double x);

    [ESInline("Math.random()")]
    public static extern double Random();
}
