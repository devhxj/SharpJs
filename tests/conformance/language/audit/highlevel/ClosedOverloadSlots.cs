interface IPair<T>
{
    int Pick(T n);
    int Pick(int n);
}

class First<T> : IPair<T>
{
    public virtual int Pick(T n) => 1;
    public virtual int Pick(int n) => 2;
}

class Last<T> : First<T>
{
    public override int Pick(int n) => 3;
    public override int Pick(T n) => 4;
}

class Explicit<T> : IPair<T>
{
    int IPair<T>.Pick(T n) => 5;
    int IPair<T>.Pick(int n) => 6;
}

class PairBox<T>
{
    public virtual int Choose<U>(T first, U second) => 1;
    public virtual int Choose<U>(U first, T second) => 2;
}

class Final<T> : PairBox<T>
{
    public override int Choose<U>(U first, T second) => 3;
    public override int Choose<U>(T first, U second) => 4;
}

interface IForward<A, B> : IPair<B> {}

class Base<A, B>
{
    public virtual int Pick(A value) => 7;
    public virtual int Pick(int value) => 8;
}

class Middle<X, Y> : Base<Y, X>, IForward<X, Y> {}

class Leaf<P, Q> : Middle<Q, P>
{
    public override int Pick(int value) => 9;
    public override int Pick(P value) => 0;
}

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int Pair<T>(IPair<T> p, T n) => p.Pick(n) * 10 + p.Pick(2);
    private static int Class<T>(First<T> p, T n) => p.Pick(n) * 10 + p.Pick(2);
    private static int Generic<T, U>(PairBox<T> p, T x, U y) => p.Choose<U>(x, y) * 10 + p.Choose<U>(y, x);

    public static int Run(int x)
    {
        int result = Pair(new First<int>(), x) * 100 + Class(new First<int>(), x);
        result = result * 31 + Class(new Last<int>(), x);
        result = result * 37 + Pair(new Last<int>(), x);
        result = result * 41 + Pair(new Explicit<int>(), x);
        result = result * 43 + Generic(new Final<int>(), x, 2);
        result = result * 47 + Pair(new Middle<int, int>(), x);
        return result * 53 + Pair(new Leaf<int, int>(), x);
    }
}
