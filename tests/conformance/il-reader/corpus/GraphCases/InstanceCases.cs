#nullable enable
using System;

public enum Stamp : byte
{
    Empty = 0,
    Ready = 42
}

public struct Metric
{
    public long Count;
    public Stamp Kind;

    public readonly int Score() => (int)Count + (int)Kind;
}

public struct Carrier
{
    public Node? Item;
    public int Tag;
}

public sealed class Parcel
{
    public static Node? Observed { get; set; }
    public static Node? LastAttempt { get; set; }
    public static int Cleanups { get; set; }

    public Node? Payload { get; set; }
    public Metric Meta;

    public Node? Link
    {
        get => Payload;
        set => Payload = value;
    }

    public Parcel(Node? payload, Stamp kind)
    {
        Payload = payload;
        Meta.Kind = kind;
    }

    public Parcel(Node payload, bool fail)
    {
        LastAttempt = payload;
        Payload = payload;
        if (fail)
        {
            throw new InvalidOperationException();
        }
        Meta.Kind = Stamp.Ready;
    }

    public Node? Unwrap()
    {
        Node? item = Link;
        Link = null;
        return item;
    }

    public void Attach(Node? item)
    {
        Payload = item;
    }

    public void Overwrite(Parcel other)
    {
        Payload = new();
        other.Payload = null;
    }

    public Parcel Combine(Parcel ignored, Node? item)
    {
        Payload = item;
        return this;
    }
}

public static class InstanceCases
{
    public static Node? ConstructAndRead()
    {
        Parcel parcel = new(new() { Value = 42 }, Stamp.Ready) { Meta = default };
        return parcel.Unwrap();
    }

    public static Parcel ConstructorFault(bool fail)
    {
        Parcel current = new(new() { Value = 21 }, Stamp.Ready);
        try
        {
            current = new(new() { Value = 99 }, fail);
            return current;
        }
        finally
        {
            Parcel.Observed = current.Payload;
        }
    }

    private static Node ArgumentEffect(bool fail)
    {
        Node created = new() { Value = 42 };
        Parcel.Observed = created;
        if (fail)
        {
            throw new InvalidOperationException();
        }
        return created;
    }

    public static Parcel InstanceOrder(bool nullReceiver, bool argThrows)
    {
        Parcel? target = nullReceiver ? null : new(null, Stamp.Empty);
        target!.Attach(ArgumentEffect(argThrows));
        return target;
    }

    private static Node CleanPayload()
    {
        try
        {
            return new() { Value = 42 };
        }
        finally
        {
            Parcel.Cleanups++;
        }
    }

    public static Node? SuspendedReceiver()
    {
        Parcel holder = new(null, Stamp.Empty);
        Parcel original = holder.Combine(holder = new(null, Stamp.Ready), CleanPayload());
        return original.Payload;
    }

    public static Parcel SameReceiverAndArgument(bool flag)
    {
        Parcel left = new(null, Stamp.Empty);
        Parcel right = new(null, Stamp.Ready);
        Parcel chosen = flag ? left : right;
        chosen.Overwrite(chosen);
        return chosen;
    }

    public static int ScalarDomain(long a, uint b, double c, Stamp kind)
    {
        _ = new Node { Value = 1 };
        Metric metric = default;
        metric.Count = -a + (long)b + (long)c + sizeof(long);
        metric.Kind = kind;
        var tuple = (metric.Count, ~b);
        Node? nothing = default;
        return nothing is null && tuple.Item1 != 0 ? metric.Score() : 0;
    }

    public static int RejectCarrier(Carrier carrier) => carrier.Tag;
}
