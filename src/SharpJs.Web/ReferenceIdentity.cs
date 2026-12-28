namespace SharpJs.Web;

/// <summary>为使用引用相等的原生对象分配稳定的散列码。</summary>
/// <remarks>弱键不会延长对象生命周期，也无需给外部对象添加隐藏属性。修改 Date 的时间不改变键的身份。</remarks>
internal static class ReferenceIdentity
{
    private static readonly WeakMap<object, int> Codes = new();
    private static int next;

    internal static int Hash(object key)
    {
        if (Codes.Has(key)) return Codes.Get(key);
        var code = unchecked(++next);
        Codes.Set(key, code);
        return code;
    }
}
