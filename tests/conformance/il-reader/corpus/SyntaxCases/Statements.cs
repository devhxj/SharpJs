namespace SyntaxCases;

public static class Statements
{
    public static int Route(int n)
    {
        int total = 0;
        if (n < 0)
        {
            goto finish;
        }
        else
        {
            checked
            {
                total++;
            }
        }
        while (n > 0)
        {
            if (--n > 1)
            {
                continue;
            }
            switch (n)
            {
                case 1:
                    total += 20;
                    goto case 0;
                case 0:
                    total += 10;
                    goto default;
                default:
                    total++;
                    break;
            }
            break;
        }
        do
        {
            unchecked
            {
                total++;
            }
        }
        while (total < 42);
        finish:
        return total;
    }

    public static bool Run()
    {
        using var data = new System.IO.MemoryStream();
        using (var buffer = new System.IO.MemoryStream())
        {
            lock (new object())
            {
                buffer.WriteByte(42);
            }
            lock (new System.Threading.Lock())
            {
                buffer.WriteTo(data);
            }
        }
        bool handled = false;
        try
        {
            if (data.Length == 1)
            {
                throw new FormatException();
            }
        }
        catch (FormatException error) when (error.Message.Length > 0)
        {
            handled = true;
        }
        finally
        {
            data.Position = 0;
        }
        ;
        return handled && data.ReadByte() == 42 && Route(3) == 42 && Route(-1) == 0;
    }
}
