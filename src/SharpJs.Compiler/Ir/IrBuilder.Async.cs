using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool? AsyncCall(ref LowerContext ctx, IlInstruction instruction, bool create)
    {
        if (!TryReadRawCall(ref ctx, instruction, out var call) ||
            !TypePlan.IsFrameworkAssembly(call.Parent.ReferenceAssemblyName ?? "") || HasBinding(ref ctx, call))
            return null;

        const string token = "System.Threading.CancellationToken";
        const string source = "System.Threading.CancellationTokenSource";
        const string registration = "System.Threading.CancellationTokenRegistration";
        const string task = "System.Threading.Tasks.Task";
        var signature = call.Signature;
        var owner = call.Parent.Display;
        if (MethodDispatch.IsConfiguredAsyncCall(call.Parent, call.Name) &&
            call.Parent.Args is [var element] && signature.ParameterTypes.IsEmpty)
        {
            if (!TryPopArgs(ref ctx, instruction, 1, out var args)) return false;
            int slot = LiteralArgument(ref ctx, MethodDispatch.AsyncSlot(ctx.Set, element, call.Name));
            var op = call.Name == "GetAsyncEnumerator" ? RuntimeOp.ConfiguredEnumerator : RuntimeOp.ConfiguredEnumeratorCall;
            var result = signature.ReturnType;
            AddRuntime(ref ctx, op, [.. args, slot], StorageStack(ctx.Set, ctx.Formatter, result), result);
            return true;
        }
        if (owner == "System.IDisposable" && call.Name == "Dispose")
            owner = ReceiverType(ref ctx, true, signature)?.Display.TrimEnd('&') ?? owner;
        RuntimeOp? operation = (owner, call.Name, signature.ParameterTypes) switch
        {
            (source, ".ctor", []) when create => RuntimeOp.CancellationTokenSourceCreate,
            (source, ".ctor", [{ Display: "int32" }]) when create => RuntimeOp.CancellationTokenSourceCreateDelay,
            (source, "get_Token", []) => RuntimeOp.CancellationTokenSourceToken,
            (source, "Cancel", []) => RuntimeOp.CancellationTokenSourceCancel,
            (source, "Cancel", [{ Display: "bool" }]) => RuntimeOp.CancellationTokenSourceCancelWithException,
            (source, "CancelAfter", [{ Display: "int32" }]) => RuntimeOp.CancellationTokenSourceCancelAfter,
            (source, "CancelAsync", []) => RuntimeOp.CancellationTokenSourceCancelAsync,
            (source, "get_IsCancellationRequested", []) => RuntimeOp.CancellationTokenSourceIsCancellationRequested,
            (source, "Dispose", []) => RuntimeOp.CancellationTokenSourceDispose,
            (token, "get_None", []) => RuntimeOp.CancellationTokenNone,
            (token, "get_CanBeCanceled", []) => RuntimeOp.CancellationTokenCanBeCanceled,
            (token, "get_IsCancellationRequested", []) => RuntimeOp.CancellationTokenIsCancellationRequested,
            (token, "ThrowIfCancellationRequested", []) => RuntimeOp.CancellationTokenThrowIfCancellationRequested,
            (token, "Register", [{ Display: "System.Action" }]) => RuntimeOp.CancellationTokenRegister,
            (token, "Register", [{ DefinitionName: "System.Action`1" }, { Display: "object" }]) => RuntimeOp.CancellationTokenRegisterState,
            (registration, "Dispose", []) => RuntimeOp.CancellationTokenRegistrationDispose,
            (task, "Delay", [{ Display: "int32" }, { Display: token }]) => RuntimeOp.TaskDelayWithToken,
            (task, "WhenAll", [{ DefinitionName: "System.ReadOnlySpan`1" }]) => RuntimeOp.TaskWhenAllSpan,
            (task, "WhenAll", [{ DefinitionName: "System.Collections.Generic.IEnumerable`1" }]) => RuntimeOp.TaskWhenAllEnumerable,
            (task or "System.Threading.Tasks.ValueTask", "FromException", [{ Display: "System.Exception" }]) => RuntimeOp.TaskFromException,
            (task, "WhenAny", [{ DefinitionName: "System.ReadOnlySpan`1" }]) => RuntimeOp.TaskWhenAnySpan,
            (task, "WhenAny", [_]) => RuntimeOp.TaskWhenAny,
            (task, "WhenAny", [_, _]) => RuntimeOp.TaskWhenAnyPair,
            ("System.Threading.Tasks.TaskAsyncEnumerableExtensions", "WithCancellation", [_, { Display: token }]) => RuntimeOp.WithCancellation,
            _ => null
        };
        if (operation == null) return null;
        return LowerIntrinsic(ref ctx, instruction, call, operation.Value, create);
    }

    private static bool LowerIntrinsic(ref LowerContext ctx, IlInstruction instruction, RawCall call,
        RuntimeOp operation, bool create)
    {
        // Use the same boolean, byref, value-copy and task boundary as table bindings.
        var binding = new BindingEntry(call.FullSignature, "", "", "", Kind: BindingKind.Compile)
        {
            CompileOperation = operation
        };
        if (call.Name == ".ctor" && !create)
            return LowerBoundInitialization(ref ctx, instruction, binding, call.Signature.ParameterTypes, call.Parent);
        return LowerBindingCall(ref ctx, instruction, binding, call.FullSignature, call.Signature.ParameterTypes,
            create ? call.Parent : call.Signature.ReturnType, !create && call.Signature.Header.IsInstance, create);
    }
}
