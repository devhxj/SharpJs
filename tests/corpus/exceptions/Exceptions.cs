using ECMAScript;

[ECMAScriptModule("exceptions.js")]
public static class Exceptions
{
    private static string _log = "";

    private static void Log(string part) => _log = string.Concat(_log, part);

    private static void ThrowWithInner() =>
        throw new InvalidOperationException("outer", new ArgumentException("inner"));

    private static bool RecordFilter(Exception ex, bool accept)
    {
        Log(string.Concat("W:", ex.Message));
        return accept;
    }

    private static bool ThrowInFilter()
    {
        Log("W!");
        throw new ArgumentException("filter-err");
    }

    private static int DivideInt(int a, int b) => a / b;

    public static string CatchTyped(int mode)
    {
        try
        {
            if (mode == 0) return "ok";
            if (mode == 1) throw new ArgumentNullException("null-arg");
            if (mode == 2) throw new InvalidOperationException("inv-op");
            throw new ArgumentOutOfRangeException("oor");
        }
        catch (InvalidOperationException ex)
        {
            return string.Concat("inv:", ex.Message);
        }
        catch (ArgumentException ex)
        {
            return string.Concat("arg:", ex.Message);
        }
        catch (Exception ex)
        {
            return string.Concat("ex:", ex.Message);
        }
    }

    public static string CatchAll(bool shouldThrow)
    {
        try
        {
            if (shouldThrow) throw new InvalidOperationException("boom");
            return "ok";
        }
        catch
        {
            return "caught";
        }
    }

    public static string UnmatchedEscapes(bool shouldThrow)
    {
        try
        {
            if (shouldThrow) throw new ArgumentException("escape");
            return "ok";
        }
        catch (InvalidOperationException)
        {
            return "wrong";
        }
    }

    public static string CatchArithmetic(int mode)
    {
        try
        {
            if (mode == 0) return DivideInt(int.MinValue, -1) == 0 ? "zero" : "nonzero";
            if (mode == 1) return DivideInt(5, mode - 1) == 0 ? "zero" : "nonzero";
            var max = int.MaxValue;
            var r = checked(max + mode);
            return r > 0 ? "pos" : "neg";
        }
        catch (DivideByZeroException)
        {
            return "dbz";
        }
        catch (OverflowException)
        {
            return "ovf";
        }
        catch (ArithmeticException)
        {
            return "arith";
        }
    }

    public static string CatchArithmeticBase(int mode)
    {
        try
        {
            if (mode == 0) return DivideInt(int.MinValue, -1) == 0 ? "zero" : "nonzero";
            return DivideInt(5, 0) == 0 ? "zero" : "nonzero";
        }
        catch (ArithmeticException)
        {
            return "arith";
        }
    }

    public static string FinallyOnNormalAndReturn(bool earlyReturn)
    {
        _log = "";
        var value = FinallyHelper(earlyReturn);
        return string.Concat(value, _log);
    }

    private static string FinallyHelper(bool earlyReturn)
    {
        try
        {
            Log("T");
            if (earlyReturn) return "R:";
            Log("M");
        }
        finally
        {
            Log("F");
        }
        return "N:";
    }

    public static string FinallyOnThrowAndNested()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new InvalidOperationException("x");
            }
            finally
            {
                Log("F1");
            }
        }
        catch (InvalidOperationException)
        {
            Log("C");
        }
        finally
        {
            Log("F2");
        }
        return _log;
    }

    public static string FinallyOverridesException()
    {
        try
        {
            try
            {
                throw new ArgumentException("e1");
            }
            finally
            {
                throw new InvalidOperationException("e2");
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string FinallyOverrideEscapes()
    {
        try
        {
            throw new ArgumentException("e1");
        }
        finally
        {
            throw new InvalidOperationException("e2");
        }
    }

    public static string InnerTryCatchInsideFinally()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new ArgumentException("e1");
            }
            finally
            {
                try
                {
                    Log("F1");
                    throw new InvalidOperationException("e2");
                }
                catch (InvalidOperationException)
                {
                    Log("CI");
                }
                Log("F2");
            }
        }
        catch (ArgumentException ex)
        {
            return string.Concat(string.Concat(_log, ":"), ex.Message);
        }
    }

    public static string CatchThrowsWhileFinallyRuns()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new ArgumentException("e1");
            }
            catch (ArgumentException)
            {
                Log("C");
                throw new InvalidOperationException("e2");
            }
            finally
            {
                Log("F");
            }
        }
        catch (InvalidOperationException ex)
        {
            return string.Concat(string.Concat(_log, ":"), ex.Message);
        }
    }

    public static string RethrowPreservesIdentity()
    {
        _log = "";
        try
        {
            try
            {
                ThrowWithInner();
            }
            catch (InvalidOperationException)
            {
                Log("R");
                throw;
            }
        }
        catch (Exception ex)
        {
            var inner = ex.InnerException;
            var innerMsg = inner is null ? "none" : inner.Message;
            return string.Concat(string.Concat(string.Concat(_log, ":"), string.Concat(ex.Message, ":")), innerMsg);
        }
        return "unreachable";
    }

    public static string FilterTrueRunsBeforeInnerFinally()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new InvalidOperationException("boom");
            }
            finally
            {
                Log("F");
            }
        }
        catch (InvalidOperationException ex) when (RecordFilter(ex, true))
        {
            Log("C");
        }
        return _log;
    }

    public static string FilterFalseRunsInnerFinallyAndFallsThrough()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new InvalidOperationException("boom");
            }
            finally
            {
                Log("F");
            }
        }
        catch (InvalidOperationException ex) when (RecordFilter(ex, false))
        {
            Log("C");
        }
        catch (Exception)
        {
            Log("E");
        }
        return _log;
    }

    public static string FilterExceptionTreatedAsFalse()
    {
        _log = "";
        try
        {
            try
            {
                Log("T");
                throw new InvalidOperationException("orig");
            }
            finally
            {
                Log("F");
            }
        }
        catch (InvalidOperationException) when (ThrowInFilter())
        {
            Log("C");
        }
        catch (Exception ex)
        {
            Log(string.Concat("E:", ex.Message));
        }
        return _log;
    }

    public static string InnerExceptionMessage()
    {
        var ex = new InvalidOperationException("outer", new ArgumentException("inner"));
        var inner = ex.InnerException;
        return string.Concat(string.Concat(ex.Message, "|"), inner is null ? "null" : inner.Message);
    }

    public static string LeaveNestedLoopFinally()
    {
        _log = "";
        for (var i = 0; i < 4; i++)
        {
            try
            {
                try
                {
                    if (i == 1)
                    {
                        Log("S");
                        continue;
                    }
                    if (i == 2)
                    {
                        Log("X");
                        break;
                    }
                    Log("B");
                }
                finally
                {
                    Log("1");
                }
            }
            finally
            {
                Log("2");
            }
        }
        return _log;
    }

    public static string NestedRethrowUsesOwnException()
    {
        _log = "";
        try
        {
            try
            {
                throw new ArgumentException("outer");
            }
            catch (ArgumentException)
            {
                try
                {
                    throw new InvalidOperationException("inner");
                }
                catch (InvalidOperationException ex)
                {
                    Log(ex.Message);
                }
                throw;
            }
        }
        catch (ArgumentException ex)
        {
            return string.Concat(string.Concat(_log, ":"), ex.Message);
        }
    }
}
