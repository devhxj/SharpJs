using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int log;
    private static bool Record(int value)
    {
        log = log * 10 + value;
        return true;
    }

    public static int Run(int x)
    {
        log = 0;
        try
        {
            try
            {
                if (x == 0) return 0;
                throw new InvalidOperationException();
            }
            catch (Exception) when (x > 0 && Record(1))
            {
                Record(2);
                throw;
            }
            finally
            {
                Record(3);
            }
        }
        catch (InvalidOperationException) when (Record(4))
        {
            Record(5);
        }
        return log;
    }
}
