using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ExceptionModule
{
    // 这些构造器的实参是附加数据。Message 在读取时才格式化，尤其是未匹配值的
    // ToString() 可以观察到抛出异常之后的修改，甚至再次抛出异常。
    [Jazor(Op.Import, "instance void System.ObjectDisposedException::.ctor(string)",
        DifferentialCase = "ExceptionValues.Disposed")]
    public static Error Disposed(string? name) => Disposed(name, null);

    [Jazor(Op.Import, "instance void System.ObjectDisposedException::.ctor(string, string)",
        DifferentialCase = "FrameworkMessages.Read")]
    public static Error Disposed(string? name, string? message)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.ObjectDisposedException");
        types.Push("System.InvalidOperationException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = CreateException(types, message ?? "Cannot access a disposed object.", null, null);
        JsRuntime.Set(error, "objectName", name ?? "");
        return error;
    }

    [Jazor(Op.Import, "instance string System.ObjectDisposedException::get_ObjectName()",
        DifferentialCase = "ExceptionValues.Disposed")]
    public static string ObjectName(Error error) => JsRuntime.ObjectText(JsRuntime.Get(error, "objectName"));

    [Jazor(Op.Import, "instance void System.ArgumentOutOfRangeException::.ctor(string, object, string)",
        DifferentialCase = "FrameworkMessages.Read")]
    public static object OutOfRange(string? name, object? value, string? message)
    {
        var error = new ArgumentOutOfRangeException(name, message);
        JsRuntime.Set(error, "actualValue", value);
        return error;
    }

    [Jazor(Op.Import, "instance object System.ArgumentOutOfRangeException::get_ActualValue()",
        DifferentialCase = "FrameworkMessages.Read")]
    public static object? ActualValue(object? error) => JsRuntime.Get(RuntimeModule.EnsureNotNull(error), "actualValue") ?? null;

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.SwitchExpressionException::.ctor(object)",
        DifferentialCase = "ExceptionValues.Unmatched")]
    public static Error SwitchExpression(object? value)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.Runtime.CompilerServices.SwitchExpressionException");
        types.Push("System.InvalidOperationException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        var error = CreateException(types, "Non-exhaustive switch expression failed to match its input.", null, null);
        JsRuntime.Set(error, "unmatchedValue", value);
        return error;
    }

    [Jazor(Op.Import, "instance object System.Runtime.CompilerServices.SwitchExpressionException::get_UnmatchedValue()",
        DifferentialCase = "ExceptionValues.Unmatched")]
    public static object? UnmatchedValue(Error error) => JsRuntime.Get(error, "unmatchedValue");
}
