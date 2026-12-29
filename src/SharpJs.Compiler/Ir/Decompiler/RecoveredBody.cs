using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

internal sealed partial class ILAstTranslation
{
    // 调用的站点、参数展开和源码位置属于 ILSpy 移入的原方法，不能借用入口的同偏移绑定。
    private IrMethod? recoveredInput;
    private IteratorBindings? iterator;
    private bool suspended;

    /// <summary>将 ILSpy 恢复的 MoveNext 正文翻译为可挂起的结构化方法。</summary>
    /// <remarks>返回类型只选择候选协议。属性、正文和挂起点均通过验证后才发布结果，
    /// 否则调用方继续使用原始状态机，不能复用本次尝试生成的局部变量。</remarks>
    internal static StructuredMethodIr? Recover(IrMethod input, StructuredMethodPipeline pipeline, IteratorBindings? bindings,
        out ILAstMethodResult? recovered)
    {
        recovered = null;
        var kind = SuspensionShape.Classify(input.ReturnType).Kind;
        if (kind == null || pipeline.RecoverExport(input, kind.Value, bindings) is not { Function: { } function } result ||
            function.Body is not IL.BlockContainer { Kind: IL.ContainerKind.Normal }) return null;
        // 迭代器包装器会读取全局 Symbol.iterator 或 Symbol.asyncIterator。
        // 同名形参会遮蔽全局绑定，必须保留显式状态机。
        if (kind != StateMachineKind.Async && input.Parameters.Any(p => p.Name == "Symbol")) return null;
        var locals = bindings?.Variables ?? function.Variables.Where(v => v.Kind is IL.VariableKind.Local or IL.VariableKind.StackSlot &&
            v.StackType is IL.StackType.I4 or IL.StackType.I8 or IL.StackType.F4 or IL.StackType.F8 or IL.StackType.Obj).ToArray();
        var returnType = kind == StateMachineKind.Async ? AsyncResultType(input.ReturnType) : TypeInfo.Void;
        // 恢复的 async 方法直接返回结果，沿用入口对 Promise 结果确定的边界表示。
        var returnMarshal = input.ReturnMarshal.PromiseResult ?? MarshallingTable.For(returnType);
        // Boolean task exports expose their normalized completion value both
        // through await and the managed task's $result. A native async function
        // cannot attach state to the promise created by its caller.
        if (returnMarshal.Kind == ValueKind.Boolean) return null;
        var points = function.MoveNextMethod?.MetadataToken is { Kind: HandleKind.MethodDefinition } handle
            ? pipeline.Symbols?.Read(input.Assembly!, (MethodDefinitionHandle)handle) : null;
        var localSlots = bindings?.Locals ?? [.. locals.Select((local, i) =>
        {
            var stack = ScalarRepresentation(local.StackType);
            var type = RecoveredType(stack);
            // F4 和 F8 都提升为 float64，局部槽不额外舍入。
            return new IrLocal(i, type, stack, MarshallingTable.For(type), false, false, false, null);
        })];
        var signature = new MethodSignature(input.DisplayName, false, returnType, returnMarshal,
            input.Parameters, localSlots, [], points);
        var visitor = new ILAstTranslation(result, new BoundMethod(signature), pipeline.Bindings, null)
            { recoveredInput = input, iterator = bindings };
        visitor.target.Suspension = kind;
        for (int i = 0; i < locals.Length; i++)
        {
            var variable = visitor.target.Locals[i];
            variable.StoreCount = locals[i].StoreCount;
            variable.AddressCount = locals[i].AddressCount;
            variable.UsesInitialValue = locals[i].UsesInitialValue;
            visitor.variables.Add(locals[i], variable);
        }
        try
        {
            var tree = visitor.Translate();
            if (!visitor.suspended || tree.Fallback != null) return null;
            for (var i = 0; i < locals.Length; i++)
                if (locals[i].Name is { Length: > 0 } name && !CompilerGeneratedName.IsTemporary(name) &&
                    JsIdentifier.CanBindImport(name) && !JsIdentifier.IsEmitterName(name))
                    tree.Locals[i].Name = name;
            tree.Complete("Native" + kind);
            tree.Decisions.Add("native: " + kind);
            recovered = result;
            return tree;
        }
        catch (Rejected rejected) when (kind == StateMachineKind.Iterator)
        {
            var offset = rejected.Offset is { } il ? $" @IL_{il:X4}" : "";
            throw new StructuredMethodPipeline.TranslationFailure($"{input.DisplayName}{offset} — {rejected.Message}");
        }
        catch (Rejected) { return null; }
    }

