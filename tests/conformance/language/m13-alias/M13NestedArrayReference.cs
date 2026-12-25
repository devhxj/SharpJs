using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private struct Item { public Part Part; }
    private struct Part { public int Number; }
    private static int Replace(ref Item item, ref int number)
    {
        item = new Item { Part = new Part { Number = 19 } };
        number++;
        return item.Part.Number;
    }

    public static int Run(int x)
    {
        var items = new Item[2];
        int index = x & 1;
        return Replace(ref items[index], ref items[index++].Part.Number) * 10 + index;
    }
}
