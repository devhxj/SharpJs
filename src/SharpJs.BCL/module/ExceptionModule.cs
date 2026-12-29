using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

[SharpJs.Web.ESModule("bcl/ExceptionModule.js")]
internal static partial class ExceptionModule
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
