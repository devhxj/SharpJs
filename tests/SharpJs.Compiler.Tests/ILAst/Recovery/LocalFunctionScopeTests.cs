using System.Collections.Immutable;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>在真实 Roslyn 闭包上分别替换一个使用点，检查调用者、槽身份和可见性对整组投影的约束。</summary>
public sealed class LocalFunctionScopeTests : TranslationTest
{
    [Fact]
    public void FrameElisionRequiresAllUsesToBeProven()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Captures", _ => { });
        EmitAssembly(path, """
            public struct Extra { public int Value; }
            [SharpJs.Web.Chunk("captures.js")]
            public static class Entry
            {
                public static int Run(int seed, int other, Extra state)
                {
                    int Read() => seed;
                    return Read();
                }
                public static int Other(int value) => value;
            }
            """);
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var diagnostics = new List<Diagnostic>();
        var formatter = new TypeNameFormatter(set);
        using var symbols = new SourceSymbols(diagnostics);
        var modules = ModuleCatalog.Discover(set, formatter, diagnostics, BindingTable.Default, symbols);
        var module = Assert.Single(modules.Roots);
        var reader = set.Main.Metadata;
        var methods = reader.GetTypeDefinition(module.TypeHandle).GetMethods().ToDictionary(
            handle => reader.GetString(reader.GetMethodDefinition(handle).Name),
            handle => IrBuilder.Build(set, module, set.Main, modules.ByType, handle, formatter,
                BindingTable.Default, diagnostics)!);
        Assert.Empty(diagnostics);
        var owner = methods["Run"];
        var other = methods["Other"];
        var local = Assert.Single(methods, pair => pair.Key.Contains("g__Read")).Value;
        var ops = Assert.Single(owner.Blocks).Ops;
        var call = Assert.Single(ops.OfType<IrCall>());
        var target = Assert.IsType<IrModuleCallTarget>(call.Target);
        var address = Assert.IsType<IrMakeRef>(ops[^2]);
        var field = Assert.Single(ops.OfType<IrStoreField>());
        var read = Assert.Single(local.Blocks).Ops;
        var load = Assert.Single(read.OfType<IrLoadField>());

        LocalFunctions Analyze(IrMethod outer, IrMethod inner, IrMethod? external = null, IrMethod? init = null,
            bool delegated = false, bool mutable = false)
        {
            var result = new LocalFunctions();
            result.Build([(outer, true), (inner, false), (external ?? other, true)], init == null ? [] : [init], null,
                [new(inner, outer, "Read")],
                new Dictionary<IrMethod, LocalFunctionUseSiteProof> { [inner] = new(delegated, !mutable) });
            return result;
        }

        var direct = Analyze(owner, local);
        Assert.Same(local, Assert.Single(direct.Children[owner]));
        Assert.Equal(1, direct.Projections[local].OmittedFrameCount);
        Assert.Equal("seed", Assert.Single(direct.Projections[local].Captures).Value);
        Assert.Empty(direct.Projections[owner].Calls[call].ArgSlots);
        Assert.Single(call.ArgSlots);

