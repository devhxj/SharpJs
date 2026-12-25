using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        string replacement = x < 0 ? null : "$&$$$`$'";
        string result = "abababa".Replace("ab", replacement);
        int hash = 0;
        for (int i = 0; i < result.Length; i++) hash = hash * 31 + result[i];
        return hash;
    }
}
