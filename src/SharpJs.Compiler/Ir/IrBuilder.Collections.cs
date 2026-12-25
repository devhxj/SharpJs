using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? CollectionCall(ref LowerContext ctx, IlInstruction insn, bool create)
    {
        if (!TryReadRawCall(ref ctx, insn, out var call) || HasBinding(ref ctx, call)) return null;
        const string list = "System.Collections.Generic.List`1";
        const string dictionary = "System.Collections.Generic.Dictionary`2";
        const string pair = "System.Collections.Generic.KeyValuePair`2";
        const string enumerable = "System.Collections.Generic.IEnumerable`1";
        const string enumerator = "System.Collections.Generic.IEnumerator`1";
        const string linq = "System.Linq.Enumerable";
        var type = call.Parent.DefinitionName;
        var signature = call.Signature;
        var parameters = signature.ParameterTypes;
        var receiver = ReceiverType(ref ctx, true, signature);
        var receiverType = receiver?.DefinitionName.TrimEnd('&');
        bool cursor = type is list + "/Enumerator" or dictionary + "/Enumerator" or enumerator ||
            receiverType is list + "/Enumerator" or dictionary + "/Enumerator" or enumerator ||
            receiver?.Display.Contains("/Enumerator<", StringComparison.Ordinal) == true;
        if (!cursor && !TypePlan.IsFrameworkAssembly(call.Parent.ReferenceAssemblyName ?? "")) return null;
        if (type is "System.IDisposable" or "System.Collections.IEnumerator" && !cursor) return null;

        if (type == list && call.Name == "Find" && parameters is [{ DefinitionName: "System.Predicate`1" }])
        {
            var element = signature.ReturnType;
            if (!PushDefault(ref ctx, insn, element) || !TryPopArgs(ref ctx, insn, 3, out var findArgs)) return false;
            bool copy = TypePlan.IsStructType(ctx.Set, element, ctx.Formatter);
            AddRuntime(ref ctx, RuntimeOp.ListFind, [.. findArgs, LiteralArgument(ref ctx, copy ? 1 : 0)],
                copy ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, element), element, copy);
            return true;
        }

        RuntimeOp? op = (type, call.Name, parameters) switch
        {
            (list or dictionary or enumerable, "GetEnumerator", []) => RuntimeOp.CollectionGetEnumerator,
            (_, "MoveNext", []) when cursor => RuntimeOp.CollectionMoveNext,
            (_, "get_Current", []) when cursor => RuntimeOp.CollectionCurrent,
            (_, "Dispose", []) when cursor => RuntimeOp.CollectionDispose,
            (pair, ".ctor", [_, _]) => RuntimeOp.CollectionKeyValuePairCreate,
            (pair, "get_Key", []) => RuntimeOp.CollectionKeyValuePairKey,
            (pair, "get_Value", []) => RuntimeOp.CollectionKeyValuePairValue,
            (dictionary, "Add", [_, _]) => RuntimeOp.CollectionDictionaryAdd,
            ("System.MemoryExtensions", "Contains", [_, _]) => RuntimeOp.CollectionContainsSpan,
            (linq, "Contains", [_, _]) => RuntimeOp.CollectionContainsEnumerable,
            (linq, "Aggregate", [_, _, { DefinitionName: "System.Func`3" }]) => RuntimeOp.EnumerableAggregate,
            (linq, "FirstOrDefault", [_, { DefinitionName: "System.Func`2" }, _]) => RuntimeOp.EnumerableFirstDefault,
            (linq, "Last", [_]) => RuntimeOp.EnumerableLast,
            (linq, "ToDictionary", [_, _, { DefinitionName: "System.Func`2" }]) => RuntimeOp.EnumerableToDictionary,
            (linq, "SelectMany", [_, { DefinitionName: "System.Func`2" }]) => RuntimeOp.EnumerableSelectMany,
            (linq, "Any", [_, _]) => RuntimeOp.CollectionAny,
            (linq, "Distinct", [_]) => RuntimeOp.CollectionDistinct,
            (linq, "Reverse", [_]) => RuntimeOp.CollectionReverse,
            (linq, "Take", [_, { Display: "int32" }]) => RuntimeOp.CollectionTake,
            ("System.Linq.IGrouping`2", "get_Key", []) => RuntimeOp.CollectionGroupingKey,
            _ => null
        };
        if (op != null) return LowerIntrinsic(ref ctx, insn, call, op.Value, create);

        op = (type, call.Name, parameters) switch
        {
            (list, "Sort", []) or ("System.Array", "Sort", [_]) => RuntimeOp.CollectionSort,
            (linq, "Any", [_]) => RuntimeOp.CollectionAny,
            (linq, "OrderBy" or "OrderByDescending", [_, _]) => RuntimeOp.CollectionOrderBy,
            (linq, "ThenBy" or "ThenByDescending", [_, _]) => RuntimeOp.EnumerableThenBy,
            (linq, "GroupBy", [_, _]) => RuntimeOp.CollectionGroupBy,
            _ => null
        };
        if (op == null) return null;
        if (!TryPopArgs(ref ctx, insn, parameters.Length + (signature.Header.IsInstance ? 1 : 0), out var args)) return false;
        int missing = LiteralArgument(ref ctx, null);
        int[] operands = op switch
        {
            RuntimeOp.CollectionOrderBy => [.. args, missing, LiteralArgument(ref ctx, call.Name == "OrderByDescending" ? 1 : 0)],
            RuntimeOp.EnumerableThenBy => [.. args, missing, LiteralArgument(ref ctx, call.Name == "ThenByDescending" ? 1 : 0)],
            RuntimeOp.CollectionGroupBy => [.. args, missing, missing],
            _ => [.. args, missing]
        };
        var result = signature.ReturnType;
        AddRuntime(ref ctx, op.Value, operands, result.Display == "void" ? null : StackTypeOf(result), result);
        return true;
    }
}
