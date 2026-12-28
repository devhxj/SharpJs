using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using ICSharpCode.Decompiler.Disassembler;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Il;

namespace IlReaderConformance;

/// <summary>用 ILSpy 的结构分析和跳过操作数路径检查边界，并将站点重新编码后逐字节对照 PE。</summary>
/// <remarks>生产路径也使用 ILParser。独立的指令与操作数语义对照由 Microsoft ildasm 提供。</remarks>
internal static class IlSpyOracle
{
    public static void Compare(string label, IlMethodBody ours, PEFile file, MethodDefinitionHandle handle,
        MetadataReader metadata, List<string> problems)
    {
        var body = file.GetMethodBody(file.Metadata.GetMethodDefinition(handle).RelativeVirtualAddress);
        var reader = body.GetILReader();
        var bytes = new BlobBuilder();
        var encoder = new InstructionEncoder(bytes);
        foreach (var site in ours.Instructions)
        {
            int offset = reader.Offset;
            if (reader.RemainingBytes == 0 || offset != site.Offset || reader.DecodeOpCode() != site.OpCode)
            {
                problems.Add($"{label}: IL_{offset:X4} differs from site IL_{site.Offset:X4} {site.Mnemonic}");
                break;
            }
            if (site.OperandType == OperandType.String)
            {
                var text = reader.DecodeUserString(file.Metadata);
                if (site.Reference.Kind != HandleKind.UserString ||
                    metadata.GetUserString((UserStringHandle)site.Reference) != text)
                    problems.Add($"{label}: IL_{offset:X4} user string differs");
            }
            else reader.SkipOperand(site.OpCode);
            encoder.OpCode(site.OpCode);
            WriteOperand(bytes, site);
            if (reader.Offset != site.NextOffset || bytes.Count != reader.Offset)
                problems.Add($"{label}: IL_{offset:X4} ends at {site.NextOffset:X4}, encoded {bytes.Count:X4}, ILSpy {reader.Offset:X4}");
        }
        if (reader.RemainingBytes != 0) problems.Add($"{label}: {reader.RemainingBytes} trailing IL bytes");
        if (!body.GetILContent().AsSpan().SequenceEqual(bytes.ToArray()))
            problems.Add($"{label}: re-encoded instructions differ from original bytes");

        // ILSpy 将共享 try 的多个处理器表示为一个 try 节点，因此比较区间集合。
        var spans = new HashSet<string>(StringComparer.Ordinal);
        Collect(new ILStructure(file, handle, new MetadataGenericContext(handle, file), body), spans);
        spans.SymmetricExceptWith(ours.ExceptionRegions.SelectMany(RegionSpans));
        foreach (var span in spans.Order(StringComparer.Ordinal))
            problems.Add($"{label}: exception structure differs on '{span}'");
    }

    private static void WriteOperand(BlobBuilder bytes, IlInstruction site)
    {
        switch (site.OperandType)
        {
            case OperandType.None: break;
            case OperandType.ShortI: bytes.WriteSByte(checked((sbyte)site.Integer)); break;
            case OperandType.I or OperandType.ShortR: bytes.WriteInt32(checked((int)site.Integer)); break;
            case OperandType.I8 or OperandType.R: bytes.WriteInt64(site.Integer); break;
            case OperandType.ShortVariable: bytes.WriteByte(checked((byte)site.Integer)); break;
            case OperandType.Variable: bytes.WriteUInt16(checked((ushort)site.Integer)); break;
            case OperandType.ShortBrTarget: bytes.WriteSByte(checked((sbyte)(site.Integer - site.NextOffset))); break;
            case OperandType.BrTarget: bytes.WriteInt32(checked((int)(site.Integer - site.NextOffset))); break;
            case OperandType.Switch:
                bytes.WriteInt32(site.Targets.Length);
                foreach (int target in site.Targets) bytes.WriteInt32(target - site.NextOffset);
                break;
            default: bytes.WriteInt32(site.Token); break;
        }
    }

    private static IEnumerable<string> RegionSpans(ExceptionRegion region)
    {
        yield return $"try IL_{region.TryOffset:X4}-IL_{region.TryOffset + region.TryLength:X4}";
        yield return $"handler IL_{region.HandlerOffset:X4}-IL_{region.HandlerOffset + region.HandlerLength:X4}";
        if (region.FilterOffset >= 0) yield return $"filter IL_{region.FilterOffset:X4}-IL_{region.HandlerOffset:X4}";
    }

    private static void Collect(ILStructure node, HashSet<string> spans)
    {
        if (node.Type is ILStructureType.Try or ILStructureType.Handler or ILStructureType.Filter)
            spans.Add($"{node.Type.ToString().ToLowerInvariant()} IL_{node.StartOffset:X4}-IL_{node.EndOffset:X4}");
        foreach (var child in node.Children) Collect(child, spans);
    }
}
