using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>核对泛型集合的身份、枚举顺序、版本和元素复制，覆盖接口与 JS 直接迭代。</summary>
public sealed class CollectionIdentityTests : TranslationTest
{
    [Fact]
    public async Task StacksAndQueuesExposeTheirOwnClosedTypeAndIterator()
    {
        var result = Compile("""
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Linq;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private struct Cell { public int Value; }
                public static int Copy() {
                    var s = new Stack<Cell>();
                    var c = new Cell { Value = 6 };
                    s.Push(c);
                    c.Value = 7;
                    var p = s.Peek();
                    p.Value = 8;
                    return s.Pop().Value;
                }
                public static int Invalidate(List<int> list)
                {
                    var view = list.AsReadOnly();
                    var iter = view.GetEnumerator();
                    list.Add(3);
                    try { iter.MoveNext(); return -1; }
                    catch (InvalidOperationException) { return view.Count; }
                }
                public static List<int> List() => new List<int>{ 1, 2 };
                public static Stack<int> Make() { var s=new Stack<int>(); s.Push(1);s.Push(2);s.Push(3);return s; }
                public static Queue<int> Line() {var q=new Queue<int>();q.Enqueue(1);q.Enqueue(2);q.Enqueue(3);return q;}
                static int Kind(object o) => (o is Array ? 1:0)+(o is IList ? 2:0)+(o is Stack<int>?4:0)+(o is Queue<int>?8:0)+(o is IReadOnlyCollection<int>?16:0)+(o is Stack<string>?32:0);
                public static int SK()=>Kind(Make());
                public static int QK()=>Kind(Line());
                public static int First()=>Make().First()*10+Line().First();
                public static int StackOrder(){var s=Make();int n=0;foreach(var x in s)n=n*10+x;return n;}
                public static int QueueOrder(){var q=Line();int n=0;foreach(var x in q)n=n*10+x;return n;}
                public static int Count(){IReadOnlyCollection<int> s=Make(); ICollection q=Line();return s.Count*10+q.Count;}
                public static int Old(){var s=Make();var c=s.GetEnumerator();s.Pop();try{return c.MoveNext()?1:0;}catch(InvalidOperationException){return 42;}}
                public static int Boxed(){IEnumerable s=Make(); var c=s.GetEnumerator();c.MoveNext();c.Reset();c.MoveNext();return (int)c.Current;}
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var collection = Assert.Single(result.Files, f => f.RelativePath == "bcl/CollectionModule.js").Content;
        Assert.Contains("AdvanceBufferCursor", collection);
        Assert.DoesNotContain("$version", collection);
        Assert.DoesNotContain("$items", collection);
        Assert.Contains("System.Collections.Generic.Stack<System.Int32>", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.SK(), 20);
                assert.equal(p.QK(), 24);
                assert.equal(p.First(), 31);
                assert.equal(p.StackOrder(), 321);
                assert.equal(p.QueueOrder(), 123);
                assert.equal(p.Count(), 33);
                assert.equal(p.Old(), 42);
                assert.equal(p.Boxed(), 3);
                assert.equal(p.Copy(), 6);
                const list = p.List();
                assert.deepEqual(Object.keys(list), ["0", "1"]);
                Object.defineProperty(list, "$version", { get() { throw Error("collision"); } });
                assert.equal(p.Invalidate(list), 3);
                for (const [make, order] of [[p.Make, [3, 2, 1]], [p.Line, [1, 2, 3]]]) {
                    const value = make();
                    assert.equal(Array.isArray(value), false);
                    assert.deepEqual(Object.keys(value), []);
                    const first = value[Symbol.iterator]();
                    assert.equal(first.next().value, order[0]);
                    assert.deepEqual([...value], order);
                    assert.equal(first.next().value, order[1]);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task SetCursorsObserveRemovalAndClearButRejectInsertion()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Edit(int mode)
                {
                    var s=new HashSet<int>{1,2,3};
                    var c=s.GetEnumerator();
                    c.MoveNext();
                    if(mode==1) s.Remove(2);
                    if(mode==2) s.Clear();
                    if(mode==3) s.Add(5);
                    if(mode==4) s.Add(2);
                    int n=0;
                    try {while(c.MoveNext()) n=n*10+c.Current;}
                    catch(InvalidOperationException){return -1;}
                    return n;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("CheckVersion(", Assert.Single(result.Files, f => f.RelativePath == "bcl/CollectionModule.js").Content);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([0, 1, 2, 3, 4].map(p.Edit), [23, 3, 0, -1, 23]);
                """);
        }
        finally { dir.Delete(true); }
    }
}
