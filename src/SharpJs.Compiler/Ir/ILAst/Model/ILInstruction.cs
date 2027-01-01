#nullable enable
// Copyright (c) 2014 Daniel Grunwald
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// SharpJs adaptation of ILVariable, ILInstruction and Block. See LICENSE and README.md.
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>目标指令携带验证后的结果类型、来源位置和按求值顺序排列的操作数。</summary>
/// <remarks>
/// 变换可原地替换 Children 中的节点。DirectFlags 只描述本指令，Flags 每次读取都合并当前子树。
/// 短路操作数可能不执行，因此不能直接合并各分支的不可达标记。
/// </remarks>
internal abstract class ILInstruction(StackType? type, SourcePosition? origin)
{
    public StackType? ResultType { get; } = type;
    public SourcePosition? Origin { get; set; } = origin;
    public virtual ILInstruction[] Children => [];
    public abstract InstructionFlags DirectFlags { get; }
    public InstructionFlags Flags
    {
        get
        {
            // 用作值的比较只选择子表达式，不再跳出当前语句。仍完整保留测试操作数的跳转、
            // 调用和异常标记，不能简单地从整棵树中去掉 MayBranch。
            if (this is ComparisonValue) return DirectFlags | Children[0].OperandFlags;
            if (this is ConditionalValue c)
                return DirectFlags | c.Test.OperandFlags | SemanticHelper.CombineBranches(c.WhenTrue.Flags, c.WhenFalse.Flags);
            if (this is LogicalTest or ShortCircuitValue)
                return DirectFlags | Children[0].OperandFlags | SemanticHelper.CombineBranches(
                    this is LogicalTest ? Children[1].OperandFlags : Children[1].Flags, InstructionFlags.None);
            if (this is NullCoalescingValue or NullCoalescingStore)
                return DirectFlags | Children[0].Flags | SemanticHelper.CombineBranches(Children[1].Flags, InstructionFlags.None);
            if (this is OptionalAccess access)
                return DirectFlags | access.Access.Children[0].Flags |
                    SemanticHelper.CombineBranches(access.Access.Flags, InstructionFlags.None);
            return DirectFlags | OperandFlags;
        }
    }

    private InstructionFlags OperandFlags
    {
        get
        {
            var flags = InstructionFlags.None;
            foreach (var child in Children) flags |= child.Flags;
            return flags;
        }
    }

    public bool Reads(ILVariable variable)
    {
        if (this is LdLoc load) return load.Variable == variable;
        if (this is ContainerValue region) return SemanticHelper.Reads(region, variable);
        foreach (var child in Children)
            if (child.Reads(variable)) return true;
        return false;
    }
}

/// <summary>按变量身份读取值或地址。非空和类型证明仅在声明分析访问过的当前使用点成立。</summary>
internal sealed class LdLoc(ILVariable variable, SourcePosition? origin = null) : ILInstruction(variable.StackType, origin)
{
    public ILVariable Variable { get; set; } = variable;
    public bool NonNull { get; set; }
    /// <summary>此读取在所有分支完成赋值之后，且不会再遇到该槽的另一写点。赋值本身仍可能是 null。</summary>
    public bool AfterJoin { get; set; }
    public string? TestedType { get; set; }
    public bool IsAddress { get; init; }
    public override InstructionFlags DirectFlags => InstructionFlags.MayReadLocals;
}

