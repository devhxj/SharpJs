using System;

interface IRoot<T> { int Read(int n) => n; }
interface ILeft<T> : IRoot<T> { int IRoot<T>.Read(int n) => n + 1; }
interface IRight<T> : IRoot<T> { int IRoot<T>.Read(int n) => n + 2; }
interface IJoin<T> : IRight<T>, ILeft<T> { int IRoot<T>.Read(int n) => n + 3; }
sealed class Concrete : IJoin<int>, ILeft<string> { }

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var value = new Concrete();
        IRoot<int> first = value;
        IRoot<string> second = value;
        Func<int, int> read = first.Read;
        return first.Read(x) * 100 + second.Read(x) * 10 + read(x);
    }
}
