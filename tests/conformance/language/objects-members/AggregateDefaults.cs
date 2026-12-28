using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SharpJs.Web;

[InlineArray(3)]
public struct Row<T>
{
    private T head;
}

public struct Point
{
    public int X;
}

// 下面四个叶类型只通过外层值的隐式初始化进入依赖图。
public struct BufferValue
{
    public int X;
    public BufferValue() => throw new InvalidOperationException();
}

public struct PairValue { public int X; }
public struct TaskValue { public int X; }
public struct FieldValue { public int X; }
public struct Absent { public int X; }

public struct Aggregate
{
    public Row<BufferValue> Buffer;
    public (PairValue Item, int Count) Pair;
    public ValueTask<TaskValue> Task;
    public FieldValue Field;
    public Absent? Optional;
    public int X;
}

public static class Initial
{
    public static int Total = Source.Read() + 5;
}

// 初始化顺序由真实的字段读取决定，包括经普通方法间接读取。
public static class Source
{
    public static int Read() => Origin.Value.X;
}

public static class Origin
{
    public static Point Value = new() { X = 42 };
    public static Row<Point> Items;
    public static (Point A, Point B) Pair;
}

[ESModule("probe.js")]
public static class Entry
{
    private static int Read(Aggregate item) => item.X;

    private static bool CheckDefaults()
    {
        var ids = new Guid[2];
        var amounts = new decimal[1, 2];
        var ranges = new System.Range[1, 2];
        var indexes = new Index[1];
        var tasks = new ValueTask<int>[2];
        return ids[0] == Guid.Empty && !(ids[1] != Guid.Empty) && amounts[0, 1] == 0m &&
            tasks[0].IsCompletedSuccessfully && tasks[0].Result == 0 &&
            ranges[0, 0].Start.Value == 0 && indexes[0].Value == 0 && tasks[1].GetAwaiter().IsCompleted;
    }

    public static int Run(int x)
    {
        if (Initial.Total != 47 || !CheckDefaults()) return -1;
        Aggregate data = default;
        data.X = x;
        if (Read(data) != x) return -2;
        var grid = new Row<Point>[2, 2];
        grid[0, 1][1].X = x + 12;
        Span<Point> view = grid[1, 0];
        ref var element = ref grid[1, 0][1];
        grid[1, 0] = grid[0, 1];
        grid[0, 1][1].X = 40;
        if (view[1].X != x + 12 || grid[1, 1][1].X != 0 || element.X != x + 12) return -3;

        var pairs = new (Point A, int B)[3, 4];
        pairs[1, 1].A.X = 7;
        pairs[0, 0] = pairs[1, 1];
        pairs[1, 1].A.X = x;
        Origin.Items = grid[1, 0];
        Origin.Pair.A = Origin.Items[1];
        Origin.Items = default;
        if (Origin.Pair.A.X != x + 12 || Origin.Items[1].X != 0) return -4;
        return pairs[0, 0].A.X + pairs[1, 1].A.X + element.X;
    }
}
