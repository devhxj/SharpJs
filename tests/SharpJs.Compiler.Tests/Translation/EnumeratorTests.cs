using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>核对托管枚举器、集合版本和宿主迭代协议在最终 JS 中的衔接。</summary>
public sealed class EnumeratorTests : TranslationTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task ResetUsesTheInterfaceSlotOrTheVersionedCollection(bool optimize, bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "EnumeratorReset", optimize, maps, "collections");
            var module = Parse(result, "probe.js");
            var reset = ImportedName(module, "./bcl/CollectionModule.js", "ResetCollectionEnumerator");
            var dispatch = Assert.Single(Nodes(Functions(module)["Reset"]).OfType<ConditionalExpression>());
            Assert.Single(Calls(dispatch.Alternate, reset));
            var slot = Assert.IsAssignableFrom<MemberExpression>(Assert.IsType<CallExpression>(dispatch.Consequent).Callee);
            var name = Assert.IsType<Identifier>(slot.Property).Name;
            var bridge = Assert.Single(Nodes(module).OfType<MethodDefinition>(),
                m => m.Key is Identifier id && id.Name == name);
            Assert.Single(MemberCalls(bridge, "Reset__"));

            var runtime = Functions(Parse(result, "bcl/CollectionModule.js"));
            Assert.Single(Calls(runtime["ResetCollectionEnumerator"], "CheckedSource"));
            Assert.Single(Calls(runtime["MoveNextCollectionEnumerator"], "CheckedSource"));
            Assert.Single(Calls(runtime["CheckedSource"], "CheckVersion"));
            Assert.Single(Calls(runtime["ResetCollectionEnumerator"], "GetIterator"));
            Assert.Single(Calls(runtime["GetCollectionEnumerator"], "UnwrapView"));
            Assert.Single(Nodes(runtime["GetIterator"]).OfType<MemberExpression>(),
                m => m is { Object: Identifier { Name: "Symbol" }, Property: Identifier { Name: "iterator" } });
            CheckListFactory("ListT1Module", "FromSource", "collection");
            CheckListFactory("EnumerableModule", "ToList", "source");

            void CheckListFactory(string owner, string method, string parameter)
            {
                var file = Parse(result, $"bcl/{owner}.js");
                var factory = ImportedName(file, "./CollectionModule.js", "MaterializeList");
                var call = Assert.Single(Calls(Functions(file)[method], factory));
                Assert.Equal(parameter, Assert.IsType<StringLiteral>(call.Arguments[^1]).Value);
            }

            await Expect(dir, result, 109, """
                import { GetCollectionEnumerator as open, GetCollectionEnumeratorCurrentObject as current, MoveNextCollectionEnumerator as move, ResetCollectionEnumerator as reset } from "./bcl/CollectionModule.js";
                const events = [];
                const host = {
                  get [Symbol.iterator]() {
                    events.push("get");
                    return function () {
                      assert.strictEqual(this, host);
                      events.push("open");
                      return [null, "ok"].values();
                    };
                  }
                };
                for (const source of [host, [null, "ok"]]) {
                  for (const key of ["$version", "$elementBox", "$open", "$available", "$items"])
                    Object.defineProperty(source, key, { get() { assert.fail(key); } });
                  const cursor = open(source);
                  assert.ok(move(cursor));
                  assert.equal(current(cursor), null);
                  if (source === host) assert.throws(() => reset(cursor), e => e.$type === "System.NotSupportedException");
                  assert.ok(move(cursor));
                  assert.equal(current(cursor), "ok");
                  assert.ok(!move(cursor));
                }
                assert.deepEqual(events, ["get", "open"]);
                """);
        }
        finally { dir.Delete(true); }
    }
}
