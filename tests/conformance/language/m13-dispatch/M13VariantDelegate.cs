using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private class Base { }
    private sealed class Derived : Base { }
    private delegate TResult Mapper<in T, out TResult>(T value);
    private delegate T Invariant<T>(T value);
    private static Derived Make(Base input) => new Derived();

    public static int Run(int x)
    {
        Mapper<Base, Derived> mapper = Make;
        object both = mapper + mapper;
        object same = (Invariant<Derived>)(item => item);
        object action = (Action<Base>)(_ => { });
        object factory = (Func<Derived>)(() => new Derived());
        int n = (both is Mapper<Derived, Base> ? 1 : 0) + (same is Invariant<Base> ? 2 : 0)
            + (action is Action<Derived> ? 4 : 0) + (factory is Func<Base> ? 8 : 0);
        return ((Mapper<Derived, Base>)both)(new Derived()) is Derived ? n + x : -50;
    }
}
