using System;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        try { _ = Task.WhenAny(new Task[0]); }
        catch (ArgumentException) { x += 10; }
        try { _ = Task.WhenAny(new Task[] { Task.CompletedTask, null }); }
        catch (ArgumentException) { x += 20; }
        return x;
    }
}
