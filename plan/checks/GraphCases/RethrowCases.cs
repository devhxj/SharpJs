using System;

public static class RethrowCases
{
    public static Exception? First;
    public static Exception? Second;

    public static void Rebind(bool bare)
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception error)
        {
            First = error;
            error = new InvalidOperationException();
            Second = error;
            if (bare)
            {
                throw;
            }
            throw error;
        }
    }

    public static Exception? AcrossFrames()
    {
        try
        {
            Rebind(true);
            return null;
        }
        catch (InvalidOperationException error) when (ReferenceEquals(error, First))
        {
            return error;
        }
    }

    public static Exception Nested()
    {
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            catch (Exception outer)
            {
                First = outer;
                try
                {
                    throw new Exception();
                }
                catch (Exception inner)
                {
                    Second = inner;
                }
                throw;
            }
        }
        catch (InvalidOperationException received)
        {
            return received;
        }
    }

    public static void ThroughFinally()
    {
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            catch (Exception error)
            {
                error = new Exception();
                try
                {
                    Second = error;
                }
                finally
                {
                    Second = null;
                }
                throw;
            }
        }
        finally
        {
            First = FilterCases.Bound();
        }
    }

    public static Exception FilterBinding(bool bare)
    {
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                First = null;
            }
        }
        catch (Exception error) when (ReferenceEquals(error = new Exception(), error))
        {
            if (bare)
            {
                throw;
            }
            return error;
        }
    }

    public static Exception Fallback()
    {
        Second = new Exception();
        try
        {
            FilterCases.Rethrow();
            return Second;
        }
        catch (Exception error) when (ReferenceEquals(First = error, Second))
        {
            return Second;
        }
        catch (InvalidOperationException error)
        {
            return error;
        }
    }

    public static Exception Mixed(bool derived)
    {
        try
        {
            try
            {
                if (derived)
                {
                    throw new InvalidOperationException();
                }
                throw new Exception();
            }
            catch (Exception)
            {
                throw;
            }
        }
        catch (InvalidOperationException error)
        {
            return error;
        }
    }

    public static Func<Exception> Capture()
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception error)
        {
            return () => error;
        }
    }

    public static void Uncertain(bool clear)
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception error)
        {
            if (clear)
            {
                error = null!;
            }
            throw error;
        }
    }

    public static void NullOnly()
    {
        try
        {
            throw null!;
        }
        catch (NullReferenceException error)
        {
            First = error;
            throw;
        }
    }

    public static void Repeat(int count)
    {
        Second = null;
        for (;;)
        {
            try
            {
                throw new InvalidOperationException();
            }
            catch (Exception error)
            {
                First = error;
                count--;
                if (count <= 0)
                {
                    throw;
                }
                Second = error;
            }
        }
    }

    public static void FailedCast() => ThrowAfterCast(false);

    public static void SuccessfulCast() => ThrowAfterCast(true);

    public static void ThrowAfterCast(bool derived)
    {
        try
        {
            if (derived)
            {
                throw new InvalidOperationException();
            }
            throw new Exception();
        }
        catch (Exception error)
        {
            var converted = error as InvalidOperationException;
            throw converted!;
        }
    }

    public static void CheckedCast()
    {
        try
        {
            throw new Exception();
        }
        catch (Exception error)
        {
            var converted = (InvalidOperationException)error;
            throw converted;
        }
    }

    public static Exception LocalFilter(bool derived)
    {
        Exception source;
        if (derived)
        {
            source = new InvalidOperationException();
        }
        else
        {
            source = new Exception();
        }
        try
        {
            throw source;
        }
        catch (InvalidOperationException error) when (ReferenceEquals(error, source))
        {
            return source;
        }
    }
}
