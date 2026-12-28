using SharpJs.Bindings;
using SharpJs.Runtime;
using Text = SharpJs.Web.String;

namespace SharpJs.Bindings.Core;

/// <summary>System.Guid 绑定：使用规范化的小写 36 字符 UUID 文本表示。</summary>
[Jazor(Op.Allowed, "System.Guid")]
[SharpJs.Web.ESModule("clr/GuidModule.js")]
internal static class GuidModule
{
    private const string ZeroGuid = "00000000-0000-0000-0000-000000000000";

    [Jazor(Op.Import, "ldsfld System.Guid System.Guid::Empty",
        DefaultValueFor = "System.Guid",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    [Jazor(Op.Import, "ldsflda System.Guid System.Guid::Empty",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    public static string Empty() => ZeroGuid;

    [Jazor(Op.Import, "System.Guid System.Guid::NewGuid()",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    public static string NewGuid() => JsRuntime.RandomUuid();

    [Jazor(Op.Import, "instance void System.Guid::.ctor(string)",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    [Jazor(Op.Import, "System.Guid System.Guid::Parse(string)",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    public static string Parse(string input)
    {
        if (input == null) throw new ArgumentNullException("input");
        var text = RuntimeModule.BclTrim(input);
        if (!JsRuntime.IsGuid(text)) RuntimeModule.ThrowFormat("Unrecognized Guid format.");
        return JsRuntime.Lowercase(text);
    }

    [Jazor(Op.Import, "instance string System.Guid::ToString()",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    public static string ToText(object? receiver)
    {
        var value = RuntimeModule.Deref(receiver);
        return JsRuntime.IsNullish(value) ? ZeroGuid : JsRuntime.ObjectText(value);
    }

    [Jazor(Op.Import, "bool System.Guid::op_Equality(System.Guid, System.Guid)",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    [Jazor(Op.Import, "instance bool System.Guid::Equals(System.Guid)",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    [Jazor(Op.Import, "instance bool System.Guid::Equals(object)",
        DifferentialCase = "language:bcl/GuidProbe.cs")]
    public static bool GuidEquals(object? left, object? right)
    {
        var l = RuntimeModule.Deref(left);
        var r = RuntimeModule.Deref(right);
        return Text.Equal(
            JsRuntime.IsNullish(l) ? ZeroGuid : JsRuntime.ObjectText(l),
            JsRuntime.IsNullish(r) ? ZeroGuid : JsRuntime.ObjectText(r));
    }
}
