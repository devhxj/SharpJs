using System.Numerics;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>ECMA-335 数值转换的目标布局。源符号只影响扩展和溢出校验，不改变目标范围。</summary>
/// <remarks>验证器按指令查，泛型数学与表达式树按目标原语查，运行时依赖和发射按 IR 查。
/// 原生整数使用 SharpJs 的 64 位目标。所有边界都以整数保存，避免经过 double 丢失精度。</remarks>
internal sealed record NumericConversion(IrConvKind Kind, StackType Stack, bool Overflow = false,
    bool UnsignedSource = false, BigInteger Minimum = default, BigInteger Maximum = default, int BitWidth = 0)
{
    private static readonly Dictionary<(PrimitiveTypeCode, bool, bool), IrConvKind> Targets = [];
    private static readonly Dictionary<IrConvKind, NumericConversion> Operations = [];

    static NumericConversion()
    {
        Integral(PrimitiveTypeCode.SByte, IrConvKind.I1, IrConvKind.OvfI1, IrConvKind.OvfI1Un, sbyte.MinValue, sbyte.MaxValue);
        Integral(PrimitiveTypeCode.Byte, IrConvKind.U1, IrConvKind.OvfU1, IrConvKind.OvfU1Un, byte.MinValue, byte.MaxValue);
        Integral(PrimitiveTypeCode.Int16, IrConvKind.I2, IrConvKind.OvfI2, IrConvKind.OvfI2Un, short.MinValue, short.MaxValue);
        Integral(PrimitiveTypeCode.UInt16, IrConvKind.U2, IrConvKind.OvfU2, IrConvKind.OvfU2Un, ushort.MinValue, ushort.MaxValue);
        Integral(PrimitiveTypeCode.Int32, IrConvKind.I4, IrConvKind.OvfI4, IrConvKind.OvfI4Un, int.MinValue, int.MaxValue);
        Integral(PrimitiveTypeCode.UInt32, IrConvKind.U4, IrConvKind.OvfU4, IrConvKind.OvfU4Un, uint.MinValue, uint.MaxValue);
        Integral(PrimitiveTypeCode.Int64, IrConvKind.I8, IrConvKind.OvfI8, IrConvKind.OvfI8Un, long.MinValue, long.MaxValue, StackType.Int64);
        Integral(PrimitiveTypeCode.UInt64, IrConvKind.U8, IrConvKind.OvfU8, IrConvKind.OvfU8Un, ulong.MinValue, ulong.MaxValue, StackType.Int64);
        Integral(PrimitiveTypeCode.IntPtr, IrConvKind.I, IrConvKind.OvfI, IrConvKind.OvfIUn, long.MinValue, long.MaxValue, StackType.NativeInt);
        Integral(PrimitiveTypeCode.UIntPtr, IrConvKind.U, IrConvKind.OvfU, IrConvKind.OvfUUn, ulong.MinValue, ulong.MaxValue, StackType.NativeInt);
        Register(new(IrConvKind.R4, StackType.Float64));
        Register(new(IrConvKind.R8, StackType.Float64));
        Register(new(IrConvKind.RUn, StackType.Float64, UnsignedSource: true));
    }

    private static void Integral(PrimitiveTypeCode type, IrConvKind plain, IrConvKind check,
        IrConvKind unsigned, BigInteger min, BigInteger max, StackType stack = StackType.Int32)
    {
        var width = PrimitiveStorage.FromCode(type).BitWidth;
        Register(new(plain, stack, false, false, min, max, width));
        Register(new(check, stack, true, false, min, max, width));
        Register(new(unsigned, stack, true, true, min, max, width));
        Targets.Add((type, false, false), plain);
        Targets.Add((type, true, false), check);
        Targets.Add((type, true, true), unsigned);
    }

    private static void Register(NumericConversion conversion) => Operations.Add(conversion.Kind, conversion);

    internal static NumericConversion? Decode(ILOpCode code) => Operations.GetValueOrDefault((IrConvKind)code);
    internal static NumericConversion For(IrConvKind kind) => Operations[kind];

    internal static bool IsUnsigned(PrimitiveTypeCode type) => type is PrimitiveTypeCode.Byte or PrimitiveTypeCode.UInt16
        or PrimitiveTypeCode.Char or PrimitiveTypeCode.UInt32 or PrimitiveTypeCode.UInt64 or PrimitiveTypeCode.UIntPtr;

    /// <summary>动态绑定允许的非恒等隐式数值转换。类型推断和重载候选的来源表共用此判定。</summary>
    /// <remarks>比较数域而非栈宽度。char 可提升到 ushort，反方向需要显式转换。
    /// bool 也有整数存储，但不能作为数值参与提升。</remarks>
    internal static bool Widens(PrimitiveTypeCode source, PrimitiveTypeCode target)
    {
        if (source == PrimitiveTypeCode.Single) return target == PrimitiveTypeCode.Double;
        if (source is PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Double ||
            target is PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Char) return false;
        var width = PrimitiveStorage.FromCode(source).BitWidth;
        if (width == 0) return false;
        if (target is PrimitiveTypeCode.Single or PrimitiveTypeCode.Double) return true;
        if (source == PrimitiveTypeCode.Char && target == PrimitiveTypeCode.UInt16) return true;
        return width < PrimitiveStorage.FromCode(target).BitWidth && (IsUnsigned(source) || !IsUnsigned(target));
    }

    /// <summary>高层类型转换要恢复源类型的扩展方式。CIL 直接写明扩展方式，使用 Decode。</summary>
    internal static IrConvKind? Select(PrimitiveTypeCode target, StackType source, bool check, bool unsigned)
    {
        if (target is PrimitiveTypeCode.Single or PrimitiveTypeCode.Double)
            return unsigned ? IrConvKind.RUn : target == PrimitiveTypeCode.Single ? IrConvKind.R4 : IrConvKind.R8;
        if (!check && source == StackType.Int32)
        {
            if (target is PrimitiveTypeCode.Int64 or PrimitiveTypeCode.UInt64) return unsigned ? IrConvKind.U8 : IrConvKind.I8;
            if (target is PrimitiveTypeCode.IntPtr or PrimitiveTypeCode.UIntPtr) return unsigned ? IrConvKind.U : IrConvKind.I;
        }
        if (target == PrimitiveTypeCode.Char) target = PrimitiveTypeCode.UInt16;
        return Targets.TryGetValue((target, check, check && unsigned), out var kind) ? kind : null;
    }

    internal static IrBinaryOp Arithmetic(IrBinaryOp op, bool check, bool unsigned) => op switch
    {
        IrBinaryOp.Add when check => unsigned ? IrBinaryOp.AddOvfUn : IrBinaryOp.AddOvf,
        IrBinaryOp.Sub when check => unsigned ? IrBinaryOp.SubOvfUn : IrBinaryOp.SubOvf,
        IrBinaryOp.Mul when check => unsigned ? IrBinaryOp.MulOvfUn : IrBinaryOp.MulOvf,
        IrBinaryOp.Div when unsigned => IrBinaryOp.DivUn,
        IrBinaryOp.Rem when unsigned => IrBinaryOp.RemUn,
        IrBinaryOp.Shr when unsigned => IrBinaryOp.ShrUn,
        _ => op
    };
}
