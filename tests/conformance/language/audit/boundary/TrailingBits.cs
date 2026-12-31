using System;
using System.Numerics;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static int FirstBit(ReadOnlySpan<uint> words)
    {
        for (int i = 0; i < words.Length; i++)
            if (words[i] != 0) return i * 32 + BitOperations.TrailingZeroCount(words[i]);
        return -1;
    }

    public static int[] Run(int x)
    {
        uint word = (uint)x;
        ulong wide = word == 0 ? 1UL << 45 : word * 8UL;
        uint[] data = [1, 0, word, 0x80000000u];
        ReadOnlySpan<uint> span = data;
        return [
            BitOperations.TrailingZeroCount(word), BitOperations.TrailingZeroCount(x),
            BitOperations.TrailingZeroCount(wide), BitOperations.TrailingZeroCount((long)x),
            BitOperations.TrailingZeroCount(0UL), BitOperations.TrailingZeroCount(1UL << 63),
            FirstBit(span), FirstBit(span[1..]), FirstBit(span.Slice(2, 1)), FirstBit(span[..0])
        ];
    }
}
