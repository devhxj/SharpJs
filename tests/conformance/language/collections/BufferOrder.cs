using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var stack = new Stack<int>();
        var queue = new Queue<int>();
        stack.Push(x);
        stack.Push(9);
        queue.Enqueue(x);
        queue.Enqueue(9);
        int result = ((ICollection)queue).Count + stack.First() - queue.First();
        foreach (var item in stack) result = result * 10 + item;
        foreach (var item in queue) result = result * 10 + item;
        var view = new List<int> { 1, 2 }.AsReadOnly();
        foreach (var item in view) result += item;
        var cursor = stack.GetEnumerator();
        stack.Pop();
        try { cursor.MoveNext(); }
        catch (InvalidOperationException) { return result; }
        return -1;
    }
}
