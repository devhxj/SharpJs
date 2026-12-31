using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ResourceCallTests
{
    [Theory]
    [InlineData("instance void System.IDisposable::Dispose()", true, true)]
    [InlineData("instance void N.Resource::Dispose()", true, false)]
    [InlineData("instance bool System.IDisposable::Dispose()", true, false)]
    [InlineData("instance void System.IDisposable<int32>::Dispose()", true, false)]
    [InlineData("generic<1> instance void System.IDisposable::Dispose()", false, false)]
    [InlineData("void System.IDisposable::Dispose()", false, false)]
    [InlineData("instance void System.IDisposable::Dispose(bool)", false, false)]
    [InlineData("instance void System.IDisposable::DisposeAsync()", false, false)]
    [InlineData("Dispose", false, false)]
    public void ADisposePatternAndTheInterfaceEventHaveDifferentRequirements(string signature, bool pattern, bool protocol)
    {
        var target = new IrBoundCallTarget(new BindingEntry(signature, "release", "resource"));
        var call = new BoundCall(null, target, 1, false);
        Assert.Equal(pattern, CallTargetFacts.IsInstanceCall(call, "Dispose"));
        Assert.Equal(protocol, CallTargetFacts.IsDisposeBinding(target));
        var rejected = target with { Binding = target.Binding with { Kind = BindingKind.Reject } };
        Assert.False(CallTargetFacts.IsDisposeBinding(rejected));
        Assert.False(CallTargetFacts.IsInstanceCall(call with { Target = rejected }, "Dispose"));
    }

    private sealed class Resource : IDisposable
    {
        public void Dispose() { }
        public void Dispose<T>() { }
        public static void Release() { }
        void IDisposable.Dispose() { }
    }

    [Fact]
    public void DirectCleanupNeedsAReferenceReceiverAndCannotReplaceAnExplicitDispatch()
    {
        using var set = AssemblySet.Open(typeof(Resource).Assembly.Location);
        var assembly = set.Main;
        var reader = assembly.Metadata;
        Assert.True(assembly.TryFindType(typeof(Resource).FullName!.Replace('+', '/'), out var handle));
        IrInstanceCallTarget Target(string name, bool generic = false)
        {
            var method = Assert.Single(reader.GetTypeDefinition(handle).GetMethods(), h =>
                reader.StringComparer.Equals(reader.GetMethodDefinition(h).Name, name)
                && (reader.GetMethodDefinition(h).GetGenericParameters().Count != 0) == generic);
            return new(assembly, method, "Resource", name, false, false, false, false, null, false, true);
        }

        var dispose = Target("Dispose");
        var call = new BoundCall(null, dispose, 1, false);
        Assert.True(CallTargetFacts.IsDisposeCall(call, out var recovered));
        Assert.Same(call, recovered);
        Assert.False(CallTargetFacts.IsDisposeCall(new BoundLoadConst(StackType.Int32, 1), out _));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { ResultType = StackType.Object }, out _));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { Arity = 2 }, out _));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { Target = dispose with { ReceiverIsValueType = true } }, out _));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { Target = dispose with { ReceiverIsByRef = true } }, out _));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { Target = dispose with { IsConstructorCall = true } }, out _));
        Assert.Null(CallTargetFacts.MemberName(Target("Release"), true));
        Assert.Null(CallTargetFacts.MemberName(Target("Dispose", generic: true), true));
        var implementation = Target("System.IDisposable.Dispose");
        Assert.Equal("Dispose", CallTargetFacts.MemberName(implementation, allowExplicit: true));
        Assert.False(CallTargetFacts.IsDisposeCall(call with { Target = implementation }, out _));
    }
}
