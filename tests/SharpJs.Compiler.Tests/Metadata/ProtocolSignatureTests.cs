using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ProtocolSignatureTests : IDisposable
{
    private readonly AssemblySet _core = AssemblySet.Open(typeof(object).Assembly.Location);
    private TypeNameFormatter Formatter => new(_core);
    private TypeInfo Int => Formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
    private TypeInfo Long => Formatter.GetPrimitiveType(PrimitiveTypeCode.Int64);
    private TypeInfo Bool => Formatter.GetPrimitiveType(PrimitiveTypeCode.Boolean);
    public void Dispose() => _core.Dispose();

    private TypeDefinitionHandle Handle(Type type)
    {
        Assert.True(_core.Main.TryFindType(type.FullName!.Replace('+', '/'), out var handle));
        return handle;
    }

    private TypeInfo Core(Type type, params TypeInfo[] arguments)
    {
        var definition = _core.Main.DefinitionType(Handle(type));
        return arguments.Length == 0 ? definition : Formatter.GetGenericInstantiation(definition, [.. arguments]);
    }

    private static MethodSignature<TypeInfo> Signature(TypeInfo result, params TypeInfo[] args) =>
        new(new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default, SignatureAttributes.Instance),
            result, args.Length, 0, [.. args]);

    [Fact]
    public void AsyncBuilderNeedsAByRefMachineAndAnActualMoveNextImplementation()
    {
        MethodDispatch.BuilderCallback? Resolve(params TypeInfo[] args) =>
            MethodDispatch.ResolveBuilderCallback(_core, Formatter, RuntimeOp.AsyncBuilderAwait, Signature(TypeInfo.Void, args));
        var machine = Core(typeof(IAsyncStateMachine));
        Assert.Null(Resolve()!.Value.Receiver);
        Assert.Null(Resolve(machine)!.Value.Receiver);
        var unknown = new TypeInfo("T", TypeSource.GenericMethodParameter, GenericParameterIndex: 0);
        var missing = Resolve(Formatter.GetByReferenceType(unknown))!.Value;
        Assert.Same(unknown, missing.Receiver);
        Assert.Null(missing.Target);
        var wrong = Resolve(Formatter.GetByReferenceType(Core(typeof(DateTime))))!.Value;
        Assert.Null(wrong.Target);
        var valid = Resolve(Int, Formatter.GetByReferenceType(machine))!.Value;
        Assert.Equal(machine, valid.Receiver);
        Assert.Equal("MoveNext", valid.Target!.Value.Name);
        var owner = valid.Target.Value.Owner;
        Assert.Null(MethodDispatch.ImplicitCallback(_core, Formatter, owner, typeof(IAsyncStateMachine), "SetStateMachine", virtualDispatch: true));
        Assert.Null(MethodDispatch.ImplicitCallback(_core, Formatter, owner, typeof(IAsyncStateMachine), "Missing", virtualDispatch: true));
        Assert.Null(MethodDispatch.ImplicitCallback(_core, Formatter, owner, typeof(IAsyncStateMachine), "MoveNext", Int, true));
    }

    [Fact]
    public void ResourceSlotsDistinguishTheOwnerParametersAndAwaitableResult()
    {
        bool Slot(Type owner, string name, TypeInfo result, params TypeInfo[] parameters) =>
            MethodDispatch.IsResourceSlot(_core.Main, Handle(owner), name, Signature(result, parameters));
        Assert.True(Slot(typeof(IDisposable), "Dispose", TypeInfo.Void));
        Assert.False(Slot(typeof(IDisposable), "Dispose", Int));
        Assert.False(Slot(typeof(IDisposable), "Dispose", TypeInfo.Void, Bool));
        var stream = typeof(IAsyncEnumerable<>);
        var iterator = typeof(IAsyncEnumerator<>);
        var result = Core(iterator, Int);
        var token = Core(typeof(CancellationToken));
        Assert.True(Slot(stream, "GetAsyncEnumerator", result, token));
        Assert.False(Slot(stream, "GetAsyncEnumerator", result));
        Assert.False(Slot(stream, "GetAsyncEnumerator", result, Int));
        Assert.False(Slot(stream, "GetAsyncEnumerator", Int, token));
        Assert.False(Slot(stream, "MoveNextAsync", Core(typeof(ValueTask<>), Bool)));
        Assert.True(Slot(iterator, "MoveNextAsync", Core(typeof(ValueTask<>), Bool)));
        Assert.False(Slot(iterator, "MoveNextAsync", Core(typeof(ValueTask<>), Int)));
        Assert.False(Slot(iterator, "MoveNextAsync", Core(typeof(ValueTask))));
        Assert.False(Slot(iterator, "MoveNextAsync", Core(typeof(ValueTask<>), Bool), token));
        Assert.False(Slot(iterator, "get_Current", TypeInfo.Void));
        Assert.True(Slot(iterator, "get_Current", Int));
        Assert.True(Slot(typeof(IAsyncDisposable), "DisposeAsync", Core(typeof(ValueTask))));
        Assert.False(Slot(typeof(IAsyncDisposable), "DisposeAsync", Core(typeof(ValueTask<>), Bool)));
        Assert.Throws<InvalidOperationException>(() => MethodDispatch.AsyncDeclaration(_core, Int, "Reset"));
    }

    [Fact]
    public void ConfiguredEnumeratorPreservesItsElementTypeAndDoesNotAcceptANewToken()
    {
        var stream = Core(typeof(ConfiguredCancelableAsyncEnumerable<>), Int);
        var iterator = Core(typeof(ConfiguredCancelableAsyncEnumerable<>.Enumerator), Int);
        RuntimeOp? Open(TypeInfo result, params TypeInfo[] args) =>
            MethodDispatch.ConfiguredOperation(stream, "GetAsyncEnumerator", Signature(result, args));
        Assert.Equal(RuntimeOp.ConfiguredEnumerator, Open(iterator));
        Assert.Null(Open(Core(typeof(ConfiguredCancelableAsyncEnumerable<>.Enumerator), Long)));
        Assert.Null(Open(Core(typeof(IAsyncEnumerator<>), Int)));
        Assert.Null(Open(iterator, Core(typeof(CancellationToken))));
        Assert.Null(MethodDispatch.ConfiguredOperation(iterator, "GetAsyncEnumerator", Signature(iterator)));
        RuntimeOp? Call(string name, TypeInfo result) => MethodDispatch.ConfiguredOperation(iterator, name, Signature(result));
        Assert.Equal(RuntimeOp.ConfiguredEnumeratorCall, Call("get_Current", Int));
        Assert.Null(Call("get_Current", Long));
        Assert.Equal(RuntimeOp.ConfiguredEnumeratorCall, Call("DisposeAsync", Core(typeof(ConfiguredValueTaskAwaitable))));
        Assert.Null(Call("DisposeAsync", Core(typeof(ValueTask))));
        Assert.Equal(RuntimeOp.ConfiguredEnumeratorCall, Call("MoveNextAsync", Core(typeof(ConfiguredValueTaskAwaitable<>), Bool)));
        Assert.Null(Call("MoveNextAsync", Core(typeof(ConfiguredValueTaskAwaitable<>), Long)));
        Assert.Null(Call("MoveNextAsync", Core(typeof(ValueTask<>), Bool)));
    }

    [Fact]
    public void GenericMathRequiresMatchingPrimitiveWidthsAndMethodArity()
    {
        PrimitiveMath? Resolve(TypeInfo owner, string name, TypeInfo result, int generic, params TypeInfo[] args) =>
            PrimitiveMath.Resolve(owner, name, new MethodSignature<TypeInfo>(
                new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default,
                    generic == 0 ? SignatureAttributes.None : SignatureAttributes.Generic),
                result, args.Length, generic, [.. args]), Long);
        var number = Core(typeof(INumberBase<>), Long);
        Assert.Equal(PrimitiveMath.Kind.Conversion, Resolve(number, "CreateChecked", Long, 1, Int)!.Value.Form);
        Assert.Null(Resolve(number, "CreateChecked", Long, 0, Int));
        Assert.Null(Resolve(number, "CreateChecked", Long, 1, Bool));
        Assert.Null(Resolve(number, "CreateChecked", Long, 1, Core(typeof(Exception))));
        Assert.Null(Resolve(number, "Abs", Long, 0, Int));
        Assert.Null(Resolve(number, "IsZero", Int, 0, Long));
        var shift = Core(typeof(IShiftOperators<,,>), Long, Int, Long);
        Assert.Equal(IrBinaryOp.Shl, Resolve(shift, "op_LeftShift", Long, 0, Long, Int)!.Value.Binary);
        Assert.Null(Resolve(shift, "op_LeftShift", Long, 0, Int, Int));
        Assert.Null(Resolve(shift, "op_LeftShift", Long, 0, Long, Long));
        var add = Core(typeof(IAdditionOperators<,,>), Long, Long, Long);
        Assert.Null(Resolve(add, "op_Addition", Long, 0, Int, Long));
        Assert.Null(Resolve(add, "op_Addition", Long, 0, Long, Int));
        Assert.Equal(IrBinaryOp.Add, Resolve(add, "op_Addition", Long, 0, Long, Long)!.Value.Binary);
    }
}
