using System;

public static class ImplicitCases
{
    public static Node? Seen;
    public static Node? Saved;
    public static Exception? Error;

    private static Node Make()
    {
        return Seen = new() { Value = 42 };
    }

    private static int Mark()
    {
        Seen = new() { Value = 42 };
        return 1;
    }

    private static Node Fail()
    {
        Seen = new();
        throw new InvalidOperationException();
    }

    public static void Store()
    {
        Node? target = null;
        target!.Next = Make();
        Saved = new();
    }

    public static void Compound()
    {
        Node? target = null;
        target!.Value += Mark();
    }

    public static void NestedRead()
    {
        Node? target = null;
        target!.Next!.Next = Make();
    }

    private static void Chain(Node? target)
    {
        target!.Next!.Next = Seen = new();
        Saved = target;
    }

    public static void NestedSites(Node? target) => Chain(target);

    public static void Interrupted()
    {
        Node? target = null;
        target!.Next = Fail();
    }

    public static void CapturedReceiver()
    {
        Node? target = null;
        try
        {
            target!.Next = new() { Next = target = new() };
        }
        finally
        {
            Saved = target;
        }
    }

    public static Node? MaybeRead(Node? target)
    {
        Node? old = new() { Value = 42 };
        try
        {
            old = target!.Next;
            return old;
        }
        finally
        {
            Saved = old;
        }
    }

    public static Node WeakRead(bool clear)
    {
        Node first = new() { Next = new() { Value = 42 } };
        Node chosen = clear ? first : new();
        chosen.Next = null;
        first.Next!.Value++;
        return first;
    }

    public static Node? CaughtStore(bool missing)
    {
        Node? target = missing ? null : new();
        try
        {
            target!.Next = Make();
            return target;
        }
        catch (NullReferenceException error) when (ReferenceEquals(Saved = Seen, Seen))
        {
            Error = error;
            return Seen;
        }
    }

    public static Node? FilterRead()
    {
        Node? target = null;
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception) when (ReferenceEquals(Seen = new(), target!.Next))
        {
            return null;
        }
        catch (InvalidOperationException error)
        {
            Error = error;
            return Seen;
        }
    }

    public static Exception? Cast(bool good)
    {
        Exception input = good ? new InvalidOperationException() : new Exception();
        Exception old = new Exception();
        try
        {
            old = (InvalidOperationException)input;
            return old;
        }
        finally
        {
            Error = old;
        }
    }

    public static Exception? CastNull()
    {
        Exception? input = null;
        return (InvalidOperationException?)input;
    }

    public static Exception? NullableCast(bool missing)
    {
        Exception? input = missing ? null : new Exception();
        return (InvalidOperationException?)input;
    }

    public static Exception? UnknownCast(Node? source)
    {
        object? value = source;
        return (Exception?)value;
    }

    public static Exception FilterCast()
    {
        try
        {
            throw new Exception();
        }
        catch (Exception error) when (ReferenceEquals(Error = error, (InvalidOperationException)error))
        {
            return new InvalidOperationException();
        }
        catch (Exception original)
        {
            return original;
        }
    }

    private static void Write(Node? target)
    {
        target!.Next = Seen = new();
        Saved = target;
    }

    public static void SummaryFault()
    {
        Write(null);
    }

    public static void SummarySuccess()
    {
        Write(new());
    }

    private static Node? Read(Node? target) => target!.Next;

    public static Node? SummaryRead(bool missing)
    {
        Node? item = missing ? null : new() { Next = new() };
        return Saved = Read(item);
    }

    private static void WriteValue(Node? target)
    {
        target!.Value = 42;
        Saved = new();
    }

    public static void SummaryScalar() => WriteValue(null);

    private static Node? Recover(Node? target)
    {
        try
        {
            return target!.Next;
        }
        catch (NullReferenceException error)
        {
            Error = error;
            return new();
        }
    }

    public static Node? LocalCatch() => Recover(null);

    public static Func<Node>? Reader;

    private static void CaptureAndWrite(Node? target)
    {
        Node current = new();
        Reader = () => current;
        current = Seen = new();
        target!.Next = null;
        current = new();
    }

    public static void SummaryCapture() => CaptureAndWrite(null);

    private static Node ReadAndClean(Node? target)
    {
        try
        {
            return target!.Next!;
        }
        finally
        {
            Seen = new();
        }
    }

    private static Node Middle(Node? target)
    {
        Node middle = new() { Value = 21 };
        try
        {
            return ReadAndClean(target);
        }
        finally
        {
            Saved = middle;
        }
    }

    public static Node Suspended()
    {
        Node old = new() { Value = 42 };
        old.Next = old;
        try
        {
            old = Middle(null);
        }
        catch (NullReferenceException error)
        {
            Error = error;
        }
        return old;
    }

    public static Node PendingStore()
    {
        Node holder = new();
        Node target = new() { Next = new() { Value = 42 } };
        holder.Next = ReadAndClean(target);
        holder.Next.Value++;
        return holder;
    }

    public static Node ReassignedStore()
    {
        Node holder = new();
        Node target = new() { Next = new() { Value = 42 } };
        holder.Next = ReadAndClean(holder = target);
        return holder;
    }

    private static Node Link(Node first, Node second)
    {
        first.Next = second;
        return first;
    }

    public static Node PendingArgument()
    {
        Node target = new() { Next = new() { Value = 42 } };
        return Link(new(), ReadAndClean(target));
    }

    private static Node Clean()
    {
        try
        {
            return new();
        }
        finally
        {
            Seen = new();
        }
    }

    public static Node PendingExit(bool fail)
    {
        try
        {
            if (fail)
            {
                throw new InvalidOperationException();
            }
            return new();
        }
        finally
        {
            Saved = Clean();
        }
    }

    public static void PendingRethrow()
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception error)
        {
            Error = error = new Exception();
            Saved = Clean();
            throw;
        }
    }

    private static void ThrowWithCleanup()
    {
        Node middle = new();
        try
        {
            throw new InvalidOperationException();
        }
        finally
        {
            Saved = middle;
        }
    }

    public static Node? SuspendedFilter()
    {
        try
        {
            ThrowWithCleanup();
            return null;
        }
        catch (Exception) when (ReferenceEquals(new Node(), Clean()))
        {
            return null;
        }
        catch (InvalidOperationException error)
        {
            Error = error;
            return Saved;
        }
    }

    private static void WriteLocal(Node? item)
    {
        Node value = new();
        item!.Next = value;
    }

    public static Node? SummaryFilter()
    {
        try
        {
            WriteLocal(null);
            return null;
        }
        catch (NullReferenceException) when (ReferenceEquals(new Node(), Clean()))
        {
            return null;
        }
        catch (NullReferenceException error)
        {
            Error = error;
            return Seen;
        }
    }
}
