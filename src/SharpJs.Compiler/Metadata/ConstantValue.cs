using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>按 CIL 的栈表示解码 Constant 行。字段、枚举和可选参数共享字符编码和无符号位模式。</summary>
internal static class ConstantValue
{
    internal static object? Read(MetadataReader metadata, ConstantHandle handle)
    {
        var constant = metadata.GetConstant(handle);
        return metadata.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode) switch
        {
            char c => (int)c,
            uint u => unchecked((int)u),
            ulong u => unchecked((long)u),
            var value => value
        };
    }
}
