namespace SharpJs.BCL.Contracts;

/// <summary>自举类型在 JS 中可直接观察的存储表示。它不赋予类型新的方法或宿主身份。</summary>
/// <remarks>集合只暴露实际支持的读取协议。枚举得到的是内部存储值，未经导出函数的标量转换。</remarks>
internal enum ValueCarrier
{
    Unspecified,
    String,
    Number,
    BigInt,
    Decimal,
    Array,
    Iterable,
    Entry,
    Entries
}

/// <summary>声明和使用载体时必须验证相同的泛型元数，避免不完整的 TypeRef 参与布局。</summary>
internal static class ValueCarrierLayout
{
    internal static int Arity(this ValueCarrier carrier) => carrier switch
    {
        ValueCarrier.String or ValueCarrier.Number or ValueCarrier.BigInt or ValueCarrier.Decimal => 0,
        ValueCarrier.Array or ValueCarrier.Iterable => 1,
        ValueCarrier.Entry or ValueCarrier.Entries => 2,
        _ => -1
    };
}

/// <summary>值载体的自有数据键。生产者与声明生成器共享拼写，运行时身份另存于弱表。</summary>
internal static class CarrierKeys
{
    internal const string Key = "$key";
    internal const string Value = "$value";
    internal const string Coefficient = "v";
    internal const string Scale = "s";
    internal const string NegativeZero = "negativeZero";
}
