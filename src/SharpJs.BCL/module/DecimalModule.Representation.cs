using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DecimalModule
{
    /// <summary>对齐两个系数的标度后比较，保留 BigInt 精度，允许对齐后的中间值超过 96 位。</summary>
    [Jazor(Op.Import, "int32 System.Decimal::Compare(System.Decimal, System.Decimal)", DifferentialCase = SignCase)]
    public static int CompareDecimal(object? a, object? b)
    {
        var av = Coefficient(a);
        var bv = Coefficient(b);
        var sa = Scale(a);
        var sb = Scale(b);
        var s = sa >= sb ? sa : sb;
        var scaledA = av * BigInt.Pow(BigInt.From(10), BigInt.From(s - sa));
        var scaledB = bv * BigInt.Pow(BigInt.From(10), BigInt.From(s - sb));
        return NullableModule.NullableCompare(scaledA, scaledB);
    }

    [Jazor(Op.Import, "instance int32 System.Decimal::CompareTo(System.Decimal)", DifferentialCase = SignCase)]
    public static int CompareTo(object? receiver, object? other) => CompareDecimal(RuntimeModule.Deref(receiver), other);

    [Jazor(Op.Import, "instance bool System.Decimal::Equals(System.Decimal)", DifferentialCase = SignCase)]
    public static bool EqualValue(object? receiver, object? other) => CompareTo(receiver, other) == 0;

    // JS 的 equals 也接受原始四元组。托管 Equals(object) 必须先验证真实的 decimal 箱。
    [Jazor(Op.Import, "instance bool System.Decimal::Equals(object)", DifferentialCase = SignCase)]
    public static bool EqualObject(object? receiver, object? other) =>
        RuntimeModule.IsBoxOf(other, DecimalLayout.TypeName) && EqualValue(receiver, RuntimeModule.ReadBox(other));

    /// <summary>按存储的标度插入小数点，保留尾随零。接收者可以是值或托管引用。</summary>
    [Jazor(Op.Import, "instance string System.Decimal::ToString()", DifferentialCase = "DecimalOps.ToText")]
    public static string DecimalToString(object? d)
    {
        var x = RuntimeModule.Deref(d);
        var v = Coefficient(x);
        var scale = Scale(x);
        var neg = v < BigInt.Zero;
        var digits = BigInt.ToText(neg ? -v : v);
        var sign = neg ? "-" : "";
        if (scale == 0) return JsRuntime.Concat2(sign, digits);
        if (JsRuntime.Length(digits) <= scale)
        {
            var zeros = JsRuntime.RepeatText("0", scale - JsRuntime.Length(digits));
            return JsRuntime.Concat2(sign,
                JsRuntime.Concat2("0.", JsRuntime.Concat2(zeros, digits)));
        }
        var split = JsRuntime.Length(digits) - scale;
        return JsRuntime.Concat2(sign,
            JsRuntime.Concat2(JsRuntime.SliceText(digits, 0, split),
                JsRuntime.Concat2(".", JsRuntime.SliceText(digits, split, scale))));
    }

    [Jazor(Op.Import, "instance string System.Decimal::ToString(System.IFormatProvider)", DifferentialCase = RoundingCase)]
    public static string DecimalText(object? value, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return DecimalToString(value);
    }

    private static BigInt RoundDecimalDigits(BigInt value, int drop, MidpointRounding mode = MidpointRounding.ToEven)
    {
        if (drop <= 0) return value;
        var neg = value < BigInt.Zero;
        var abs = neg ? -value : value;
        var div = BigInt.Pow(BigInt.From(10), BigInt.From(drop));
        if (mode >= MidpointRounding.ToZero)
        {
            // BigInt 除法向零取整。向正负无穷取整只在存在余数且方向与符号一致时多走一步。
            var truncated = value / div;
            if (BigInt.Equal(value % div, BigInt.Zero)) return truncated;
            if (mode == MidpointRounding.ToNegativeInfinity && neg) return truncated - BigInt.One;
            if (mode == MidpointRounding.ToPositiveInfinity && !neg) return truncated + BigInt.One;
            return truncated;
        }
        var q = RoundPositiveQuotient(abs, div, mode == MidpointRounding.AwayFromZero);
        return neg ? -q : q;
    }

    /// <summary>对非负分子和正分母求最接近的整数商，恰好居中时默认取偶数。</summary>
    /// <remarks>调用方先分离符号并检查除零。比较两倍余数可避免转换为 JS Number 丢失低位。</remarks>
    private static BigInt RoundPositiveQuotient(BigInt numerator, BigInt denominator, bool awayFromZero = false)
    {
        var q = numerator / denominator;
        var twiceRemainder = (numerator % denominator) * BigInt.From(2);
        if (twiceRemainder > denominator ||
            (BigInt.Equal(twiceRemainder, denominator) && (awayFromZero || BigInt.Equal(q & BigInt.One, BigInt.One))))
            return q + BigInt.One;
        return q;
    }

    /// <summary>把运算的中间结果舍入到 96 位系数和允许的标度范围，无法容纳时抛出溢出异常。</summary>
    /// <remarks>调用方提供非负标度。每次缩减都从原系数重新计算，避免逐位舍入改变中点判断。</remarks>
    private static object CreateDecimal(BigInt coefficient, int scale, bool negativeZero = false)
    {
        var drop = scale > DecimalLayout.MaxScale ? scale - DecimalLayout.MaxScale : 0;
        var val = RoundDecimalDigits(coefficient, drop);
        scale -= drop;
        while (scale > 0 && (val < -BigInt.DecimalMax || val > BigInt.DecimalMax))
        {
            drop += 1;
            val = RoundDecimalDigits(coefficient, drop);
            scale -= 1;
        }
        if (val < -BigInt.DecimalMax || val > BigInt.DecimalMax)
            throw new OverflowException(DecimalLayout.OverflowMessage);
        var negative = val < BigInt.Zero || val == BigInt.Zero && (negativeZero || coefficient < BigInt.Zero);
        var magnitude = val < BigInt.Zero ? -val : val;
        return DecimalConstant(Word(magnitude), Word(magnitude >> 32), Word(magnitude >> 64),
            scale << DecimalLayout.ScaleShift | (negative ? int.MinValue : 0));
    }

    private static int Word(BigInt value) => JsRuntime.IntegerValue(BigInt.AsIntN(32, value));

    /// <summary>只在算术、比较和格式化时还原有符号系数。零的符号由标志字保留。</summary>
    internal static BigInt Coefficient(object? value)
    {
        var lo = BigInt.From((uint)JsRuntime.Word(value, DecimalLayout.Low));
        var mid = BigInt.From((uint)JsRuntime.Word(value, DecimalLayout.Middle));
        var hi = BigInt.From((uint)JsRuntime.Word(value, DecimalLayout.High));
        var magnitude = (hi << 64) | (mid << 32) | lo;
        return IsNegative(value) ? -magnitude : magnitude;
    }

    /// <summary>所有内建构造路径共用同一身份登记。外部直接调用原型构造器仍须经过入站校验。</summary>
    [Jazor(Op.Import, RuntimeOp.DecimalConstant)]
    public static object DecimalConstant(int lo, int mid, int hi, int flags)
    {
        var result = new Decimal(lo, mid, hi, flags);
        MetadataModule.Define(result).TypeName = DecimalLayout.TypeName;
        return result;
    }

    /// <summary>调用端可传入 GetBits 字序的只读四元组。只复用本运行时已冻结、已登记的值。</summary>
    [Jazor(Op.Import, RuntimeOp.DecimalInput)]
    public static object DecimalInput(object? words) =>
        TryReadTuple(words) ?? throw new ArgumentException(FrameworkResources.Arg_DecBitCtor);

    private static object? TryReadTuple(object? words)
    {
        if (!JsRuntime.IsArray(words)) return null;
        return JsRuntime.Equal(MetadataModule.Read(words).TypeName, DecimalLayout.TypeName) ? words : ReadWords(words);
    }

    /// <summary>JS 四元组和托管 int[] 共用合法性检查。每个元素只读一次，防止 getter 在校验后改变值。</summary>
    private static object? ReadWords(object? words)
    {
        if (JsRuntime.Length(words) != DecimalLayout.Count) return null;
        var lo = JsRuntime.GetIndex(words, DecimalLayout.Low);
        var mid = JsRuntime.GetIndex(words, DecimalLayout.Middle);
        var hi = JsRuntime.GetIndex(words, DecimalLayout.High);
        var flags = JsRuntime.GetIndex(words, DecimalLayout.Flags);
        if (!JsRuntime.IsInt32(lo) || !JsRuntime.IsInt32(mid) || !JsRuntime.IsInt32(hi) || !JsRuntime.IsInt32(flags)) return null;
        int bits = JsRuntime.IntegerValue(flags);
        if ((bits & DecimalLayout.Reserved) != 0 || ((bits >> DecimalLayout.ScaleShift) & byte.MaxValue) > DecimalLayout.MaxScale)
            return null;
        return DecimalConstant(JsRuntime.IntegerValue(lo), JsRuntime.IntegerValue(mid), JsRuntime.IntegerValue(hi), bits);
    }

    [Jazor(Op.Import, "instance void System.Decimal::.ctor(int32[])", DifferentialCase = SignCase)]
    public static object FromBits(object? bits)
    {
        if (bits is null) throw new ArgumentNullException("bits");
        return ReadWords(bits) ?? throw new ArgumentException(FrameworkResources.Arg_DecBitCtor);
    }

    private const string SignCase = "language:bcl/DecimalSigns.cs";

    [Jazor(Op.Import, "bool System.Decimal::IsNegative(System.Decimal)", DifferentialCase = SignCase)]
    public static bool IsNegative(object? value) => JsRuntime.Word(value, DecimalLayout.Flags) < 0;

    [Jazor(Op.Import, "instance uint8 System.Decimal::get_Scale()", DifferentialCase = SignCase)]
    public static int Scale(object? value) =>
        (JsRuntime.Word(RuntimeModule.Deref(value), DecimalLayout.Flags) >> DecimalLayout.ScaleShift) & byte.MaxValue;

    /// <summary>GetBits 以小端字序返回 96 位无符号系数、标度和独立的符号位。</summary>
    [Jazor(Op.Import, "int32[] System.Decimal::GetBits(System.Decimal)", DifferentialCase = SignCase)]
    public static object? GetBits(object? value)
    {
        // .NET 调用方获得独立的可变 int[]，不会改写 Decimal 本身。
        var result = ArrayModule.CreateArray(JsRuntime.Int32View(), DecimalLayout.Count, "System.Int32", null);
        for (int i = 0; i < DecimalLayout.Count; i++)
            JsRuntime.SetIndexInt32(result, i, JsRuntime.Word(value, i));
        return result;
    }
}
