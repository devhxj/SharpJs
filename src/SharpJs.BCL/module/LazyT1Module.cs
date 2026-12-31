using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>当前 JS agent 内按需执行工厂，发布第一次求值得到的值或异常。</summary>
/// <remarks>工厂调用本身是同步的。返回 Task 时缓存任务身份，不等待其完成。</remarks>
[Jazor(Op.Allowed, "System.Lazy<T>")]
[Chunk("bcl/LazyT1Module.js")]
internal static class LazyT1Module
{
    [Jazor(Op.Import, "instance void System.Lazy<T>::.ctor(System.Func<T>)", DifferentialCase = "LazyValues.Read")]
    public static object Create(IInvocationCallback? factory)
    {
        if (factory is null) throw new ArgumentNullException("valueFactory");
        var result = JsRuntime.NewObject();
        JsRuntime.Set(result, "factory", factory);
        JsRuntime.SetBoolean(result, "created", false);
        return result;
    }

    [Jazor(Op.Import, "instance bool System.Lazy<T>::get_IsValueCreated()", DifferentialCase = "LazyValues.Read")]
    public static bool IsCreated(object? lazy) => JsRuntime.GetBoolean(RuntimeModule.EnsureNotNull(lazy), "created");

    [Jazor(Op.Import, "instance T System.Lazy<T>::get_Value()", DifferentialCase = "LazyValues.Read")]
    public static object? Value(object? lazy)
    {
        if (IsCreated(lazy)) return JsRuntime.Get(lazy, "value");
        if (JsRuntime.Get(lazy, "error") is { } error) throw JsRuntime.AsException(error);
        var factory = JsRuntime.Get(lazy, "factory");
        if (JsRuntime.IsNullish(factory))
            throw new InvalidOperationException("ValueFactory attempted to access the Value property of this instance.");
        // 调用前释放工厂，递归读取会在上面失败。工厂仍可捕获递归异常并返回一个值。
        JsRuntime.Set(lazy, "factory", null);
        try
        {
            var value = JsRuntime.Apply0(factory, null);
            JsRuntime.Set(lazy, "value", value);
            JsRuntime.SetBoolean(lazy, "created", true);
            return value;
        }
        catch (Exception failure)
        {
            JsRuntime.Set(lazy, "error", failure);
            throw;
        }
    }
}
