using SharpJs.Web;

[ESModule("scenario-boolean.js")]
public static class BooleanScenarios
{
    public static bool And(bool a, bool b) => a & b;
    public static bool Or(bool a, bool b) => a | b;
    public static bool Xor(bool a, bool b) => a ^ b;
    public static bool Not(bool a) => !a;
    public static bool ShortCircuitAnd(bool a, bool b) => a && b;
    public static bool ShortCircuitOr(bool a, bool b) => a || b;

    public static bool Equal(bool a, bool b) => a == b;
    public static bool NotEqual(bool a, bool b) => a != b;
    public static int Compare(bool a, bool b)
        => (a == b ? 1 : 0) * 10 + (a ? 1 : 0);

    public static bool FromInt(int value) => value != 0;
    public static int ToInt(bool value) => value ? 1 : 0;
    public static bool FromLong(long value) => value != 0L;
    public static bool FromDouble(double value) => value != 0d;
    public static bool FromChar(char value) => value != '\0';
    public static bool FromString(string? value) => !string.IsNullOrEmpty(value);

    public static bool Select(bool condition, bool whenTrue, bool whenFalse)
        => condition ? whenTrue : whenFalse;

    public static int CountTrue(int mask, int bits)
    {
        var count = 0;
        for (var i = 0; i < bits; i++)
        {
            if (((mask >> i) & 1) != 0) count++;
        }
        return count;
    }

    public static bool AnyTrue(int mask, int bits)
    {
        for (var i = 0; i < bits; i++)
        {
            if (((mask >> i) & 1) != 0) return true;
        }
        return false;
    }

    public static bool AllTrue(int mask, int bits)
    {
        for (var i = 0; i < bits; i++)
        {
            if (((mask >> i) & 1) == 0) return false;
        }
        return true;
    }

    public static int TruthTable(int a, int b)
    {
        bool x = a != 0;
        bool y = b != 0;
        var result = 0;
        if (x & y) result += 1;
        if (x | y) result += 2;
        if (x ^ y) result += 4;
        if (!x) result += 8;
        return result;
    }

    public static bool GuardedDivide(int value, int divisor, bool enabled)
    {
        if (!enabled) return false;
        return value / divisor > 0;
    }

    public static bool AllocateShortCircuit(bool condition)
    {
        bool reached = false;
        bool result = condition && Mark(ref reached);
        return result || reached;
    }

    private static bool Mark(ref bool flag)
    {
        flag = true;
        return true;
    }

    public static bool Flag = true;

    public static bool Toggle()
    {
        Flag = !Flag;
        return Flag;
    }

    public static Task<bool> Completed(int value) => Task.FromResult(value > 0);
    public static ValueTask<bool> Immediate(int value) => new(value < 0);
    public static ValueTask<bool> DefaultResult() => default;

    public static async Task<bool> AfterYield(int value)
    {
        await Task.Yield();
        return value == 7;
    }

    public static bool[] Flags(int value)
    {
        var flags = new bool[3];
        flags[0] = value > 0;
        Mark(ref flags[1]);
        return flags;
    }

    public static bool[] Store(bool[] flags, int value)
    {
        flags[0] = value != 0;
        return flags;
    }

    public static int CountFlags(int value)
    {
        var flags = Flags(value);
        return (flags[0] ? 1 : 0) + (flags[1] ? 1 : 0) + (flags[2] ? 1 : 0);
    }

    public static int SharedGuard(int value)
    {
        var count = 0;
        if (value == 0 || ++count > value || 24 / value > 3)
            count += 10;
        return count;
    }
}
