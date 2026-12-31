using System;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Target { public int Value; }

    public static int Run(int x)
    {
        object box = x;
        var reference = new WeakReference(box);
        var other = reference;
        if (!other.IsAlive || other.Target != box) return -10;
        other.Target = null;
        if (reference.IsAlive || reference.Target != null) return -11;
        var target = new Target { Value = x };
        reference.Target = target;
        if (other.Target != target) return -12;
        var weak = new WeakReference<Target>(null);
        object alias = weak;
        if (alias is not WeakReference<Target> copy || alias is WeakReference<object>) return -13;
        if (weak.TryGetTarget(out var value) || value != null) return -14;
        copy.SetTarget(target);
        if (!weak.TryGetTarget(out value) || value != target) return -15;
        weak.SetTarget(null);
        if (copy.TryGetTarget(out value) || value != null) return -16;
        var boxed = new WeakReference<object>(box);
        if (!boxed.TryGetTarget(out var result) || result != box) return -17;
        try { ((WeakReference<object>)null).TryGetTarget(out result); return -18; }
        catch (NullReferenceException) { if (result != box) return -19; }
        return target.Value + 1;
    }
}
