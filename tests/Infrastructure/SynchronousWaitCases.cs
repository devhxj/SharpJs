namespace SharpJs.Tests;

/// <summary>用相同源码验证 IDE 与编译器。每项只含一次目标调用，避免一个禁止项掩盖另一个重载。</summary>
public static class SynchronousWaitCases
{
    public static IEnumerable<object[]> Calls()
    {
        string[] waits =
        [
            "task.Wait()", "task.Wait(timeout)", "task.Wait(timeout, token)",
            "task.Wait(1)", "task.Wait(1, token)", "task.Wait(token)",
            "Task.WaitAll(tasks)", "Task.WaitAll(tasks, token)", "Task.WaitAll(tasks, 1)",
            "Task.WaitAll(tasks, 1, token)", "Task.WaitAll(tasks, timeout)",
            "Task.WaitAll((IEnumerable<Task>)tasks, token)", "Task.WaitAll((ReadOnlySpan<Task>)tasks)",
            "Task.WaitAny(tasks)", "Task.WaitAny(tasks, token)", "Task.WaitAny(tasks, timeout)",
            "Task.WaitAny(tasks, 1)", "Task.WaitAny(tasks, 1, token)", "_ = result.Result"
        ];
        foreach (var call in waits) yield return [call];
    }

    public static string Source(string call) => $$"""
        using System;
        using System.Collections.Generic;
        using System.Threading;
        using System.Threading.Tasks;

        [SharpJs.Web.Chunk("sync.js")]
        public static class Sync
        {
            public static void Run(Task task, Task[] tasks, Task<int> result, TimeSpan timeout, CancellationToken token) =>
                Helper.Wait(task, tasks, result, timeout, token);
        }

        static class Helper
        {
            public static void Wait(Task task, Task[] tasks, Task<int> result, TimeSpan timeout, CancellationToken token)
            {
                {{call}};
            }
        }

        static class Unused
        {
            public static void Wait(Task task, Task[] tasks, Task<int> result, TimeSpan timeout, CancellationToken token)
            {
                {{call}};
            }
        }
        """;
}
