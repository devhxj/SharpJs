using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static bool ObjectEquals<T>(T left, object? right) where T : struct => left.Equals(right);
    private static bool Same<T>(T left, T right) where T : IEquatable<T> => left.Equals(right);

    private static object Replace(ref Guid target, Guid value)
    {
        target = value;
        return value;
    }

    public static int Run(int x)
    {
        var id = Guid.Parse(" 00112233-4455-6677-8899-AABBCCDDEEFF ");
        var equal = new Guid("00112233-4455-6677-8899-aabbccddeeff");
        object box = equal;
        Guid zero = default;
        if (zero != Guid.Empty || !Guid.Empty.Equals(zero) || zero == id) return -10;
        if (id != equal || !id.Equals(equal) || !Same(id, equal) || Same(id, zero)) return -11;
        if (!id.Equals(box) || !box.Equals(id) || id.Equals(id.ToString()) || id.Equals(null)) return -12;
        if (!ObjectEquals(id, box) || ObjectEquals(id, id.ToString()) || ObjectEquals(id, zero)) return -13;
        if (!zero.Equals(Replace(ref zero, id)) || zero != id) return -14;
        var fresh = Guid.NewGuid();
        if (fresh == Guid.Empty || fresh.ToString()[14] != '4') return -15;
        return Guid.Empty.ToString().Length + x;
    }
}
