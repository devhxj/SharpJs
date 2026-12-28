using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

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
            Assert.Empty(AttributeDecoder.Decode(image, type.GetCustomAttributes(), formatter, ContractNames.ESHostAttribute));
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
        using var set = AssemblySet.Open(typeof(Web.ESModuleAttribute).Assembly.Location, [AssemblySet.FrameworkDirectory]);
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
    public async Task HostNamesFollowTheDeclaringTypeAndAnonymousResultsUseTheirInstance(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [ESModule("host.mjs")]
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
            assert.equal(options.localeMatcher, "best fit");
            assert.equal(options.style, undefined);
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
            [ESName("globalThis")]
            public static class Local
            {
                public static int Read() => 17;
            }
            [ESModule("host.mjs")]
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
            [ESModule("host.mjs")]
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
            [String] public enum Mode { [ESName("")] Empty, [ESName("a-b")] Named, Other }
            public enum Numeric { [ESName("no")] Value = 1 }
            public record A([property: ESName("x")] int X);
            public record B([property: Spread] A Data, [property: ESName("x")] int Override, bool Enabled);
            public record Checked(int X) { public int X { get; init; } = X + 1; }
            public record Swapped
            {
                public int X { get; init; }
                public int Y { get; init; }
                public Swapped(int X, int Y) { this.X = Y; this.Y = X; }
            }
            public record Value(int X);
            [ESModule("other.mjs")]
            public static class Other
            {
                public static Mode State = Mode.Named;
            }
            [ESModule("host.mjs")]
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
    public async Task SelfConstraintSelectsTheTypedArrayAndLeavesNamedHostsAlone(bool optimize)
    {
        var result = Translate("""
            using SharpJs.Web;
            [ESModule("host.mjs")]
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
