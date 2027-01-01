using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class MethodDispatchTests : TranslationTest
{
    [Fact]
    public async Task TaskCurrentPreservesDispatchAndBoxedCursorState()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Api
            {
                public static Task<int> First(int value)
                {
                    var list = new List<Task<int>> { Task.FromResult(value) };
                    var cursor = list.GetEnumerator();
                    cursor.MoveNext();
                    return cursor.Current;
                }

                private sealed class Cursor : IEnumerator<Task<int>>
                {
                    public Task<int> Current => Task.FromResult(73);
                    object System.Collections.IEnumerator.Current => Current;
                    public bool MoveNext() => true;
                    public void Reset() {}
                    public void Dispose() {}
                }

                public static Task<int> Choose(bool useList)
                {
                    IEnumerator<Task<int>> cursor = useList
                        ? new List<Task<int>> { Task.FromResult(29) }.GetEnumerator() : new Cursor();
                    cursor.MoveNext();
                    return cursor.Current;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("TagTask(GetCollectionEnumeratorCurrent(", js);
        Assert.Contains("$get_Current", js);
        Assert.Contains("export function Choose(useList: boolean): Promise<number>;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(await p.First(21), 21);
                assert.equal(await p.Choose(true), 29);
                assert.equal(await p.Choose(false), 73);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ResourceDelegateAndExplicitReimplementationUseTheSameSlot()
    {
        await Check("""
            class Resource : IDisposable
            {
                public int Count;
                public void Dispose() => Count += 1;
                void IDisposable.Dispose() => Count += 10;
            }
            [Chunk("slots.js")]
            public static class Slots
            {
                public static int Run()
                {
                    var resource = new Resource();
                    Action close = ((IDisposable)resource).Dispose;
                    close();
                    resource.Dispose();
                    return resource.Count;
                }
            }
            """, "11");
    }

    [Fact]
    public async Task MostSpecificDefaultBodyAndBoxedStructKeepInterfaceIdentity()
    {
        await Check("""
            interface IBase { int Run() => 1; }
            interface IChild : IBase { int IBase.Run() => 2; }
            sealed class Derived : IChild { }
            interface IChange { int Bump(); }
            struct Cell : IChange
            {
                public int value;
                public int Bump() => ++value;
            }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int Read(IBase item) => item.Run();
                public static int Run()
                {
                    var cell = new Cell { value = 3 };
                    object box = cell;
                    var first = ((IChange)box).Bump();
                    var copy = (Cell)box;
                    ((IChange)box).Bump();
                    copy.value += 2;
                    return Read(new Derived()) * 10000 + cell.value * 1000 +
                        first * 100 + copy.value * 10 + ((Cell)box).value;
                }
            }
            """, "23465");
    }

    [Fact]
    public async Task InterfaceSlotsSeparateExplicitPublicInheritedAndReimplementedTargets()
    {
        await Check("""
            interface IFirst { int F(int x); }
            interface ISecond { int F(int x); }
            class A : IFirst, ISecond
            {
                public int F(int x) => x + 1;
                int IFirst.F(int x) => x + 2;
                int ISecond.F(int x) => x + 3;
            }
            class B : A
            {
                public new int F(int x) => x + 4;
            }
            sealed class C : B, IFirst
            {
                int IFirst.F(int x) => x + 5;
            }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int ViaFirst(IFirst a) => a.F(0);
                static int ViaSecond(ISecond a) => a.F(0);
                static int ViaDelegate(IFirst a)
                {
                    Func<int, int> f = a.F;
                    return f(0);
                }
                public static int Run()
                {
                    var c = new C();
                    return ((A)c).F(0) * 100000 + c.F(0) * 10000 +
                        ViaFirst(new B()) * 1000 + ViaFirst(c) * 100 + ViaSecond(c) * 10 + ViaDelegate(c);
                }
            }
            """, "142535");
    }

    [Fact]
    public async Task AbstractClassSlotsFollowActualReceiversAndDirectBaseCalls()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            abstract class Parent<T>
            {
                public virtual int Read() => Unused();
                private static int Unused() => 99;
                public int ViaThis() => Read();
                public Func<int> Capture() => Read;
            }
            sealed class Override : Parent<int> { public override int Read() => 3; }
            sealed class Inherit : Parent<string> { }
            sealed class Forward : Parent<byte> { public override int Read() => base.Read() + 1; }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int Virtual<T>(Parent<T> value) => value.ViaThis();
                public static int Run()
                {
                    var first = new Override();
                    return Virtual(first) + first.Capture()() + Virtual(new Inherit()) + Virtual(new Forward());
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var defaults = result.Reachability.Methods.Where(m => m.DisplayName.Contains("::int32 Unused()")).ToArray();
        Assert.Equal(2, defaults.Length);
        Assert.DoesNotContain(defaults, m => m.Inst.TypeArgs.Single().Display == "int32");
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./slots.js";
                assert.equal(Run(), 205);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NewVirtualSlotAndOriginalOverrideChainRemainDistinct()
    {
        await Check("""
            class A { public virtual int F() => 1; }
            class B : A { public override int F() => 2; }
            class C : B { public new virtual int F() => 3; }
            sealed class D : C { public override int F() => base.F() + 1; }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int BaseCall(A a) => a.F();
                static int DerivedCall(C c) => c.F();
                public static int Run()
                {
                    var d = new D();
                    return BaseCall(d) * 100 + DerivedCall(new C()) * 10 + DerivedCall(d);
                }
            }
            """, "234");
    }

    [Fact]
    public async Task ClosedInterfacesWithIdenticalSignaturesUseDifferentMethodImplRows()
    {
        await Check("""
            interface IKey<T> { int Read(); }
            sealed class Key : IKey<int>, IKey<string>
            {
                int IKey<int>.Read() => 6;
                int IKey<string>.Read() => 7;
            }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int Number(IKey<int> key) => key.Read();
                static int Text(IKey<string> key) => key.Read();
                public static int Run()
                {
                    var key = new Key();
                    return 10 * Number(key) + Text(key);
                }
            }
            """, "67");
    }

    [Fact]
    public async Task DefaultInterfaceBodyInvokesTheConcreteSlotOnThis()
    {
        await Check("""
            interface IScore
            {
                int Number();
                int Score() => 10 + Number();
            }
            sealed class Score : IScore { public int Number() => 4; }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int Read(IScore score) => score.Score();
                public static int Run() => Read(new Score());
            }
            """, "14");
    }

    [Fact]
    public async Task ConstrainedExplicitStructCallMutatesOriginalAddress()
    {
        await Check("""
            interface IBump { void Bump(); }
            struct Cell : IBump
            {
                public int Value;
                void IBump.Bump() => Value += 3;
                public void Bump() => Value += 7;
            }
            [Chunk("slots.js")]
            public static class Slots
            {
                static void Increment<T>(ref T value) where T : IBump => value.Bump();
                public static int Run()
                {
                    Cell cell = default;
                    Increment(ref cell);
                    int before = cell.Value;
                    cell.Bump();
                    return before * 100 + cell.Value;
                }
            }
            """, "310");
    }

    [Fact]
    public async Task NonVirtualCallvirtChecksNullAfterArguments()
    {
        await Check("""
            class A { public int Read(int value) => value; }
            class B : A { public new int Read(int value) => value + 10; }
            [Chunk("slots.js")]
            public static class Slots
            {
                private static int trace;
                static int Next() => ++trace;
                static int Read(A a) => a.Read(Next());
                public static int Run()
                {
                    int first = Read(new B());
                    try { return Read(null); }
                    catch (NullReferenceException) { return first * 100 + trace; }
                }
            }
            """, "102");
    }

    [Fact]
    public async Task DeepInheritancePreservesHiddenSlotsAndClosedInterfaceImplementation()
    {
        // The old walk stopped after 64 parents. The leaf hides Read, while
        // both the base reference and the inherited interface keep the root slot.
        var levels = string.Join("\n", Enumerable.Range(1, 70)
            .Select(i => $"class Level{i} : Level{i - 1} {{ }}"));
        await Check($$"""
            interface IReader<T> { int Read(T value); }
            class Level0 : IReader<int> { public int Read(int value) => value + 1; }
            {{levels}}
            class Leaf : Level70 { public new int Read(int value) => value + 5; }
            [Chunk("slots.js")]
            public static class Slots
            {
                static int ReadBase(Level0 value) => value.Read(1);
                static int ReadInterface(IReader<int> value) => value.Read(2);
                public static int Run()
                {
                    var value = new Leaf();
                    return ReadBase(value) * 100 + ReadInterface(value) * 10 + value.Read(3);
                }
            }
            """, "238");
    }

    private static async Task Check(string source, string expected)
    {
        var result = Compile("using System; using SharpJs.Web;\n" + source);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory("sharpjs-dispatch-");
        try
        {
            result.WriteTo(dir.FullName);
            var file = Path.Combine(dir.FullName, "run.mjs");
            await File.WriteAllTextAsync(file, """
                import { Run } from "./slots.js";
                process.stdout.write(String(Run()));
                """, TestContext.Current.CancellationToken);
            var actual = await NodeHostClient.RunFileAsync(file, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(actual.ExitCode == 0, actual.Stderr);
            Assert.Equal(expected, actual.Stdout);
        }
        finally { dir.Delete(true); }
    }
}
