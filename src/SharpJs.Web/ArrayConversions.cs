namespace SharpJs.Web;

/// <summary>通过集合的公开协议复制元素。转换后的 Array 与原集合独立，保留只读视图和列表的修改语义。</summary>
public partial class Array<T>
{
    private static Array<T> CopyFrom(IEnumerable<T> source)
    {
        var result = new Array<T>();
        foreach (var item in source) result.Push(item);
        return result;
    }

    private static List<T> CopyToList(Array<T> source)
    {
        var result = new List<T>();
        foreach (var item in (T[])source) result.Add(item);
        return result;
    }
}
