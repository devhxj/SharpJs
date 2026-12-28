using SharpJs.Web;

[ESModule("exceptions.js")]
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

    public static string ThrowNullTyped(bool useNull)
    {
        Exception? error = useNull ? null : new ArgumentException("preserved");
        try
        {
            throw error!;
        }
        catch (NullReferenceException)
        {
            return "null-reference";
        }
        catch (ArgumentException ex)
        {
            return ex == error ? ex.Message : "lost-identity";
        }
    }

    public static string ThrowNullFiltered()
    {
        _log = "";
        try
        {
            try
            {
                throw null!;
            }
            finally
            {
                Log("F");
            }
        }
        catch (NullReferenceException) when (AcceptNull())
        {
            Log("C");
        }
        return _log;
    }

    private static bool AcceptNull()
    {
        Log("W");
        return true;
    }

    private static void ThrowThroughCleanup(bool replace)
    {
        try
        {
            Log("T");
            throw new ArgumentException("first");
        }
        finally
        {
            Log("F");
            if (replace) throw new InvalidOperationException("second");
        }
    }

    private static void Middle(int mode)
    {
        try
        {
            ThrowThroughCleanup(mode == 2);
        }
        catch (ArgumentException) when (RecordFilter(new Exception("inner"), mode == 1))
        {
            Log("I");
        }
        finally
        {
            Log("M");
        }
    }

    public static string CrossFrame(int mode)
    {
        _log = "";
        try
        {
            Middle(mode);
        }
        catch (Exception ex) when (RecordFilter(ex, true))
        {
            Log("C");
        }
        return _log;
    }

    public static string CrossFrameLocal()
    {
        _log = "";
        var seen = 0;
        try
        {
            ThrowThroughCleanup(false);
        }
        catch (Exception) when (++seen == 1 && AcceptNull())
        {
            Log(seen == 1 ? "C" : "duplicate");
        }
        return _log;
    }

    public static string CrossFrameThrowingFilter()
    {
        _log = "";
        try
        {
            ThrowThroughCleanup(false);
        }
        catch (ArgumentException) when (ThrowInFilter())
        {
            Log("bad");
        }
        catch (Exception ex) when (RecordFilter(ex, true))
        {
            Log("C");
        }
        return _log;
    }

    public static string CrossFrameTypedBarrier()
    {
        _log = "";
        try
        {
            try
            {
                ThrowThroughCleanup(false);
            }
            catch (ArgumentException)
            {
                Log("I");
                throw;
            }
        }
        catch (Exception) when (AcceptNull())
        {
            Log("C");
        }
        return _log;
    }

    private static void TwoLoopsAndCatch(int count)
    {
        try
        {
            for (var i = 0; i < count; i++) Log("A");
            for (var j = count; j > 0; j--) Log("B");
            ThrowThroughCleanup(false);
        }
        catch (ArgumentException)
        {
            Log("I");
        }
    }

    public static string CrossFrameLocalCatch()
    {
        _log = "";
        try
        {
            TwoLoopsAndCatch(2);
            ThrowThroughCleanup(false);
        }
        catch (Exception) when (AcceptNull())
        {
            Log("C");
        }
        return _log;
    }

    private static bool FilterWithCleanup()
    {
        ThrowThroughCleanup(false);
        return true;
    }

    public static string CrossFrameReentrantFilter()
    {
        _log = "";
        try
        {
            ThrowThroughCleanup(false);
        }
        catch (Exception) when (FilterWithCleanup())
        {
            Log("bad");
        }
        catch (ArgumentException) when (AcceptNull())
        {
            Log("C");
        }
        return _log;
    }

    public static string CrossFrameSameObject()
    {
        _log = "";
        var original = new ArgumentException("same");
        try
        {
            try
            {
                throw original;
            }
            finally
            {
                Log("F");
                throw original;
            }
        }
        catch (Exception ex) when (RecordFilter(ex, true))
        {
            Log(ex == original ? "C" : "lost");
        }
        return _log;
    }

    public static void CrossFrameDecline()
    {
        _log = "";
        try
        {
            ThrowThroughCleanup(false);
        }
        catch (Exception ex) when (RecordFilter(ex, false))
        {
            Log("bad");
        }
    }

    public static string AfterDecline() => _log;

    public static bool BaseExceptionIdentity()
    {
        var root = new ArgumentException("root");
        var middle = new Exception("middle", root);
        var outer = new InvalidOperationException("outer", middle);
        return outer.GetBaseException() == root && root.GetBaseException() == root;
    }

    internal static void Note(string text) => Log(text);

    public static string CursorLifetime(int mode)
    {
        _log = "";
        var sequence = new NumberSequence();
        Log("A");
        try
        {
            for (int round = 0; round < 2; round++)
            {
                using var cursor = sequence.GetEnumerator(mode);
                while (cursor.MoveNext())
                {
                    Log(cursor.Current == 1 ? "1" : "2");
                    if (mode == 1) break;
                }
            }
        }
        catch (ArgumentException)
        {
            Log("R");
        }
        catch (InvalidOperationException)
        {
            Log("C");
        }
        return _log;
    }

    public static bool DispatchIdentity(bool missing)
    {
        var error = new InvalidOperationException("captured");
        try
        {
            var dispatch = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(missing ? null! : error);
            dispatch.Throw();
        }
        catch (ArgumentNullException) { return missing; }
        catch (InvalidOperationException caught) { return !missing && error == caught; }
        return false;
    }

    public static bool ExceptionType()
    {
        Exception error = new ArgumentException("bad");
        return error.GetType() == typeof(ArgumentException);
    }

    public static bool DerivedExceptionIdentity()
    {
        var inner = new ArgumentException("inner");
        var error = new RequestError("outer", inner, 42);
        try { throw error; }
        catch (RequestError caught)
        {
            Exception value = caught;
            return caught == error && caught.Code == 42 && value.Message == "outer" &&
                value.InnerException == inner && value.GetType() == typeof(RequestError);
        }
    }

    public static string DerivedExceptionDefault()
    {
        try { throw new EmptyError(); }
        catch (Exception error) { return error.Message; }
    }

    public static void ThrowDerivedException() => throw new RequestError("failed", new Exception("cause"), 7);

    private static string ReadMessage(Exception error) => error.Message;

    public static string VirtualMessages()
    {
        var hidden = new HiddenMessage();
        return string.Concat(ReadMessage(new Exception("plain")), ReadMessage(new CustomMessage()),
            ReadMessage(hidden), hidden.Message);
    }

    public static bool DerivedArgument()
    {
        var failure = new BadArgument("value", "System.ArgumentException");
        return failure.ParamName == "value" && failure.Message == "System.ArgumentException (Parameter 'value')";
    }
}

internal sealed class RequestError(string message, Exception inner, int code) : Exception(message, inner)
{
    public int Code { get; } = code;
}

internal sealed class EmptyError : Exception;

internal sealed class CustomMessage() : Exception("base")
{
    public override string Message => string.Concat("override:", base.Message);
}

internal sealed class HiddenMessage() : Exception("original")
{
    public new string Message => "hidden";
}

internal sealed class BadArgument(string name, string message) : ArgumentException(message, name);

internal sealed class NumberSequence
{
    public NumberCursor GetEnumerator(int mode) => new NumberCursor(mode);
}

internal ref struct NumberCursor
{
    private readonly int mode;
    private int current;
    public NumberCursor(int mode)
    {
        this.mode = mode;
        current = 0;
        Exceptions.Note("O");
    }

    public int Current => current;

    public bool MoveNext()
    {
        if (mode == 2 || mode == 4) throw new ArgumentException("next");
        return ++current <= 2;
    }

    public void Dispose()
    {
        Exceptions.Note("D");
        if (mode == 3 || mode == 4) throw new InvalidOperationException("dispose");
    }
}
