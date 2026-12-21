namespace SyntaxCases;

public union Outcome(int, string);

public closed record State;
public sealed record Empty : State;
public sealed record Full(int Value) : State;

public sealed class Row(int size)
{
    public int[] Values { get; } = new int[size];
}

public static class Version15
{
    extension(Row row)
    {
        public int this[int index]
        {
            get => row.Values[index];
            set => row.Values[index] = value;
        }

        public int Length => row.Values.Length;
    }

    public static int Read(Outcome value) => value switch
    {
        string s => s.Length,
        int n => n
    };

    public static int Count(State state) => state switch
    {
        Empty => 0,
        Full(var value) => value
    };

    public static int Jump()
    {
        int sum = 0;
        outer: for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (i == 1)
                {
                    continue outer;
                }
                if (i == 2)
                {
                    break outer;
                }
                sum += 14;
            }
        }
        return sum;
    }

    public static bool Run()
    {
        int[] values = [12, 30];
        List<int> list = [with(capacity: 8), .. values];
        HashSet<string> unique = [with(StringComparer.OrdinalIgnoreCase), "X", "x"];
        Row row = new(2);
        row[1] = list.Sum();
        return list.Capacity == 8 && row[1] == 42 && row.Length == 2 && unique.Count == 1 &&
            Read(42) == 42 && Read("ok") == 2 && Count(new Empty()) == 0 &&
            Count(new Full(42)) == 42 && Jump() == 42;
    }
}
