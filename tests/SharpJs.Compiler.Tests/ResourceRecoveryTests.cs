using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>ILSpy 恢复的 using 必须和同一 finally 子句的调用对应。无法确认时保留显式清理的机会。</summary>
public sealed class ResourceRecoveryTests
{
    private static class Acquisition
    {
        public static int Read(IDisposable resource, int value)
        {
            using (resource) return value + 1;
        }
    }

    [Fact]
    public void CleanupMustBeUniqueAndGuardedOnlyByADisposableTypeTest()
    {
        using var fixture = new FunctionTranslation(typeof(Acquisition));
        var (tree, bound) = fixture.Read("Read");
        Assert.Single(tree.Function!.Descendants.OfType<IL.UsingInstruction>());
        var handler = Assert.Single(bound.Signature.ExceptionRegions);
        var original = Assert.Single(bound.Sites, site =>
            site.Key >= handler.HandlerOffset && site.Key < handler.HandlerOffset + handler.HandlerLength &&
            site.Value.Any(o => o is BoundCall or BoundRuntimeCall));
        Assert.Contains("using: ILSpy resource protocol", Translate(tree, bound).Decisions);

        var dispose = Assert.Single(original.Value.OfType<BoundRuntimeCall>());
        Assert.Equal(RuntimeOp.CollectionDispose, dispose.Operation);
        var guard = new BoundIsInst("System.IDisposable");
        void Reject(params BoundOperation[] site)
        {
            bound.Sites[original.Key] = site;
            var failure = Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound));
            Assert.Contains("dispose binding", failure.Message);
        }
        Reject();
        Reject(dispose, dispose);
        Reject(dispose with { Arity = 2 });
        Reject(dispose with { ResultType = StackType.Int32 });
        Reject(dispose with { Operation = RuntimeOp.MonitorExit });
        Reject(new BoundCastClass("System.IDisposable"), dispose);
        Reject(guard, guard, dispose);
        Reject(dispose, guard);
        Reject(new BoundIsInst("System.IAsyncDisposable"), dispose);
        Reject(guard);
        var cleanup = new BoundCall(null, new IrBoundCallTarget(
            new Bindings.BindingEntry("instance void System.IDisposable::Dispose()", "dispose", "resource")), 1, false);
        bound.Sites[original.Key] = [cleanup];
        Assert.Contains("using: ILSpy resource protocol", Translate(tree, bound).Decisions);
        Reject(cleanup, cleanup);
        Reject(cleanup with { Arity = 2 });
        Reject(guard, cleanup);
        bound.Sites[original.Key] = [guard, dispose];
        Assert.Contains("using: ILSpy resource protocol", Translate(tree, bound).Decisions);
        bound.Sites[original.Key] = original.Value;
        Assert.Contains("using: ILSpy resource protocol", Translate(tree, bound).Decisions);
    }

    [Fact]
    public void AcquisitionAndProtectedRegionRemainInseparable()
    {
        using var fixture = new FunctionTranslation(typeof(Acquisition));
        var (tree, bound) = fixture.Read("Read");
        var resource = Assert.Single(tree.Function!.Descendants.OfType<IL.UsingInstruction>());
        void Reject(string reason) =>
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
        resource.IsAsync = true;
        Reject("async using");
        resource.IsAsync = false;
        resource.IsRefStruct = true;
        Reject("ref-struct using");
        resource.IsRefStruct = false;
        var body = resource.Body;
        resource.Body = new IL.Nop();
        Reject("no verified IL range");
        resource.Body.AddILRange(new Interval(500, 510));
        Reject("finally region is missing");
        resource.Body = body;
        var block = Assert.IsType<IL.BlockContainer>(tree.Function.Body).EntryPoint;
        block.Instructions.Insert(0, new IL.StLoc(resource.Variable, new IL.LdNull()));
        Reject("multiple stores");
        block.Instructions.RemoveAt(0);
        Assert.Contains("using: ILSpy resource protocol", Translate(tree, bound).Decisions);
    }
}
