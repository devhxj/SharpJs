using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static unsafe int Run(int x)
    {
        var bytes = new byte[32];
        int total = 0;
        for (int i = 0; i < 3; i++)
        {
            fixed (byte* p = bytes)
            {
                var values = new Span<int>(p + 1, 4);
                *(int*)(p + 1) = x + i;
                values[1] = values[0] * 257;
                values[..2].CopyTo(values[1..]);
                total += *(int*)(p + 9) + values.ToArray()[1];
            }
        }
        return total + bytes[1];
    }
}
