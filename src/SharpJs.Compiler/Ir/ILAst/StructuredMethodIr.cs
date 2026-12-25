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
using System.Diagnostics;
using System.Diagnostics.Metrics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

internal enum VariableKind { Parameter, Local, StackSlot, Merge }

// Independent live ranges may share a metadata local index.
internal sealed class ILVariable(VariableKind kind, StackType type, int index = -1)
{
    public VariableKind Kind { get; } = kind;
    public StackType StackType { get; } = type;
    public int Index { get; } = index;
    public int LoadCount, StoreCount, AddressCount;
    public int? SourceOffset;
    // Recovered writes, including for initializers, steps and conditional stores.
    public List<StLoc>? Definitions;
    public bool IsSingleDefinition => StoreCount == 1 && AddressCount == 0;
    public bool DeclareAtStore, IsCounter, LoopScoped, IsIterationVariable;
    public string? Name;
    public string? SnapshotReason;
}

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
            if (this is ConditionalValue c)
                return DirectFlags | c.Test.Flags | SemanticHelper.CombineBranches(c.WhenTrue.Flags, c.WhenFalse.Flags);
            if (this is LogicalTest or ShortCircuitValue or NullCoalescingValue or NullCoalescingStore)
                return DirectFlags | Children[0].Flags | SemanticHelper.CombineBranches(Children[1].Flags, InstructionFlags.None);
            if (this is OptionalAccess access)
                return DirectFlags | access.Access.Children[0].Flags |
                    SemanticHelper.CombineBranches(access.Access.Flags, InstructionFlags.None);
            var flags = DirectFlags;
            foreach (var child in Children) flags |= child.Flags;
            return flags;
        }
    }

    public bool Reads(ILVariable variable) => this is LdLoc load && load.Variable == variable ||
        Children.Any(child => child.Reads(variable));
}

internal sealed class LdLoc(ILVariable variable, SourcePosition? origin = null) : ILInstruction(variable.StackType, origin)
{
    public ILVariable Variable { get; set; } = variable;
    public bool NonNull { get; set; }
    public string? TestedType { get; set; }
    public bool IsAddress { get; init; }
    public override InstructionFlags DirectFlags => InstructionFlags.MayReadLocals;
}

