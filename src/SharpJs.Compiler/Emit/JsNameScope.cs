using System.Globalization;

namespace SharpJs.Compiler.Emit;

/// <summary>声明身份用于查表，语义签名只用于同名竞争，二者都不依赖本次枚举的顺序。</summary>
internal readonly record struct JsDeclaration<T>(T Member, string Preferred, string Source, string Identity,
    string? MethodGroup = null);

/// <summary>每个实现有独立名称。只有参与跨 JS 签名分派的代表才有入口和选择值。</summary>
internal readonly record struct JsMember<T>(T Member, string Name, string? CilSignature = null,
    string? Dispatcher = null, string? Selector = null);

/// <summary>一个开放方法拥有一个已保留的名称。可达的闭合实参按身份排序，只有新增实例才需要另取名称。</summary>
/// <remarks>模块函数和类型方法共用此分配。继承链上的 override 与根槽持有同一个分配表，
/// 使直接调用和虚调用即使只分别见到一部分闭合实参，仍能找到同一实现。</remarks>
internal sealed class JsSpecializations(JsNameScope scope, string name, string identity)
{
    private readonly Dictionary<string, string> names = new(StringComparer.Ordinal);

    internal string Resolve(string key)
    {
        if (names.TryGetValue(key, out var result)) return result;
        result = names.Count == 0 ? name : scope.AllocateNumbered(name + "$" + JsNaming.HashName(identity + "::" + key)[1..]);
        names.Add(key, result);
        return result;
    }

    internal static void Declare(IEnumerable<(JsSpecializations Method, string Key)> instances)
    {
        foreach (var (method, key) in instances.OrderBy(i => i.Method.Identity, StringComparer.Ordinal)
                     .ThenBy(i => i.Key, StringComparer.Ordinal))
            method.Resolve(key);
    }

    private string Identity => identity;
}

/// <summary>单个 JS 词法作用域。父作用域决定遮蔽边界，子作用域的分配不会污染兄弟作用域。</summary>
/// <remarks>原始身份由调用方的元数据句柄或 ILAst 变量持有。只有首选名冲突时才使用稳定语义键，
/// 同一作用域还会复查生成的名字，避免签名摘要与用户声明碰撞。</remarks>
internal sealed class JsNameScope(Func<string, bool>? inherited = null)
{
    private readonly HashSet<string> names = new(StringComparer.Ordinal);

    internal IReadOnlySet<string> Names => names;
    internal void Reserve(string name) => names.Add(name);
    internal bool Contains(string name) => names.Contains(name) || inherited?.Invoke(name) == true;
    private bool TryClaim(string name) => inherited?.Invoke(name) != true && names.Add(name);

    /// <summary>同一名称的多个生存期按本组序号区分。只检查这个词干，不使用作用域全局计数器。</summary>
    internal string AllocateNumbered(string stem, string separator = "$", int first = 1, Func<string, bool>? unavailable = null)
    {
        var name = stem;
        for (int i = first; unavailable?.Invoke(name) == true || !TryClaim(name); i++)
            name = stem + separator + i.ToString(CultureInfo.InvariantCulture);
        return name;
    }

    /// <summary>按声明顺序保留整组首选名，再为占名的变量分配序号。后面的 value2 不能被前面的第二个 value 抢走。</summary>
    /// <remarks>顺序由所属作用域提供，例如签名参数位置、同名变量的生存期或已排序的模块说明符。</remarks>
    internal IEnumerable<(T Member, string Name)> DeclareNumbered<T>(IEnumerable<T> members, Func<T, string> preferred,
        string separator = "$", int first = 1, Func<T, string, bool>? unavailable = null)
    {
        List<(T Member, string Stem)>? conflicts = null;
        foreach (var member in members)
        {
            var name = preferred(member);
            if (unavailable?.Invoke(member, name) != true && TryClaim(name)) yield return (member, name);
            else (conflicts ??= []).Add((member, name));
        }
        if (conflicts == null) yield break;
        foreach (var (member, stem) in conflicts)
            yield return (member, AllocateNumbered(stem, separator, first,
                unavailable == null ? null : name => unavailable(member, name)));
    }

