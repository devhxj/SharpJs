using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>SharpJs runtime helpers implemented in C# and emitted as an ES module.</summary>
[ESModule("runtime.mjs")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ApplicationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ApplicationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ApplicationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentNullException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentNullException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentNullException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArithmeticException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArithmeticException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArithmeticException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArrayTypeMismatchException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArrayTypeMismatchException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArrayTypeMismatchException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.DivideByZeroException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.DivideByZeroException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.DivideByZeroException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Exception::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Exception::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Exception::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.IndexOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.IndexOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.IndexOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidCastException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidCastException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidCastException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidOperationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidOperationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.InvalidOperationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Collections.Generic.KeyNotFoundException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.NullReferenceException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.NullReferenceException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.NullReferenceException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.OverflowException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.OverflowException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.OverflowException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.SystemException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.SystemException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.SystemException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentNullException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentOutOfRangeException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.ArgumentException::.ctor(string, string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.ParameterAndCause")]
    [RuntimeIntrinsic(RuntimeOp.NewException, Binds = "instance void System.NotSupportedException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.UnsupportedOperation")]
    public static Error CreateException(Array<string> types, string message, object? inner, string? parameter)
    {
        if (parameter is not null && !SharpJs.Web.String.Equal(parameter, ""))
            message = SharpJs.Web.String.Concat2(message, SharpJs.Web.String.Concat2(" (Parameter '",
                SharpJs.Web.String.Concat2(parameter, "')")));
        var error = new Error(message);
        Error.SetType(error, types[0]);
        Error.SetTypes(error, types);
        if (inner is not null) Error.SetCause(error, inner);
        if (parameter is not null) JsRuntime.Set(error, "$paramName", parameter);
        return error;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionParameterName, Binds = "instance string System.ArgumentException::get_ParamName()",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    public static string? GetExceptionParameterName(Error ex)
    {
        EnsureNotNull(ex);
        var parameter = JsRuntime.GetText(ex, "$paramName");
        return JsRuntime.IsNullish(parameter) ? null : parameter;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionMessage, Binds = "instance string System.Exception::get_Message()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static string GetExceptionMessage(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        return ex.Message ?? "";
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionInner, Binds = "instance System.Exception System.Exception::get_InnerException()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static object? GetInnerException(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        var cause = ex.Cause;
        return JsRuntime.IsNullish(cause) ? null : cause;
    }

    /// <summary>Returns a non-null object reference or throws the CLR null-reference exception.</summary>
    [RuntimeIntrinsic(RuntimeOp.NullCheck)]
    public static object? EnsureNotNull(object? value)
    {
        if (value is null)
            throw new NullReferenceException();
        return value;
    }
}
