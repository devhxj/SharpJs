using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>为框架内部资源访问器提供构建时选定的中性文本。</summary>
/// <remarks>多个框架程序集定义了 System.SR。逐项限定声明方，避免把同名键映射到不同资源。</remarks>
[SharpJs.Web.ESModule("clr/SRModule.js")]
internal static class SRModule
{
    /// <summary>保留调用方的溢出检查、异常构造和 throw，仅替换依赖 CLR 资源管理器的读取。</summary>
    [Jazor(Op.Import, "string System.SR::get_Overflow_NegateTwosCompNum()",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "MathOps.AbsMessage")]
    public static string NegationOverflow() => FrameworkResources.Overflow_NegateTwosCompNum;
}
