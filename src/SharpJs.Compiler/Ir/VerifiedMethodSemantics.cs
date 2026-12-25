using System.Collections.Immutable;

namespace SharpJs.Compiler.Ir;

/// <summary>
/// Read-only semantic view over a verified method. This boundary translates
/// typed stack-slot blocks and IrOp nodes into slot-free facts. Downstream
/// analyses consume this view instead of the verification graph.
/// </summary>
internal readonly struct VerifiedMethodSemantics
{
    private readonly IrMethod _method;

    private VerifiedMethodSemantics(IrMethod method) => _method = method;

    internal static VerifiedMethodSemantics Read(IrMethod method) =>
        new(method ?? throw new ArgumentNullException(nameof(method)));

    internal int BlockCount => _method.Blocks.Length;

    internal ImmutableArray<IrExceptionRegion> ExceptionRegions => _method.ExceptionRegions;

    internal VerifiedBlockList Blocks => new(_method.Blocks);

    internal bool TryGetBlock(int id, out VerifiedBlockSemantics block)
    {
        var blocks = _method.Blocks;
        if ((uint)id < blocks.Length && blocks[id].Id == id)
        {
            block = new VerifiedBlockSemantics(blocks[id]);
            return true;
        }
        for (int i = 0; i < blocks.Length; i++)
        {
            if (blocks[i].Id != id) continue;
            block = new VerifiedBlockSemantics(blocks[i]);
            return true;
        }
        block = default;
        return false;
    }

    internal VerifiedBlockSemantics Block(int id) =>
        TryGetBlock(id, out var block)
            ? block
            : throw new InvalidOperationException($"Verified block B{id} does not exist.");

    internal bool BlockStartsInRange(int blockId, int start, int end) =>
        TryGetBlock(blockId, out var block) && block.StartOffset >= start && block.StartOffset < end;

    internal int? LineAt(int offset) => _method.Symbols?.At(offset)?.Line;

    internal VerifiedBindingFacts ReadBindingFacts() => VerifiedBindingFacts.Read(_method);
}

/// <summary>A zero-allocation enumeration of verified blocks.</summary>
internal readonly struct VerifiedBlockList(ImmutableArray<IrBlock> blocks)
{
    internal int Length => blocks.IsDefault ? 0 : blocks.Length;

    internal VerifiedBlockSemantics this[int index] => new(blocks[index]);

    public VerifiedBlockEnumerator GetEnumerator() => new(blocks);
}

internal struct VerifiedBlockEnumerator(ImmutableArray<IrBlock> blocks)
{
    private int _index = -1;

    public VerifiedBlockSemantics Current => new(blocks[_index]);

    public bool MoveNext()
    {
        _index++;
        return !blocks.IsDefaultOrEmpty && _index < blocks.Length;
    }
}

/// <summary>
/// A semantic block view. Operations and the terminator are projected on
/// demand, so consumers do not allocate a second copy of the CFG.
/// </summary>
internal readonly struct VerifiedBlockSemantics(IrBlock block)
{
    internal int Id => block.Id;

    internal int StartOffset => block.StartOffset;

    internal int OperationCount => block.Ops.Length;

    internal VerifiedOperationList Operations => new(block);

    // Ignore arithmetic, copies and storage on the common protocol scan.
    // Bind only observations that can actually create a protocol site.
    internal BoundOperation? ProtocolAt(int index) => block.Ops[index] is
        IrRuntimeCall or IrEndFilter or IrEndFinally or IrRethrow or IrThrow or IrCall ? OperationAt(index) : null;

    internal BoundOperation OperationAt(int index) => BoundOperation.Bind(block.Ops[index]);

    internal int InstructionOffsetAt(int index) =>
        block.InstructionOffsets is { } offsets && (uint)index < (uint)offsets.Length
            ? offsets[index]
            : block.StartOffset;

    internal int? OriginLineAt(int index) =>
        block.Origins is { } origins && (uint)index < (uint)origins.Length
            ? origins[index]?.Line
            : null;

    internal int TerminatorOffset => block.TerminatorOffset ?? block.StartOffset;

    internal int? TerminatorLine => block.TerminatorOrigin?.Line;

    internal VerifiedTransfer Transfer => VerifiedTransfer.From(block.Terminator);
}

/// <summary>Projects verified operations on demand.</summary>
internal readonly struct VerifiedOperationList(IrBlock block)
{
    internal int Length => block.Ops.Length;

    internal BoundOperation this[int index] => BoundOperation.Bind(block.Ops[index]);

    public VerifiedOperationEnumerator GetEnumerator() => new(block);
}

internal struct VerifiedOperationEnumerator(IrBlock block)
{
    private int _index = -1;

    public BoundOperation Current => BoundOperation.Bind(block.Ops[_index]);

    public bool MoveNext()
    {
        _index++;
        return (uint)_index < (uint)block.Ops.Length;
    }
}

internal enum VerifiedTransferKind
{
    Other,
    Return,
    Jump,
    Leave,
    Branch,
    Compare,
    Switch,
}

/// <summary>Semantic terminator facts without stack-slot operands.</summary>
internal readonly record struct VerifiedTransfer
{
    internal VerifiedTransferKind Kind { get; init; }
    internal bool BranchWhenTrue { get; init; }
    internal bool HasValue { get; init; }
    internal int TargetBlockId { get; init; }
    internal int TrueBlockId { get; init; }
    internal int FalseBlockId { get; init; }
    internal int LeaveOffset { get; init; }
    internal StackType ConditionType { get; init; }
    internal StackType OperandType { get; init; }
    internal IrCmpKind CompareKind { get; init; }
    internal ImmutableArray<int> SwitchTargets { get; init; }
    internal int FallthroughBlockId { get; init; }

    internal static VerifiedTransfer From(IrTerminator terminator) => terminator switch
    {
        IrReturn value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Return,
            HasValue = value.ValueSlot is not null,
        },
        IrJump value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Jump,
            TargetBlockId = value.TargetBlockId,
        },
        IrLeave value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Leave,
            TargetBlockId = value.TargetBlockId,
            LeaveOffset = value.LeaveOffset,
        },
        IrBranchIf value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Branch,
            BranchWhenTrue = value.BranchWhenTrue,
            TrueBlockId = value.TrueBlockId,
            FalseBlockId = value.FalseBlockId,
            ConditionType = value.ConditionType,
        },
        IrBranchCmp value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Compare,
            TrueBlockId = value.TrueBlockId,
            FalseBlockId = value.FalseBlockId,
            OperandType = value.OperandType,
            CompareKind = value.Kind,
        },
        IrSwitch value => new VerifiedTransfer
        {
            Kind = VerifiedTransferKind.Switch,
            SwitchTargets = value.TargetBlockIds,
            FallthroughBlockId = value.FallthroughBlockId,
        },
        _ => new VerifiedTransfer { Kind = VerifiedTransferKind.Other },
    };
}
