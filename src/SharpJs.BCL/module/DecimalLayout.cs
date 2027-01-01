namespace SharpJs.BCL;

/// <summary>Decimal.GetBits 的固定字序。前三个字保存无符号系数，标志字独立保存符号和标度。</summary>
internal static class DecimalLayout
{
    internal const string TypeName = "System.Decimal";
    internal const int Low = 0;
    internal const int Middle = 1;
    internal const int High = 2;
    internal const int Flags = 3;
    internal const int Count = 4;
    internal const int ScaleShift = 16;
    internal const int Reserved = 0x7f00ffff;
    internal const int MaxScale = 28;
    internal const string OverflowMessage = "Value was either too large or too small for a Decimal.";
}
