using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>SharpJs runtime helpers implemented in C# and emitted as an ES module.</summary>
[ESModule("runtime.mjs")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.NewException)]
    [Jazor(Op.Compile, "instance void System.ApplicationException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, "instance void System.ApplicationException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, "instance void System.ApplicationException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, "instance void System.ArgumentException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, "instance void System.ArgumentException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, "instance void System.ArgumentException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, "instance void System.ArgumentNullException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, "instance void System.ArgumentNullException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, "instance void System.ArgumentNullException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, "instance void System.ArgumentOutOfRangeException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.ArgumentOutOfRangeException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.ArgumentOutOfRangeException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.ArithmeticException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, "instance void System.ArithmeticException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, "instance void System.ArithmeticException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, "instance void System.ArrayTypeMismatchException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, "instance void System.ArrayTypeMismatchException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, "instance void System.ArrayTypeMismatchException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, "instance void System.DivideByZeroException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, "instance void System.DivideByZeroException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, "instance void System.DivideByZeroException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, "instance void System.Exception::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, "instance void System.Exception::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, "instance void System.Exception::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, "instance void System.IndexOutOfRangeException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.IndexOutOfRangeException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.IndexOutOfRangeException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, "instance void System.InvalidCastException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, "instance void System.InvalidCastException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, "instance void System.InvalidCastException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, "instance void System.InvalidOperationException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, "instance void System.InvalidOperationException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, "instance void System.InvalidOperationException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, "instance void System.Collections.Generic.KeyNotFoundException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, "instance void System.NullReferenceException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, "instance void System.NullReferenceException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, "instance void System.NullReferenceException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, "instance void System.OverflowException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, "instance void System.OverflowException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, "instance void System.OverflowException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, "instance void System.SystemException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, "instance void System.SystemException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, "instance void System.SystemException::.ctor(string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, "instance void System.ArgumentException::.ctor(string, string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, "instance void System.ArgumentNullException::.ctor(string, string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, "instance void System.ArgumentOutOfRangeException::.ctor(string, string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, "instance void System.ArgumentException::.ctor(string, string, System.Exception)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.ParameterAndCause")]
    [Jazor(Op.Compile, "instance void System.NotSupportedException::.ctor(string)", nameof(RuntimeOp.NewException),
        DifferentialCase = "ExceptionConstructors.UnsupportedOperation")]
    [Jazor(Op.Compile, "instance void System.PlatformNotSupportedException::.ctor()", nameof(RuntimeOp.NewException),
        DifferentialCase = "MathOps.UnsupportedPlatform")]
    public static Error CreateException(Array<string> types, string message, object? inner, string? parameter)
    {
        var error = new Error(FormatExceptionMessage(message, parameter));
        Error.SetType(error, types[0]);
        Error.SetTypes(error, types);
        SetExceptionDetails(error, inner, parameter);
        return error;
    }

    /// <summary>用户异常已有 Error 身份和派生类型标签，基类只负责填充消息、参数名与 cause。</summary>
    /// <remarks>只有缺省消息中的基类名随实际类型变化，用户传入的文本必须逐字保留。</remarks>
    [RuntimeIntrinsic(RuntimeOp.InitializeException)]
    public static void InitializeException(Error error, string? message, object? inner, string? parameter,
        string defaultMessage, string baseType)
    {
        message ??= SharpJs.Web.String.ReplaceAll(defaultMessage, baseType, JsRuntime.GetText(error, "$type"));
        JsRuntime.Set(error, "message", FormatExceptionMessage(message, parameter));
        SetExceptionDetails(error, inner, parameter);
    }

    private static string FormatExceptionMessage(string message, string? parameter)
    {
        if (parameter is not null && !SharpJs.Web.String.Equal(parameter, ""))
            message = SharpJs.Web.String.Concat2(message, SharpJs.Web.String.Concat2(" ", Arg_ParamName_Name(parameter)));
        return message;
    }

    private static void SetExceptionDetails(Error error, object? inner, string? parameter)
    {
        if (inner is not null) Error.SetCause(error, inner);
        if (parameter is not null) JsRuntime.Set(error, "$paramName", parameter);
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionParameterName)]
    [Jazor(Op.Compile, "instance string System.ArgumentException::get_ParamName()", nameof(RuntimeOp.ExceptionParameterName),
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    public static string? GetExceptionParameterName(Error ex)
    {
        EnsureNotNull(ex);
        var parameter = JsRuntime.GetText(ex, "$paramName");
        return JsRuntime.IsNullish(parameter) ? null : parameter;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionMessage)]
    [Jazor(Op.Compile, "instance string System.Exception::get_Message()", nameof(RuntimeOp.ExceptionMessage),
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static string GetExceptionMessage(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        return ex.Message ?? "";
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionInner)]
    [Jazor(Op.Compile, "instance System.Exception System.Exception::get_InnerException()", nameof(RuntimeOp.ExceptionInner),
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
