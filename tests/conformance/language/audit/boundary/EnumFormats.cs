using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private enum Code : sbyte { None = 0, One = 1, First = 1, Two = 2, Negative = -1 }
    [Flags] private enum State : uint { None = 0, A = 1, Alias = 1, B = 2, Last = 0x80000000 }
    private static string Format(Enum value, string spec) => value.ToString(spec);

    public static string[] Run(int x)
    {
        var code = (Code)x;
        var state = (State)x;
        return [
            code.ToString(), code.ToString("G"), code.ToString("F"), Format(code, "d"), code.ToString("x"),
            state.ToString(), Format(state, "G"), state.ToString("F"), state.ToString("D"), state.ToString("X"),
            $"{code}|{code:G}|{code:F}|{code:d}|{code:x}|{state}|{state:g}|{state:f}|{state:D}|{state:X}",
            ((Code)1).ToString(), Format(State.Last | State.A, "x"), Format(code, null)
        ];
    }
}
