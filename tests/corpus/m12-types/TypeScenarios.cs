using System;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

internal interface IFlag { }

internal sealed class Item<T> : IFlag
{
    public int Read(int value) => value * 3;
    public override string ToString() => "item";
}

internal struct Cell
{
    public int Value;
}

[ESModule("type-scenarios.js")]
public static partial class TypeScenarios
{
    public static decimal ExactDecimal() => -792281625142643375935439503.35m;

    public static int Identity(int kind)
    {
        object? item = kind < 0 ? null : kind == 0 ? new Item<string>() : new Item<int>();
        int flag = item is IFlag ? 1 : 0;
        int closed = item is Item<int> ? 1 : 0;
        return flag * 100 + closed * 10 + (item != null ? 1 : 0);
    }

    public static int RuntimeType(bool text)
    {
        object item = text ? "x" : new Item<int>();
        return item.GetType() == typeof(Item<int>) ? item.ToString()!.Length : -1;
    }

    public static int EmptyString(bool present)
    {
        object? item = present ? "" : null;
        return (item is string ? 1 : 0) + (item is null ? 10 : 0);
    }

    public static int TaskIdentity(bool number)
    {
        object item = number ? Task.FromResult(3) : Task.FromResult("3");
        return item is Task<int> ? 1 : item is Task ? 2 : 0;
    }

    public static int NestedArray(int value)
    {
        int[][] rows = [[value], [2, 4]];
        object boxed = rows;
        return (boxed is int[][] ? 10 : 0) + (boxed is object[] ? 20 : 0) + rows[0][0];
    }

    public static int CovariantWrite(bool invalid)
    {
        object[] array = new string[1];
        try
        {
            array[0] = invalid ? new object() : "value";
            return array[0] is string ? 3 : 4;
        }
        catch (ArrayTypeMismatchException) { return 9; }
    }

    public static int Matrix(int row, int column)
    {
        var cells = new int[2, 3];
        try
        {
            cells[row, column] = 11;
            ref int selected = ref cells[row, column];
            selected += 5;
            return cells[row, column] + cells.GetLength(0) * 100 + cells.GetLength(1) * 10;
        }
        catch (IndexOutOfRangeException) { return -1; }
    }

    public static int StructMatrix(int value)
    {
        var cells = new Cell[2, 2];
        var source = new Cell { Value = value };
        cells[1, 0] = source;
        source.Value++;
        var read = cells[1, 0];
        read.Value += 2;
        return cells[1, 0].Value * 100 + read.Value * 10 + source.Value;
    }

    private static object Acquire(object target, ref int count)
    {
        count++;
        return target;
    }

    public static int Locked(bool fail)
    {
        object gate = new object();
        int count = 0;
        try
        {
            lock (Acquire(gate, ref count))
            {
                lock (gate)
                {
                    count += 10;
                    if (fail) throw new InvalidOperationException();
                }
            }
        }
        catch (InvalidOperationException) { count += 20; }
        try { Monitor.Exit(gate); }
        catch (SynchronizationLockException) { count += 100; }
        return count;
    }

    private static int Next(ref int count) => ++count;

    public static int OptionalArgument(bool present)
    {
        Item<int>? item = present ? new Item<int>() : null;
        int count = 0;
        int? value = item?.Read(Next(ref count));
        return (value ?? -1) + 10 * count;
    }

    private static bool? And(bool? a, bool? b) => a & b;
    private static bool? Or(bool? a, bool? b) => a | b;
    private static bool? Flag(int input) => input < 0 ? null : input > 0;
    private static int Encode(bool? value) => value.HasValue ? value.Value ? 2 : 1 : 0;
    public static int Truth(int a, int b) =>
        Encode(And(Flag(a), Flag(b))) * 10 + Encode(Or(Flag(a), Flag(b)));
}
