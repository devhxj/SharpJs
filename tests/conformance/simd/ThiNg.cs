using System;
using SharpJs.Web;
using SharpJs.Web.WebAssembly;

namespace NumericsExample;

/// <summary>直接导入 @thi.ng/simd 的同步入口。模块在 init 时编译内嵌的 Wasm。</summary>
[Chunk(Import = "@thi.ng/simd")]
internal static class ThiNg
{
#pragma warning disable CS0626
    [Wire("init")] internal static extern Exports Init(Memory memory);
#pragma warning restore CS0626
}

/// <summary>init 返回的原生对象。地址以字节计，长度以 vec4 计，步长以 float 计。</summary>
/// <remarks>这些函数只处理完整向量。调用方为每段单独预留尾组，避免写过相邻区域。</remarks>
[Shape]
internal sealed class Exports
{
    public delegate int Binary(int output, int a, int b, int count, int so, int sa, int sb);
    public delegate int Scale(int output, int a, float factor, int count, int so, int sa);
    public delegate int MultiplyAdd(int output, int a, float factor, int b, int count, int so, int sa, int sb);
    public delegate int Mix(int output, int a, int b, float factor, int count, int so, int sa, int sb);

    [Wire("f32")] public required Float32Array F32 { get; init; }
    [Wire("add4_f32")] public required Binary Add4 { get; init; }
    [Wire("sub4_f32")] public required Binary Sub4 { get; init; }
    [Wire("mul4_f32")] public required Binary Mul4 { get; init; }
    [Wire("div4_f32")] public required Binary Div4 { get; init; }
    [Wire("muln4_f32")] public required Scale MulN4 { get; init; }
    [Wire("maddn4_f32")] public required MultiplyAdd MaddN4 { get; init; }
    [Wire("mixn4_f32")] public required Mix MixN4 { get; init; }
}

/// <summary>示例共享的内存布局。每段独占整数个 vec4，限制字节偏移在 int 正数范围内。</summary>
internal static class Layout
{
    internal static int Vectors(int length) => (length + 3) >> 2;

    internal static Exports Allocate(int length, int segments)
    {
        if (length < 0 || length > int.MaxValue / 16 / segments * 4)
            throw new ArgumentOutOfRangeException(nameof(length));
        int pages = Math.Max(1, (Vectors(length) * segments + 4095) >> 12);
        return ThiNg.Init(new Memory(new MemoryDescriptor(pages, pages)));
    }
}
