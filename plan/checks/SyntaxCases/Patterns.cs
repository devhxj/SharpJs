namespace SyntaxCases;

public static class Patterns
{
    public static int Match(object? input)
    {
        switch (input)
        {
            case null:
                return -1;
            case int n when n > 0:
                return n;
            case Full { Value: >= 0 and < 50 } f:
                return f.Value;
            default:
                return 0;
        }
    }

    public static bool Run()
    {
        int[] data = [10, 20, 12];
        object pair = (42, 0);
        var row = new Row(2);
        return int.TryParse("42", out _) && pair is not (string or int) &&
            data is [10, .. var middle, 12] && middle[0] == 20 &&
            pair is (int n, _) && n is not (0 or 1) && row is { Values.Length: 2 } &&
            new Full(42) is Full(Value: var value) && value == n &&
            Match(null) == -1 && Match(new Full(n)) == 42 && Match(n) == 42 &&
            (data.Length switch { 0 => false, _ => true });
    }
}
