using System;

public static class ResumeCases
{
    public static int Ticks;
    public static Node? Seen;
    public static Exception? Error;

    private static Node Fresh()
    {
        try
        {
            return new();
        }
        finally
        {
            Ticks++;
        }
    }

    public static Node Consecutive()
    {
        Node item = new() { Value = 42 };
        Node first = Fresh();
        first.Next = item;
        int copy = first.Next.Value;
        Node second = Fresh();
        second.Value = copy;
        return second;
    }

    private static Node Maybe(bool fail)
    {
        try
        {
            if (fail)
            {
                throw new InvalidOperationException();
            }
            return new() { Value = 42 };
        }
        finally
        {
            Ticks++;
        }
    }

    public static Node Replace(bool fail)
    {
        Node item = new() { Value = 21 };
        try
        {
            item = Maybe(fail);
        }
        catch (InvalidOperationException error)
        {
            Error = error;
        }
        return item;
    }

    public static Node FilterRoute(bool accept)
    {
        Node first = new() { Value = 21 };
        Node second = new() { Value = 42 };
        try
        {
            return Maybe(true);
        }
        catch (Exception) when (accept)
        {
            return first;
        }
        catch (InvalidOperationException)
        {
            return second;
        }
    }

    private static void FailAfterCall()
    {
        Fresh();
        throw new InvalidOperationException();
    }

    public static int FilterOnly()
    {
        Node token = new() { Value = 42 };
        try
        {
            FailAfterCall();
            return 0;
        }
        catch (InvalidOperationException error) when (ReferenceEquals(Seen = token, token))
        {
            Error = error;
            return 1;
        }
    }

    public static bool Operand()
    {
        Node left = new();
        return ReferenceEquals(left, Fresh());
    }

    public static int BackEdge(int rounds)
    {
        Node counter = new();
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            counter.Value++;
            sum += counter.Value;
            Fresh();
        }
        return sum;
    }

    private static Node Cycle(int value)
    {
        Node item = new() { Value = value };
        item.Next = item;
        try
        {
            return item;
        }
        finally
        {
            Ticks++;
        }
    }

    public static int Temporary(int rounds)
    {
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node item = Cycle(i + 1);
            sum += item.Value;
        }
        return sum;
    }

    public static int Window(int rounds)
    {
        Node previous = new();
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node next = Cycle(i + 1);
            sum += previous.Value;
            previous = next;
        }
        return sum;
    }

    public static void Growth(int rounds)
    {
        Seen = null;
        for (int i = 0; i < rounds; i++)
        {
            Node next = Cycle(i + 1);
            next.Next = Seen;
            Seen = next;
        }
    }

    public static int SparseWindow(int rounds)
    {
        Node previous = new();
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            if (i % 2 == 0)
            {
                Node next = Cycle(i + 1);
                sum += previous.Value;
                previous = next;
            }
            else if (ReferenceEquals(previous.Next, previous))
            {
                sum += previous.Value;
            }
        }
        return sum;
    }

    public static int EarlyWindow(int rounds, int stop)
    {
        Node previous = new();
        int sum = 0;
        for (int i = 0; i < rounds; i++)
        {
            Node next = Cycle(i + 1);
            if (i + 1 == stop)
            {
                return sum + previous.Value;
            }
            sum += previous.Value;
            previous = next;
        }
        return sum;
    }

    private static Node FaultCycle(int value, bool fail)
    {
        Node item = new() { Value = value };
        item.Next = item;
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
            Ticks++;
        }
    }

    public static int FaultWindow(int rounds, int failAt)
    {
        Node previous = new();
        int sum = 0;
        try
        {
            for (int i = 0; i < rounds; i++)
            {
                Node next = FaultCycle(i + 1, i + 1 == failAt);
                sum += previous.Value;
                previous = next;
            }
            return sum;
        }
        catch (InvalidOperationException)
        {
            return 0 - 1 - sum - previous.Value;
        }
    }

    public static Node RecoverWindow(int rounds, int failAt)
    {
        Node previous = new();
        for (int i = 0; i < rounds; i++)
        {
            try
            {
                Node next = FaultCycle(i + 1, i + 1 == failAt);
                next.Value += previous.Value;
                previous = next;
            }
            catch (InvalidOperationException error)
            {
                Error = error;
                Seen = previous;
            }
        }
        return previous;
    }
}
