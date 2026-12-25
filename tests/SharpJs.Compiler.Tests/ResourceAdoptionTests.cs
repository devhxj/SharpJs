using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class ResourceAdoptionTests : TranslationTest
{
    private const string Source = """
        using System;
        using SharpJs.Web;

        public sealed class Resource : IDisposable
        {
            public int Id;
            public Resource(int id) { Id = id; }
            public void Dispose() { Probe.DisposeOrder = Probe.DisposeOrder * 10 + Id; }
        }

        public sealed class Explicit : IDisposable
        {
            void IDisposable.Dispose() { Probe.DisposeOrder += 7; }
            public void Dispose() { Probe.DisposeOrder += 99; }
        }

        public sealed class Cursor : IDisposable
        {
            private int current;
            public int Current => current;
            public bool MoveNext()
            {
                current = current + 1;
                return current <= 3;
            }
            public void Dispose() { Probe.DisposeOrder = Probe.DisposeOrder * 10 + 7; }
        }

        public sealed class Sequence
        {
            public Cursor GetEnumerator() => new Cursor();
        }

        [ESModule("resources.js")]
        public static class Probe
        {
            public static int DisposeOrder;

            public static int UsingReturn(bool early)
            {
                DisposeOrder = 0;
                using (var resource = new Resource(4))
                {
                    DisposeOrder = DisposeOrder * 10 + 1;
                    if (early) return DisposeOrder * 10 + 2;
                }
                return DisposeOrder * 10 + 3;
            }

            public static int UsingThrow(bool fail)
            {
                DisposeOrder = 0;
                try
                {
                    using (var resource = new Resource(5))
                    {
                        DisposeOrder = DisposeOrder * 10 + 1;
                        if (fail) throw new InvalidOperationException("boom");
                    }
                }
                catch (InvalidOperationException)
                {
                    DisposeOrder = DisposeOrder * 10 + 2;
                }
                return DisposeOrder * 10 + 3;
            }

            public static int ExplicitDispose()
            {
                DisposeOrder = 0;
                using (var item = new Explicit()) { DisposeOrder = 1; }
                return DisposeOrder;
            }

            public static int CursorForeach()
            {
                DisposeOrder = 0;
                int sum = 0;
                using (var cursor = new Sequence().GetEnumerator())
                {
                    while (cursor.MoveNext())
                    {
                        int item = cursor.Current;
                        sum = sum * 10 + item;
                        if (item == 2) break;
                    }
                }
                return sum * 100 + DisposeOrder;
            }

            public static int CursorContinue()
            {
                DisposeOrder = 0;
                int sum = 0;
                using (var cursor = new Sequence().GetEnumerator())
                {
                    while (cursor.MoveNext())
                    {
                        int item = cursor.Current;
                        if (item == 2) continue;
                        sum = sum * 10 + item;
                    }
                }
                return sum * 100 + DisposeOrder;
            }
        }
        """;

    [Fact]
    public async Task UsingAndEnumeratorProtocolsExecuteWithExactCleanupOrder()
    {
        var result = Compile(Source);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, method =>
            method.Method.Contains("UsingReturn", StringComparison.Ordinal) &&
            method.VisitedNodes.Contains("UsingInstruction") &&
            method.Decisions.Contains("using: ILSpy resource protocol") &&
            method.Decisions.Contains("using: non-null resource"));
        Assert.Contains(result.MethodTranslations, method =>
            method.Method.Contains("CursorForeach", StringComparison.Ordinal) &&
            method.Decisions.Contains("foreach: enumerator protocol"));

        var js = Assert.Single(result.Files, file => file.RelativePath == "resources.js").Content;
        var module = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 }).ParseModule(js, "resources.js");
        Assert.Contains(Descendants(module), node => node is TryStatement { Finalizer: not null });

        var directory = Directory.CreateTempSubdirectory("sharpjs-resources-");
        try
        {
            result.WriteTo(directory.FullName);
            var runner = Path.Combine(directory.FullName, "run.mjs");
            await File.WriteAllTextAsync(runner, """
                import { UsingReturn, UsingThrow, CursorForeach, CursorContinue, ExplicitDispose } from "./resources.js";
                process.stdout.write(JSON.stringify([
                  UsingReturn(true), UsingReturn(false), UsingThrow(false), UsingThrow(true),
                  CursorForeach(), CursorContinue(), ExplicitDispose()
                ]));
                """, TestContext.Current.CancellationToken);
            var node = await NodeHostClient.RunFileAsync(runner, cancellationToken: TestContext.Current.CancellationToken);
            Assert.True(node.ExitCode == 0, node.Stderr);
            Assert.Equal("[12,143,153,1523,1207,1307,8]", node.Stdout);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static IEnumerable<Node> Descendants(Node node)
    {
        foreach (var child in node.ChildNodes)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }
}
