using System;

public static class FilterCases
{
    public static Node? Observed;
    public static Node? Handled;

    private static bool BrokenFilter()
    {
        Observed = CleanupCases.Saved;
        throw new Exception();
    }

    public static Node? Accepted()
    {
        Node sentinel = new();
        CleanupCases.Saved = sentinel;
        try
        {
            return CleanupCases.Interrupted(true);
        }
        catch (InvalidOperationException) when (ReferenceEquals(Observed = CleanupCases.Saved, sentinel))
        {
            return Handled = CleanupCases.Saved;
        }
    }

    public static Node? Rejected()
    {
        Node other = new();
        CleanupCases.Saved = new();
        try
        {
            return CleanupCases.Interrupted(true);
        }
        catch (InvalidOperationException) when (ReferenceEquals(Observed = CleanupCases.Saved, other))
        {
            return other;
        }
        catch (Exception)
        {
            return Handled = CleanupCases.Saved;
        }
    }

    public static Node? FilterThrew()
    {
        CleanupCases.Saved = new();
        try
        {
            return CleanupCases.Interrupted(true);
        }
        catch (InvalidOperationException) when (BrokenFilter())
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return Handled = CleanupCases.Saved;
        }
    }

    public static Node? NoMatch()
    {
        try
        {
            throw new Exception();
        }
        catch (InvalidOperationException) when (BrokenFilter())
        {
            return new();
        }
    }

    public static Node? Unknown(bool accept)
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception) when (accept)
        {
            return new();
        }
    }

    public static Node? SameFrame()
    {
        Node sentinel = new();
        CleanupCases.Saved = sentinel;
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                CleanupCases.Saved = new() { Value = 42 };
            }
        }
        catch (Exception) when (ReferenceEquals(Observed = CleanupCases.Saved, sentinel))
        {
            return Handled = CleanupCases.Saved;
        }
    }

    public static Node? Replaced()
    {
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                throw new Exception();
            }
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (Exception)
        {
            return new() { Value = 42 };
        }
    }

    public static Exception Bound()
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception error)
        {
            return error;
        }
    }

    public static void Rethrow()
    {
        try
        {
            throw new InvalidOperationException();
        }
        catch (Exception)
        {
            throw;
        }
    }
}
