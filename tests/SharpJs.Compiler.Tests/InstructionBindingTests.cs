using ICSharpCode.Decompiler.TypeSystem;
using ICSharpCode.Decompiler.Util;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.Web;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;
using static SharpJs.Compiler.Tests.Infrastructure.FunctionTranslation;

namespace SharpJs.Compiler.Tests;

/// <summary>在原始方法上撤回或替换一次站点证明。访问器应放弃不再成立的变换，不能借相邻的调用或字段继续发射。</summary>
public sealed class InstructionBindingTests
{
    private sealed class Cell
    {
        public int Value = 1;
        public static int Shared = 2;
    }

    private static class Source
    {
        public static ArgumentException Argument(string first, string second) => new(first, second);
        public static ArgumentNullException Missing(string first, string second) => new(first, second);
        public static void Print(int first, object second) => Console.Log("label", first, second);
        public static int Number(int value) => value;
        public static int Sum(int x, int y) => x + y;
        public static int Next(int x) => Number(x);
        public static int Field(Cell c) => c.Value;
        public static ref int Address(Cell c) => ref c.Value;
        public static ref int Global() => ref Cell.Shared;
        public static ref int Element(int[] array) => ref array[0];
        public static int[] Vector(int n) => new int[n];
        public static int Length(int[] array) => array.Length;
        public static int Narrow(long n) => (int)n;
        public static int Complement(int n) => ~n;
        public static int Read(ref int n) => n;
        public static int? ReadNullable(ref int? n) => n;
        public static int Assign(ref int n, int value) { n = value; return value; }
    }

