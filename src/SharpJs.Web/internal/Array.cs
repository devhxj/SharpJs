namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Array&lt;T&gt;</c>.</summary>
[ESHost]
public sealed class Array<T>
{
    [ESInline("[]")]
    public extern Array();

    public extern int Length
    {
        [ESInline("((__arg1).length | 0)")]
        get;
    }

    public extern T this[int index]
    {
        [ESInline("(__arg1)[(__arg2) | 0]")]
        get;
        [ESInline("((__arg1)[(__arg2) | 0] = __arg3)")]
        set;
    }

    [ESInline("(__arg1).push(__arg2)")]
    public extern void Push(T item);

    [ESInline("(__arg1).pop()")]
    public extern T Pop();

    [ESInline("(__arg1).shift()")]
    public extern T Shift();

    [ESInline("(__arg1).at((__arg2) | 0)")]
    public extern T At(int index);

    [ESInline("(__arg1).includes(__arg2)")]
    public extern bool Includes(T item);

    [ESInline("(__arg1).splice((__arg2) | 0, (__arg3) | 0)")]
    public extern void Splice(int start, int deleteCount);

    [ESInline("((__arg1).length = 0)")]
    public extern void Clear();

    [ESInline("(__arg1).join(__arg2)")]
    public extern string Join(string separator);

    [ESInline("(__arg1).slice((__arg2) | 0, (__arg3) | 0)")]
    public extern Array<T> Slice(int start, int end);
}
