using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>自举模块只替代 CoreLib 资源查找。异常构造、参数顺序与抛出保留原方法体。</summary>
[SharpJs.Web.ESModule("clr/ThrowHelperModule.js")]
internal static class ThrowHelperModule
{
    private static SharpJs.Web.Array<string>? _resources;

    /// <summary>由资源同步脚本核实枚举次序和消息。CoreLib 对未知编号返回空串。</summary>
    [Jazor(Op.Import, "string System.ThrowHelper::GetResourceString(System.ExceptionResource)",
        DifferentialCase = "language:collections/ComparerIdentity.cs")]
    public static string GetResourceString(int resource) =>
        JsRuntime.GetStringAt(_resources ??= JsRuntime.SplitTags(FrameworkResources.ExceptionResources), resource) ?? "";
}
