using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Range 用一个 BigInt 的高低两个 32 位字保存起止 Index，避免跨过 Number 的精确整数范围。</summary>
/// <remarks>
/// C# 的 <c>default(Range)</c> 与 <c>new Range()</c> 都编译为 <c>initobj System.Range</c>：值类型的隐式无参构造没有
/// MethodDef。这里用它的规范签名声明一条普通成员映射，并登记为该类型的默认值工厂，验证层据此把
/// <c>initobj</c> 与隐式 <c>.ctor()</c> 路由到这里。<c>default(Range)</c> 是 0..0，不等于 <c>Range.All</c>。
/// </remarks>
[Jazor(Op.Allowed, "System.Range")]
[SharpJs.Web.Chunk("bcl/RangeModule.js")]
internal static class RangeModule
{
    internal static object? RangeWindow(object? source, object? range, bool text)
    {
        var first = Start(range);
        var last = End(range);
        if (JsRuntime.IsNullish(source))
        {
            if (!SpanModule.IsStartIndex(first) || !SpanModule.IsStartIndex(last)) throw new ArgumentNullException(text ? "text" : "array");
            return SpanModule.CreateEmptySpan();
        }
        int size = JsRuntime.Length(source);
        int start = IndexModule.GetOffset(first, size);
        int end = IndexModule.GetOffset(last, size);
        if (start < 0 || end < start || end > size) throw new ArgumentOutOfRangeException("length");
        return SpanModule.MakeSpan(source, start, end - start, text);
    }

    [Jazor(Op.Import, "instance void System.Range::.ctor()",
        DefaultValueFor = "System.Range",
        DifferentialCase = "Ranges.RangeDefault")]
    public static object? Default() => Create(IndexModule.Start(), IndexModule.Start());

    [Jazor(Op.Import, RuntimeOp.RangeAll, "System.Range System.Range::get_All()",
        DifferentialCase = "Ranges.IndexAndRangeProps")]
    public static object? All() => Create(IndexModule.Start(), IndexModule.End());

    [Jazor(Op.Import, RuntimeOp.RangeCreate, "instance void System.Range::.ctor(System.Index, System.Index)",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? Create(object? start, object? end)
    {
        var first = BigInt.From(IndexModule.Encoded(start));
        var last = BigInt.From(IndexModule.Encoded(end));
        return (first << BigInt.From(32)) | BigInt.AsUintN(32, last);
    }

    [Jazor(Op.Import, RuntimeOp.RangeStart, "instance System.Index System.Range::get_Start()",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? Start(object? range)
    {
        var bits = JsRuntime.ToBigInt(RuntimeModule.Deref(range));
        return JsRuntime.ToI32Object(JsRuntime.IntegerValue(bits >> BigInt.From(32)));
    }

    [Jazor(Op.Import, RuntimeOp.RangeEnd, "instance System.Index System.Range::get_End()",
        DifferentialCase = "Ranges.RangeWithVars")]
    public static object? End(object? range)
    {
        var bits = JsRuntime.ToBigInt(RuntimeModule.Deref(range));
        return JsRuntime.ToI32Object(JsRuntime.IntegerValue(BigInt.AsIntN(32, bits)));
    }

    private const string ValueCase = "language:bcl/IndexRangeValues.cs";

    [Jazor(Op.Import, "instance int32 System.Range::GetHashCode()", DifferentialCase = ValueCase)]
    public static int GetHash(object? range) => HashCodeModule.WideHash(range);

    [Jazor(Op.Import, "instance bool System.Range::Equals(System.Range)", DifferentialCase = ValueCase)]
    public static bool Equal(object? left, object? right) => RuntimeModule.ScalarEquals(left, right);

    [Jazor(Op.Import, "instance bool System.Range::Equals(object)", DifferentialCase = ValueCase)]
    public static bool EqualObject(object? left, object? right) => RuntimeModule.ScalarEqualsObject(left, right, "System.Range");

    [Jazor(Op.Import, "instance string System.Range::ToString()", DifferentialCase = ValueCase)]
    public static string Format(object? range)
    {
        var value = RuntimeModule.Deref(range);
        return JsRuntime.Concat2(IndexModule.Format(Start(value)), JsRuntime.Concat2("..", IndexModule.Format(End(value))));
    }
}