    [Theory]
    [InlineData("Sum", typeof(BoundBinary), "unverified numeric operation")]
    [InlineData("Complement", typeof(BoundUnary), "unverified unary operation")]
    [InlineData("Next", typeof(BoundCall), "missing verified call target")]
    [InlineData("Field", typeof(BoundLoadField), "unresolved storage")]
    [InlineData("Address", typeof(BoundMakeFieldRef), "unknown field address")]
    [InlineData("Global", typeof(BoundMakeRef), "unknown static field address")]
    [InlineData("Element", typeof(BoundArrayElemRef), "unknown element address")]
    [InlineData("Vector", typeof(BoundNewArray), "unknown array constructor")]
    [InlineData("Length", typeof(BoundArrayLength), "unknown array length")]
    [InlineData("Narrow", typeof(BoundConv), "unverified numeric conversion")]
    public void ATransformedInstructionStillRequiresItsOwnBinding(string name, Type operation, string reason)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(name);
        var original = Assert.Single(bound.Sites, site => site.Value.Any(operation.IsInstanceOfType));
        var direct = Result(tree, bound);
        bound.Sites.Remove(original.Key);
        var failure = Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound));
        Assert.Contains(reason, failure.Message);
        bound.Sites.Add(original.Key, original.Value);
        Assert.Equal(direct.ResultType, Result(tree, bound).ResultType);
    }

    [Fact]
    public void IndirectAccessRequiresBothTheAddressShapeAndTheRightOperandCount()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Read));
        var site = Assert.Single(bound.Sites, p => p.Value is [BoundLoadIndirect]);
        var read = Assert.IsType<IL.LdObj>(Return(tree).Value);
        Assert.IsType<BoundLoadIndirect>(Assert.IsType<Instruction>(Result(tree, bound)).Operation);
        bound.Sites[site.Key] = [new BoundLoadField(StackType.Int32, "Value", false, false, false)];
        Assert.Contains("unverified memory access", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        bound.Sites[site.Key] = [new BoundStoreIndirect(false, bound.Signature.ReturnMarshal)];
        Assert.Contains("operand count changed", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        bound.Sites[site.Key] = [new BoundCopy(StackType.ManagedRef)];
        Assert.Equal(StackType.ManagedRef, Result(tree, bound).ResultType);
        Return(tree).Value = new IL.LdObj(read.Target.Clone(), read.Type);
        Assert.Contains("unresolved storage", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
    }

    [Fact]
    public void OnlyASyntheticNullableReadCanReconstructAnIndirectOperandWithoutASite()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.ReadNullable));
        var leave = Return(tree);
        var read = Assert.IsType<IL.LdObj>(leave.Value);
        leave.Value = new IL.LdObj(read.Target.Clone(), read.Type);
        Assert.Equal(new BoundLoadIndirect(StackType.Object, false), Assert.IsType<Instruction>(Result(tree, bound)).Operation);
        leave.Value = new IL.LdObj(new IL.LdNull(), read.Type);
        Assert.Contains("unresolved storage", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnIndirectAssignmentReturnsItsOriginalValueAcrossTheSetter(bool changed)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Assign));
        var leave = Return(tree);
        var write = Assert.Single(tree.Function!.Descendants.OfType<IL.StObj>());
        var site = Assert.Single(bound.Sites, p => p.Value is [BoundStoreIndirect]);
        var block = Assert.IsType<IL.Block>(write.Parent);
        block.Instructions.Remove(write);
        if (changed)
        {
            var parameter = Assert.IsType<IL.LdLoc>(write.Value).Variable;
            block.Instructions.Insert(0, new IL.StLoc(parameter, new IL.LdcI4(45)));
        }
        leave.Value = write;
        var method = Translate(tree, bound);
        var result = Assert.Single(Assert.Single(method.Blocks).Exit.Children);
        var store = Assert.Single(method.Blocks.Single().Statements,
            s => s.Value is Instruction { Operation: BoundStoreIndirect });
        if (changed)
        {
            // 固定写入值既可用于 setter 也可用于返回，不需要重新读取可能已被 setter 改写的位置。
            Assert.Equal(45, Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(result).Operation).Value);
            Assert.Equal(45, Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(store.Value.Children[^1]).Operation).Value);
        }
        else
        {
            var parameter = Assert.IsType<LdLoc>(result).Variable;
            Assert.Equal(VariableKind.Parameter, parameter.Kind);
            Assert.Same(parameter, Assert.IsType<LdLoc>(store.Value.Children[^1]).Variable);
        }
        bound.Sites[site.Key] = [new BoundLoadIndirect(StackType.Int32, false)];
        Assert.Contains("invalid assignment result", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
    }

    [Fact]
    public void ShapeChangesCannotReuseACallWithDifferentOperandOrder()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Next");
        var site = Assert.Single(bound.Sites, pair => pair.Value is [BoundCall]);
        var call = Assert.IsType<BoundCall>(site.Value[0]);
        void Reject(string reason) =>
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        bound.Sites[site.Key] = [call with { Arity = 2 }];
        Reject("verified call arity mismatch");
        bound.Sites[site.Key] = [new BoundCopy(StackType.Int32)];
        Reject("invalid verified call target");
        bound.Sites[site.Key] = [new BoundLoadConst(StackType.Int32, 1), call];
        Reject("expansion signature mismatch");
        bound.Sites[site.Key] = site.Value;
        Assert.Same(call, Assert.IsType<Instruction>(Result(tree, bound)).Operation);
    }

    [Fact]
    public void AFieldValueCannotBeReusedAsAnEscapingAddress()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Address");
        var site = Assert.Single(bound.Sites, pair => pair.Value is [BoundMakeFieldRef]);
        var address = Assert.IsType<IL.LdFlda>(Return(tree).Value);
        void Reject(params BoundOperation[] replacement)
        {
            bound.Sites[site.Key] = replacement;
            Assert.Contains("unknown field address", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        }
        var field = new BoundLoadField(StackType.Int32, "Value", false, false, false);
        var tuple = new BoundRuntimeCall(StackType.ValueType, RuntimeOp.TupleGet, 1, false);
        Reject(field);
        Reject(tuple);
        Reject(tuple with { ResultType = StackType.Int32 });
        address.DelayExceptions = true;
        Reject(field);
        Reject(tuple);
        bound.Sites[site.Key] = site.Value;
        Assert.IsType<BoundMakeFieldRef>(Assert.IsType<Instruction>(Result(tree, bound)).Operation);
    }

    [Fact]
    public void StaticAddressOnlyAcceptsANullaryAddressProducer()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Global");
        var key = Assert.Single(bound.Sites, pair => pair.Value is [BoundMakeRef]).Key;
        var runtime = new BoundRuntimeCall(StackType.ManagedRef, RuntimeOp.ManagedReference, 0, false);
        var getter = new BoundCall(StackType.ManagedRef,
            new IrBoundCallTarget(new Bindings.BindingEntry("int32& Cell::get_Shared()", "address", "test")), 0, false);
        foreach (var address in new BoundOperation[] { runtime, getter, runtime with { ResultType = StackType.NativeInt },
                     getter with { ResultType = StackType.NativeInt }, new BoundMakeModuleFieldRef("./peer.js", "shared", "setShared") })
        {
            bound.Sites[key] = [address];
            Assert.Same(address, Assert.IsType<Instruction>(Result(tree, bound)).Operation);
        }
        foreach (var value in new BoundOperation[] { runtime with { Arity = 1 }, getter with { Arity = 1 },
                     runtime with { ResultType = StackType.Object }, getter with { ResultType = StackType.Int32 } })
        {
            bound.Sites[key] = [value];
            Assert.Contains("unknown static field address", Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        }
    }

    [Fact]
    public void AConvertedExpressionCannotAcquireStorageOrMetadataIdentityOnItsOwn()
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read("Number");
        var function = tree.Function!;
        var ret = Return(tree);
        var type = function.ReturnType;
        var method = function.Method!;
        void Reject(IL.ILInstruction expression, string reason)
        {
            ret.Value = expression;
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        }
        Reject(new IL.LdFtn(method), "unresolved function pointer");
        Reject(new IL.LdMemberToken(method), "missing verified metadata handle");
        Reject(new IL.LdTypeToken(type), "missing verified metadata handle");
        Reject(new IL.LdLoca(Assert.Single(function.Variables, v => v.Kind == IL.VariableKind.Parameter)),
            "unverified storage address");
        Reject(new IL.LdObjIfRef(new IL.LdNull(), type), "unverified constrained receiver");
        Reject(new IL.LdElemaInlineArray(type, new IL.LdNull(), new IL.LdcI4(0)), "unknown inline array helper");
        Reject(new IL.Block(), "missing block result");
        Reject(new IL.Block(IL.BlockKind.ArrayInitializer) { FinalInstruction = new IL.LdcI4(2) }, "unverified initializer target");
        Reject(new IL.Block(IL.BlockKind.CallWithNamedArgs) { FinalInstruction = new IL.LdcI4(2) }, "ambiguous named argument");
        var pin = new IL.Conv(new IL.LdLoca(Assert.Single(function.Variables, v => v.Kind == IL.VariableKind.Parameter)),
            IL.PrimitiveType.I, false, Sign.Unsigned);
        pin.AddILRange(new Interval(18, 19));
        tree.OriginalRanges[pin.Argument] = (16, 17);
        bound.Sites[16] = [new BoundMakeRef(new IrParameterReferenceTarget(0), bound.Signature.ReturnMarshal, null, false)];
        bound.Sites[18] = [new BoundRuntimeCall(StackType.NativeInt, RuntimeOp.MemoryPinnedReference, 1, false)];
        ret.Value = pin;
        Assert.Equal(RuntimeOp.MemoryPinnedReference, Assert.IsType<Instruction>(Result(tree, bound)).Operation.RuntimeOperation);
    }

    [Theory]
    [InlineData("dense")]
    [InlineData("arity")]
    [InlineData("repeated index")]
    [InlineData("dynamic index")]
    [InlineData("clone")]
    [InlineData("larger")]
    public void OnlyFullyProvenHostArgumentsCanBeExpanded(string scenario)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(nameof(Source.Print), builtIns: true);
        var call = Assert.Single(bound.Sites, e => e.Value is [BoundCall { Target: IrHostCallTarget }]);
        if (scenario == "arity")
        {
            var operation = Assert.IsType<BoundCall>(call.Value[0]);
            bound.Sites[call.Key] = [operation with { Arity = 1 }];
            Assert.Contains("verified host arity mismatch", Assert.Throws<ILAstTranslation.Rejected>(() => Translate(tree, bound)).Message);
            return;
        }
        var array = Assert.Single(tree.Function!.Descendants.OfType<IL.Block>(), b => b.Kind == IL.BlockKind.ArrayInitializer);
        var last = Assert.IsType<IL.StObj>(array.Instructions.Last());
        var target = Assert.IsType<IL.LdElema>(last.Target);
        switch (scenario)
        {
            case "repeated index": target.Indices[0] = new IL.LdcI4(0); break;
            case "dynamic index":
                var index = Assert.Single(tree.Function.Variables, v => v.Kind == IL.VariableKind.Parameter && v.Index == 0);
                target.Indices[0] = new IL.LdLoc(index);
                break;
            case "larger": Assert.Single(array.Descendants.OfType<IL.NewArr>()).Indices[0] = new IL.LdcI4(3); break;
            case "clone":
                foreach (var (offset, ops) in bound.Sites.ToArray())
                    if (ops is [BoundStoreElem store]) bound.Sites[offset] = [store with { CloneStruct = true }];
                break;
        }
        var function = Translate(tree, bound);
        var calls = function.Blocks.SelectMany(b => b.Statements).Select(s => s.Value).OfType<Instruction>()
            .Select(n => n.Operation).OfType<BoundCall>();
        var actual = Assert.Single(calls, c => c.Target is IrHostCallTarget);
        Assert.Equal(scenario == "dense" ? 3 : 2, actual.Arity);
        Assert.Equal(scenario != "dense", Assert.IsType<IrHostCallTarget>(actual.Target).Member.SpreadLast);
    }

    [Theory]
    [InlineData("Argument", 0, 1)]
    [InlineData("Missing", 1, 0)]
    public void ConstructorArgumentOrderMustRemainAPermutation(string name, int message, int parameter)
    {
        using var fixture = new FunctionTranslation(typeof(Source));
        var (tree, bound) = fixture.Read(name, builtIns: true);
        var site = Assert.Single(bound.Sites, p => p.Value is [BoundNewException]);
        var op = Assert.IsType<BoundNewException>(site.Value[0]);
        var order = bound.Arguments[op];
        Assert.Equal([message, parameter], order);
        Assert.Same(op, Assert.IsType<Instruction>(Result(tree, bound)).Operation);
        void Reject(string reason) =>
            Assert.Contains(reason, Assert.Throws<ILAstTranslation.Rejected>(() => Result(tree, bound)).Message);
        order[0] = parameter;
        Reject("invalid exception argument order");
        order[0] = message;
        bound.Sites[site.Key] = [op with { HasMessage = false }];
        Reject("invalid exception argument count");
        bound.Sites[site.Key] = site.Value;
        var call = Assert.IsType<IL.NewObj>(Return(tree).Value);
        call.Arguments.Add(new IL.LdNull());
        Reject("invalid exception argument count");
        call.Arguments.RemoveAt(2);
        call.Arguments.RemoveAt(1);
        Reject("invalid exception argument count");
    }
}
