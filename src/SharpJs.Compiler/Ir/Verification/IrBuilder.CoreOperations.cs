using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>解析需要保留栈表示的运行时调用。显式成员绑定和宿主操作已在调用方处理。</summary>
    private static bool? CoreOperation(ref LowerContext ctx, RuntimeOp? operation,
        MethodSignature<TypeInfo> method, bool virtualCall)
    {
        if (operation is not { } op) return null;
        // Object.ToString 的非虚调用要保留基实现，constrained. 的值还需要按实际类型分派。
        if (op == RuntimeOp.ObjectString)
        {
            if (!virtualCall) return null;
            if (ctx.ConstrainedType is { } receiver)
            {
                // 闭合接收者绑定已优先处理。原语按实际类型格式化，用户值类型继续解析自己的重写。
                if (NullableTypeInfo.TryGetUnderlying(ctx.Set, receiver, out var payload))
                {
                    var address = ctx.Pop();
                    AddRuntime(ref ctx, RuntimeOp.ValueToString,
                        [address, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(payload))], StackType.Object, method.ReturnType);
                    return true;
                }
                if (!TypeFacts.IsValueType(ctx.Set, receiver, ctx.Formatter))
                {
                    // 引用类型 T 的 constrained. 持有对象所在的地址。ObjectString 在调用时读取
                    // 该地址并走 Object 的虚槽，保留派生重写、字符串以及空接收者的异常。
                    var address = ctx.Pop();
                    AddRuntime(ref ctx, RuntimeOp.ObjectString, [address], StackType.Object, method.ReturnType);
                    return true;
                }
                if (!TypeFacts.IsPrimitiveValueType(receiver)) return null;
                var value = ctx.Pop(out var state);
                value = ScalarReceiver(ref ctx, value, state, receiver);
                AddRuntime(ref ctx, RuntimeOp.PrimitiveString, [value, LiteralArgument(ref ctx, TypeFacts.RuntimeTypeTag(receiver))],
                    StackType.Object, method.ReturnType);
                return true;
            }
        }
        var slots = ctx.PopArguments(ArgumentCount(method));
        StackType? result = method.ReturnType == TypeInfo.Void ? null : StorageStack(ctx.Formatter, method.ReturnType);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ? ctx.Push(result.Value, exactType: method.ReturnType) : null,
            result, op, [.. slots]));
        return true;
    }
}
