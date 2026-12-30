using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DynamicModule
{
    private static int Storage(DynamicCandidate candidate, int i) =>
        candidate.Storage![i] & ~(int)DynamicStorage.Inferred;

    // Sources 只包含元数据已证明的数值、引用、装箱及可空转换。声明为 Base 的参数即使持有 Derived，
    // 也不能通过运行时类型测试把静态调用变成更窄的重载。
    private static bool Accepts(DynamicCandidate candidate, int i, string source)
    {
        var target = candidate.Parameters![i];
        if (JsRuntime.Equal(target, source) || JsRuntime.Equal(target, "System.Object")) return true;
        var sources = candidate.Sources;
        return sources != null && sources[i] != null && JsRuntime.ArrayIncludes(sources[i], source);
    }

    private static bool Matches(DynamicCandidate candidate, object? args, Array<string?>? declared)
    {
        var parameters = candidate.Parameters;
        if (parameters == null) return JsRuntime.Length(args) == 0;
        if (parameters.Length != JsRuntime.Length(args)) return false;
        for (int i = 0; i < parameters.Length; i++)
        {
            var value = JsRuntime.GetIndex(args, i);
            var type = declared == null ? null : declared[i];
            var untypedNull = JsRuntime.IsNullish(value) && JsRuntime.IsNullish(type);
            if ((candidate.Storage![i] & (int)DynamicStorage.Inferred) != 0)
            {
                // 编译器已核对这组实参到闭合签名的转换。按推断时的实参身份匹配，
                // 例如 (int, long) 选择 (long, long)，而 (null, null) 不能借用其他调用的 T。
                var observed = untypedNull ? null : ArgumentType(value, type);
                if (!JsRuntime.StrictEquals(observed, candidate.Inference![i])) return false;
                continue;
            }
            if (untypedNull)
            {
                if (Storage(candidate, i) == (int)DynamicStorage.Value) return false;
                continue;
            }
            var source = ArgumentType(value, type);
            if (Accepts(candidate, i, source)) continue;
            if (JsRuntime.IsNotNullish(type) || Storage(candidate, i) != (int)DynamicStorage.Reference ||
                RuntimeModule.IsInstance(value, parameters[i]) == null) return false;
        }
        return true;
    }

    // 比较目标类型的隐式转换方向。T 可提升到 T?，反向不可行。整数目标均可行且无相互转换时，
    // 与 C# 的 better conversion target 一致，较窄或同宽的有符号目标优先。
    private static bool Converts(DynamicCandidate from, DynamicCandidate to, int i) =>
        !(Storage(from, i) == (int)DynamicStorage.Nullable && Storage(to, i) == (int)DynamicStorage.Value) &&
        Accepts(to, i, from.Parameters![i]);

    private static bool SignedPreference(string left, string right)
    {
        var width = NumericModule.IntegerWidth(left);
        return width != 0 && width <= NumericModule.IntegerWidth(right) &&
            !NumericModule.IsUnsignedInteger(left) && NumericModule.IsUnsignedInteger(right);
    }

    private static bool Better(DynamicCandidate left, DynamicCandidate right)
    {
        var parameters = left.Parameters;
        var wins = false;
        var equivalent = true;
        if (parameters != null)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                var a = parameters[i];
                var b = right.Parameters![i];
                if (JsRuntime.Equal(a, b) && Storage(left, i) == Storage(right, i)) continue;
                equivalent = false;
                bool forward = Converts(left, right, i);
                bool backward = Converts(right, left, i);
                if (forward != backward)
                {
                    if (backward) return false;
                    wins = true;
                }
                else if (SignedPreference(b, a)) return false;
                else if (SignedPreference(a, b)) wins = true;
            }
        }
        if (!equivalent) return wins;
        if (left.Kind != right.Kind) return left.Kind == (int)DynamicMemberKind.Method;
        bool expanded = JsRuntime.IsNotNullish(left.RestFactory);
        if (expanded != JsRuntime.IsNotNullish(right.RestFactory)) return !expanded;
        if (expanded && left.RestCount != right.RestCount) return left.RestCount < right.RestCount;
        return !left.Omitted && right.Omitted;
    }

    /// <summary>必须有一个成员逐参数优于所有其他适用成员。各胜一个参数时是歧义，不能靠总分或枚举顺序打破。</summary>
    private static DynamicCandidate SelectOverload(Array<DynamicCandidate> applicable, string name)
    {
        var best = applicable[0];
        for (int i = 1; i < applicable.Length; i++)
            if (Better(applicable[i], best)) best = applicable[i];
        for (int i = 0; i < applicable.Length; i++)
            if (best != applicable[i] && !Better(best, applicable[i]))
                throw BinderError(JsRuntime.Concat2("Ambiguous dynamic member ", name));
        return best;
    }

    /// <summary>只对选中成员转换一次。先按来源恢复无符号值，再构造目标载体，同宽传参保留原位模式。</summary>
    private static object? Argument(object? value, string? declared, string parameter, int storage)
    {
        if (JsRuntime.IsNullish(value)) return null;
        if ((storage & ~(int)DynamicStorage.Inferred) == (int)DynamicStorage.Reference)
        {
            if (MetadataModule.HasIdentity(value) || RuntimeModule.IsString(value)) return value;
            return RuntimeModule.Box(ArgumentType(value, declared), value, true);
        }
        var item = RuntimeModule.Payload(value);
        if (JsRuntime.Equal(parameter, "System.Boolean")) return JsRuntime.LiftBool(JsRuntime.Truthy(item));
        var source = ArgumentType(value, declared);
        if (JsRuntime.Equal(parameter, source)) return RuntimeModule.Clone(item);
        return IsNumber(source) && IsNumber(parameter) ? ConvertNumber(item, source, parameter, false) : RuntimeModule.Clone(item);
    }
}
