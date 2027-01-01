using System.Collections.ObjectModel;
using SharpJs.Web;

[Chunk("derived-views.js")]
public static class DerivedViews
{
    private sealed class Values<T>(IList<T> source, int key) : ReadOnlyCollection<T>(source)
    {
        public int Code() => key;
        public bool Wraps(object value) => ReferenceEquals(value, Items);
    }

    private sealed class Table(IDictionary<int, string> source) : ReadOnlyDictionary<int, string>(source)
    {
        public bool Wraps(object value) => ReferenceEquals(value, Dictionary);
    }

    public static int List(int mode)
    {
        int[] array = [11, 19];
        var source = new List<int> { 15 };
        var view = new Values<int>(mode == 4 ? null! : mode == 1 ? array : source, 8);
        array[0] = 31;
        source.Add(26);
        IList<int> list = view;
        IReadOnlyList<int> read = view;
        object value = view;
        switch (mode)
        {
            case 0: return view.Wraps(source) ? view.Code() + view.Count + view[1] : -1;
            case 1: return view.Wraps(array) ? read[0] + list[1] : -1;
            case 2: return value is Values<int> && value is ReadOnlyCollection<int> && value is not Values<string> ? 1 : 0;
            case 3: list.Add(8); break;
            case 5:
                int result = 0;
                foreach (var item in read) result += item;
                return result;
            case 6: return list.IsReadOnly && list.Contains(26) && read.Count == 2 ? 1 : 0;
        }
        return -1;
    }

    public static string Map(int mode)
    {
        var source = new Dictionary<int, string> { [4] = "first" };
        var view = new Table(mode == 4 ? null! : source);
        source[4] = "changed";
        source.Add(5, "second");
        IDictionary<int, string> map = view;
        IReadOnlyDictionary<int, string> read = view;
        object value = view;
        switch (mode)
        {
            case 0: return view.Wraps(source) && view.Count == 2 ? view[4] : "bad";
            case 1: return map[4] + read[5];
            case 2: return value is Table && value is ReadOnlyDictionary<int, string> ? "ok" : "bad";
            case 3: map.Remove(4); break;
            case 5: return read.ContainsKey(4) && read.TryGetValue(5, out var item) ? item : "bad";
        }
        return "bad";
    }
}
