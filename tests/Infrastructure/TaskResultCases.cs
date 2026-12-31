namespace SharpJs.Tests;

/// <summary>同一份源码经 Roslyn CFG、状态机 CIL 和直接异步 CIL 验证。</summary>
public static class TaskResultCases
{
    public static IEnumerable<object[]> Reads()
    {
        string[] safe =
        [
            "return Task.FromResult(x).Result;",
            "var done = Task.FromResult(x); var alias = done; return alias.Result;",
            "return Task.FromException<int>(new Exception()).Result;",
            "return Task.FromCanceled<int>(new CancellationToken(true)).Result;",
            "await task; return task.Result;",
            "var copy = task; await copy.ConfigureAwait(false); return task.Result;",
            "var copy = task; await task; task = other; return copy.Result;",
            "if (x > 0) await task; else await task.ConfigureAwait(true); return task.Result;",
            "task = x > 0 ? Task.FromResult(x) : Task.FromResult(0); return task.Result;",
            "if (!task.IsCompleted) await task; return task.Result;",
            "if (task.IsCompletedSuccessfully) return task.Result; return 0;",
            "if (task.IsCompleted && x != 0) return task.Result; return 0;",
            "if (task.IsFaulted || task.IsCanceled) return task.Result; return 0;",
            "while (!task.IsCompleted) await Task.Yield(); return task.Result;",
            "try { await task; } catch { return 0; } return task.Result;",
            "try { await task; } catch { task = Task.FromResult(x); } return task.Result;",
            "var alias = task; if (x != 0) { task = other; await other; } else await alias; return task.Result;",
            "var configured = task.ConfigureAwait(false); await configured; return task.Result;",
            "var saved = task; await task.ConfigureAwait((task = other) == null); return saved.Result;",
            "await task; do { task = Load(x); await task; } while (--x > 0); return task.Result;",
            "return await task.ContinueWith(t => t.Result);",
            "return await task.ContinueWith(t => { var copy = t; return copy.Result + x; });",
            "return await task.ContinueWith((t, state) => t.Result, new object());",
            "return await await task.ContinueWith(async t => { await Task.Yield(); return t.Result; });",
            "return new Fake().Result;",
            "return ValueTask.FromResult(x).Result;"
        ];
        foreach (var body in safe) yield return [Source(body), true];

        string[] unsafeReads =
        [
            "return task.Result;",
            "return Load(x).Result;",
            "Fake.Await(task); return task.Result;",
            "if (x > 0) await task; return task.Result;",
            "if (x > 0) await task; else await other; return task.Result;",
            "await other; return task.Result;",
            "var alias = task; await alias; task = other; return task.Result;",
            "var alias = task; if (x > 0) alias = other; await alias; return task.Result;",
            "await task; if (x > 0) task = Load(x); return task.Result;",
            "task = x > 0 ? Task.FromResult(x) : Load(x); return task.Result;",
            "var copy = task; await task; Replace(ref copy, other); return copy.Result;",
            "await task; while (x-- > 0) { var k = task.Result; task = Load(k); } return 0;",
            "while (x-- > 0) await task; return task.Result;",
            "if (!task.IsCompleted) return task.Result; return 0;",
            "if (task.IsCompleted || other.IsCompleted) return task.Result; return 0;",
            "if (x != 0 && task.IsCompleted) return 0; return task.Result;",
            "var configured = task.ConfigureAwait(false); task = other; await configured; return task.Result;",
            "await task.ConfigureAwait((task = other) == null); return task.Result;",
            "await task; try { if (x != 0) task = other; } finally { x += task.Result; } return x;",
            "await task; try { if (x != 0) task = other; throw new Exception(); } catch { return task.Result; }",
            "try { await task; } catch { } return task.Result;",
            "try { await task; } finally { task = other; } return task.Result;",
            "try { task = other; throw new Exception(); } catch { return task.Result; }",
            "return await task.ContinueWith(t => other.Result);",
            "return await task.ContinueWith(t => { t = other; return t.Result; });",
            "return await task.ContinueWith((t, s) => ((Task<int>)s).Result, other);",
            "Func<Task<int>, int> f = t => t.Result; return f(other) + await task.ContinueWith(f);",
            "int Read(Task<int> value) => value.Result; return Read(other) + await task.ContinueWith(Read);",
            "return Fake.FromResult(task).Result;",
            "return Fake.ContinueWith(task, t => t.Result);",
            "await task.ConfigureAwait(false); return (task = other).Result;"
        ];
        foreach (var body in unsafeReads) yield return [Source(body), false];

        const string read = "static int Read(Task<int> t) => t.Result;";
        const string observe = """
            static int Read(Task<int> t)
            {
                if (t.IsFaulted) { _ = t.Exception; return 0; }
                return t.IsCanceled ? 0 : t.Result;
            }
            """;
        const string relay = "static int Relay(Task<int> t) => Read(t);";
        const string select = "static int Select(Task<int> left, Task<int> right) => right.Result;";
        const string recurse = "static int Recur(Task<int> t, int i) => i == 0 ? t.Result : Recur(t, i - 1);";
        yield return [Source("return Read(Task.FromResult(x));", read), true];
        yield return [Source("await task; return Read(task);", read), true];
        yield return [Source("if (task.IsCompleted) return Read(task); return await task.ContinueWith(t => Read(t) + x);", observe), true];
        yield return [Source("return await task.ContinueWith(t => Relay(t));", read + relay), true];
        yield return [Source("return await task.ContinueWith(t => Read(other));", read), false];
        yield return [Source("if (task.IsCompleted) return Read(task); return Read(other);", observe), false];
        yield return [Source("return Read(task);", observe), false];
        yield return [Source("if (task.IsCompleted) return Relay(task); return Relay(other);", read + relay), false];
        yield return [Source("await task; return Select(right: task, left: task = other);", select), true];
        yield return [Source("await task; return Select(left: task, right: task = other);", select), false];
        yield return [Source("await task; return Recur(task, 2);", recurse), true];
        yield return [Source("return Recur(task, 2);", recurse), false];
        yield return [Source("await task; return Read(task);", "public " + read), false];
        yield return [Source("Func<Task<int>, int> f = Read; await task; return Read(task) + f(other);", read), false];
        yield return [Source("await task; return Read(task);",
            "static int Read(Task<int> t) { t = Load(1); return t.Result; }"), false];
        yield return [Source("await task; return await Read(task);",
            "static async Task<int> Read(Task<int> t) { await Task.Yield(); return t.Result; }"), true];
        const string generic = "static T Read<T>(Task<T> t) => t.Result;";
        const string genericAsync = "static async Task<T> Read<T>(Task<T> t) { await Task.Yield(); return t.Result; }";
        yield return [Source("await task; return Read(task) + Read(Task.FromResult(42));", generic), true];
        yield return [Source("await task; return Read(task) + Read(other);", generic), false];
        yield return [Source("await task; return await Read(task) + (await Read(Task.FromResult(true)) ? 1 : 0);", genericAsync), true];
        yield return [Source("await task; return await Read(task) + (await Read(Flag()) ? 1 : 0);",
            genericAsync + " static async Task<bool> Flag() { await Task.Yield(); return true; }"), false];
        yield return [Source("static int Local(Task<int> t) => t.Result; await task; return Local(task);"), true];
        yield return [Source("static int Local(Task<int> t) => t.Result; await task; return Local(other);"), false];
        yield return [Source("return await task.ContinueWith(t => Read(t), TaskContinuationOptions.ExecuteSynchronously);", observe), true];
        yield return [Source("if (task.IsCompleted) return Read(task); return await task.ContinueWith(t => Read(t), TaskContinuationOptions.ExecuteSynchronously);", observe), true];
        yield return [Source("if (task.IsCompleted) return Read(task); return await task.ContinueWith(t => Read(other));", observe), false];
        yield return [Source("try { await task; } catch { return Read(other); } return Read(task);", read), false];
        yield return [Source("await task; return Read(task);", read + " public static int Unknown(Task<int> value) => Read(value);"), false];
        yield return [Source("await task; return Read(task);",
            "static int Read(Task<int> t) { Replace(ref t, Load(1)); return t.Result; }"), false];
        yield return [Source("await task; return Read(task);",
            "static int Read(Task<int> t) { var old = t; t = Load(1); return old.Result; }"), true];
        yield return [Source("await task; return Indirect(task, other, x);",
            read + "static int Indirect(Task<int> t, Task<int> u, int n) => n == 0 ? Read(t) : Indirect(u, t, n - 1);"), false];
    }

    private static string Source(string body, string helpers = "") => $$"""
        using System;
        using System.Threading;
        using System.Threading.Tasks;

        [SharpJs.Web.Chunk("probe.js")]
        public static class Entry
        {
            static void Replace(ref Task<int> value, Task<int> other) => value = other;
            static async Task<int> Load(int x) { await Task.Yield(); return x; }
            {{helpers}}
            public static async Task<int> Run(Task<int> task, Task<int> other, int x)
            {
                {{body}}
            }
        }
        sealed class Fake
        {
            public static void Await(Task<int> task) { }
            public int Result => 5;
            public static Task<int> FromResult(Task<int> task) => task;
            public static int ContinueWith(Task<int> task, Func<Task<int>, int> f) => f(task);
        }
        """;
}
