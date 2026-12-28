using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>SharpJs runtime helpers implemented in C# and emitted as an ES module.</summary>
[ESModule("runtime.mjs")]
public static partial class RuntimeModule
{
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ApplicationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateApplicationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentNullException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArgumentOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArithmeticException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArithmeticException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArrayTypeMismatchException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateArrayTypeMismatchException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.DivideByZeroException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateDivideByZeroException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Exception::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.IndexOutOfRangeException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateIndexOutOfRangeException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidCastException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidCastException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.InvalidOperationException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateInvalidOperationException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.Collections.Generic.KeyNotFoundException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateKeyNotFoundException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NullReferenceException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateNullReferenceException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.OverflowException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateOverflowException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor()",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.SystemException::.ctor(string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.CreateSystemException")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentNullException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentOutOfRangeException::.ctor(string, string)",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.ArgumentException::.ctor(string, string, System.Exception)",
        DifferentialCase = "ExceptionConstructors.ParameterAndCause")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.NotSupportedException::.ctor(string)",
        DifferentialCase = "ExceptionConstructors.UnsupportedOperation")]
    [Jazor(Op.Compile, RuntimeOp.NewException, "instance void System.PlatformNotSupportedException::.ctor()",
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
    [Jazor(Op.Import, RuntimeOp.InitializeException)]
    public static void InitializeException(Error error, string? message, object? inner, string? parameter,
        string defaultMessage, string baseType)
    {
        message ??= JsRuntime.ReplaceAll(defaultMessage, baseType, JsRuntime.GetText(error, "$type"));
        JsRuntime.Set(error, "message", FormatExceptionMessage(message, parameter));
        SetExceptionDetails(error, inner, parameter);
    }

    private static string FormatExceptionMessage(string message, string? parameter)
    {
        if (parameter is not null && !JsRuntime.Equal(parameter, ""))
            message = JsRuntime.Concat2(message, JsRuntime.Concat2(" ", Arg_ParamName_Name(parameter)));
        return message;
    }

    private static void SetExceptionDetails(Error error, object? inner, string? parameter)
    {
        if (inner is not null) Error.SetCause(error, inner);
        if (parameter is not null) JsRuntime.Set(error, "$paramName", parameter);
    }

    [Jazor(Op.Import, "instance string System.ArgumentException::get_ParamName()",
        DifferentialCase = "ExceptionConstructors.ParameterOrder")]
    public static string? GetExceptionParameterName(Error ex)
    {
        EnsureNotNull(ex);
        var parameter = JsRuntime.GetText(ex, "$paramName");
        return JsRuntime.IsNullish(parameter) ? null : parameter;
    }

    [Jazor(Op.Import, RuntimeOp.ExceptionMessage, "instance string System.Exception::get_Message()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static string GetExceptionMessage(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        return ex.Message ?? "";
    }

    [Jazor(Op.Import, "instance System.Exception System.Exception::get_InnerException()",
        DifferentialCase = "Exceptions.InnerExceptionMessage")]
    public static object? GetInnerException(Error ex)
    {
        if (ex is null) throw new NullReferenceException();
        var cause = ex.Cause;
        return JsRuntime.IsNullish(cause) ? null : cause;
    }

    /// <summary>Returns a non-null object reference or throws the CLR null-reference exception.</summary>
    [Jazor(Op.Import, RuntimeOp.NullCheck)]
    public static object? EnsureNotNull(object? value)
    {
        if (value is null)
            throw new NullReferenceException();
        return value;
    }
}
