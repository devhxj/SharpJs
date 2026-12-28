using SharpJs.Bindings;

namespace SharpJs.Bindings.Core;

[SharpJs.Web.ESModule("clr/ExceptionModule.js")]
internal static class ExceptionModule
{
    // Adapted from Jazor.CLR/module/ExceptionModule.cs. See docs/Jazor-LICENSE.txt.
    [Jazor(Op.Import, "instance System.Exception System.Exception::GetBaseException()",
        DifferentialCase = "Exceptions.BaseExceptionIdentity")]
    public static Exception _28405309253586ce(Exception instance)
    {
        while (instance.InnerException is { } inner)
            instance = inner;
        return instance;
    }
}
