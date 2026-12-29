namespace SharpJs.Tests;

/// <summary>隔离反例共用的伪造源码。类型与内部契约同名，由被测应用自行定义，不能成为白名单来源。</summary>
internal static class LookalikeMetadata
{
    internal const string Definitions = """
        using SharpJs.BCL.Contracts;
        namespace SharpJs.BCL.Contracts
        {
            internal enum Op { Import = 3, Inline = 4, Reject = 6 }
            internal sealed class JazorAttribute(Op op, string member, string? value = null, string? modulePath = null) : System.Attribute { }
        }

        """;
}
