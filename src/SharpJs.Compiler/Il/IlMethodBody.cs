using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using ICSharpCode.Decompiler.Disassembler;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Il;

/// <summary>ILSpy 反汇编得到的原始站点。分支与 switch 使用绝对偏移，元数据引用保留原始 token。</summary>
/// <remarks>操作数类型由操作码唯一决定。浮点数以原始位保存在 Integer 中，避免单精度信号 NaN
/// 在拓宽为 double 时改变载荷。验证器和可达性分析共享站点，助记符仅用于显示和签名协议。</remarks>
public sealed record IlInstruction(int Offset, ILOpCode OpCode, int NextOffset,
    long Integer = 0, ImmutableArray<int> Targets = default, Handle Reference = default)
{
    public float Single => BitConverter.Int32BitsToSingle((int)Integer);
    public double Double => BitConverter.Int64BitsToDouble(Integer);
    public int Size => NextOffset - Offset;
    public string Mnemonic => OpCode.GetDisplayName();
    public OperandType OperandType => OpCode.GetOperandType();
    public bool HasToken => !Reference.IsNil;
    public int Token => MetadataTokens.GetToken(Reference);

    /// <summary>仅供实体指令使用。ldstr 引用 #US 堆，须直接使用 UserStringHandle。</summary>
    internal EntityHandle Entity => (EntityHandle)Reference;

    /// <summary>紧邻的 constrained. 前缀指定的类型，按调用者的泛型上下文闭合。</summary>
    internal EntityHandle Constraint { get; init; }
}

/// <summary>在 PE 存活期间提取方法头和原始指令，供依赖发现、站点绑定和 IL 查看共用。</summary>
/// <remarks>ILSpy 的 ILFunction 会折叠指令。成员解析和诊断需要定位到折叠前的边界。
/// 解码失败时抛出带原始偏移的 BadImageFormatException，调用方不得缓存部分结果。</remarks>
public sealed class IlMethodBody
{
    public int MaxStack { get; }
    public StandaloneSignatureHandle LocalSignature { get; }
    public bool LocalVariablesInitialized { get; }
    public ImmutableArray<ExceptionRegion> ExceptionRegions { get; }
    public ImmutableArray<IlInstruction> Instructions { get; }
    /// <summary>依赖发现使用原指令中的引用子集，保留顺序和重复站点。</summary>
    internal ImmutableArray<IlInstruction> ReferenceSites { get; }

    /// <summary>ILSpy 按结束偏移标识原始生产者。仅在同一方法已解码的有序站点中定位。</summary>
    internal IlInstruction? ReferenceEndingAt(int end) => EndingAt(ReferenceSites, end);
    internal IlInstruction? InstructionEndingAt(int end) => EndingAt(Instructions, end);

