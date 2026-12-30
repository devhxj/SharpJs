[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int trace;
    private static void Log(int step) => trace = trace * 10 + step;

    private sealed class Counter(int value)
    {
        public int Value = value;
        public static Counter operator ++(Counter item)
        {
            Log(4);
            return new Counter(item.Value + 1);
        }
        public static Counter operator +(Counter item, int amount)
        {
            Log(6);
            return new Counter(item.Value + amount);
        }
    }

    private sealed class Store
    {
        public Counter Current = new Counter(0);
        public Counter this[int index]
        {
            get { Log(3); return Current; }
            set { Log(5); Current = value; }
        }
        public Store Receiver() { Log(1); return this; }
        public int Index() { Log(2); return 0; }
        public int Replace(int value) { Log(7); Current = new Counter(-123); return value; }
    }

    public static int Run(int x)
    {
        trace = 0;
        var store = new Store { Current = new Counter(x) };
        var before = store.Receiver()[store.Index()]++;
        int first = trace;
        trace = 0;
        var after = (store.Receiver()[store.Index()] += store.Replace(x));
        return first * 17 + trace + before.Value * 7 + after.Value * 13 + store.Current.Value;
    }
}
