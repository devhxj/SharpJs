using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

[Jazor(Op.Allowed, "System.Runtime.ExceptionServices.ExceptionDispatchInfo")]
internal static partial class ExceptionModule
{
    [Jazor(Op.Import, "System.Runtime.ExceptionServices.ExceptionDispatchInfo System.Runtime.ExceptionServices.ExceptionDispatchInfo::Capture(System.Exception)", DifferentialCase = "Exceptions.DispatchIdentity")]
    public static object ExceptionCapture(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
        var dispatch = JsRuntime.NewObject();
        JsRuntime.Set(dispatch, "$source", source);
        return dispatch;
    }

    [Jazor(Op.Import, "instance void System.Runtime.ExceptionServices.ExceptionDispatchInfo::Throw()", DifferentialCase = "Exceptions.DispatchIdentity")]
    public static void ExceptionDispatchThrow(object? dispatch) =>
        throw JsRuntime.AsException(JsRuntime.Get(RuntimeModule.EnsureNotNull(dispatch), "$source"));
}
