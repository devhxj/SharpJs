using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>运行时和 Decimal 绑定共享的数值表示。实际值为带符号的 BigInt 系数乘以 10 的负标度次幂。</summary>
/// <remarks>字段名由 CreateDecimal 写入，绑定按同一协议读取。常量在 CIL 中内联，避免自举时访问外部静态字段。</remarks>
internal static class DecimalLayout
{
    internal const string Coefficient = CarrierKeys.Coefficient;
    internal const string Scale = CarrierKeys.Scale;
    // BigInt 只有一个 0。只有系数为零时才需要额外的符号位，比较、散列和普通格式化忽略它。
    internal const string NegativeZero = CarrierKeys.NegativeZero;
    internal const int MaxScale = 28;
    internal const string OverflowMessage = "Value was either too large or too small for a Decimal.";
}
