using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    [Jazor(Op.Import, RuntimeOp.RectangularArray)]
    public static object? RectangularArray(string element, object dimensions, object? ctor, object? factory,
        object? hostConstructor = null, bool nativeValue = false)
    {
        int rank = JsRuntime.Length(dimensions);
        int length = 1;
        for (int i = 0; i < rank; i++)
        {
            int size = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(dimensions, i)));
            if (size < 0) throw new OverflowException();
            length = checked(length * size);
        }
        var array = CreateArray(ctor, length, element, factory, hostConstructor, nativeValue);
        JsRuntime.Set(array, "$dimensions", dimensions);
        var suffix = JsRuntime.Concat2("[", JsRuntime.Concat2(JsRuntime.RepeatText(",", rank - 1), "]"));
        JsRuntime.Set(array, "$type", JsRuntime.Concat2(element, suffix));
        return array;
    }

    [Jazor(Op.Import, "instance int32 System.Array::GetLength(int32)", DifferentialCase = "language:arrays/Rectangular.cs")]
    public static int ArrayDimension(object? array, int dimension)
    {
        if (JsRuntime.IsNullish(array)) throw new NullReferenceException();
        var shape = JsRuntime.Get(array, "$dimensions");
        if (JsRuntime.IsNullish(shape))
        {
            if (dimension != 0) throw new IndexOutOfRangeException();
            return JsRuntime.Length(array);
        }
        if (dimension < 0 || dimension >= JsRuntime.Length(shape)) throw new IndexOutOfRangeException();
        return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(shape, dimension)));
    }

    private static int RectangularIndex(object? array, object indices)
    {
        int index = 0;
        for (int i = 0; i < JsRuntime.Length(indices); i++)
        {
            int size = ArrayDimension(array, i);
            int coordinate = JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.GetIndex(indices, i)));
            if (coordinate < 0 || coordinate >= size) throw new IndexOutOfRangeException();
            index = index * size + coordinate;
        }
        return index;
    }

    /// <summary>与 TupleGet 相同，只借用当前位置。按值读取时由闭合调用的 CloneReturn 隔离副本。</summary>
    [Jazor(Op.Import, RuntimeOp.RectangularGet)]
    public static object? RectangularGet(object? array, object indices) =>
        JsRuntime.GetIndex(array, RectangularIndex(array, indices));

    [Jazor(Op.Import, RuntimeOp.RectangularSet)]
    public static void RectangularSet(object? array, object indices, object? value)
    {
        int index = RectangularIndex(array, indices);
        StoreElement(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), value);
    }

    [Jazor(Op.Import, RuntimeOp.RectangularAddress)]
    public static object? RectangularAddress(object? array, object indices)
    {
        int index = RectangularIndex(array, indices);
        return ElementRef(array, index, JsRuntime.GetBoolean(array, "$elemIsStruct"), false);
    }
}
