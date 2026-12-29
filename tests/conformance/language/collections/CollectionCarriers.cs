using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private enum Color : byte { Red, Green }
    private struct Cell(int value) { public int Value = value; }

    private static bool Invalid(IEnumerator cursor)
    {
        try { _ = cursor.Current; return false; }
        catch (InvalidOperationException) { return true; }
    }

    private static bool NullableColor(IEnumerable source)
    {
        var cursor = source.GetEnumerator();
        if (!Invalid(cursor) || !cursor.MoveNext() || cursor.Current != null || !cursor.MoveNext()) return false;
        object first = cursor.Current;
        return first is Color.Green && first is Enum && first.ToString() == "Green" &&
            !ReferenceEquals(first, cursor.Current) && !cursor.MoveNext() && Invalid(cursor);
    }

    private static object First(IEnumerable source)
    {
        var cursor = source.GetEnumerator();
        return cursor.MoveNext() ? cursor.Current : throw new InvalidOperationException();
    }

    public static int Run(int x)
    {
        object set = new HashSet<string>();
        if (set is not HashSet<string> || set is not ISet<string> || set is not IReadOnlySet<string> ||
            set is not IEnumerable<object> || set is not ICollection<string> || set is ICollection<object> ||
            set is IList || set is Array) return -10;
        var dictionary = new Dictionary<string, int> { ["a"] = x };
        object map = dictionary;
        if (map is not IDictionary<string, int> || map is not IReadOnlyDictionary<string, int> ||
            map is not IEnumerable<KeyValuePair<string, int>> || map is IEnumerable<object> ||
            map is not IDictionary || map is Dictionary<string, long>) return -11;
        object view = new ReadOnlyDictionary<string, int>(dictionary);
        if (view is not IDictionary<string, int> || view is Dictionary<string, int> ||
            First((IEnumerable)view) is not KeyValuePair<string, int> pair || pair.Key != "a" || pair.Value != x) return -12;

        var words = new[] { "word" }.ToList();
        object list = words;
        if (list is not IList<string> || list is not IReadOnlyList<object> ||
            list is IList<object> || list is Array || list is not IList) return -13;
        object readOnly = new ReadOnlyCollection<string>(words);
        if (readOnly is not IReadOnlyList<object> || readOnly is IList<object> || readOnly is List<string>) return -14;
        if (First(new HashSet<int> { x }) is not int n || n != x ||
            First(new HashSet<Cell> { new(x) }) is not Cell c || c.Value != x) return -15;
        object box = x;
        if (!ReferenceEquals(box, First(new HashSet<object> { box })) ||
            !ReferenceEquals(box, First(new List<object> { box })) ||
            !ReferenceEquals(box, First(new object[] { box }))) return -16;
        var colors = new Color?[] { null, Color.Green };
        if (!NullableColor(colors) || !NullableColor(colors.ToList()) ||
            !NullableColor(new HashSet<Color?>(colors)) || !NullableColor(new ReadOnlyCollection<Color?>(colors))) return -17;
        object[] copies = new object[2];
        Array.Copy(colors, copies, copies.Length);
        if (copies[0] != null || copies[1] is not Color.Green || copies[1].ToString() != "Green" ||
            First(new Color[] { Color.Red }) is not Enum) return -18;
        var destinations = new IEnumerable<object>[2];
        destinations[0] = (HashSet<string>)set;
        destinations[1] = words;
        return ReferenceEquals(destinations[0], set) && ReferenceEquals(destinations[1], words) ? x + 73 : -19;
    }
}
