using SharpJs.Web;

[Chunk("exception-constructors.js")]
public static class ExceptionConstructors
{
    public static void ThrowNested()
        => throw new InvalidOperationException("outer-msg", new OverflowException("inner-msg", new SystemException()));

    public static string NullMessages()
        => string.Concat(new ApplicationException(null).Message, "|",
            new SystemException(null, null).Message, new InvalidOperationException(null).Message);

    public static string NullInner()
        => string.Concat(new ArgumentNullException("custom", (Exception?)null).Message, "|",
            new ArgumentOutOfRangeException("custom", (Exception?)null).Message);

    public static string EmptyParameter()
        => string.Concat(new ArgumentNullException("").Message, "|", new ArgumentOutOfRangeException("").Message);

    public static string ParameterOrder()
    {
        var a = new ArgumentException("bad", "first");
        var b = new ArgumentNullException("second", "missing");
        var c = new ArgumentOutOfRangeException("third", "outside");
        return string.Concat(string.Concat(a.Message, b.Message, c.Message),
            string.Concat(a.ParamName, b.ParamName, c.ParamName));
    }

    public static string ParameterAndCause()
    {
        var cause = new Exception("root");
        var error = new ArgumentException(null, "input", cause);
        return error.InnerException == cause ? string.Concat(error.Message, "|", error.ParamName) : "lost cause";
    }

    public static string UnsupportedOperation()
    {
        try { throw new NotSupportedException("unavailable"); }
        catch (SystemException error) { return error.Message; }
    }

    public static string PlatformMessage()
    {
        try { throw new PlatformNotSupportedException("browser required"); }
        catch (NotSupportedException error) { return error.Message; }
    }

    public static string CreateApplicationException()
    {
        var root = new ApplicationException();
        var named = new ApplicationException("sample");
        try { throw new ApplicationException("wrapped", root); }
        catch (ApplicationException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateArgumentException()
    {
        var root = new ArgumentException();
        var named = new ArgumentException("sample");
        try { throw new ArgumentException("wrapped", root); }
        catch (ArgumentException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateArgumentNullException()
    {
        var root = new ArgumentNullException();
        var named = new ArgumentNullException("sample");
        try { throw new ArgumentNullException("wrapped", root); }
        catch (ArgumentNullException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateArgumentOutOfRangeException()
    {
        var root = new ArgumentOutOfRangeException();
        var named = new ArgumentOutOfRangeException("sample");
        try { throw new ArgumentOutOfRangeException("wrapped", root); }
        catch (ArgumentOutOfRangeException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateArithmeticException()
    {
        var root = new ArithmeticException();
        var named = new ArithmeticException("sample");
        try { throw new ArithmeticException("wrapped", root); }
        catch (ArithmeticException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateArrayTypeMismatchException()
    {
        var root = new ArrayTypeMismatchException();
        var named = new ArrayTypeMismatchException("sample");
        try { throw new ArrayTypeMismatchException("wrapped", root); }
        catch (ArrayTypeMismatchException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateDivideByZeroException()
    {
        var root = new DivideByZeroException();
        var named = new DivideByZeroException("sample");
        try { throw new DivideByZeroException("wrapped", root); }
        catch (DivideByZeroException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateException()
    {
        var root = new Exception();
        var named = new Exception("sample");
        try { throw new Exception("wrapped", root); }
        catch (Exception error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateIndexOutOfRangeException()
    {
        var root = new IndexOutOfRangeException();
        var named = new IndexOutOfRangeException("sample");
        try { throw new IndexOutOfRangeException("wrapped", root); }
        catch (IndexOutOfRangeException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateInvalidCastException()
    {
        var root = new InvalidCastException();
        var named = new InvalidCastException("sample");
        try { throw new InvalidCastException("wrapped", root); }
        catch (InvalidCastException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateInvalidOperationException()
    {
        var root = new InvalidOperationException();
        var named = new InvalidOperationException("sample");
        try { throw new InvalidOperationException("wrapped", root); }
        catch (InvalidOperationException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateKeyNotFoundException()
    {
        var root = new KeyNotFoundException();
        var named = new KeyNotFoundException("sample");
        try { throw new KeyNotFoundException("wrapped", root); }
        catch (KeyNotFoundException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateNullReferenceException()
    {
        var root = new NullReferenceException();
        var named = new NullReferenceException("sample");
        try { throw new NullReferenceException("wrapped", root); }
        catch (NullReferenceException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateOverflowException()
    {
        var root = new OverflowException();
        var named = new OverflowException("sample");
        try { throw new OverflowException("wrapped", root); }
        catch (OverflowException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateFormatException()
    {
        var root = new FormatException();
        var named = new FormatException("bad format");
        try { throw new FormatException("wrapped", root); }
        catch (FormatException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }

    public static string CreateSynchronizationLockException()
    {
        try { throw new System.Threading.SynchronizationLockException("not entered"); }
        catch (System.Threading.SynchronizationLockException ex) { return ex.Message; }
    }

    public static string CreateSystemException()
    {
        var root = new SystemException();
        var named = new SystemException("sample");
        try { throw new SystemException("wrapped", root); }
        catch (SystemException error)
        {
            return root.InnerException is null && error.InnerException == root
                ? string.Concat(root.Message, "|", named.Message, error.Message)
                : "lost cause";
        }
    }
}
