using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>
/// Minimal JS host primitives used by the self-hosted runtime module. These are boundary operations
/// (property access, calls, allocation, and typed conversions), not runtime helper implementations.
/// </summary>
internal static partial class JsRuntime
{
    [ESInline("undefined")]
    public static extern object? Undefined();

    // 单次求值，保持和托管引用分支相同的空值语义，包括 document.all。
    [ESInline("(__arg1 ?? null) === null")]
    public static extern bool IsNullish(object? value);

    [ESInline("(__arg1 ?? null) !== null")]
    public static extern bool IsNotNullish(object? value);

    [ESInline("!!__arg1")]
    public static extern bool Truthy(object? value);

    [ESInline("typeof __arg1")]
    public static extern string TypeOf(object? value);

    [ESInline("(__arg1 === __arg2)")]
    public static extern bool StrictEquals(object? left, object? right);

    [ESInline("(__arg1)[__arg2]")]
    public static extern object? Get(object? target, string key);

    [ESInline("(__arg1)[(__arg2) | 0]")]
    public static extern object? GetIndex(object? target, int index);

    [ESInline("((__arg1)[__arg2] = __arg3)")]
    public static extern object? Set(object? target, string key, object? value);

    [ESInline("((__arg1)[__arg2] = ((__arg3) | 0))")]
    public static extern object? SetInt32(object? target, string key, int value);

    [ESInline("(__arg1[__arg2] = !!__arg3)")]
    public static extern void SetBoolean(object? target, string key, bool value);

    [ESInline("(__arg1[__arg2] = __arg3)")]
    public static extern void SetIndexInt32(object? target, int index, int value);

    [ESInline("__arg1.bind(null, __arg2, __arg3, __arg4)")]
    public static extern object BindElement(object callback, object? array, int index, bool flag);

    [ESInline("__arg1.bind(null, __arg2)")]
    public static extern object BindReceiver(object callback, object? receiver);

    [ESInline("__arg1.bind(null)")]
    public static extern object BindFunction(object callback);

    [ESInline("((__arg1)[(__arg2) | 0] = __arg3)")]
    public static extern object? SetIndex(object? target, int index, object? value);

    [ESInline("(__arg1).length")]
    public static extern int Length(object? value);

    [ESInline("(__arg1)(__arg2)")]
    public static extern object? Invoke1(object? fn, object? arg);

    [ESInline("(__arg1)(__arg2, __arg3)")]
    internal static extern object? Invoke2(object? fn, object? left, object? right);

    // 方法可能来自有副作用的 getter。保留一次读取的函数以及它原有的 this。
    [ESInline("Reflect.apply(__arg1, __arg2, [])")]
    internal static extern object? Apply0(object? method, object? receiver);

    [ESInline("Reflect.apply(__arg1, __arg2, [__arg3, __arg4])")]
    internal static extern object? Apply2(object? method, object? receiver, object? left, object? right);

    [ESInline("(__arg1)[__arg2]()")]
    public static extern object? InvokeMethod0(object? target, string name);

    [ESInline("(__arg1)[__arg2](__arg3)")]
    public static extern object? InvokeMethod1(object? target, string name, object? argument);

    [ESInline("(__arg1)[__arg2](__arg3, __arg4)")]
    public static extern object? InvokeMethod2(object? target, string name, object? left, object? right);

    [ESInline("({})")]
    public static extern object NewObject();

    [ESInline("[]")]
    public static extern object? NewArray();

    [ESInline("new __arg1((__arg2) | 0)")]
    public static extern object? Construct(object? ctor, int length);

    // Object(value) 让原始的 number、bigint 等也能用它们的构造器判断。只在判断时包装，数组保留原值。
    [ESInline("typeof __arg2 === 'function' && __arg2.prototype && __arg2 !== Object ? Object(__arg1) instanceof __arg2 : typeof __arg1 === 'object' || typeof __arg1 === 'function'")]
    internal static extern bool MatchesHostElement(object value, object ctor);

    [ESInline("new Array((__arg1) | 0).fill(__arg2)")]
    public static extern object? ArrayFilled(int length, object? value);

    [ESInline("new Array((__arg1) | 0).fill(false)")]
    public static extern object BooleanArray(int length);

