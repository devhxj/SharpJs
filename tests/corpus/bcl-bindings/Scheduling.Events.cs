using System.Threading;

public static partial class Scheduling
{
    public static int Events(int mode)
    {
        using var auto = new AutoResetEvent(mode == 1);
        using var manual = new ManualResetEvent(true);
        try
        {
            switch (mode)
            {
                case 0: return auto.WaitOne(0) ? -1 : 1;
                case 1: return auto.WaitOne() && !auto.WaitOne(TimeSpan.Zero) ? 2 : -1;
                case 2: return auto.Set() && auto.Set() && auto.WaitOne(0) && !auto.WaitOne(0) ? 3 : -1;
                case 3: return manual.WaitOne(0) && manual.WaitOne() && manual.Reset() && !manual.WaitOne(0) ? 4 : -1;
                case 4: return auto.Set() && auto.Reset() && !auto.WaitOne(0) ? 5 : -1;
                case 5: auto.Dispose(); auto.WaitOne(0); break;
                case 6: manual.Close(); manual.Set(); break;
                case 7: auto.WaitOne(-2); break;
                case 8: manual.WaitOne(TimeSpan.FromMilliseconds(-3)); break;
                case 9:
                    using (var handle = new EventWaitHandle(false, EventResetMode.ManualReset))
                        return handle.Set() && handle.WaitOne(0) && handle.WaitOne(0) ? 6 : -1;
                case 10:
                    using (var handle = new EventWaitHandle(true, EventResetMode.AutoReset))
                        return handle.WaitOne(0) && !handle.WaitOne(0) ? 7 : -1;
                case 11: new EventWaitHandle(false, (EventResetMode)2).Dispose(); break;
                case 12: ((IDisposable)auto).Dispose(); auto.Set(); break;
            }
            return -1;
        }
        catch (ObjectDisposedException) { return 8; }
        catch (ArgumentOutOfRangeException) { return 9; }
        catch (ArgumentException) { return 10; }
    }
}
