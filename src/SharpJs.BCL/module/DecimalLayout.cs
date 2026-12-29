using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>运行时和 Decimal 绑定共享的数值表示。实际值为带符号的 BigInt 系数乘以 10 的负标度次幂。</summary>
/// <remarks>字段名由 CreateDecimal 写入，绑定按同一协议读取。常量在 CIL 中内联，避免自举时访问外部静态字段。</remarks>
internal static class DecimalLayout
{
    internal const string Coefficient = "v";
    internal const string Scale = "s";
    internal const int MaxScale = 28;
    internal const string OverflowMessage = "Value was either too large or too small for a Decimal.";
}
