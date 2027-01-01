using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>核对编译器生成的静态方法组缓存。只有唯一的读取和写回都属于同一个 ??= 时，才能忽略缓存身份。</summary>
/// <remarks>类型规划先排除初始化器和动态成员，再以当前编译的绑定站点核对读写。
/// 直接调用还须由使用方排除比较、多播、逃逸和参数适配。普通静态字段不参加投影。</remarks>
internal sealed class MethodGroupCaches
{
    private readonly record struct Slot(string Owner, string Field);
    private readonly HashSet<Slot> candidates = [];

    internal void Register(LoadedAssembly image, TypeDefinitionHandle type, string key,
        IEnumerable<(FieldDefinitionHandle Handle, string JsName)> fields)
    {
        if (!CompilerGeneratedName.IsGenerated(image, type, CompilerGeneratedTypeKind.DelegateCache)) return;
        var reader = image.Metadata;
        foreach (var (handle, name) in fields)
        {
            var field = reader.GetFieldDefinition(handle);
            if (CompilerGeneratedName.TryDecodeField(reader.GetString(field.Name), out var generated) &&
                generated.Kind == CompilerGeneratedFieldKind.CachedDelegate)
                candidates.Add(new(key, name));
        }
    }

    internal void Verify(IEnumerable<BoundOperation[]> sites)
    {
        if (candidates.Count == 0) return;
        HashSet<Slot> reads = [], writes = [];
        foreach (var site in sites)
        foreach (var operation in site)
        {
            switch (operation)
            {
                case BoundLoadStaticField { InternalTypeKey: { } owner } load:
                    Observe(new(owner, load.JsName), reads);
                    break;
                case BoundStoreStaticField { InternalTypeKey: { } owner } store:
                    Observe(new(owner, store.JsName), writes);
                    break;
                case BoundMakeRef { Target: IrMemberReferenceTarget address }:
                    candidates.Remove(new(address.ReceiverTypeKey, address.MemberName));
                    break;
            }
        }
        candidates.IntersectWith(reads);
        candidates.IntersectWith(writes);

        void Observe(Slot slot, HashSet<Slot> seen)
        {
            if (candidates.Contains(slot) && !seen.Add(slot)) candidates.Remove(slot);
        }
    }

    internal bool IsPrivateToSite(BoundLoadStaticField field) =>
        field.InternalTypeKey is { } owner && candidates.Contains(new(owner, field.JsName));

    /// <summary>同一个生成类型可能还要为逃逸委托保留其他字段。由最终引用图逐项决定去留。</summary>
    internal IEnumerable<(string Owner, string Member)> Fields => candidates.Select(slot => (slot.Owner, slot.Field));
}