    [ESInline("Array.from({ length: (__arg1) | 0 }, __arg2)")]
    public static extern Array<object?> ArrayFromFactory(int length, object? factory);

    [ESInline("(__arg1).slice((__arg2) | 0, (__arg3) | 0)")]
    public static extern object? ArraySlice(object? value, int start, int end);

    [ESInline("(__arg1).includes(__arg2)")]
    public static extern bool ArrayIncludes(object? value, object? item);

    [ESInline("(__arg1).concat(__arg2)")]
    public static extern Array<object?> ArrayConcat(object? left, object? right);

    [ESInline("(__arg1)[__arg2]")]
    public static extern Array<object?> GetArray(object? target, string key);

    [ESInline("__arg1[__arg2]")]
    internal static extern Array<string>? GetStrings(object? target, string key);

    [ESInline("(__arg1)[__arg2]")]
    public static extern BigInt GetBigInt(object? target, string key);

    [ESInline("(__arg1)[__arg2]")]
    public static extern int GetInt32(object? target, string key);

    [ESInline("(__arg1)[__arg2]")]
    public static extern bool GetBoolean(object? target, string key);

    [ESInline("(__arg1)[__arg2]")]
    public static extern string GetText(object? target, string key);

    [ESInline("__arg1")]
    public static extern System.Exception AsException(object? value);

    [ESInline("(__arg1).charCodeAt((__arg2) | 0)")]
    public static extern int CharCodeAt(object? text, int index);

    [ESInline("String.fromCharCode((__arg1) & 65535)")]
    public static extern string FromCharCode(int value);

    [ESInline("(__arg1).slice((__arg2) | 0, ((__arg2) | 0) + ((__arg3) | 0))")]
    public static extern string SliceText(object? text, int start, int length);

    [ESInline("(__arg1).repeat((__arg2) | 0)")]
    public static extern string RepeatText(object? text, int count);

    [ESInline("(__arg1)(__arg2)")]
    internal static extern object AllocateVector(object factory, int length);

    [ESInline("Number(__arg1)")]
    public static extern double ToNumber(object? value);

    [ESInline("(__arg1) < (__arg2)")]
    public static extern bool PrimitiveLess(object? left, object? right);

    [ESInline("BigInt(__arg1)")]
    public static extern BigInt ToBigInt(object? value);

    [ESInline("Number.isFinite(__arg1)")]
    public static extern bool IsFinite(double value);

    [ESInline("Number.isFinite(__arg1)")]
    public static extern bool IsFiniteObject(object? value);

    [ESInline("Number.isInteger(__arg1)")]
    public static extern bool IsInteger(double value);

    [ESInline("Math.trunc(__arg1)")]
    public static extern double Trunc(double value);

    [ESInline("(__arg1) | 0")]
    public static extern int ToInt32(double value);

    [ESInline("(__arg1) >>> 0")]
    public static extern uint ToUInt32(int value);

    [ESInline("(__arg1) >>> 0")]
    public static extern uint ToUInt32(double value);

    [ESInline("Array.prototype.slice.call(arguments, 1)")]
    public static extern Array<object?> ArgumentsAfterFirst();

    [ESInline("new Promise(__arg1)")]
    public static extern object PromiseNew(object executor);

    [ESInline("Promise.resolve(__arg1)")]
    public static extern object? PromiseResolve(object? value);

    [ESInline("(__arg1).then(__arg2, __arg3)")]
    public static extern object? PromiseThen(object? promise, object fulfilled, object rejected);

    [ESInline("queueMicrotask(__arg1)")]
    public static extern void QueueMicrotask(object action);

    [ESInline("setTimeout(__arg1, (__arg2) | 0)")]
    public static extern void SetTimeout(object action, int milliseconds);

    [ESInline("Math.trunc(__arg1 / __arg2) | 0")]
    public static extern int I32DivRaw(int left, int right);

    [ESInline("(__arg1 % __arg2) | 0")]
    public static extern int I32RemRaw(int left, int right);

    [ESInline("Math.trunc((__arg1 >>> 0) / (__arg2 >>> 0)) | 0")]
    public static extern int U32DivRaw(uint left, uint right);

    [ESInline("((__arg1 >>> 0) % (__arg2 >>> 0)) | 0")]
    public static extern int U32RemRaw(uint left, uint right);
}