// Copy at a CIL storage boundary, never on a read through an address.
internal sealed class CopyValue(ILInstruction value, StackType type, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

internal sealed class Instruction(BoundOperation operation, StackType? type, ILInstruction[] children, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public BoundOperation Operation { get; } = operation;
    public override ILInstruction[] Children { get; } = children;
    public override InstructionFlags DirectFlags => Operation switch
    {
        BoundLoadConst or BoundLoadException or BoundUnary => InstructionFlags.None,
        BoundRuntimeCall { Operation: RuntimeOp.MemoryUtf8 or RuntimeOp.MemoryArglist } => InstructionFlags.None,
        BoundBinary { Op: IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Mul or IrBinaryOp.And or IrBinaryOp.Or
            or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn or IrBinaryOp.Ceq
            or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn } => InstructionFlags.None,
        BoundBinary or BoundConv => InstructionFlags.MayThrow,
        BoundSuspend => InstructionFlags.SideEffect | InstructionFlags.ControlFlow | InstructionFlags.MayThrow |
            InstructionFlags.MayReadLocals | InstructionFlags.MayWriteLocals,
        BoundThrow or BoundRethrow => InstructionFlags.MayThrow | InstructionFlags.EndPointUnreachable,
        _ => InstructionFlags.SideEffect | InstructionFlags.MayThrow
    };
}

// The expression body has its own parameter scope. Outer optimizations
// must neither evaluate its conversions now nor inline across this boundary.
internal sealed class ExpressionFactoryValue(string[] parameters, ILInstruction body, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public string[] Parameters { get; } = parameters;
    public override ILInstruction[] Children { get; } = [body];
    public ILInstruction Body => Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect;
}

internal sealed class DelegateValue(BoundLoadFunction method, string typeTag, ILInstruction target, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public BoundLoadFunction Method { get; } = method;
    public string TypeTag { get; } = typeTag;
    public override ILInstruction[] Children { get; } = [target];
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

internal sealed class ComparisonValue(Transfer test) : ILInstruction(StackType.Int32, test.Origin)
{
    public override ILInstruction[] Children { get; } = [test];
    public override InstructionFlags DirectFlags => InstructionFlags.None;
}

// A value-producing region with internal branches. The arrow boundary is
// lexical: it captures this, references and already evaluated arguments.
internal sealed class ContainerValue(MethodStructurer.Flow body, StackType type, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public MethodStructurer.Flow Body { get; } = body;
    public override InstructionFlags DirectFlags => InstructionFlags.SideEffect | InstructionFlags.ControlFlow |
        InstructionFlags.MayThrow | InstructionFlags.MayReadLocals | InstructionFlags.MayWriteLocals;
}

internal sealed class NullableRegion(ILInstruction value, StackType type, SourcePosition? origin) : ILInstruction(type, origin)
{
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class NullableRead(ILInstruction value, StackType type, bool refInput, bool refOutput, SourcePosition? origin)
    : ILInstruction(type, origin)
{
    public bool RefInput { get; } = refInput;
    public bool RefOutput { get; } = refOutput;
    public override ILInstruction[] Children { get; } = [value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow | InstructionFlags.MayThrow | InstructionFlags.SideEffect;
}

internal sealed class OrderedValue(List<StLoc> prefix, ILInstruction value) : ILInstruction(value.ResultType, value.Origin)
{
    public override ILInstruction[] Children { get; } = [.. prefix.Select(s => s.Variable == null ? s.Value : new AssignmentResult(s)), value];
    public override InstructionFlags DirectFlags => InstructionFlags.MayWriteLocals;
}

internal sealed class AssignmentResult(StLoc store) : ILInstruction(store.Variable!.StackType, store.Origin)
{
    public override ILInstruction[] Children { get; } = [store];
    public StLoc Store => (StLoc)Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.MayWriteLocals;
}

internal sealed class NullCoalescingStore(ILInstruction target, ILInstruction value, SourcePosition? origin)
    : ILInstruction(StackType.Object, origin)
{
    public override ILInstruction[] Children { get; } = [target, value];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow | InstructionFlags.SideEffect | InstructionFlags.MayThrow;
}

internal sealed class LogicalTest(Transfer left, Transfer right, bool and, bool rightPositive)
    : ILInstruction(StackType.Int32, left.Origin)
{
    public bool And { get; } = and;
    public bool RightPositive { get; } = rightPositive;
    public override ILInstruction[] Children { get; } = [left, right];
    public Transfer Left => (Transfer)Children[0];
    public Transfer Right => (Transfer)Children[1];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

// The skipped arm produces 0 for AND and 1 for OR. The evaluated right arm
// retains its i4 value, which need not be a normalized Boolean in hand-written IL.
internal sealed class ShortCircuitValue(Transfer test, bool positive, bool and, ILInstruction right)
    : ILInstruction(StackType.Int32, test.Origin)
{
    public bool Positive { get; } = positive;
    public bool And { get; } = and;
    public override ILInstruction[] Children { get; } = [test, right];
    public Transfer Test => (Transfer)Children[0];
    public ILInstruction Right => Children[1];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

// The receiver is evaluated unconditionally. The rest of this access,
// including its arguments, executes only on the non-null path.
internal sealed class OptionalAccess(Instruction access, SourcePosition? origin)
    : ILInstruction(access.ResultType, origin)
{
    public override ILInstruction[] Children { get; } = [access];
    public Instruction Access => (Instruction)Children[0];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class NullCoalescingValue(ILInstruction left, ILInstruction fallback, SourcePosition? origin)
    : ILInstruction(fallback.ResultType ?? left.ResultType, origin)
{
    public override ILInstruction[] Children { get; } = [left, fallback];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

internal sealed class ConditionalValue(Transfer test, ILInstruction yes, ILInstruction no)
    : ILInstruction(yes.ResultType ?? no.ResultType, test.Origin)
{
    public override ILInstruction[] Children { get; } = [test, yes, no];
    public Transfer Test => (Transfer)Children[0];
    public ILInstruction WhenTrue => Children[1];
    public ILInstruction WhenFalse => Children[2];
    public override InstructionFlags DirectFlags => InstructionFlags.ControlFlow;
}

// A null target denotes evaluation for effect, including a popped call result.
internal sealed class StLoc(ILVariable? variable, ILInstruction value, SourcePosition? origin) : ILInstruction(null, origin)
{
    public ILVariable? Variable { get; set; } = variable;
    public override ILInstruction[] Children { get; } = [value];
    public ILInstruction Value => Children[0];
    public override InstructionFlags DirectFlags => Variable is null ? InstructionFlags.None : InstructionFlags.MayWriteLocals;
}

internal sealed class Transfer(TransferKind end, ILInstruction[] children, SourcePosition? origin) : ILInstruction(null, origin)
{
    public TransferKind End { get; } = end;
    public override ILInstruction[] Children { get; } = children;
    public override InstructionFlags DirectFlags => InstructionFlags.MayBranch;
}

internal sealed class ILBlock(List<StLoc> statements, Transfer exit)
{
    public List<StLoc> Statements { get; } = statements;
    public Transfer Exit { get; set; } = exit;
    public bool Terminates => Statements.LastOrDefault()?.Value is Instruction { Operation: BoundThrow or BoundRethrow or BoundEndFilter or BoundEndFinally };
}

internal sealed class StructuredMethodIr(MethodSignature method, CancellationToken cancellation = default)
{
    public CancellationToken Cancellation => cancellation;
    public int Revisited, Rewrites;
    public List<string> Decisions { get; } = [];
    public BindingFacts? Bindings { get; init; }
    public MethodSignature Method { get; } = method;
    internal StateMachineKind? Suspension { get; set; }
    internal string[] TranslatedNodes { get; set; } = [];
    public ILVariable[] Parameters { get; } = method.Parameters.Select(p =>
        new ILVariable(VariableKind.Parameter, p.StackType, p.Index) { Name = p.Name }).ToArray();
    // The prefix preserves metadata indexing for address targets. Split ranges
    // are appended, and cannot be the target of an address operation.
    public List<ILVariable> Locals { get; } = [.. method.Locals.Select(l => new ILVariable(VariableKind.Local, l.StackType, l.Index))];
    public List<ILVariable> Merges { get; } = [];
    public List<ILBlock> Blocks { get; } = [];
    public List<ILVariable> Temporaries { get; } = [];
    public int? CapturedLocal;
    public MethodStructurer.Flow? Body;
    public string? Fallback;
    public int? FallbackOffset;
    public List<string> Stages { get; } = [];
    // Opt-in measurements never enter MethodTranslation or printed output.
    private static readonly Meter Meter = new("SharpJs.Compiler.ILAst");
    private static readonly Histogram<double> Duration = Meter.CreateHistogram<double>("sharpjs.stage.duration", "ms");
    internal static long StartMeasurement() => Duration.Enabled ? Stopwatch.GetTimestamp() : 0;
    internal static void RecordMeasurement(string stage, long start)
    {
        if (start != 0) Duration.Record(Stopwatch.GetElapsedTime(start).TotalMilliseconds,
            new KeyValuePair<string, object?>("stage", stage));
    }
    private long _start = StartMeasurement();
    public void Complete(string stage)
    {
        Stages.Add(stage);
        if (_start == 0) return;
        RecordMeasurement(stage, _start);
        _start = Stopwatch.GetTimestamp();
    }

    public string Describe() => $"{Method.DisplayName} @IL_0000 " +
        $"{Fallback ?? Body?.GetType().Name ?? "protected"} blocks={Blocks.Count} merges={Merges.Count} spills={Temporaries.Count}";
}
