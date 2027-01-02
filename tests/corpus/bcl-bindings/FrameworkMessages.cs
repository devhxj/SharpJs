using SharpJs.Web;

[Chunk("framework-messages.js")]
public static class FrameworkMessages
{
    private sealed class Value
    {
        public string Text = "before";
        public override string ToString() => Text;
    }

    public static string Read(int mode)
    {
        try
        {
            switch (mode)
            {
                case 0: return char.ConvertToUtf32("ab\ud800", 2).ToString();
                case 1: return char.ConvertToUtf32("a\udc00", 1).ToString();
                case 2: return char.ConvertToUtf32('x', '\udc00').ToString();
                case 3: return char.ConvertToUtf32('\ud800', 'x').ToString();
                case 4: return char.ConvertFromUtf32(0x110000);
                case 5: return Math.Clamp(1.0, 1.25, -0.5).ToString();
                case 6: return Math.Clamp(1f, 2.5f, -3f).ToString();
                case 7: return Math.Sign(double.NaN).ToString();
                case 8: ArgumentOutOfRangeException.ThrowIfNegative(-7, "count"); break;
                case 9: ArgumentOutOfRangeException.ThrowIfGreaterThan(17L, 11L, "limit"); break;
                case 10: ArgumentOutOfRangeException.ThrowIfNegative(0L, "count"); break;
                case 11: return new ObjectDisposedException("resource", "gone").Message.Replace(Environment.NewLine, "\n");
                case 12: return new ObjectDisposedException(null, (string?)null).Message;
                case 13:
                    var value = new Value();
                    var error = new ArgumentOutOfRangeException("p", value, "bad");
                    value.Text = "after";
                    return ReferenceEquals(value, error.ActualValue) + "/" + error.Message.Replace(Environment.NewLine, "\n");
                case 14: return new ArgumentOutOfRangeException(null, null, null).Message;
                case 15: return Math.Round(1.5, (MidpointRounding)27).ToString();
                case 16: return char.ConvertFromUtf32(0x1f603);
                case 17: return Math.Clamp(1d, 0d, 2d).ToString() + "/" + Math.Clamp(1.5f, 0f, 2f).ToString();
                case 18: return char.ConvertFromUtf32(0x6587);
            }
            return "ok";
        }
        catch (Exception error) { return error.Message.Replace(Environment.NewLine, "\n"); }
    }

    public static string Group(int mode)
    {
        var first = new InvalidOperationException("first");
        var actual = new Value();
        Exception[] reasons = mode switch
        {
            0 => [],
            1 => [first, new ArgumentOutOfRangeException("item", actual, "range")],
            2 => [null!],
            3 => null!,
            _ => [first, new AggregateException("inside", new Exception[] { new Exception("leaf") })]
        };
        var group = mode == 5 ? new AggregateException(reasons) : new AggregateException(mode == 0 ? null : "outer", reasons);
        if (reasons.Length != 0) reasons[0] = new Exception("replaced");
        actual.Text = "changed";
        return group.Message.Replace(Environment.NewLine, "\n") + "/" + group.InnerExceptions.Count + "/" +
            ReferenceEquals(group.InnerException, first) + "/" +
            ReferenceEquals(group.InnerExceptions, group.InnerExceptions);
    }
}
