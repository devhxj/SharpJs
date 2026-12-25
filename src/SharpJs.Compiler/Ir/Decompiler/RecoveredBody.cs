using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    // Recovered offsets refer to MoveNext, never to the entry method. Bind
    // the proven subset by ILSpy operand identity and closed type instead of
    // looking up coincident offsets in the entry method's verification table.
    private IrMethod? recoveredInput;
    private bool suspended;
    private static readonly TypeInfo IntType = new("int32", TypeSource.Other);
    private static readonly MarshalSpec IntMarshal = MarshallingTable.For(IntType);
    private static readonly TypeInfo Int64Type = new("int64", TypeSource.Other);
    private static readonly TypeInfo Float64Type = new("float64", TypeSource.Other);
    private static readonly TypeInfo ObjectType = new("object", TypeSource.Other);
    private static readonly TypeInfo NativeIntType = new("native int", TypeSource.Other);

    internal static StructuredMethodIr? Recover(IrMethod input, StructuredMethodPipeline pipeline,
        out ILAstMethodResult? recovered)
    {
        recovered = null;
        var returnDisplay = input.ReturnType.Display;
        var kind = returnDisplay switch
        {
            "System.Threading.Tasks.Task" or "System.Threading.Tasks.ValueTask" => StateMachineKind.Async,
            _ when returnDisplay.StartsWith("System.Threading.Tasks.Task<", StringComparison.Ordinal) ||
                returnDisplay.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal) => StateMachineKind.Async,
            _ when returnDisplay.StartsWith("System.Collections.Generic.IEnumerator<", StringComparison.Ordinal) ||
                returnDisplay.StartsWith("System.Collections.Generic.IEnumerable<", StringComparison.Ordinal) => StateMachineKind.Iterator,
            _ when returnDisplay.StartsWith("System.Collections.Generic.IAsyncEnumerator<", StringComparison.Ordinal) ||
                returnDisplay.StartsWith("System.Collections.Generic.IAsyncEnumerable<", StringComparison.Ordinal) => StateMachineKind.AsyncIterator,
            _ => (StateMachineKind?)null
        };
        if (kind == null || pipeline.RecoverExport(input, kind.Value) is not { Function: { } function } result ||
            function.Body is not IL.BlockContainer { Kind: IL.ContainerKind.Normal }) return null;
        if (kind != StateMachineKind.Async && input.Parameters.Any(p => p.Name == "Symbol")) return null;
        var locals = function.Variables.Where(v => v.Kind is IL.VariableKind.Local or IL.VariableKind.StackSlot &&
            v.StackType is IL.StackType.I4 or IL.StackType.I8 or IL.StackType.F4 or IL.StackType.F8 or IL.StackType.Obj).ToArray();
        var returnType = kind == StateMachineKind.Async ? AsyncResultType(input) : TypeInfo.Void;
        // Boolean task exports expose their normalized completion value both
        // through await and the managed task's $result. A native async function
        // cannot attach state to the promise created by its caller.
        if (MarshallingTable.For(returnType).Kind == ValueKind.Boolean) return null;
        var points = function.MoveNextMethod?.MetadataToken is { Kind: HandleKind.MethodDefinition } handle
            ? pipeline.Symbols?.Read(input.Assembly!, (MethodDefinitionHandle)handle) : null;
        var localSlots = new IrLocal[locals.Length];
        for (var i = 0; i < locals.Length; i++)
        {
            var mapped = MapLocalType(locals[i].StackType);
            localSlots[i] = new IrLocal(i, mapped.Type, mapped.Stack, mapped.Marshal, false, false, mapped.Type.Display == "float32", null);
        }
        var signature = new MethodSignature(input.DisplayName, false, returnType, MarshallingTable.For(returnType),
            input.Parameters, [.. localSlots], [], points);
        var visitor = new ILAstTranslation(result, new BoundMethod(signature), pipeline.Bindings, null) { recoveredInput = input };
        visitor.target.Suspension = kind;
        for (int i = 0; i < locals.Length; i++)
        {
            var variable = visitor.target.Locals[i];
            variable.StoreCount = locals[i].StoreCount + locals[i].AddressCount;
            visitor.variables.Add(locals[i], variable);
        }
        try
        {
            var tree = visitor.Translate();
            if (!visitor.suspended || tree.Fallback != null) return null;
            for (var i = 0; i < locals.Length; i++)
                if (locals[i].Name is { Length: > 0 } name && !name.StartsWith("CS$", StringComparison.Ordinal) &&
                    JsIdentifier.CanBindImport(name) && !JsIdentifier.IsEmitterName(name))
                    tree.Locals[i].Name = name;
            tree.Complete("Native" + kind);
            tree.Decisions.Add("native: " + kind);
            recovered = result;
            return tree;
        }
        catch (Rejected) { return null; }
    }

    private string Field(IL.LdsFlda field) =>
        StateMachineNativeShape.TryStaticFieldName(recoveredInput!.Assembly, recoveredInput.MethodHandle, field.Field, out var name) &&
            Method.Parameters.All(p => p.Name != name) ? name : throw new Rejected(field, "unverified state-machine field");

    private static BoundBinary Arithmetic(IL.ILInstruction node, IL.BinaryNumericOperator op) =>
        new(StackType.Int32, op switch
        {
            IL.BinaryNumericOperator.Add => IrBinaryOp.Add,
            IL.BinaryNumericOperator.Sub => IrBinaryOp.Sub,
            IL.BinaryNumericOperator.Mul => IrBinaryOp.Mul,
            IL.BinaryNumericOperator.BitAnd => IrBinaryOp.And,
            IL.BinaryNumericOperator.BitOr => IrBinaryOp.Or,
            IL.BinaryNumericOperator.BitXor => IrBinaryOp.Xor,
            _ => throw new Rejected(node, "unsupported state-machine arithmetic")
        }, false);

    private static BoundLoadStaticField ReadField(string name, IL.StackType type) =>
        new(StackTypeOf(type), name, null, false, false, null, false);
    private static BoundStoreStaticField WriteField(string name, IL.StackType type) =>
        new(name, name, null, false, false, null, StackTypeOf(type), MarshalOf(type), false);

    private static StackType StackTypeOf(IL.StackType type) => type switch
    {
        IL.StackType.I4 => StackType.Int32,
        IL.StackType.I8 => StackType.Int64,
        IL.StackType.F8 => StackType.Float64,
        IL.StackType.Obj or IL.StackType.Ref => StackType.Object,
        IL.StackType.F4 => StackType.Float64,
        _ => StackType.Object
    };

    private static MarshalSpec MarshalOf(IL.StackType type) => MapLocalType(type).Marshal;

    private static TypeInfo AsyncResultType(IrMethod input)
    {
        var display = input.ReturnType.Display;
        if (!display.StartsWith("System.Threading.Tasks.Task<", StringComparison.Ordinal) &&
            !display.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal)) return TypeInfo.Void;
        if (input.ReturnType.Args.Length == 1) return input.ReturnType.Args[0];
        var open = display.IndexOf('<') + 1;
        var close = display.LastIndexOf('>');
        return open > 0 && close > open
            ? new TypeInfo(display[open..close].Trim(), TypeSource.Other)
            : TypeInfo.Void;
    }

    private static (TypeInfo Type, StackType Stack, MarshalSpec Marshal) MapLocalType(IL.StackType type) => type switch
    {
        IL.StackType.I4 => (IntType, StackType.Int32, IntMarshal),
        IL.StackType.I8 => (Int64Type, StackType.Int64, MarshallingTable.For(Int64Type)),
        IL.StackType.F4 or IL.StackType.F8 => (Float64Type, StackType.Float64, MarshallingTable.For(Float64Type)),
        IL.StackType.Obj => (ObjectType, StackType.Object, MarshallingTable.For(ObjectType)),
        IL.StackType.Ref => (ObjectType, StackType.Object, MarshallingTable.For(ObjectType)),
        _ => (ObjectType, StackType.Object, MarshallingTable.For(ObjectType))
    };

    private BoundOperation[] RecoveredSite(IL.ILInstruction node) => node switch
    {
        IL.BinaryNumericInstruction { CheckForOverflow: false, IsLifted: false, ResultType: IL.StackType.I4 } op =>
            [Arithmetic(op, op.Operator)],
        IL.LdObj { Target: IL.LdsFlda field } => [ReadField(Field(field), node.ResultType)],
        IL.StObj { Target: IL.LdsFlda field } => [WriteField(Field(field), ((IL.StObj)node).Value.ResultType)],
        _ => []
    };

    // A suspension is an observable effect and an ordering barrier. All other
    // statements, including loops and finally, use the ordinary Flow visitor.
    private bool SuspensionEffect(IL.ILInstruction node, List<StLoc> stores)
    {
        switch (node)
        {
            case IL.Await step when target.Suspension != StateMachineKind.Iterator &&
                StateMachineNativeShape.TaskYieldCall(step.Value) is { } call:
                var origin = Origin(call) ?? Origin(step.Value) ?? Origin(step);
                stores.Add(new StLoc(null, Operation(new BoundSuspend(false), origin), origin));
                suspended = true;
                return true;
            case IL.YieldReturn item when target.Suspension != StateMachineKind.Async:
                var value = expressions.Read(item.Value, stores);
                if (value.ResultType is not (StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.NativeInt or StackType.Object))
                    throw new Rejected(item, "unsupported yield value type");
                var position = value.Origin ?? Origin(item);
                stores.Add(new StLoc(null, Operation(new BoundSuspend(true), position, value), position));
                suspended = true;
                return true;
            case IL.NumericCompoundAssign { CheckForOverflow: false, IsLifted: false,
                    UnderlyingResultType: IL.StackType.I4, TargetKind: IL.CompoundTargetKind.Address } update:
                var op = Arithmetic(update, update.Operator);
                var right = expressions.Lazy(update.Value);
                if (update.Target is IL.LdLoca local)
                {
                    var variable = Variable(local.Variable);
                    stores.Add(new StLoc(variable, Operation(op, Origin(update), new LdLoc(variable), right), Origin(update)));
                }
                else if (update.Target is IL.LdsFlda field)
                {
                    var name = Field(field);
                    var result = Operation(op, null, Operation(ReadField(name, IL.StackType.I4), null), right);
                    stores.Add(new StLoc(null, Operation(WriteField(name, IL.StackType.I4), null, result), null));
                }
                else throw new Rejected(node, "unverified compound target");
                return true;
            default: return false;
        }
    }
}
