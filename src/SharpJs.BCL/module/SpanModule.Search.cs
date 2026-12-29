using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class SpanModule
{
    internal static bool ContainsSpanValue(object? span, object? item, string tag, object? comparer, string? equals)
    {
        var s = RuntimeModule.Deref(span);
        var length = GetSpanLength(s);
        var source = CollectionModule.ManagedElements(JsRuntime.Get(s, "$arr"));
        var start = JsRuntime.GetInt32(s, "$start");
        var text = JsRuntime.GetBoolean(s, "$str");
        for (var i = 0; i < length; i++)
        {
            var value = text ? JsRuntime.CharCodeAt(source, start + i) : JsRuntime.GetIndex(source, start + i);
            if (EqualityComparerT1Module.MatchesElement(value, item, tag, comparer, equals)) return true;
        }
        return false;
    }
}
