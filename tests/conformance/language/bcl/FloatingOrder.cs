[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        double d = x < 0 ? double.NaN : x == 0 ? -0.0 : double.PositiveInfinity;
        float f = (float)d;
        if (d.Equals(double.NaN) != f.Equals(float.NaN)) return -1;
        if (d.CompareTo(double.NaN) != f.CompareTo(float.NaN)) return -2;
        return (d.Equals(0d) ? 100 : 0) + (f.Equals(float.NaN) ? 10 : 0)
            + d.CompareTo(0d) * 3 + f.CompareTo(0f);
    }
}
