namespace SharpJs.Web;

/// <summary>通过集合的公开协议复制元素。转换后的 Array 与原集合独立，保留只读视图和列表的修改语义。</summary>
public partial class Array<T>
{
    // 原生数组允许变长， CLR 数组有固定长度和元素类型。两边都重新分配，
    // 让普通元素访问完成标量转换和结构体复制，也让 newarr 建立正确的数组身份。
    private static Array<T> CopyFrom(T[] source)
    {
        if (source is null) return null!;
        var result = new Array<T>();
        foreach (var item in source) result.Add(item);
        return result;
    }

    private static T[] CopyToArray(Array<T> source)
    {
        if (source is null) return null!;
        int length = source.Length;
        var result = new T[length];
        for (var i = 0; i < length; i++) result[i] = source[i];
        return result;
    }

    private void CopyElements(T[] array, int arrayIndex)
    {
        var snapshot = CopyToArray(this);
        System.Array.Copy(snapshot, 0, array, arrayIndex, snapshot.Length);
    }

    private static Array<T> CopyFrom(IEnumerable<T> source)
    {
        var result = new Array<T>();
        foreach (var item in source) result.Add(item);
        return result;
    }

    private static List<T> CopyToList(Array<T> source)
    {
        var result = new List<T>();
        int length = source.Length;
        for (var i = 0; i < length; i++) result.Add(source[i]);
        return result;
    }
}
