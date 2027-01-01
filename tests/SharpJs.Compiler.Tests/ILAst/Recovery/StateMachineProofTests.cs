using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Tests;

public sealed class StateMachineProofTests : TranslationTest, IDisposable
{
    private readonly MetadataFixture _files = new();
    private readonly AssemblySet _set;
    private readonly ILAstSession _session;

    public StateMachineProofTests()
    {
        var path = _files.WriteAssembly("Suspension", _ => { });
        EmitAssembly(path, """
            using System.Threading.Tasks;
            using System.Runtime.CompilerServices;
            public class Entry
            {
                public static int Plain;
                public static async Task<int> Pause() { await Task.Yield(); return Plain; }
                public static System.Collections.Generic.IEnumerable<T[]> Rows<T>(T value)
                {
                    yield return new[] { value };
                }
                public static YieldAwaitable Save() => Task.Yield();
                public static YieldAwaitable Yield() => default;
                public static YieldAwaitable Custom() => Yield();
            }
            """);
        _set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        _session = new ILAstSession(_set);
    }

    private MethodDefinitionHandle Find(string name)
    {
        var reader = _set.Main.Metadata;
        return Assert.Single(reader.MethodDefinitions, method => reader.StringComparer.Equals(reader.GetMethodDefinition(method).Name, name));
    }

    private ILAstMethodResult Read(MethodDefinitionHandle handle) =>
        _session.Read(_set.Main, handle, cancellationToken: TestContext.Current.CancellationToken);

    public void Dispose()
    {
        _session.Dispose();
        _set.Dispose();
        _files.Dispose();
    }

