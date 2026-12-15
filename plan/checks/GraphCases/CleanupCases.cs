using System;

public static class CleanupCases
{
    public static Node? Saved;

    public static Node RebindReturn()
    {
        Node item = new() { Value = 21 };
        try
        {
            return item;
        }
        finally
        {
            item.Value *= 2;
            item = new();
            Saved = item;
        }
    }

    public static Node ReturnBeforeClear()
    {
        Node holder = new();
        holder.Next = new() { Value = 42 };
        try
        {
            return holder.Next;
        }
        finally
        {
            holder.Next = null;
        }
    }

    public static Node SplitReturn(bool first)
    {
        Node left = new();
        Node right = new();
        try
        {
            if (first)
            {
                left.Next = new();
                return right;
            }
            right.Next = new();
            return left;
        }
        finally
        {
            Saved = null;
        }
    }

    public static Node FallThrough()
    {
        Node item = new();
        Node old = new();
        try
        {
            item.Next = new();
        }
        finally
        {
            old = new();
            Saved = old;
        }
        return item;
    }

    public static Node Nested()
    {
        Node item = new();
        try
        {
            try
            {
                return item;
            }
            finally
            {
                item.Next = new() { Value = 42 };
            }
        }
        finally
        {
            Saved = item.Next;
            item.Next = null;
        }
    }

    public static Node Interrupted(bool fail)
    {
        Node item = new();
        try
        {
            item.Next = new() { Value = 42 };
            if (fail)
            {
                throw new InvalidOperationException();
            }
            item.Next = null;
            return item;
        }
        finally
        {
            Saved = item.Next;
        }
    }

    private static Node Fill(Node item, bool fail)
    {
        item.Next = new() { Value = 42 };
        if (fail)
        {
            throw new InvalidOperationException();
        }
        return new();
    }

    public static Node CallInAssignment(bool fail)
    {
        Node item = new();
        try
        {
            item = Fill(item, fail);
            return item;
        }
        finally
        {
            Saved = item.Next;
        }
    }

    public static Node ReplaceExit(bool fail)
    {
        Node item = new();
        try
        {
            if (fail)
            {
                throw new InvalidOperationException();
            }
            return item;
        }
        finally
        {
            throw new Exception();
        }
    }

    private static Node Create(bool fail)
    {
        if (fail)
        {
            throw new InvalidOperationException();
        }
        return new();
    }

    public static Node LiveOnFailure(bool fail)
    {
        Node item = new() { Value = 42 };
        try
        {
            try
            {
                Saved = null;
            }
            finally
            {
                item = Create(fail);
            }
            return item;
        }
        finally
        {
            Saved = item;
        }
    }

    public static Node AlwaysThrows(bool fail)
    {
        Node item = new() { Value = 42 };
        try
        {
            item = ReplaceExit(fail);
            item.Next = new();
            return item;
        }
        finally
        {
            Saved = item;
        }
    }

    private static Node Detach(Node item)
    {
        try
        {
            return item;
        }
        finally
        {
            item.Next = null;
        }
    }

    public static Node CalleeFinally()
    {
        Node item = new();
        item.Next = new();
        return Detach(item);
    }

    public static Node Loop(int count)
    {
        Node head = new();
        do
        {
            try
            {
                head.Next = new();
                count--;
            }
            finally
            {
                head.Next = null;
            }
        }
        while (count > 0);
        return head;
    }

    public static void OtherException()
    {
        throw new ArgumentException();
    }

    public static Node CatchCase()
    {
        try
        {
            throw new Exception();
        }
        catch (Exception)
        {
            return new();
        }
    }

    public static Node? FilterCase()
    {
        Node sentinel = new();
        Saved = sentinel;
        try
        {
            return Interrupted(true);
        }
        catch (InvalidOperationException) when (ReferenceEquals(Saved, sentinel))
        {
            return Saved;
        }
    }
}
