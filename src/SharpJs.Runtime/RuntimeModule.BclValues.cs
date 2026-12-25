using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    /// <summary>解析带可选正负号的十进制整数，失败时仍向目标引用写入零。</summary>
    [RuntimeIntrinsic(RuntimeOp.BclIntTryParse, CilCall = "bool System.Int32::TryParse(string, int32&)")]
    public static bool TryParseInt32(string? input, object? destination)
    {
        var text = input == null ? "" : BclTrim(input);
        var length = Text.Length(text);
        var sign = length == 0 ? 0 : JsRuntime.CharCodeAt(text, 0);
        int i = sign == '-' || sign == '+' ? 1 : 0;
        // 负数允许多一个单位的绝对值，先提升到 double 才能表示 -Int32.MinValue。
        var limit = sign == '-' ? -(double)int.MinValue : (double)int.MaxValue;
        double n = 0;
        bool valid = i < length;
        for (; i < length; i++)
        {
            int c = JsRuntime.CharCodeAt(text, i);
            n = n * 10 + c - '0';
            if (!BclIsDigit(c) || n > limit)
            {
                valid = false;
                break;
            }
        }
        JsRuntime.SetRef(destination, JsRuntime.ToI32Object(!valid ? 0 : sign == '-' ? -n : n));
        return valid;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedCompareExchange, IncludeSpecializations = true, CilCall = "generic<1> !!0 System.Threading.Interlocked::CompareExchange(!!0&, !!0, !!0)")]
    public static object? CompareExchange(object? cell, object? value, object? comparand)
    {
        var previous = JsRuntime.GetRef(cell);
        if (JsRuntime.SameValue(previous, comparand)) JsRuntime.SetRef(cell, value);
        return previous;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedExchange, IncludeSpecializations = true, CilCall = "generic<1> !!0 System.Threading.Interlocked::Exchange(!!0&, !!0)")]
    public static object? Exchange(object? cell, object? value)
    {
        var previous = JsRuntime.GetRef(cell);
        JsRuntime.SetRef(cell, value);
        return previous;
    }

    private static int AdjustInt32(object? cell, int difference)
    {
        int result = JsRuntime.IntegerValue(JsRuntime.GetRef(cell)) + difference;
        JsRuntime.SetRef(cell, JsRuntime.ToI32Object(result));
        return result;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedIncrement, CilCall = "int32 System.Threading.Interlocked::Increment(int32&)")]
    public static int Increment(object? cell) => AdjustInt32(cell, 1);

    [RuntimeIntrinsic(RuntimeOp.BclInterlockedDecrement, CilCall = "int32 System.Threading.Interlocked::Decrement(int32&)")]
    public static int Decrement(object? cell) => AdjustInt32(cell, -1);

    [RuntimeIntrinsic(RuntimeOp.BclJsonSerialize, CilCall = "generic<1> string System.Text.Json.JsonSerializer::Serialize(!!0, System.Text.Json.JsonSerializerOptions)")]
    public static string SerializeJson(object? value, object? options)
    {
        if (JsRuntime.IsNotNullish(options)) throw new NotSupportedException("Custom JSON options.");
        return JsRuntime.JsonStringify(JsRuntime.Payload(value)) ?? "null";
    }

    [RuntimeIntrinsic(RuntimeOp.BclGuidEmpty, CilField = "System.Guid System.Guid::Empty")]
    public static string EmptyGuid() => "00000000-0000-0000-0000-000000000000";

    [RuntimeIntrinsic(RuntimeOp.BclGuidNew, CilCall = "System.Guid System.Guid::NewGuid()")]
    public static string NewGuid() => JsRuntime.RandomUuid();

    [RuntimeIntrinsic(RuntimeOp.BclGuidParse, CilCall = "instance void System.Guid::.ctor(string)")]
    [RuntimeIntrinsic(RuntimeOp.BclGuidParse, CilCall = "System.Guid System.Guid::Parse(string)")]
    public static string ParseGuid(string input)
    {
        if (input == null) throw new ArgumentNullException("input");
        var text = BclTrim(input);
        if (!JsRuntime.IsGuid(text)) ThrowFormat("Unrecognized Guid format.");
        return JsRuntime.Lowercase(text);
    }

    private static void ThrowFormat(string message)
    {
        var types = new Array<string>();
        types.Push("System.FormatException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        throw JsRuntime.AsException(CreateException(types, message, null, null));
    }

    // constrained. System.Guid 后的 Object.ToString 仍须由调用方根据接收者类型分派。
    [RuntimeIntrinsic(RuntimeOp.BclGuidToString, CilCall = "instance string System.Guid::ToString()")]
    public static string GuidText(object? receiver) =>
        JsRuntime.IsNullish(Deref(receiver)) ? EmptyGuid() : JsRuntime.ObjectText(Deref(receiver));

    [RuntimeIntrinsic(RuntimeOp.BclGuidEquals, CilCall = "bool System.Guid::op_Equality(System.Guid, System.Guid)")]
    [RuntimeIntrinsic(RuntimeOp.BclGuidEquals, CilCall = "instance bool System.Guid::Equals(System.Guid)")]
    [RuntimeIntrinsic(RuntimeOp.BclGuidEquals, CilCall = "instance bool System.Guid::Equals(object)")]
    public static bool GuidEquals(object? left, object? right) => Text.Equal(GuidText(left), GuidText(right));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeCreate, Defaults = new object[] { 0, 0, 0, 0 }, CilCall = "instance void System.DateTime::.ctor(int32, int32, int32)")]
    [RuntimeIntrinsic(RuntimeOp.BclDateTimeCreate, Defaults = new object[] { 0 }, CilCall = "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32)")]
    [RuntimeIntrinsic(RuntimeOp.BclDateTimeCreate, CilCall = "instance void System.DateTime::.ctor(int32, int32, int32, int32, int32, int32, int32)")]
    public static object CreateDate(int year, int month, int day, int hour, int minute, int second, int millisecond)
    {
        // Date.UTC 将 0–99 年映射到 1900–1999。校验和构造共用平移后的公历年份，
        // 最后减去一个完整的 400 年周期，保留闰日和星期。
        const double cycleMilliseconds = 146_097d * (TimeSpan.TicksPerDay / TimeSpan.TicksPerMillisecond);
        var utcYear = year < 100 ? year + 400 : year;
        if (year < 1 || year > 9999 || month < 1 || month > 12 ||
            day < 1 || day > JsRuntime.UtcDaysInMonth(utcYear, month) ||
            hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59 ||
            millisecond < 0 || millisecond > 999) throw new ArgumentOutOfRangeException();
        var ms = JsRuntime.UtcMilliseconds(utcYear, month, day, hour, minute, second, millisecond);
        return JsRuntime.DateTicks(year < 100 ? ms - cycleMilliseconds : ms);
    }

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeFromTicks, CilCall = "instance void System.DateTime::.ctor(int64)")]
    public static object DateFromTicks(long ticks)
    {
        if (ticks < 0 || ticks > MaxDateTicks) throw new ArgumentOutOfRangeException("ticks");
        return JsRuntime.AsTicks(ticks);
    }

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeTicks, CilCall = "instance int64 System.DateTime::get_Ticks()")]
    public static object? DateTimeTicks(object? date) => Deref(date) ?? JsRuntime.AsTicks(0);

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeEquals, CilCall = "bool System.DateTime::op_Equality(System.DateTime, System.DateTime)")]
    [RuntimeIntrinsic(RuntimeOp.BclDateTimeEquals, CilCall = "instance bool System.DateTime::Equals(System.DateTime)")]
    [RuntimeIntrinsic(RuntimeOp.BclDateTimeEquals, CilCall = "instance bool System.DateTime::Equals(object)")]
    public static bool DateEquals(object? a, object? b) => JsRuntime.StrictEquals(DateTimeTicks(a), DateTimeTicks(b));

    private static double Milliseconds(object? date) => JsRuntime.DateMilliseconds(DateTimeTicks(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeYear, CilCall = "instance int32 System.DateTime::get_Year()")]
    public static int DateYear(object? date) =>
        JsRuntime.UtcYear(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMonth, CilCall = "instance int32 System.DateTime::get_Month()")]
    public static int DateMonth(object? date) =>
        JsRuntime.UtcMonth(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDay, CilCall = "instance int32 System.DateTime::get_Day()")]
    public static int DateDay(object? date) =>
        JsRuntime.UtcDay(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeHour, CilCall = "instance int32 System.DateTime::get_Hour()")]
    public static int DateHour(object? date) =>
        JsRuntime.UtcHour(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMinute, CilCall = "instance int32 System.DateTime::get_Minute()")]
    public static int DateMinute(object? date) =>
        JsRuntime.UtcMinute(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeSecond, CilCall = "instance int32 System.DateTime::get_Second()")]
    public static int DateSecond(object? date) =>
        JsRuntime.UtcSecond(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeMillisecond, CilCall = "instance int32 System.DateTime::get_Millisecond()")]
    public static int DateMillisecond(object? date) =>
        JsRuntime.UtcMillisecond(Milliseconds(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDayOfWeek, CilCall = "instance System.DayOfWeek System.DateTime::get_DayOfWeek()")]
    public static int DateDayOfWeek(object? date) =>
        JsRuntime.UtcDayOfWeek(DateYear(date), DateMonth(date), DateDay(date));

    [RuntimeIntrinsic(RuntimeOp.BclDateTimeDayOfYear, CilCall = "instance int32 System.DateTime::get_DayOfYear()")]
    public static int DateDayOfYear(object? date) =>
        JsRuntime.UtcDayOfYear(DateYear(date), DateMonth(date), DateDay(date));
}
