using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>SharpJs runtime helpers implemented in C# and emitted as an ES module.</summary>
[ESModule("runtime.mjs")]
public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.NewException)]
    public static Error CreateException(string typeName, string? message, object? inner)
    {
        var msg = message;
        if (inner is null && SharpJs.Web.String.Equal(typeName, "System.ArgumentNullException"))
        {
            msg = message is null
                ? "Value cannot be null."
                : SharpJs.Web.String.Concat2("Value cannot be null. (Parameter '", SharpJs.Web.String.Concat2(message, "')"));
        }
        else if (inner is null && SharpJs.Web.String.Equal(typeName, "System.ArgumentOutOfRangeException"))
        {
            msg = message is null
                ? "Specified argument was out of the range of valid values."
                : SharpJs.Web.String.Concat2("Specified argument was out of the range of valid values. (Parameter '", SharpJs.Web.String.Concat2(message, "')"));
        }
        var error = new Error(msg ?? typeName);
        Error.SetType(error, typeName);
        if (inner is not null) Error.SetCause(error, inner);
        var types = new Array<string>();
        types.Push(typeName);
        if (SharpJs.Web.String.Equal(typeName, "System.OverflowException") || SharpJs.Web.String.Equal(typeName, "System.DivideByZeroException")) types.Push("System.ArithmeticException");
        if (SharpJs.Web.String.Equal(typeName, "System.ArgumentNullException") || SharpJs.Web.String.Equal(typeName, "System.ArgumentOutOfRangeException")) types.Push("System.ArgumentException");
        if (!SharpJs.Web.String.Equal(typeName, "System.Exception"))
        {
            if (!SharpJs.Web.String.Equal(typeName, "System.ApplicationException") && !SharpJs.Web.String.Equal(typeName, "System.SystemException")) types.Push("System.SystemException");
            types.Push("System.Exception");
        }
        types.Push("System.Object");
        Error.SetTypes(error, types);
        return error;
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionMessage)]
    public static string GetExceptionMessage(Error ex)
    {
        if (ex is null) throw new NullReferenceException("Object reference not set to an instance of an object.");
        return ex.Message ?? "";
    }

    [RuntimeIntrinsic(RuntimeOp.ExceptionInner)]
    public static object? GetInnerException(Error ex)
    {
        if (ex is null) throw new NullReferenceException("Object reference not set to an instance of an object.");
        return ex.Cause;
    }

    /// <summary>Returns a non-null object reference or throws the CLR null-reference exception.</summary>
    [RuntimeIntrinsic(RuntimeOp.NullCheck)]
    public static object? EnsureNotNull(object? value)
    {
        if (value is null)
            throw new NullReferenceException("Object reference not set to an instance of an object.");
        return value;
    }

    public static void ThrowException(string typeName, string? message, object? inner = null)
        => throw JsRuntime.AsException(CreateException(typeName, message, inner));
}
