using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class CollectionModule
{
    private static int DefaultCompare(object? left, object? right)
    {
        if (JsRuntime.IsNullish(left)) return JsRuntime.IsNullish(right) ? 0 : -1;
        if (JsRuntime.IsNullish(right)) return 1;
        if (JsRuntime.StrictEquals(left, right)) return 0;
        var lt = JsRuntime.TypeOf(left);
        var rt = JsRuntime.TypeOf(right);
        if (!JsRuntime.StrictEquals(lt, rt)) throw new NotSupportedException("Collection values are not comparable.");
        if (JsRuntime.StrictEquals(lt, "number"))
        {
            if (!JsRuntime.IsSelfEqual(left)) return JsRuntime.IsSelfEqual(right) ? -1 : 0;
            if (!JsRuntime.IsSelfEqual(right)) return 1;
        }
        if (JsRuntime.StrictEquals(lt, "number") || JsRuntime.StrictEquals(lt, "bigint") ||
            JsRuntime.StrictEquals(lt, "string") || JsRuntime.StrictEquals(lt, "boolean"))
        {
            if (JsRuntime.PrimitiveLess(left, right)) return -1;
            if (JsRuntime.PrimitiveLess(right, left)) return 1;
            return 0;
        }
        throw new NotSupportedException("Collection values require an explicit comparer.");
    }

    internal static int Compare(object? comparer, object? left, object? right)
    {
        if (JsRuntime.IsNullish(comparer)) return DefaultCompare(left, right);
        if (IsFunction(comparer)) return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.Invoke2(comparer,
            RuntimeModule.ValueArgument(left), RuntimeModule.ValueArgument(right))));
        var compareMethod = JsRuntime.Get(comparer, "Compare");
        if (JsRuntime.IsNotNullish(compareMethod))
            return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.Apply2(compareMethod, comparer, left, right)));
        var norm = JsRuntime.Get(comparer, JsRuntime.KeyNormalizer);
        if (JsRuntime.IsNotNullish(norm))
            return DefaultCompare(JsRuntime.Invoke1(norm, left), JsRuntime.Invoke1(norm, right));
        throw new NotSupportedException("Unsupported comparer for collection sort.");
    }

    internal static void SortCollection(object? collection, object? comparer)
    {
        var c = RuntimeModule.Deref(collection);
        if (JsRuntime.IsNullish(c)) throw new NullReferenceException();
        var count = JsRuntime.Length(c);
        for (var i = 1; i < count; i++)
        {
            var value = JsRuntime.GetIndex(c, i);
            var j = i - 1;
            while (j >= 0 && Compare(comparer, JsRuntime.GetIndex(c, j), value) > 0)
            {
                JsRuntime.SetIndex(c, j + 1, JsRuntime.GetIndex(c, j));
                j--;
            }
            JsRuntime.SetIndex(c, j + 1, value);
        }
        // List.Sort 成功后即使元素顺序未变也会使枚举器失效。Array.Sort 不维护列表版本。
        MarkChanged(c);
    }
}
