using System.Runtime.InteropServices;

namespace SyntaxCases;

public ref struct Slot(ref int value)
{
    public ref int Value = ref value;
}

public unsafe struct Buffer
{
    public fixed byte Bytes[4];
}

public static class References
{
    public static int Read(in int n) => n;
    public static int ReadAgain(ref readonly int n) => n;
    public static int First(scoped ReadOnlySpan<int> data) => data[0];
    public static ref int Select(bool first, ref int x, ref int y) =>
        ref (first ? ref x : ref y);

    public static int Size<T>(T value) where T : allows ref struct => 42;

    // CLR-specific forms are compiled but never invoked by the runtime checks.
    public static void Arguments(__arglist) => _ = __arglist;

    public static Type Typed(ref int n)
    {
        TypedReference reference = __makeref(n);
        __refvalue(reference, int) = 42;
        return __reftype(reference);
    }

    [DllImport("syntax_fixture_only")]
    private static extern int Native(int value);

    private static int Twice(int n) => 2 * n;
    private struct Cell
    {
        public int Value;
    }

    public static bool Run()
    {
        int x = 12, y = 30;
        scoped ref int selected = ref Select(true, ref x, ref y);
        selected = ref y;
        Slot place = new(ref selected);
        place.Value += Read(in x);
        Span<int> data = stackalloc int[] { 10, 20 };
        Span<int> more = stackalloc[] { 1, 2 };
        foreach (ref int item in data)
        {
            item++;
        }
        ref readonly int first = ref data[0];
        unsafe
        {
            Cell cell = new() { Value = 12 };
            Cell* pointer = &cell;
            int[] a = [30];
            fixed (int* p = a)
            {
                pointer->Value += *p;
            }
            delegate* managed<int, int> twice = &Twice;
            delegate* unmanaged[Cdecl]<int, void> absent = null;
            if (cell.Value != 42 || twice(21) != 42 || absent != null || sizeof(Cell) != 4)
            {
                return false;
            }
        }
        return ReadAgain(in first) == 11 && First(more) == 1 && y == 42 && Size(place) == 42;
    }
}
