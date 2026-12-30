using System.Threading;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var gate = new Lock();
        Monitor.Enter(gate);
        try
        {
            if (gate.IsHeldByCurrentThread) return -10;
            gate.Enter();
            var scope = gate.EnterScope();
            var copy = scope;
            scope.Dispose();
            scope.Dispose();
            if (!gate.IsHeldByCurrentThread) return -11;
            copy.Dispose();
            if (gate.IsHeldByCurrentThread) return -12;
            try { gate.Exit(); return -13; }
            catch (SynchronizationLockException) { }
            default(Lock.Scope).Dispose();
            lock (gate)
            {
                if (!gate.IsHeldByCurrentThread) return -14;
                using (gate.EnterScope()) x++;
                if (!gate.IsHeldByCurrentThread) return -15;
            }
            return gate.IsHeldByCurrentThread ? -16 : x + 10;
        }
        finally { Monitor.Exit(gate); }
    }
}