    /// <summary>先保留所有可用的首选名，再尝试原始声明名，最后才按签名消歧。</summary>
    internal IEnumerable<(T Member, string Name)> Declare<T>(IEnumerable<JsDeclaration<T>> declarations)
    {
        var conflicts = new List<JsDeclaration<T>>();
        foreach (var item in declarations.OrderBy(d => d.Preferred, StringComparer.Ordinal)
                     .ThenByDescending(d => d.Preferred == d.Source).ThenBy(d => d.Identity, StringComparer.Ordinal))
        {
            if (TryClaim(item.Preferred)) yield return (item.Member, item.Preferred);
            else conflicts.Add(item);
        }
        List<JsDeclaration<T>>? remaining = null;
        foreach (var item in conflicts)
        {
            var source = JsIdentifier.Escape(item.Source);
            if (source != item.Preferred && TryClaim(source)) yield return (item.Member, source);
            else (remaining ??= []).Add(item);
        }
        if (remaining == null) yield break;
        foreach (var item in remaining)
            yield return (item.Member, Disambiguate(item.Preferred, item.Identity));
    }

    internal string Disambiguate(string stem, string identity)
    {
        return AllocateNumbered(stem + "$" + JsNaming.HashName(identity)[1..9]);
    }

    /// <summary>按 CLR 方法名和指定的 JS 拼写分组。不同声明恰好转义成同名时只需消歧，不能构造重载。</summary>
    /// <remarks>公开重载先按 JS 参数序列分组。优先选基元参数最多的声明，同分按开放声明身份决胜。
    /// 只有一组时代表直接使用原名。
    /// 所有实现仍有独立的 CIL 身份，不能因为传入 JS 的都是 number 就丢掉 int 或 double 的方法体。</remarks>
    internal IEnumerable<JsMember<T>> DeclareMembers<T>(List<JsDeclaration<T>> declarations,
        Func<T, (JsCallSignature Parameters, string Declaration)>? signature = null)
        where T : notnull
    {
        var families = declarations.Where(d => d.MethodGroup != null)
            .GroupBy(d => (d.Preferred, d.MethodGroup))
            .Where(g => g.Count() > 1).OrderBy(g => g.Key.Preferred, StringComparer.Ordinal)
            .ThenBy(g => g.Key.MethodGroup, StringComparer.Ordinal)
            .Select(g => g.OrderBy(d => d.Identity, StringComparer.Ordinal).ToArray()).ToArray();
        if (families.Length == 0)
        {
            foreach (var (member, name) in Declare(declarations)) yield return new(member, name);
            yield break;
        }

        var grouped = families.SelectMany(f => f).Select(d => d.Member).ToHashSet();
        var direct = declarations.Where(d => !grouped.Contains(d.Member));
        // 用组的名字竞争入口。即使另加的签名排在首位，也不能改变整个组与同名字段的分配顺序。
        if (signature != null) direct = direct.Concat(families.Select(f => f[0] with { Identity = "group|" + f[0].MethodGroup }));
        var entries = new Dictionary<T, string>();
        foreach (var (member, name) in Declare(direct))
        {
            if (grouped.Contains(member)) entries.Add(member, name);
            else yield return new(member, name);
        }
        foreach (var family in families)
        {
            var entry = entries.GetValueOrDefault(family[0].Member);
            var stem = entry ?? family[0].Preferred;
            var signatures = signature == null ? null : family.ToDictionary(d => d.Member, d => signature(d.Member));
            var representatives = signatures == null ? null :
                family.Select(d => d.Member).OrderByDescending(m => signatures[m].Parameters.PrimitiveCount)
                    .DistinctBy(m => signatures[m].Parameters).ToHashSet();
            var selectors = new JsNameScope();
            foreach (var item in family)
            {
                var declaration = signatures?[item.Member].Declaration;
                var representative = representatives?.Contains(item.Member) == true;
                if (representative && representatives!.Count == 1)
                {
                    yield return new(item.Member, entry!, declaration);
                    continue;
                }
                // 即使摘要与另一个摘要或用户声明相同，也不能让调用落到另一个实现上。
                var selector = selectors.AllocateNumbered(JsNaming.HashName(item.Identity)[1..]);
                var name = AllocateNumbered(stem + "$" + selector);
                yield return representative ? new(item.Member, name, declaration, entry, selector) : new(item.Member, name, declaration);
            }
        }
    }
}
