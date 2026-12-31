using System;
using System.Collections.Generic;
using System.Text.Json;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static string[] Run(int x)
    {
        string text = x switch
        {
            -1 => "\u001f !\"#$%&'()*+,-./",
            0 => "09:;<=>?@AZ[\\]^_\u0060az{|}~\u007f",
            1 => "\0\b\t\n\f\r\u001b",
            2 => "中文é\u2028\u2029",
            3 => "𐐨🦊",
            255 => "\ud800x\udc00",
            _ => "plain ASCII"
        };
        return [
            JsonSerializer.Serialize(text), JsonSerializer.Serialize(new[] { text, null, "" }),
            JsonSerializer.Serialize(new Dictionary<string, string> { [text] = "\\u000B\\\"" + text }),
            Number(double.NaN), Number(double.PositiveInfinity), Number(double.NegativeInfinity), Number(x)
        ];
    }

    private static string Number(double value)
    {
        try { return JsonSerializer.Serialize(new[] { value }); }
        catch (ArgumentException) { return "non-finite"; }
    }
}
