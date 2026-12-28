// Adapted from Jazor ECMAScript/internal/UnionTypes.cs by scripts/csharp/sync-ecmascript.cs.
namespace SharpJs.Web;

/// <summary>
/// Strongly typed union representation of an ECMAScript property key.
/// ECMAScript PropertyKey 的强类型联合表示。
/// </summary>
/// <remarks>
/// <c>PropertyKey</c> permits <see cref="string"/>, <see cref="Number"/>, and <see cref="Symbol"/> authoring branches and erases to the corresponding JavaScript value.
/// The <c>AsX</c> properties retain exact branch projections and must not be treated as a reflectable CLR union object.
/// <c>PropertyKey</c> 允许 <see cref="string"/>、<see cref="Number"/> 和 <see cref="Symbol"/> 三种 authoring 分支，并在编译后擦除为对应 JavaScript 值；
/// <c>AsX</c> 属性保持精确分支投影，不应将其视为可反射的 CLR union 对象。
/// </remarks>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct PropertyKeyRef : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern PropertyKeyRef(string value);
    [ESInline("__arg1")] public static extern implicit operator PropertyKeyRef(string value);
    [ESInline("__arg1")] public extern PropertyKeyRef(Number value);
    [ESInline("__arg1")] public static extern implicit operator PropertyKeyRef(Number value);
    [ESInline("__arg1")] public extern PropertyKeyRef(Symbol value);
    [ESInline("__arg1")] public static extern implicit operator PropertyKeyRef(Symbol value);
    /// <summary>Gets the string branch, or <see langword="null"/> for another branch. 获取 string 分支；其他分支时为 <see langword="null"/>。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === 'string' ? __arg1 : null")] get; }

    /// <summary>Gets the number branch, or <see langword="null"/> for another branch. 获取 Number 分支；其他分支时为 <see langword="null"/>。</summary>
    public extern Number? AsNumber { [ESInline("typeof __arg1 === 'number' ? __arg1 : null")] get; }

    /// <summary>Gets the Symbol branch, or <see langword="null"/> for another branch. 获取 Symbol 分支；其他分支时为 <see langword="null"/>。</summary>
    public extern Symbol? AsSymbol { [ESInline("typeof __arg1 === 'symbol' ? __arg1 : null")] get; }
    #region Generated union numeric conversions
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(byte value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(decimal value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(double value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(float value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(int value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(sbyte value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(short value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(uint value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator PropertyKeyRef(ushort value) => (PropertyKeyRef)(SharpJs.Web.Number)value;
    #endregion
}

/// <summary>JavaScript Date constructor primitive input union. JavaScript Date 构造器原始值输入联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct DatePrimitive : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern DatePrimitive(string value);
    [ESInline("__arg1")] public static extern implicit operator DatePrimitive(string value);
    [ESInline("__arg1")] public extern DatePrimitive(Number value);
    [ESInline("__arg1")] public static extern implicit operator DatePrimitive(Number value);
    /// <summary>Gets the date-string branch. 获取日期字符串分支。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === 'string' ? __arg1 : null")] get; }

    /// <summary>Gets the millisecond timestamp branch. 获取毫秒时间戳分支。</summary>
    public extern Number? AsNumber { [ESInline("typeof __arg1 === 'number' ? __arg1 : null")] get; }
    #region Generated union numeric conversions
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(byte value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(decimal value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(double value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(float value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(int value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(sbyte value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(short value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(uint value) => (DatePrimitive)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator DatePrimitive(ushort value) => (DatePrimitive)(SharpJs.Web.Number)value;
    #endregion
}

/// <summary>Result value union returned by <c>Atomics.waitAsync</c>. <c>Atomics.waitAsync</c> 返回的结果值联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct AtomicsWaitAsyncValue : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern AtomicsWaitAsyncValue(string value);
    [ESInline("__arg1")] public static extern implicit operator AtomicsWaitAsyncValue(string value);
    [ESInline("__arg1")] public extern AtomicsWaitAsyncValue(Promise<string> value);
    [ESInline("__arg1")] public static extern implicit operator AtomicsWaitAsyncValue(Promise<string> value);
    /// <summary>Gets the synchronous status branch. 获取同步状态分支。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === 'string' ? __arg1 : null")] get; }

    /// <summary>Gets the asynchronous status Promise branch. 获取异步状态 Promise 分支。</summary>
    public extern Promise<string>? AsPromise { [ESInline("__arg1 instanceof Promise ? __arg1 : null")] get; }
}

/// <summary>JavaScript <c>Intl.NumberFormat.useGrouping</c> input union. JavaScript <c>Intl.NumberFormat.useGrouping</c> 输入联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlUseGrouping : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlUseGrouping(bool value);
    [ESInline("__arg1")] public static extern implicit operator IntlUseGrouping(bool value);
    [ESInline("__arg1")] public extern IntlUseGrouping(Intl.NumberFormatUseGrouping value);
    [ESInline("__arg1")] public static extern implicit operator IntlUseGrouping(Intl.NumberFormatUseGrouping value);
    /// <summary>Gets the Boolean branch. 获取布尔值分支。</summary>
    public extern bool? AsBool { [ESInline("typeof __arg1 === 'boolean' ? __arg1 : null")] get; }

    /// <summary>Gets the string-mode enum branch. 获取字符串模式枚举分支。</summary>
    public extern Intl.NumberFormatUseGrouping? AsMode { [ESInline("[\"auto\", \"always\", \"min2\"].includes(__arg1) ? __arg1 : null")] get; }
}

/// <summary>Mathematical-value union accepted by ECMA-402 number APIs. ECMA-402 数值 API 接受的数学值联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlNumberInput : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlNumberInput(Number value);
    [ESInline("__arg1")] public static extern implicit operator IntlNumberInput(Number value);
    [ESInline("__arg1")] public extern IntlNumberInput(BigInt value);
    [ESInline("__arg1")] public static extern implicit operator IntlNumberInput(BigInt value);
    [ESInline("__arg1")] public extern IntlNumberInput(string value);
    [ESInline("__arg1")] public static extern implicit operator IntlNumberInput(string value);
    /// <summary>Gets the JavaScript number branch. 获取 JavaScript Number 分支。</summary>
    public extern Number? AsNumber { [ESInline("typeof __arg1 === 'number' ? __arg1 : null")] get; }

    /// <summary>Gets the JavaScript bigint branch. 获取 JavaScript BigInt 分支。</summary>
    public extern BigInt? AsBigInt { [ESInline("typeof __arg1 === 'bigint' ? __arg1 : null")] get; }

    /// <summary>Gets the decimal-string branch. 获取十进制字符串分支。</summary>
    public extern string? AsString { [ESInline("typeof __arg1 === 'string' ? __arg1 : null")] get; }
    #region Generated union numeric conversions
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(byte value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(decimal value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(double value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(float value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(int value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(sbyte value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(short value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(uint value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlNumberInput(ushort value) => (IntlNumberInput)(SharpJs.Web.Number)value;
    #endregion
}

/// <summary>Date-or-timestamp union accepted by ECMA-402 date/time APIs. ECMA-402 日期时间 API 接受的 Date 或时间戳联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlDateTimeInput : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlDateTimeInput(Date value);
    [ESInline("__arg1")] public static extern implicit operator IntlDateTimeInput(Date value);
    [ESInline("__arg1")] public extern IntlDateTimeInput(Number value);
    [ESInline("__arg1")] public static extern implicit operator IntlDateTimeInput(Number value);
    /// <summary>Gets the Date object branch. 获取 Date 对象分支。</summary>
    public extern Date? AsDate { [ESInline("__arg1 instanceof Date ? __arg1 : null")] get; }

    /// <summary>Gets the millisecond timestamp branch. 获取毫秒时间戳分支。</summary>
    public extern Number? AsNumber { [ESInline("typeof __arg1 === 'number' ? __arg1 : null")] get; }
    #region Generated union numeric conversions
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(byte value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(decimal value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(double value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(float value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(int value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(sbyte value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(short value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(uint value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    /// <summary>Accepts a numeric value through the declared Number branch; avoids two chained C# user conversions. 经现有 Number 分支接受数值。</summary>
    public static implicit operator IntlDateTimeInput(ushort value) => (IntlDateTimeInput)(SharpJs.Web.Number)value;
    #endregion
}

/// <summary>Month-style union for ECMA-402 date/time formatting. ECMA-402 日期时间格式化的月份样式联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlMonthStyle : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlMonthStyle(Intl.NumericTwoDigit value);
    [ESInline("__arg1")] public static extern implicit operator IntlMonthStyle(Intl.NumericTwoDigit value);
    [ESInline("__arg1")] public extern IntlMonthStyle(Intl.LongShortNarrow value);
    [ESInline("__arg1")] public static extern implicit operator IntlMonthStyle(Intl.LongShortNarrow value);
    /// <summary>Gets the numeric or two-digit branch. 获取 numeric 或 two-digit 分支。</summary>
    public extern Intl.NumericTwoDigit? AsNumeric { [ESInline("[\"numeric\", \"2-digit\"].includes(__arg1) ? __arg1 : null")] get; }

    /// <summary>Gets the long, short, or narrow text branch. 获取 long、short 或 narrow 文本分支。</summary>
    public extern Intl.LongShortNarrow? AsText { [ESInline("[\"long\", \"short\", \"narrow\"].includes(__arg1) ? __arg1 : null")] get; }
}

/// <summary>Duration text-or-numeric style union. Duration 的文本或数值样式联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlDurationTextStyle : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlDurationTextStyle(Intl.LongShortNarrow value);
    [ESInline("__arg1")] public static extern implicit operator IntlDurationTextStyle(Intl.LongShortNarrow value);
    [ESInline("__arg1")] public extern IntlDurationTextStyle(Intl.NumericTwoDigit value);
    [ESInline("__arg1")] public static extern implicit operator IntlDurationTextStyle(Intl.NumericTwoDigit value);
    /// <summary>Gets the textual-style branch. 获取文本样式分支。</summary>
    public extern Intl.LongShortNarrow? AsText { [ESInline("[\"long\", \"short\", \"narrow\"].includes(__arg1) ? __arg1 : null")] get; }

    /// <summary>Gets the numeric-style branch. 获取数值样式分支。</summary>
    public extern Intl.NumericTwoDigit? AsNumeric { [ESInline("[\"numeric\", \"2-digit\"].includes(__arg1) ? __arg1 : null")] get; }
}

/// <summary>Duration fractional-second text-or-numeric style union. Duration 小数秒的文本或数值样式联合。</summary>
[ESHost, System.Runtime.CompilerServices.Union]
public readonly struct IntlDurationFractionStyle : System.Runtime.CompilerServices.IUnion
{
    public extern object? Value { [ESInline("__arg1")] get; }
    [ESInline("__arg1")] public extern IntlDurationFractionStyle(Intl.LongShortNarrow value);
    [ESInline("__arg1")] public static extern implicit operator IntlDurationFractionStyle(Intl.LongShortNarrow value);
    [ESInline("__arg1")] public extern IntlDurationFractionStyle(Intl.DurationNumericStyle value);
    [ESInline("__arg1")] public static extern implicit operator IntlDurationFractionStyle(Intl.DurationNumericStyle value);
    /// <summary>Gets the textual-style branch. 获取文本样式分支。</summary>
    public extern Intl.LongShortNarrow? AsText { [ESInline("[\"long\", \"short\", \"narrow\"].includes(__arg1) ? __arg1 : null")] get; }

    /// <summary>Gets the numeric-style branch. 获取数值样式分支。</summary>
    public extern Intl.DurationNumericStyle? AsNumeric { [ESInline("[\"numeric\"].includes(__arg1) ? __arg1 : null")] get; }
}