    [Fact]
    public async Task RecoveredTasksUseClosedFieldBindingsAndOriginalHandlers()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("peer.js")]
            public static class Peer
            {
                public static long Count = 2;
                public static long Add(long n) => Count + n;
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                [SharpJs.Web.Wire("wire")] public static int Count;
                private static readonly int Offset = 3;
                public static async Task<long> Calc(byte n)
                {
                    n++;
                    await Task.Yield();
                    Count = Offset;
                    Peer.Count += 10;
                    return Peer.Add(n + Count);
                }
                public static async Task<int> Regions(int n)
                {
                    try { await Task.Yield(); return 42 / n; }
                    catch (DivideByZeroException) { return -1; }
                    finally { Count++; }
                }
                public static async Task<char> Ch() { await Task.Yield(); return 'A'; }
                public static async Task<ulong> Max() { await Task.Yield(); return ulong.MaxValue; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export async function Calc(", js);
        Assert.Contains("n + 1 & 255", js);
        Assert.Contains("export async function Regions(", js);
        Assert.Contains("DivideInt32(", js);
        Assert.Contains("export let wire: number", dts);
        Assert.Contains("export function Calc(n: number): Promise<bigint>", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                import * as peer from "./peer.js";
                assert.equal(await p.Calc(255), 15n);
                assert.equal(p.wire, 3);
                assert.equal(peer.Count, 12n);
                assert.equal(await p.Calc(1), 27n);
                assert.equal(await p.Regions(0), -1);
                assert.equal(await p.Regions(2), 21);
                assert.equal(p.wire, 5);
                assert.equal(await p.Ch(), "A");
                assert.equal(await p.Max(), 18446744073709551615n);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void StateMachineRequiresTheSameImageKindAndNestedDefinition()
    {
        var entry = Find("Pause");
        var machine = StateMachineDeclaration.Read(_set.Main, entry, new TypeNameFormatter(_set));
        Assert.NotNull(machine);
        var tree = Read(entry);
        Assert.True(tree.TryMoveNext(_set.Main, machine.Value, out var move));
        Assert.Equal(machine.Value.Type, _set.Main.Metadata.GetMethodDefinition(move).GetDeclaringType());
        using var other = AssemblySet.Open(typeof(object).Assembly.Location);
        Assert.False(tree.TryMoveNext(other.Main, machine.Value, out _));
        Assert.False(tree.TryMoveNext(_set.Main, machine.Value with { Type = default }, out _));
        Assert.False(tree.TryMoveNext(_set.Main, machine.Value with { Kind = StateMachineKind.Iterator }, out _));
        Assert.False(tree.TryMoveNext(_set.Main, machine.Value with { Kind = StateMachineKind.AsyncIterator }, out _));
        Assert.False((tree with { Function = null }).TryMoveNext(_set.Main, machine.Value, out _));
        Assert.False(Read(Find("Save")).TryMoveNext(_set.Main, machine.Value, out _));
    }

    [Fact]
    public void GenericIteratorClosureRequiresTheExactConstructorAndAllTypeArguments()
    {
        var formatter = new TypeNameFormatter(_set);
        var declaration = StateMachineDeclaration.Read(_set.Main, Find("Rows"), formatter);
        Assert.NotNull(declaration);
        var iterator = declaration.Value;
        Assert.Equal(StateMachineKind.Iterator, iterator.Kind);
        var argument = formatter.GetSZArrayType(formatter.GetPrimitiveType(PrimitiveTypeCode.UInt32));
        var closed = new Instantiation([argument], []);
        var owner = new MethodDispatch.Owner(_set.Main, iterator.Type, closed);
        Assert.Equal(closed, iterator.CloseIterator(_set.Main, owner));
        Assert.Null(iterator.CloseIterator(_set.Main, owner with { Inst = Instantiation.Empty }));
        var open = formatter.GetSZArrayType(formatter.GetGenericMethodParameter(null, 0));
        Assert.Null(iterator.CloseIterator(_set.Main, owner with { Inst = new([open], []) }));
        var task = StateMachineDeclaration.Read(_set.Main, Find("Pause"), formatter)!.Value;
        var taskOwner = new MethodDispatch.Owner(_set.Main, task.Type, Instantiation.Empty);
        Assert.Null(iterator.CloseIterator(_set.Main, taskOwner));
        Assert.Null(task.CloseIterator(_set.Main, taskOwner));
        using var duplicate = AssemblySet.Open(_set.Main.Path);
        Assert.Null(iterator.CloseIterator(_set.Main, owner with { Assembly = duplicate.Main }));
    }

    [Fact]
    public void YieldProofFollowsUniqueDefinitionsAndTerminatesOnCycles()
    {
        var function = Read(Find("Save")).Function!;
        var block = Assert.IsType<IL.BlockContainer>(function.Body).EntryPoint;
        var yield = Assert.Single(function.Descendants.OfType<IL.Call>());
        var custom = Assert.Single(Read(Find("Custom")).Function!.Descendants.OfType<IL.Call>());
        Assert.Null(StateMachineNativeShape.TaskYieldCall(custom));
        Assert.Null(StateMachineNativeShape.TaskYieldCall(new IL.Conv(new IL.LdcI4(0), IL.PrimitiveType.I8,
            false, ICSharpCode.Decompiler.TypeSystem.Sign.Signed)));
        IL.ILVariable Temp(string name) => function.RegisterVariable(IL.VariableKind.StackSlot, yield.Method.ReturnType, name);
        var first = Temp("first");
        var second = Temp("second");
        var saved = Assert.IsType<IL.Call>(yield.Clone());
        block.Instructions.Insert(0, new IL.StLoc(first, saved));
        block.Instructions.Insert(1, new IL.StLoc(second, new IL.LdLoc(first)));
        Assert.Same(saved, StateMachineNativeShape.TaskYieldCall(new IL.LdLoca(second)));
        block.Instructions.Insert(2, new IL.StLoc(first, custom.Clone()));
        Assert.Null(StateMachineNativeShape.TaskYieldCall(new IL.LdLoc(second)));
        var loop = Temp("loop");
        block.Instructions.Insert(0, new IL.StLoc(loop, new IL.LdLoc(loop)));
        Assert.Null(StateMachineNativeShape.TaskYieldCall(new IL.LdLoc(loop)));
    }
}
