using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;
using Ast = Acornima.Ast;

namespace SharpJs.Compiler.Tests;

/// <summary>宿主声明、托管辅助方法和业务数据在同一模块中协作。以 Node 的实际值验证边界。</summary>
public sealed class WebProjectionTests : TranslationTest
{
    [Fact]
    public void OnlyOuterDeclarationsMarkHostScopes()
    {
        using var set = AssemblySet.Open(typeof(Web.Global).Assembly.Location, [AssemblySet.FrameworkDirectory]);
        var image = set.Main;
        var formatter = new TypeNameFormatter(set);
        foreach (var handle in image.Metadata.TypeDefinitions)
        {
            var type = image.Metadata.GetTypeDefinition(handle);
            if (!type.IsNested) continue;
            Assert.Empty(AttributeDecoder.Decode(image, type.GetCustomAttributes(), formatter, ContractNames.RealmAttribute));
        }

        CheckHost(typeof(Web.Global), typeof(Web.Global), "globalThis");
        CheckHost(typeof(Web.Intl.NumberFormat), typeof(Web.Intl), "Intl.NumberFormat");
        CheckHost(typeof(Web.Intl.FormatPart), typeof(Web.Intl), null);
        CheckHost(typeof(Web.JSON.ParseContext), typeof(Web.JSON), null);
        CheckHost(typeof(Web.JSON.RawValue), typeof(Web.JSON), null);
        Assert.False(WebProjection.IsHost(image, Handle(typeof(Web.Intl.LocaleMatcher))));
        Assert.False(WebProjection.IsHost(image, Handle(typeof(Web.Intl.NumberFormatOptions))));
        var callback = image.Metadata.GetTypeDefinition(Handle(typeof(Web.HandleEventCallback)));
        foreach (var member in callback.GetMethods())
            Assert.False(HostDeclaration.IsNative(image.Metadata.GetMethodDefinition(member)));
        // C# 扩展块在 Global 下生成带 ExtensionAttribute 的辅助类型，实际调用仍指向 Global 的方法。
        var extensions = typeof(Web.Global).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)
            .Where(t => t.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false)).ToArray();
        Assert.NotEmpty(extensions);
        Assert.All(extensions, t => Assert.False(WebProjection.IsHost(image, Handle(t)), t.FullName));

        static TypeDefinitionHandle Handle(Type type) => (TypeDefinitionHandle)MetadataTokens.EntityHandle(type.MetadataToken);

        void CheckHost(Type type, Type root, string? path)
        {
            var host = Assert.NotNull(WebProjection.Host(image, Handle(type)));
            Assert.Equal(Handle(root), host.Root);
            Assert.Equal(path, host.Path(formatter));
        }
    }

    [Fact]
    public void PublicNativeDeclarationsHaveAValidProjection()
    {
        using var set = AssemblySet.Open(typeof(Web.ChunkAttribute).Assembly.Location, [AssemblySet.FrameworkDirectory]);
        var image = set.Main;
        var metadata = image.Metadata;
        var formatter = new TypeNameFormatter(set);
        Assert.True(WebProjection.IsPlatform(image));
        var failures = new List<string>();
        foreach (var handle in metadata.TypeDefinitions)
        {
            if (!WebProjection.IsHost(image, handle)) continue;
            var type = metadata.GetTypeDefinition(handle);
            foreach (var member in type.GetMethods())
            {
                var method = metadata.GetMethodDefinition(member);
                if (method.RelativeVirtualAddress != 0 ||
                    (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) continue;
                if (BindingScanner.TryReadInlineAttribute(image, member, formatter, out var template))
                {
                    var signature = method.DecodeSignature(formatter, Instantiation.Empty);
                    var instance = signature.Header.IsInstance && !metadata.StringComparer.Equals(method.Name, ".ctor");
                    if (!InlineTemplate.TryParse(template, signature.ParameterTypes.Length + (instance ? 1 : 0), out _, out var error))
                        failures.Add(image.MethodDisplayName(member, formatter, Instantiation.Empty) + " " + error);
                    continue;
                }
                if (WebProjection.Resolve(image, member, formatter) != null) continue;
                // 泛型基类的静态入口在闭合前没有全局根。逐个验证实际发布的具体子类。
                var instances = metadata.TypeDefinitions.Select(t => metadata.GetTypeDefinition(t).BaseType)
                    .Where(h => !h.IsNil).Select(h => TokenResolver.TypeOf(image, h, formatter, Instantiation.Empty))
                    .Where(t => !t.Args.IsEmpty && t.Handle == handle && t.Owner == image).ToArray();
                if (instances.Length == 0 || instances.Any(t => WebProjection.Resolve(image, member, formatter, new(t.Args, [])) == null))
                    failures.Add(image.MethodDisplayName(member, formatter, Instantiation.Empty));
            }
        }
        Assert.True(failures.Count == 0, string.Join("\n", failures));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PackKeepsTheArrayForPromiseAllWhileArrayOfSpreadsIt(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static IPromise All(IPromise[] items) => Promise.All(items);
                public static Array<IPromise> Values(IPromise[] items) => Array<IPromise>.Of(items);
            }
            """, optimize);
        var module = Parse(result, "host.mjs");
        var all = Assert.Single(MemberCalls(module, "all"));
        var of = Assert.Single(MemberCalls(module, "of"));
        Assert.IsType<Ast.Identifier>(Assert.Single(all.Arguments));
        Assert.IsType<Ast.SpreadElement>(Assert.Single(of.Arguments));
        await Check(result, """
            const items = [Promise.resolve(3), Promise.resolve(1)];
            assert.deepEqual(await p.All(items), [3, 1]);
            assert.deepEqual(p.Values(items), items);
            assert.deepEqual(await p.All([]), []);
            assert.deepEqual(p.Values([]), []);
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HostNamesFollowTheDeclaringTypeAndAnonymousResultsUseTheirInstance(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static bool Matches(string value) => Global.RegExp("^ok$").Test(value);
                public static string[] Locales() => Intl.NumberFormat.SupportedLocalesOf("en");
                public static Intl.NumberFormatOptions Options() => new(LocaleMatcher: Intl.LocaleMatcher.BestFit);
                public static string Part() => new Intl.NumberFormat("en", Options()).FormatToParts((Number)123)[0].Value;
                public static string Raw() => JSON.RawJSON("123").RawJSON;
                public static string Source(JSON.ParseContext context) => context.Source;
            }
            """, optimize);
        await Check(result, """
            assert.equal(p.Matches("ok"), true);
            assert.equal(p.Matches("no"), false);
            assert.deepEqual(p.Locales(), Intl.NumberFormat.supportedLocalesOf("en"));
            const options = p.Options();
            assert.equal(Object.getPrototypeOf(options), Object.prototype);
            assert.deepEqual(options, { localeMatcher: "best fit" });
            assert.equal(({ style: "currency", ...options }).style, "currency");
            assert.equal(p.Part(), new Intl.NumberFormat("en").formatToParts(123)[0].value);
            assert.equal(p.Raw(), JSON.rawJSON("123").rawJSON);
            assert.equal(JSON.parse("1e3", (key, value, context) => p.Source(context)), "1e3");
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HostScopePreservesManagedImplementations(bool optimize)
    {
        var result = Translate("""
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Wire("globalThis")]
            public static class Local
            {
                public static int Read() => 17;
            }
            [Chunk("host.mjs")]
            public static class Host
            {
                public static int Managed() => Local.Read();
                public static string Native() => Global.TypeOf(42);
                public static async Task<string> Body() => await new Response("hello").Text();
                public static async Task<int> TakeOne(ReadableStream stream)
                {
                    await foreach (var item in stream) return 1;
                    return 0;
                }
                public static int Copy()
                {
                    SharpJs.Web.Array<int> a = new int[] { 5, 9 };
                    var b = new int[3];
                    a.CopyTo(b, 1);
                    return b[2];
                }
                public static int Captures()
                {
                    int n = 0;
                    foreach (var value in new RegExp("(a)").Exec("a")) n++;
                    return n;
                }
                public static bool Numeric()
                {
                    Number n = 3;
                    var date = new Date();
                    var hash = date.GetHashCode();
                    date.SetTime(31);
                    return n.Equals(n) && !n.Equals((Number)4) && n.GetHashCode() == 3 &&
                        BigInt.One.Equals(BigInt.One) && !BigInt.One.Equals(BigInt.Zero) &&
                        date.Equals(date) && !date.Equals(new Date(31)) && date.GetHashCode() == hash;
                }
                public static int Hash(Date date) => date.GetHashCode();
                public static int Collections()
                {
                    var items = new System.Collections.Generic.List<int> { 5 };
                    SharpJs.Web.Array<int> copy = items;
                    System.Collections.Generic.List<int> roundTrip = copy;
                    SharpJs.Web.Array<int> view = new System.Collections.ObjectModel.ReadOnlyCollection<int>(items);
                    copy[0] = 42;
                    return view[0] + roundTrip[0];
                }
            }
            """, optimize);
        Assert.Contains(result.MethodTranslations, m => m.Assembly == "SharpJs.Web" && m.Provider == "ILSpy" &&
            m.Method.Contains("GetAwaiter", StringComparison.Ordinal));
        await Check(result, """
            assert.equal(p.Managed(), 17);
            assert.equal(p.Native(), "number");
            assert.equal(await p.Body(), "hello");
            assert.equal(p.Copy(), 9);
            assert.equal(p.Captures(), 2);
            assert.equal(p.Numeric(), true);
            const date = Object.freeze(new Date(3));
            const hash = p.Hash(date);
            date.setTime(9);
            assert.equal(p.Hash(date), hash);
            assert.equal(p.Collections(), 10);
            let closed = 0;
            const stream = { async *[Symbol.asyncIterator]() {
                try { yield 1; yield 2; } finally { await Promise.resolve(); ++closed; }
            }};
            assert.equal(await p.TakeOne(stream), 1);
            assert.equal(closed, 1);
            assert.equal(await p.TakeOne(new ReadableStream({ start(c) { c.close(); } })), 0);
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WebIdlAndHandwrittenContractsUseTheSameValues(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static int Status() => new Response(init: new ResponseInit(Status: 201)).Status;
                public static string Tomorrow() => new Intl.RelativeTimeFormat("en").Format(1, Intl.RelativeTimeUnit.Day);
                public static bool DefaultType() => new Response().Type == ResponseType.Default;
                public static RequestInit Options() => new RequestInit(Mode: RequestMode.NoCors, Keepalive: true);
                public static int Size() => (int)Uint8Array.BYTES_PER_ELEMENT * 10 + (int)Uint16Array.BYTES_PER_ELEMENT;
                public static int Element() => Uint16Array.Of(7, 470)[1];
                public static int Maximum() => (int)new ArrayBuffer(2, new ArrayBufferOption(17)).MaxByteLength;
                public static bool Wasm() => new SharpJs.Web.WebAssembly.Module(
                    new Uint8Array(new byte[] { 0, 97, 115, 109, 1, 0, 0, 0 })) != null;
                public static string Pair()
                {
                    foreach (var p in new URLSearchParams("x=ok")) return p.Item2;
                    return "";
                }
                public static int Notify()
                {
                    int n = 0;
                    var t = new EventTarget();
                    HandleEventCallback f = e => n++;
                    t.AddEventListener("z", f, false);
                    t.DispatchEvent(new EventRef("z"));
                    return n;
                }
                public static string Union()
                {
                    URLSearchParamsInit value = "ok";
                    return value.AsStringArrayArray == null ? value.AsString : "wrong";
                }
                public static PropertyKeyRef Key() => "key";
                public static PropertyKeyRef Price() => 1.25m;
                public static bool Nested() { BodyInit body = "ok"; return body.AsXMLHttpRequestBodyInit != null; }
            }
            """, optimize);
        await Check(result, """
            assert.equal(p.Status(), 201);
            assert.equal(p.Tomorrow(), new Intl.RelativeTimeFormat("en").format(1, "day"));
            assert.equal(p.DefaultType(), true);
            assert.equal(p.Options().mode, "no-cors");
            assert.equal(p.Options().keepalive, true);
            assert.equal(p.Size(), 12);
            assert.equal(p.Element(), 470);
            assert.equal(p.Maximum(), 17);
            assert.equal(p.Wasm(), true);
            assert.equal(p.Pair(), "ok");
            assert.equal(p.Notify(), 1);
            assert.equal(p.Union(), "ok");
            assert.equal(p.Key(), "key");
            assert.equal(p.Price(), 1.25);
            assert.equal(p.Nested(), true);
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecordLiteralsAndEnumsPreserveDeclaredRepresentations(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [String] public enum Mode { [Wire("")] Empty, [Wire("a-b")] Named, Other }
            public enum Numeric { [Wire("no")] Value = 1 }
            public record A([property: Wire("x")] int X);
            public record B([property: Spread] A Data, [property: Wire("x")] int Override, bool Enabled);
            public record Checked(int X) { public int X { get; init; } = X + 1; }
            public record Swapped
            {
                public int X { get; init; }
                public int Y { get; init; }
                public Swapped(int X, int Y) { this.X = Y; this.Y = X; }
            }
            public record Value(int X);
            [Chunk("other.mjs")]
            public static class Other
            {
                public static Mode State = Mode.Named;
            }
            [Chunk("host.mjs")]
            public static class Host
            {
                public static Mode State;
                public static Mode? Optional;
                public static async System.Threading.Tasks.Task<Mode> Delayed()
                {
                    await System.Threading.Tasks.Task.Yield();
                    return Mode.Named;
                }
                public static bool Exchange()
                {
                    State = Other.State;
                    Optional = State;
                    Set(ref Other.State);
                    return Optional.Value == Mode.Named && Other.State == Mode.Other;
                }
                private static void Set(ref Mode mode) => mode = Mode.Other;
                public static Mode Empty() => default;
                public static Mode Identity(Mode value) => value;
                public static bool IsNamed(Mode value) => Identity(value) == Mode.Named;
                public static Mode[] Modes() => [Mode.Named, Mode.Empty, Mode.Other];
                public static Numeric Plain() => Numeric.Value;
                public static B Build()
                {
                    int n = 0;
                    return new B(new A(++n), ++n, n == 2);
                }
                public static A Copy(A item) => item with { X = 4 };
                public static int Custom() => new Checked(2).X;
                public static int Reordered() => new Swapped(1, 2).X;
                public static bool Equal() => new Value(2) == new Value(2);
            }
            """, optimize);
        var declarations = result.Files.Single(f => f.RelativePath == "host.d.mts").Content;
        Assert.Contains("export function Identity(value: string): string;", declarations);
        Assert.Contains("export function Plain(): number;", declarations);
        Assert.Contains("export let State: string;", declarations);
        Assert.Contains("export function Delayed(): Promise<string>;", declarations);
        await Check(result, """
            import * as other from "./other.mjs";
            assert.equal(await p.Delayed(), "a-b");
            assert.equal(p.State, "");
            assert.equal(p.Optional, null);
            assert.equal(other.State, "a-b");
            assert.equal(p.Exchange(), true);
            assert.equal(p.State, "a-b");
            assert.equal(p.Optional, "a-b");
            assert.equal(other.State, "Other");
            assert.equal(p.Empty(), "");
            assert.equal(p.Identity("a-b"), "a-b");
            assert.equal(p.IsNamed("a-b"), true);
            assert.equal(p.IsNamed("Other"), false);
            assert.deepEqual(p.Modes(), ["a-b", "", "Other"]);
            assert.equal(p.Plain(), 1);
            assert.deepEqual(p.Build(), { x: 2, Enabled: true });
            const a = { x: 3 };
            assert.deepEqual(p.Copy(a), { x: 4 });
            assert.equal(a.x, 3);
            assert.equal(p.Custom(), 3);
            assert.equal(p.Reordered(), 2);
            assert.equal(p.Equal(), true);
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecordDispatchFollowsAllKnownReceiversAndLeavesUnrelatedDataLiteral(bool optimize)
    {
        var result = Translate("""
            using System;
            using SharpJs.Web;
            public interface IRow { int X { get; } }
            public record Data(int X) : IRow;
            public record A(int X) : IRow;
            public record B(int X) : IRow;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static Data Literal() => new(7);
                public static bool Check(bool left)
                {
                    object first = new A(1);
                    if (!first.Equals(new A(1)) || first.Equals(new B(1))) return false;
                    object item = left ? new A(1) : new B(2);
                    if (item.GetType() != (left ? typeof(A) : typeof(B))) return false;
                    object same = left ? new A(1) : new B(2);
                    return item.Equals(same) && item.GetHashCode() == same.GetHashCode();
                }
                public static int Read(bool left)
                {
                    IRow row = left ? new A(1) : new B(2);
                    return row.X;
                }
                public static string Text()
                {
                    object item = new B(2);
                    Func<string> text = item.ToString;
                    return text();
                }
                public static bool Boxed(int n)
                {
                    object item = n;
                    return item.GetType() == typeof(int) && item.Equals(n) &&
                        item.GetHashCode() == n && item.ToString() == n.ToString();
                }
                public static bool Direct(bool present)
                {
                    object item = present ? new A(1) : null;
                    return item.Equals(new A(1));
                }
                public static bool Mixed(bool record)
                {
                    object item = record ? new A(1) : 1;
                    return item.Equals(new A(1));
                }
                public static int ViaDelegate(int n)
                {
                    object item = n;
                    Func<int> hash = item.GetHashCode;
                    return hash();
                }
            }
            """, optimize);
        var js = Assert.Single(result.Files, f => f.RelativePath == "host.mjs").Content;
        Assert.Contains("return { X: 7 };", js);
        Assert.DoesNotContain("$Example_Data", js);
        Assert.Contains("class $Example_A ", js);
        Assert.Contains("class $Example_B ", js);
        Assert.Contains("String(n)", js);
        // 同一模块有记录重写，并不表示每个 object 调用都要在桥和载体之间选择。
        var functions = new Acornima.Parser().ParseModule(js).Body.OfType<Ast.ExportNamedDeclaration>()
            .Select(e => e.Declaration).OfType<Ast.FunctionDeclaration>()
            .ToDictionary(f => f.Id!.Name, f => js[f.Body.Start..f.Body.End]);
        Assert.Contains(".Equals__object(", functions["Direct"]);
        Assert.DoesNotContain("$v$", functions["Direct"]);
        Assert.Contains("ObjectEquals(", functions["Boxed"]);
        Assert.Contains("ObjectHash(", functions["Boxed"]);
        Assert.DoesNotContain("$v$", functions["Boxed"]);
        Assert.DoesNotContain("$v$", functions["ViaDelegate"]);
        Assert.Contains("$v$", functions["Mixed"]);
        Assert.Contains("ObjectEquals(", functions["Mixed"]);
        await Check(result, """
            assert.deepEqual(p.Literal(), { X: 7 });
            assert.equal(p.Check(true), true);
            assert.equal(p.Check(false), true);
            assert.equal(p.Read(true), 1);
            assert.equal(p.Read(false), 2);
            assert.equal(p.Text(), "B { X = 2 }");
            assert.equal(p.Boxed(-2147483648), true);
            assert.equal(p.Direct(true), true);
            assert.throws(() => p.Direct(false), x => x.$type === "System.NullReferenceException");
            assert.equal(p.Mixed(true), true);
            assert.equal(p.Mixed(false), false);
            assert.equal(p.ViaDelegate(-17), -17);
            """);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnknownAndAliasedReceiversKeepAllPossibleRecordOverrides(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            public record A(int X);
            public record B(int X);
            [Chunk("host.mjs")]
            public static class Host
            {
                public static string Known() => new A(1).ToString();
                public static B Create() => new B(2);
                public static string Text(object item) => item.ToString();
                private static void Replace(ref object value) => value = Create();
                public static bool Aliased()
                {
                    object item = new A(1);
                    Replace(ref item);
                    return item.GetType() == typeof(B) && item.Equals(new B(2));
                }
            }
            """, optimize);
        var js = Assert.Single(result.Files, f => f.RelativePath == "host.mjs").Content;
        Assert.Contains("class $Example_A ", js);
        Assert.Contains("class $Example_B ", js);
        Assert.Contains("return $Example_B.$new__int32(2);", js);
        await Check(result, """
            assert.equal(p.Known(), "A { X = 1 }");
            assert.equal(p.Text(p.Create()), "B { X = 2 }");
            assert.equal(p.Aliased(), true);
            """);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RecordDefaultsCopiesAndTypeTestsKeepClrSemantics(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            public record Row(int X) { public int Count { get; init; } public string Text { get; init; } }
            public record Empty { public bool Done { get; init; } }
            public record Nested(Row Child);
            public record View([property: Spread] Row Original, int X);
            public record Boxed(object Payload);
            public record Validated(int X) { protected Validated(Validated from) { X = from.X + 1; } }
            public record Marked(int X);
            public record Identified(int X);
            public record Other(int X);
            public interface IValue { int X { get; } }
            public record Value(int X) : IValue;
            public interface IMarker { }
            public record Tagged(int X) : IMarker;
            public record struct Cell(int X);
            public record Holder(Cell Cell);
            public record FieldOwner(int X) { public int State; }
            public record Child(int X, int Y) : FieldOwner(X);
            public record Colliding([property: Wire("v")] int A, [property: Wire("v")] int B);
            public record Computed(int X) { public int Twice => 2 * X; }
            public record DefaultCell { public Cell Value { get; init; } }
            [String] public enum Mode { First, Second }
            [String] public enum NoZero { Ready = 1 }
            public record DefaultMode { public Mode Mode { get; init; } public Mode? Optional { get; init; } }
            public record StoredMode { public Mode Mode { get; init; } public NoZero Code { get; init; } }
            [Chunk("host.mjs")]
            public static class Host
            {
                public static Row Default() => new Row(1);
                public static Empty Empty() => new();
                public static Nested Clone(Nested item) => item with { };
                public static int SpreadRead() => new View(new Row(1), 2).Original.X;
                public static int Unbox() => (int)new Boxed(12).Payload;
                public static int CustomCopy() => (new Validated(4) with { }).X;
                public static int CopyInheritedField()
                {
                    var original = new Child(1, 2) { State = 3 };
                    var copy = original with { Y = 5 };
                    return copy.X * 100 + copy.Y * 10 + copy.State;
                }
                public static int ReadBoth()
                {
                    var pair = new Colliding(2, 4);
                    return pair.A * 10 + pair.B;
                }
                public static int Getter() => new Computed(5).Twice;
                public static int StructDefault() => new DefaultCell().Value.X;
                public static Mode EnumDefault() => new DefaultMode().Mode;
                public static DefaultMode LiteralDefault() => new();
                public static bool TupleHash(int n) => (n, 2).GetHashCode() == (n, 2).GetHashCode();
                public static bool StoredDefault()
                {
                    var item = new StoredMode();
                    return item.Mode == Mode.First && (int)item.Code == 0;
                }
                public static bool IsMarked(object value) => value is Marked;
                public static bool Identity() => new Identified(4).GetType() == typeof(Identified);
                public static bool IsTagged(object value) => value is IMarker;
                public static int Read(IValue value) => value.X;
                public static bool Test() => IsMarked(new Marked(4)) && !IsMarked(new Other(4))
                    && IsTagged(new Tagged(4)) && !IsTagged(new Other(4)) && Read(new Value(4)) == 4;
                public static bool NullCopy(Row row)
                {
                    int n = 0;
                    try { var copy = row with { Count = ++n }; return false; }
                    catch (System.NullReferenceException) { return n == 0; }
                }
                public static int NullRead(Row row)
                {
                    try { return row.X; }
                    catch (System.NullReferenceException) { return -1; }
                }
                public static int CopyCell()
                {
                    var cell = new Cell(3);
                    var item = new Holder(cell);
                    cell.X++;
                    var local = item.Cell;
                    local.X++;
                    return item.Cell.X;
                }
            }
            """, optimize);
        var js = Assert.Single(result.Files, file => file.RelativePath == "host.mjs").Content;
        var copyCell = Functions(new Acornima.Parser().ParseModule(js))["CopyCell"];
        Assert.Empty(Calls(copyCell, "CreateReference"));
        Assert.Equal(2, Nodes(copyCell).OfType<Ast.CallExpression>().Count(call =>
            call.Callee is Ast.MemberExpression { Property: Ast.Identifier { Name: "set_X__int32" } }));
        await Check(result, """
            const row = p.Default();
            assert.deepEqual(row, { X: 1, Count: 0, Text: null });
            assert.deepEqual(p.Empty(), { Done: false });
            const source = { Child: row };
            const copy = p.Clone(source);
            assert.notEqual(copy, source);
            assert.equal(copy.Child, source.Child);
            assert.equal(p.SpreadRead(), 1);
            assert.equal(p.Unbox(), 12);
            assert.equal(p.CustomCopy(), 5);
            assert.equal(p.CopyInheritedField(), 153);
            assert.equal(p.ReadBoth(), 24);
            assert.equal(p.Getter(), 10);
            assert.equal(p.StructDefault(), 0);
            assert.equal(p.EnumDefault(), "First");
            assert.equal(p.TupleHash(7), true);
            assert.deepEqual(p.LiteralDefault(), { Mode: "First", Optional: null });
            assert.equal(p.StoredDefault(), true);
            assert.equal(p.Identity(), true);
            assert.equal(p.Test(), true);
            assert.equal(p.NullCopy(null), true);
            assert.equal(p.NullCopy(row), false);
            assert.equal(p.NullRead(null), -1);
            assert.equal(p.NullRead(row), 1);
            assert.equal(p.CopyCell(), 3);
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DictionaryKeysFollowTheParameterContract(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static int Calls;
                private static string Next(string text) { Calls++; return text; }
                public static ImageEncodeOptions Build(string type) => new(Next(type), 0);
                public static ImageEncodeOptions Replace(ImageEncodeOptions item, string type) => item with { Type = Next(type) };
                public static string Read(ImageEncodeOptions item) => item.Type;
                public static DetectedFace Required(DOMRectReadOnly box) => new(box, null);
                public static AddEventListenerOptions Inherited() => new(Passive: false, Capture: true);
                public static AddEventListenerOptions Clear() => Inherited() with { Passive = null };
                public static AuthenticationExtensionsClientInputs Group() => AuthenticationExtensionsClientInputs.OptionalGetCredBlob(false);
                public static AuthenticationExtensionsClientInputs Empty() => AuthenticationExtensionsClientInputs.OptionalGetCredBlob();
            }
            """, optimize);
        await Check(result, """
            assert.deepEqual(p.Build(null), { quality: 0 });
            assert.equal(p.Calls, 1);
            const original = p.Build("");
            assert.deepEqual(original, { type: "", quality: 0 });
            const cleared = p.Replace(original, null);
            assert.deepEqual(cleared, { quality: 0 });
            assert.equal(p.Read(cleared), null);
            assert.equal(original.type, "");
            assert.deepEqual(p.Replace(cleared, "png"), { type: "png", quality: 0 });
            assert.equal(p.Calls, 4);
            const box = {};
            assert.deepEqual(p.Required(box), { boundingBox: box, landmarks: null });
            assert.deepEqual(p.Inherited(), { passive: false, once: false, capture: true });
            assert.deepEqual(p.Clear(), { once: false, capture: true });
            assert.deepEqual(p.Group(), { getCredBlob: false });
            assert.deepEqual(p.Empty(), {});
            """);
    }

    [Fact]
    public void DictionaryFactoriesProjectExactlyTheirDeclaredKeys()
    {
        using var set = AssemblySet.Open(typeof(Web.ChunkAttribute).Assembly.Location, [AssemblySet.FrameworkDirectory]);
        using var session = new Ir.ILAstSession(set);
        var image = set.Main;
        var metadata = image.Metadata;
        var formatter = new TypeNameFormatter(set);
        var factories = 0;
        foreach (var type in metadata.TypeDefinitions)
        {
            var definition = metadata.GetTypeDefinition(type);
            if (!definition.GetMethods().Any(m => metadata.StringComparer.Equals(metadata.GetMethodDefinition(m).Name, "<Clone>$")))
                continue;
            foreach (var handle in definition.GetMethods())
            {
                var method = metadata.GetMethodDefinition(handle);
                if (!HostDeclaration.IsPublicNative(method) || !method.Attributes.HasFlag(MethodAttributes.Static)) continue;
                var shape = session.Records.Resolve(image, type, formatter);
                Assert.NotNull(shape);
                Assert.True(shape.Members.TryGetValue(handle, out var factory), image.MethodDisplayName(handle, formatter, Instantiation.Empty));
                Assert.Equal(HostOperation.Literal, factory.Operation);
                var keys = method.GetParameters().Where(p => metadata.GetParameter(p).SequenceNumber > 0)
                    .Select(p => AttributeDecoder.WireName(image, p, formatter));
                Assert.NotNull(factory.Entries);
                Assert.Equal(keys, factory.Entries.Select(e => e.Key));
                factories++;
            }
        }
        Assert.True(factories > 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SelfConstraintSelectsTheTypedArrayAndLeavesNamedHostsAlone(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [Chunk("host.mjs")]
            public static class Host
            {
                public static BigInt64Array Wide() => BigInt64Array.Of(BigInt.One);
                public static Uint8Array Narrow() => Uint8Array.Of(7);
                public static SharpJs.Web.Array<BigInt> Ordinary() => SharpJs.Web.Array<BigInt>.Of(BigInt.One);
                public static BigInt Copied()
                {
                    BigInt[] source = [BigInt.One, BigInt.Two];
                    var target = new BigInt[2];
                    System.Array.Copy(source, target, 2);
                    var slice = new System.Span<BigInt>(target).ToArray();
                    slice[0] = slice[1];
                    return slice[0];
                }
                public static bool Rejects(object[] array, object value)
                {
                    try { array[0] = value; return false; }
                    catch (System.ArrayTypeMismatchException) { return true; }
                }
                public static bool WrongHost() => Rejects(new BigInt[1], new Date());
                public static bool WrongManaged() => Rejects(new string[1], BigInt.One);
                public static bool WrongCopy()
                {
                    try { System.Array.Copy(new object[] { "1" }, new BigInt[1], 1); return false; }
                    catch (System.InvalidCastException) { return true; }
                }
                public static Date DateItem(Date item) => new Date[] { item }[0];
                public static string Key() => new PropertyKeyRef[] { "x" }[0].AsString!;
                public static AddEventListenerOptions Option() => new[] { new AddEventListenerOptions(Once: true) }[0];
            }
            """, optimize);
        await Check(result, """
            assert.deepEqual(p.Wide(), BigInt64Array.of(1n));
            assert.deepEqual(p.Narrow(), Uint8Array.of(7));
            assert.deepEqual(p.Ordinary(), [1n]);
            assert.equal(p.Copied(), 2n);
            assert.equal(p.WrongHost(), true);
            assert.equal(p.WrongManaged(), true);
            assert.equal(p.WrongCopy(), true);
            const d = Object.freeze(new Date());
            assert.equal(p.DateItem(d), d);
            assert.equal(p.Key(), "x");
            assert.equal(p.Option().once, true);
            """);
    }

    private static CompilationResult Translate(string code, bool optimize)
    {
        var result = CompileApplication(code, set => SharpJsCompiler.Compile(set, whitelistOptimizations: optimize));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    }

    private static async Task Check(CompilationResult result, string script)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./host.mjs";

                """ + script);
        }
        finally { dir.Delete(true); }
    }
}
