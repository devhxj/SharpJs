namespace SyntaxCases.Forms
{
    extern alias samples;
    using unsafe IntPointer = int*;

    [Tag(name: "forms")]
    public interface IItem : IDisposable
    {
        int Value { get; }
        int this[int index] { get; }
        event Action Changed;
    };

    [Tag("delegate")]
    public delegate T Factory<T>() where T : class?;

    public enum Kind
    {
        [Tag("member")] Ready
    };

    [Tag("record")]
    public record Data<T>(T Value) where T : notnull;

    [Tag("union")]
    public union Result<T>(T, string) : IDisposable where T : struct
    {
        public void Dispose() { }
    }

    public struct Amount<T> where T : struct
    {
        [Tag("field")]
        public int Value;

        [Tag("sum")]
        public static Amount<T> operator +(Amount<T> x, Amount<T> y)
        {
            return new() { Value = x.Value + y.Value };
        }

        [Tag("convert")]
        public static explicit operator int(Amount<T> x)
        {
            return x.Value;
        }

        public static explicit operator checked int(Amount<T> x) => x.Value;
    };

    public interface IConvert<T> where T : IConvert<T>
    {
        static abstract T operator +(T a, T b);
        static abstract explicit operator int(T value);
    }

    public struct Explicit : IConvert<Explicit>
    {
        static Explicit IConvert<Explicit>.operator +(Explicit a, Explicit b) => a;
        static explicit IConvert<Explicit>.operator int(Explicit value) => 42;
    }

    public sealed class Item<T> : IItem where T : class?
    {
        [Tag("ctor")]
        public Item() { }

        [Tag("finalizer")]
        unsafe ~Item() => Updated = null;

        [Tag("event")]
        public event Action? Updated;

        [Tag("custom")]
        event Action IItem.Changed
        {
            add { Updated += value; }
            remove { Updated -= value; }
        }

        int IItem.Value => 42;
        [Tag("index")]
        int IItem.this[int index] => index;
        public void Dispose()
        {
            Updated?.Invoke();
            Updated = null;
        }
    }

    public static class Forms
    {
        extension<T>(T[] data) where T : struct
        {
            public T Head => data[0];
        };

        public static unsafe int Pointer(ref int value)
        {
            delegate*<ref int, int> read = &Read;
            fixed (IntPointer p = &value)
            {
                return read(ref *p);
            }
        }

        public static int Read(ref int n) => n;

        private static async IAsyncEnumerable<(int, int)> Entries()
        {
            await Task.Yield();
            yield return (12, 30);
        }

        public static async Task<bool> Run()
        {
            static T Echo<T>(T value) where T : struct
            {
                return value;
            }

            Func<Task<int>> get = async delegate { await Task.Yield(); return 42; };
            Func<int, Task<int>> pass = static async x => { await Task.Yield(); return x; };
            Func<int, Task<int>> copy = async (int x) => { await Task.Yield(); return x; };
            var grid = new[,] { { 12, 30 } };
            int sum;
            for (sum = 0; sum < 1; sum++) { }
            var values = new[] { grid[0, 0], grid[0, 1] };
            var query = from int x in values
                        join int y in values on x equals y
                        select x;
            var stream = new System.IO.MemoryStream();
            await using (stream)
            {
                await foreach (var (x, y) in Entries())
                {
                    sum = x + y;
                }
            }
            int result = sum switch
            {
                int n when n > 0 => Echo(n),
                _ => 0
            };
            return values is [12, 30] pair && pair.Head == 12 && query.Sum() == result &&
                Pointer(ref result) == 42 && await copy(await pass(await get())) == samples::CycleCase.Run();
        }
    }
};

namespace SyntaxCases.Forms
{
    /// <summary>
    /// <see cref="Number.operator checked +(Number, Number)"/>
    /// <see cref="Amount{T}.explicit operator checked int(Amount{T})"/>
    /// <see cref="Forms.Read(ref int)"/>
    /// <see cref="References.ReadAgain(ref readonly int)"/>
    /// <see cref="Forms.extension{T}(T[]).Head"/>
    /// </summary>
    public sealed class ReferenceGuide;
}