        // 保留真实的地址形参和调用签名，局部声明本身仍可嵌套。
        void KeepsFrame(LocalFunctions result)
        {
            Assert.Single(result.Children);
            Assert.Empty(result.Projections);
        }
        KeepsFrame(Analyze(owner, local, mutable: true));
        KeepsFrame(Analyze(WithOps(owner, [.. ops[..^1], call with { CloneReturn = true }]), local));
        KeepsFrame(Analyze(WithOps(owner, [.. ops[..^2], address with { NeedsClone = false }, call]), local));
        KeepsFrame(Analyze(WithOps(owner, [.. ops[..^2], address with { Slot = address.Slot + 1 }, call]), local));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1], load with { NeedsClone = true }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1], load with { FieldJsName = "different" }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1], load with { ObjectSlot = 3 }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1], load with { Slot = 2 }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1], load with { Type = StackType.Int64 }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read[..^1]])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read, field])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read, call with { Target = target with { Handle = other.MethodHandle } }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read, load with { ReceiverIsByRef = false }])));
        KeepsFrame(Analyze(owner, WithOps(local, [.. read, load with { NeedsClone = true }])));
        // 每个 IL 站点都有独立的指令对象，即使两次取址的目标和栈槽都相同。
        KeepsFrame(Analyze(WithOps(owner, [.. ops, address with { }]), local));

        // 对其他局部或形参的访问不能让未逃逸的捕获丢失。局部函数中的纯算术也不改变帧身份。
        var parameter = owner.Parameters[0];
        IrLocal Scratch(int index) => new(index, parameter.Type, parameter.StackType, parameter.Marshal,
            parameter.IsValueType, false, false, null);
        var independent = WithOps(owner, [.. ops[..^2],
            new IrLoadConst(0, StackType.Int32, 1), new IrStoreLocal(1, 0, StackType.Int32, false),
            new IrLoadLocal(0, StackType.Int32, 1, false), new IrStoreArg(1, "other", 0, StackType.Int32, false),
            new IrMakeRef(0, new IrParameterReferenceTarget(2), owner.Parameters[2].Marshal),
            new IrLoadArg(1, StackType.Int32, 1, "other", false),
            field with { FieldJsName = "Value" }, .. ops[^2..]], Scratch(1));
        var arithmetic = WithOps(local, [.. read,
            new IrStoreLocal(0, 0, StackType.Int32, false), new IrLoadLocal(0, StackType.Int32, 0, false),
            new IrLoadConst(1, StackType.Int32, 2), new IrCopy(2, StackType.Int32, 1),
            new IrBinary(1, StackType.Int32, IrBinaryOp.Mul, 1, 2),
            new IrUnary(1, StackType.Int32, IrUnaryOp.Neg, 1),
            new IrConv(1, StackType.Int32, IrConvKind.I4, 1, StackType.Int32),
            new IrBinary(0, StackType.Int32, IrBinaryOp.Add, 0, 1)], Scratch(0));
        var projected = Analyze(independent, arithmetic);
        Assert.Equal("seed", Assert.Single(projected.Projections[arithmetic].Captures).Value);
        Assert.Empty(projected.Projections[independent].Calls[call].ArgSlots);

        IrOp[] escapes =
        [
            new IrStoreArg(0, parameter.Name, 1, parameter.StackType, false),
            new IrMakeRef(1, new IrParameterReferenceTarget(0), parameter.Marshal),
            new IrLoadLocal(1, StackType.ValueType, 0, true),
            new IrStoreLocal(0, 1, StackType.ValueType, true),
            address with { Slot = 2 }, field with { ValueSlot = 3 }
        ];
        foreach (var escape in escapes)
            KeepsFrame(Analyze(WithOps(owner, [.. ops[..^2], escape, .. ops[^2..]]), local));

        // 外部使用点需要模块级声明。即使子函数本身只读，也不能局部替换部分调用。
        void KeepsEntry(LocalFunctions result)
        {
            Assert.Empty(result.Children);
            Assert.Empty(result.Projections);
            Assert.Empty(result.Names);
        }
        var external = WithOps(other, [address, call]);
        KeepsEntry(Analyze(owner, local, external: external));
        KeepsEntry(Analyze(owner, local, init: external));
        KeepsEntry(Analyze(owner, local, delegated: true));
        KeepsEntry(Analyze(WithOps(owner, [.. ops[..^1], call with { Target = target with { IsCrossModule = true } }]), local));
        var pointer = new IrLoadFunction(0, false, target.JsName, null, new([StackType.ManagedRef], [call]));
        KeepsEntry(Analyze(owner, local, external: WithOps(other, [pointer])));
    }

    private static IrMethod WithOps(IrMethod method, ImmutableArray<IrOp> operations, IrLocal? scratch = null) => new()
    {
        Assembly = method.Assembly, MethodHandle = method.MethodHandle,
        DisplayName = method.DisplayName, JsName = method.JsName, IsInstance = method.IsInstance,
        IsConstructor = method.IsConstructor, GenericParameterCount = method.GenericParameterCount,
        ReturnType = method.ReturnType, ReturnMarshal = method.ReturnMarshal,
        Parameters = method.Parameters, Locals = scratch == null ? method.Locals : method.Locals.Add(scratch),
        MaxStackSlots = scratch == null ? method.MaxStackSlots : Math.Max(method.MaxStackSlots, 3),
        Blocks = [method.Blocks[0] with { Ops = operations, InstructionOffsets = null }]
    };
}