    private string Field(IL.LdsFlda field) =>
        StateMachineNativeShape.TryStaticFieldName(recoveredInput!.Assembly, recoveredInput.MethodHandle, field.Field, out var name) &&
            Method.Parameters.All(p => p.Name != name) ? name : throw new Rejected(field, "unverified state-machine field");

    private static BoundBinary Arithmetic(IL.ILInstruction node, IL.BinaryNumericOperator op) =>
        new(StackType.Int32, UncheckedArithmetic(op) ??
            throw new Rejected(node, "unsupported state-machine arithmetic"), false);

    private static BoundLoadStaticField ReadField(string name, IL.StackType type) =>
        new(ScalarRepresentation(type), name, null, false, false, null, false);

    private static BoundStoreStaticField WriteField(string name, IL.StackType type)
    {
        var stack = ScalarRepresentation(type);
        return new(name, name, null, false, false, null, stack, MarshallingTable.For(RecoveredType(stack)), false);
    }

    // 使用已替换的类型实参，保留嵌套泛型的定义句柄。非泛型任务完成时没有结果值。
    private static TypeInfo AsyncResultType(TypeInfo type) =>
        type.Args is [var result] && SuspensionShape.Classify(type).Kind == StateMachineKind.Async
            ? result : TypeInfo.Void;

    private static TypeInfo RecoveredType(StackType stack) => PrimitiveSignature.Decode(stack switch
    {
        StackType.Int32 => PrimitiveTypeCode.Int32,
        StackType.Int64 => PrimitiveTypeCode.Int64,
        StackType.Float64 => PrimitiveTypeCode.Double,
        _ => PrimitiveTypeCode.Object
    });

    private BoundOperation[] RecoveredSite(IL.ILInstruction node) => node switch
    {
        _ when iterator?.Sites.TryGetValue(node, out var site) == true => site.Operations,
        _ when iterator?.Storage.TryGetValue(node, out var storage) == true => storage,
        _ when iterator != null => [],
        IL.BinaryNumericInstruction { CheckForOverflow: false, IsLifted: false, ResultType: IL.StackType.I4 } op =>
            [Arithmetic(op, op.Operator)],
        IL.LdObj { Target: IL.LdsFlda field } => [ReadField(Field(field), node.ResultType)],
        IL.StObj { Target: IL.LdsFlda field } store => [WriteField(Field(field), store.Value.ResultType)],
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
                if (value.ResultType is not (StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.NativeInt or StackType.Object)
                    && !(iterator != null && value.ResultType == StackType.ValueType))
                    throw new Rejected(item, "unsupported yield value type");
                var position = value.Origin ?? Origin(item);
                stores.Add(new StLoc(null, Operation(new BoundSuspend(true), position, value), position));
                suspended = true;
                return true;
            case IL.NumericCompoundAssign { CheckForOverflow: false, IsLifted: false,
                    UnderlyingResultType: IL.StackType.I4, TargetKind: IL.CompoundTargetKind.Address } update:
                var op = Arithmetic(update, update.Operator);
                var right = expressions.Lazy(update.Value);
                var updatePosition = Origin(update);
                if (update.Target is IL.LdLoca local)
                {
                    var variable = Variable(local.Variable);
                    stores.Add(new StLoc(variable, Operation(op, updatePosition, new LdLoc(variable), right), updatePosition));
                }
                else if (update.Target is IL.LdsFlda field)
                {
                    var name = Field(field);
                    var result = Operation(op, updatePosition, Operation(ReadField(name, IL.StackType.I4), updatePosition), right);
                    stores.Add(new StLoc(null, Operation(WriteField(name, IL.StackType.I4), updatePosition, result), updatePosition));
                }
                else throw new Rejected(node, "unverified compound target");
                return true;
            default: return false;
        }
    }
}
