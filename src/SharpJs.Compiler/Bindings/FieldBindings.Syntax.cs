namespace SharpJs.Compiler.Bindings;

/// <summary>共享字段签名的指令前缀。实例访问先消费接收者，写入再消费一个值；取址不执行读取模板。</summary>
internal static partial class FieldBindings
{
    /// <summary>清单和分析器从访问方式选择指令，生成器和 CIL 验证器反向读取同一约定。</summary>
    internal readonly record struct Access(string Opcode, bool IsStatic, bool Write = false, bool Address = false)
    {
        internal int ArgumentCount => (IsStatic ? 0 : 1) + (Write ? 1 : 0);
    }

    private static readonly Access[] Operations =
    [
        new("ldsfld", true), new("stsfld", true, Write: true), new("ldsflda", true, Address: true),
        new("ldfld", false), new("stfld", false, Write: true), new("ldflda", false, Address: true)
    ];

    internal static string Operation(bool isStatic, bool write = false, bool address = false)
    {
        foreach (var operation in Operations)
            if (operation.IsStatic == isStatic && operation.Write == write && operation.Address == address)
                return operation.Opcode;
        throw new ArgumentException("字段写入与取址不能同时发生。");
    }

    private static Access? Lookup(ReadOnlySpan<char> opcode)
    {
        foreach (var operation in Operations)
            if (opcode.SequenceEqual(operation.Opcode.AsSpan())) return operation;
        return null;
    }

    internal static Access? FromSignature(string signature)
    {
        var end = signature.IndexOf(' ');
        return end > 0 ? Lookup(signature.AsSpan(0, end)) : null;
    }

    /// <summary>识别指令后再检查字段类型、声明类型和字段名，防止残缺的方法签名被当成字段。</summary>
    internal static bool IsValidSignature(string signature, Access access)
    {
        var start = access.Opcode.Length + 1;
        var separator = signature.IndexOf("::", start, StringComparison.Ordinal);
        return separator > start && signature.AsSpan(separator + 2).Trim().Length > 0 &&
            signature.IndexOf('(', separator + 2) < 0 &&
            SignatureTemplate.TryParseMemberTypes(signature.AsSpan(start, separator - start), out var type, out _) &&
            !(type.Base == "void" && type.Suffix.Length == 0);
    }
}
