using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var value = ('Z', (x > 0, 'c'));
        string text = value.ToString();
        return text == (x > 0 ? "(Z, (True, c))" : "(Z, (False, c))") ? 1 : 0;
    }
}