    private static IlInstruction? EndingAt(ImmutableArray<IlInstruction> sites, int end)
    {
        int low = 0, high = sites.Length - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            var site = sites[mid];
            if (site.NextOffset == end) return site;
            if (site.NextOffset < end) low = mid + 1;
            else high = mid - 1;
        }
        return null;
    }
    private readonly int[] blockEnds;

    /// <summary>按 ILSpy 块的顺序直接取回原始站点。索引在解码时记录，绑定时无需重新查找边界。</summary>
    internal ReadOnlySpan<IlInstruction> BlockInstructions(int block)
    {
        var start = block == 0 ? 0 : blockEnds[block - 1];
        return Instructions.AsSpan(start, blockEnds[block] - start);
    }

    /// <summary>读取指定映像内的一个方法，并在同一映像上验证操作数令牌的种类和范围。</summary>
    public IlMethodBody(LoadedAssembly assembly, MethodDefinitionHandle method)
        : this(assembly, method, null) { }

    /// <summary>编译时只关联 ILSpy 原始块中的指令。反汇编传入 null，读取整个方法体。</summary>
    internal IlMethodBody(LoadedAssembly assembly, MethodDefinitionHandle method, List<(int Start, int End)>? blocks)
    {
        var metadata = assembly.Metadata;
        var body = assembly.PE.GetMethodBody(metadata.GetMethodDefinition(method).RelativeVirtualAddress);
        MaxStack = body.MaxStack;
        LocalSignature = body.LocalSignature;
        LocalVariablesInitialized = body.LocalVariablesInitialized;
        ExceptionRegions = body.ExceptionRegions;
        var reader = body.GetILReader();
        var sites = ImmutableArray.CreateBuilder<IlInstruction>(reader.Length / 2);
        var references = ImmutableArray.CreateBuilder<IlInstruction>();
        if (blocks == null)
        {
            blockEnds = [];
            ReadSites(reader, metadata, reader.Length, sites, references);
        }
        else
        {
            blockEnds = new int[blocks.Count];
            for (int i = 0; i < blocks.Count; i++)
            {
                var (start, end) = blocks[i];
                reader.Offset = start;
                ReadSites(reader, metadata, end, sites, references);
                blockEnds[i] = sites.Count;
            }
        }
        Instructions = sites.DrainToImmutable();
        ReferenceSites = references.DrainToImmutable();
    }

    private static void ReadSites(BlobReader reader, MetadataReader metadata, int end,
        ImmutableArray<IlInstruction>.Builder sites, ImmutableArray<IlInstruction>.Builder references)
    {
        EntityHandle constraint = default;
        while (reader.Offset < end)
        {
            int offset = reader.Offset;
            var code = reader.DecodeOpCode();
            // ILSpy 还为保留的单字节前缀提供显示名，包括方法末尾孤立的 0xFE。
            if (!Enum.IsDefined(code))
                throw new BadImageFormatException($"Invalid opcode at IL_{offset:X4}.");

            long integer = 0;
            Handle reference = default;
            ImmutableArray<int> targets = default;
            try
            {
                var operand = code.GetOperandType();
                switch (operand)
                {
                    case OperandType.None: break;
                    case OperandType.ShortI: integer = reader.ReadSByte(); break;
                    case OperandType.I or OperandType.ShortR: integer = reader.ReadInt32(); break;
                    case OperandType.I8 or OperandType.R: integer = reader.ReadInt64(); break;
                    case OperandType.ShortVariable or OperandType.Variable:
                        integer = reader.DecodeIndex(code);
                        break;
                    case OperandType.ShortBrTarget or OperandType.BrTarget:
                        // 反汇编器容忍截断，返回哨兵且不推进游标。验证器不能接受这种站点。
                        if (reader.RemainingBytes < code.GetBranchOperandSize()) throw new BadImageFormatException();
                        integer = reader.DecodeBranchTarget(code);
                        break;
                    case OperandType.Switch:
                        // ILSpy 会截短残缺的跳转表，先在游标副本上核对完整长度，避免计数乘法溢出。
                        var header = reader;
                        if (header.ReadUInt32() > header.RemainingBytes / sizeof(int)) throw new BadImageFormatException();
                        targets = [.. reader.DecodeSwitchTargets()];
                        break;
                    case OperandType.String or OperandType.Field or OperandType.Method or OperandType.Type or OperandType.Sig or OperandType.Tok:
                        reference = MetadataTokens.Handle(reader.ReadInt32());
                        if (!Matches(metadata, reference, operand)) throw new BadImageFormatException();
                        break;
                    default:
                        throw new BadImageFormatException();
                }
            }
            catch (Exception error) when (error is BadImageFormatException or ArgumentException)
            {
                throw new BadImageFormatException($"Invalid operand for {code.GetDisplayName()} at IL_{offset:X4}.", error);
            }
            var site = new IlInstruction(offset, code, reader.Offset, integer, targets, reference) { Constraint = constraint };
            sites.Add(site);
            if (site.HasToken) references.Add(site);
            // 前缀只作用于同一块的下一条指令。即使它没有 token，也不能把约束留给更远的调用。
            constraint = code == ILOpCode.Constrained ? site.Entity : default;
        }
    }

    // 同一 MemberRef 表同时容纳字段与方法，须按签名头区分。种类错误会导致依赖解析
    // 指向错误的成员，甚至把另一张表的行号当作当前表的句柄。
    private static bool Matches(MetadataReader metadata, Handle handle, OperandType operand)
    {
        if (handle.IsNil) return false;
        if (operand == OperandType.String)
            return handle.Kind == HandleKind.UserString &&
                MetadataTokens.GetHeapOffset((UserStringHandle)handle) < metadata.GetHeapSize(HeapIndex.UserString);
        if (!MetadataTokens.TryGetTableIndex(handle.Kind, out var table) ||
            MetadataTokens.GetRowNumber((EntityHandle)handle) > metadata.GetTableRowCount(table)) return false;
        return handle.Kind switch
        {
            HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification =>
                operand is OperandType.Type or OperandType.Tok,
            HandleKind.FieldDefinition => operand is OperandType.Field or OperandType.Tok,
            HandleKind.MethodDefinition or HandleKind.MethodSpecification => operand is OperandType.Method or OperandType.Tok,
            HandleKind.MemberReference => operand == OperandType.Tok || operand ==
                (metadata.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field
                    ? OperandType.Field : OperandType.Method),
            HandleKind.StandaloneSignature => operand == OperandType.Sig,
            _ => false
        };
    }
}
