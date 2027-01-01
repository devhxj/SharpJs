using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public abstract partial class SyntaxTest
{
    /// <summary>独立的数值断言用于防止构造的样本丢失边界条件，不能替换任何一端的结果。</summary>
    protected sealed record CheckedInputs(int[] Inputs, Action<int, object?> Verify);

    protected static CheckedInputs UnsignedQuotient(int[] inputs) => new(inputs, (x, exact) =>
    {
        var quotient = unchecked((ulong)x) / (ulong)((x & 2) + 1);
        Assert.Equal(unchecked((int)quotient), Assert.IsType<int>(exact));
    });
}
