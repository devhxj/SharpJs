using System.Globalization;
using System.Numerics;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public abstract partial class SyntaxTest
{
    /// <summary>显式选用 binary64 观察值。普通测试继续按原始 CLR 值逐项比较。</summary>
    protected sealed record NumberInputs(int[] Inputs, Func<int, object?, object?> Expected);

    /// <summary>位重解释和移位的结果写入一个宽整数槽，再执行 ToString。</summary>
    protected static NumberInputs StoredBits(int[] inputs, bool unsigned = false) => new(inputs, (_, exact) =>
    {
        var text = Assert.IsType<string>(exact);
        if (text == "NaN") return text;
        var bits = unsigned ? unchecked((long)ulong.Parse(text, CultureInfo.InvariantCulture)) : long.Parse(text, CultureInfo.InvariantCulture);
        return NumberText(bits, unsigned);
    });

    // 浮点数转回 BigInteger 按实际二进制值取整。只有正上界在有符号槽中代表 long.MaxValue。
    protected static string NumberText(double stored, bool unsigned)
    {
        var bits = stored == (double)long.MaxValue ? long.MaxValue : new BigInteger(stored);
        return (unsigned ? bits & ulong.MaxValue : bits).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>无符号除法写回 number 后再窄化，不能把低位直接从精确商取出。</summary>
    protected static NumberInputs StoredQuotient(int[] inputs) => new(inputs, (x, exact) =>
    {
        var quotient = unchecked((ulong)x) / (ulong)((x & 2) + 1);
        Assert.Equal(unchecked((int)quotient), Assert.IsType<int>(exact));
        return int.CreateTruncating(new BigInteger((double)unchecked((long)quotient)));
    });
}