/// <summary>在 CIL 存储边界隔离值类型副本。经由地址读取时必须保留对原存储的访问。</summary>
internal sealed class CopyValue(ILInstruction value, StackType type, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

/// <summary>承载一个已绑定的操作。未证明安全的操作一律保留副作用和可能抛出的异常。</summary>
internal sealed class Instruction(BoundOperation operation, StackType? type, ILInstruction[] children, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public BoundOperation Operation { get; private set; } = operation;
    /// <summary>替换整型表达式时保留原指令的源码位置。</summary>
    internal static Instruction Int32(int value, ILInstruction site) =>
        new(new BoundLoadConst(StackType.Int32, value), StackType.Int32, [], site.Origin);
    /// <summary>只有已验证结果协议的改写才可承诺引用结果非空。</summary>
    internal bool NonNullResult { get; set; }

    /// <summary>只有对象的绑定能随声明一起捕获。结构体内部指针必须跟随外层引用的写回。</summary>
    internal ILVariable? StableFieldReceiver => Operation is BoundMakeFieldRef
        { ReceiverIsByRef: false, ReceiverIsValueType: false } &&
        Children is [LdLoc { IsAddress: false, Variable: { StableObject: true } owner }] &&
        (owner.Kind == VariableKind.Parameter || owner.DeclareAtStore) ? owner : null;

    /// <summary>只有从局部、参数或 this 开始的结构体字段链可安全地重复取址。</summary>
    internal bool HasDirectStructStorage => Operation switch
    {
        BoundMakeRef { NeedsClone: true, Target: IrThisReferenceTarget } => true,
        BoundMakeRef { ValueStorage: StackType.ValueType, Target: IrLocalReferenceTarget or IrParameterReferenceTarget } => true,
        BoundMakeFieldRef { ReceiverIsByRef: true, ValueStorage: StackType.ValueType } =>
            Children is [Instruction { HasDirectStructStorage: true }],
        _ => false
    };

    /// <summary>借用取址点的存储，保留接收者和所有下标的求值。只能丢弃编译器附加的写入常量。</summary>
    internal Instruction? ImmediateRead(StackType type)
    {
        if (Operation is BoundRuntimeCall { StorageRead: { } read, DispatchSlot: null })
        {
            for (int i = read.Arity; i < Children.Length; i++)
                if (Children[i] is not Instruction { Operation: BoundLoadConst }) return null;
            var arguments = read.Arity == Children.Length ? Children : Children[..read.Arity];
            return new Instruction(new BoundRuntimeCall(type, read.Operation, read.Arity, false), type, arguments, Origin);
        }
        return Operation.ImmediateRead(type) is { } load ? new Instruction(load, load.Representation, Children, Origin) : null;
    }

    /// <summary>按绑定阶段给出的参数索引构造展开步骤。负索引引用同一作用域内已经求值的步骤。</summary>
    /// <remarks>直接调用与方法指针共用此投影。调用方决定中间值保存在哪个词法作用域。
    /// ILSpy 变换改变原始实参时返回空值，由调用方拒绝本次恢复。</remarks>
    internal static ILInstruction? ExpandStep(BoundOperation operation, ReadOnlySpan<int> indices,
        ReadOnlySpan<ILInstruction> inputs, ReadOnlySpan<ILInstruction> previous, SourcePosition? origin, int inputStart = 0)
    {
        var arguments = new ILInstruction[indices.Length];
        for (int i = 0; i < indices.Length; i++)
        {
            var index = indices[i];
            // 只有原始参数受已消去的接收者影响。负索引始终指向同一展开中的前序操作。
            if (index < 0)
            {
                if (~index >= previous.Length) return null;
                arguments[i] = previous[~index];
            }
            else
            {
                if ((uint)(index - inputStart) >= (uint)inputs.Length) return null;
                arguments[i] = inputs[index - inputStart];
            }
        }
        return operation is BoundCopy ? arguments[0] : new Instruction(operation, operation.Representation, arguments, origin);
    }

    /// <summary>保留原调用的子项、返回表示和来源。词法树与控制流出口可能引用同一指令。</summary>
    internal void InlineCall(Bindings.InlineTemplate template, Range? operands = null)
    {
        var call = (BoundCall)Operation;
        if (operands is { } range) arguments = Children[range];
        Operation = call with { Target = new IrInlineCallTarget(template), Arity = Children.Length };
    }

    /// <summary>原位替换已绑定操作，保持词法树与控制流出口引用的指令身份及结果约定。</summary>
    internal void Rewrite(BoundOperation updated, ILInstruction[]? operands = null)
    {
        if (updated.OperandCount != (operands ?? Children).Length || updated.Representation != Operation.Representation)
            throw new InvalidOperationException("Instruction rewrite has an inconsistent operand count or result representation.");
        if (operands != null) arguments = operands;
        Operation = updated;
    }

    private ILInstruction[] arguments = children;
    public override ILInstruction[] Children => arguments;
    public override InstructionFlags DirectFlags => Operation switch
    {
        BoundLoadConst or BoundLoadException or BoundUnary => InstructionFlags.None,
        BoundCapture { Access: CaptureAccess.Load, ReadOnly: true } => InstructionFlags.MayReadLocals,
        // 可原位更新的局部结构体只需选定位置。可替换的表示仍保留快照边界，静态字段可能触发 .cctor。
        BoundMakeRef { Target: IrThisReferenceTarget } => InstructionFlags.None,
        BoundMakeRef or BoundMakeFieldRef when HasDirectStructStorage => InstructionFlags.None,
        BoundRuntimeCall { Operation: RuntimeOp.MemoryUtf8 or RuntimeOp.MemoryArglist } => InstructionFlags.None,
        // 直接持有可空值时只检查空状态。真实地址可能有 getter，默认实参本身的标记仍由 Children 合并。
        BoundRuntimeCall { Operation: RuntimeOp.NullableHasValue or RuntimeOp.NullableDefault,
            DispatchSlot: null, CloneReturn: false } when Children is [{ ResultType: StackType.Object }, ..] => InstructionFlags.None,
        BoundBinary { Op: IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Mul or IrBinaryOp.And or IrBinaryOp.Or
            or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn or IrBinaryOp.Ceq
            or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn } => InstructionFlags.None,
        // i4 到原生整数的扩展也不会抛出。转换本身只需排除受检指令，输入的异常仍由 Children 保留。
        BoundConv { SourceType: StackType.Int32 } c when !NumericConversion.For(c.Kind).Overflow => InstructionFlags.None,
        BoundBinary or BoundConv => InstructionFlags.MayThrow,
        BoundSuspend => InstructionFlags.SideEffect | InstructionFlags.ControlFlow | InstructionFlags.MayThrow |
            InstructionFlags.MayReadLocals | InstructionFlags.MayWriteLocals,
        BoundThrow or BoundRethrow => InstructionFlags.MayThrow | InstructionFlags.EndPointUnreachable,
        _ => InstructionFlags.SideEffect | InstructionFlags.MayThrow
    };
}

/// <summary>保存一次赋值。目标为空时仍须求值，例如调用结果被 pop 丢弃时。</summary>
internal sealed class StLoc(ILVariable? variable, ILInstruction value, SourcePosition? origin) : ILInstruction(null, origin)
{
    public ILVariable? Variable { get; set; } = variable;
    public override ILInstruction[] Children { get; } = [value];
    public ILInstruction Value => Children[0];
    public override InstructionFlags DirectFlags => Variable is null ? InstructionFlags.None : InstructionFlags.MayWriteLocals;
}

/// <summary>将已验证的出口种类与当前操作数绑定，供分支、循环和返回共用。</summary>
internal sealed class Transfer(TransferKind end, ILInstruction[] children, SourcePosition? origin) : ILInstruction(null, origin)
{
    public TransferKind End { get; } = end;
    public override ILInstruction[] Children { get; } = children;
    public override InstructionFlags DirectFlags => InstructionFlags.MayBranch;

    /// <summary>ILSpy 有时先把比较物化为 0/1 再反向测试。沿每次测试的极性还原真实条件。</summary>
    internal (Transfer Test, bool Positive) UnderlyingCondition(bool positive)
    {
        var test = this;
        while (test is { End: Predicate predicate, Children: [ComparisonValue { Children: [Transfer inner] }] })
        {
            positive = predicate.BranchWhenTrue == positive;
            test = inner;
        }
        return (test, positive);
    }
}
