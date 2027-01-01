using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把新建值对象的连续自动属性写入并入同一字面量，复用每个写入点已绑定的边界转换。</summary>
/// <remarks>声明必须支配全部读取。构造器先创建的键即使被覆盖也不能移动位置，
/// 否则 Object.keys 和 JSON 序列化顺序会改变。带展开的条目还可能执行外部 getter。</remarks>
internal static class ShapeInitializer
{
    internal static bool Fold(StructuredMethodIr function, List<StLoc> stores)
    {
        bool changed = false;
        for (int i = 0; i + 1 < stores.Count; i++)
        {
            if (stores[i] is not { Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                    Kind: VariableKind.StackSlot or VariableKind.Local } target,
                Value: Instruction { Operation: BoundCall { DispatchSlot: null, CloneReturn: false,
                    Target: IrHostCallTarget { Member: { Operation: HostOperation.Literal, Entries: { } layout } } host } call } literal } ||
                stores[i + 1].Variable != null || layout.Any(e => e.Spread)) continue;

            var entries = layout.ToList();
            var positions = new Dictionary<string, int>(layout.Count, StringComparer.Ordinal);
            for (int j = 0; j < layout.Count; j++) positions.Add(layout[j].Key, j);
            var values = literal.Children.ToList();
            var parameters = host.Web?.Parameters.ToBuilder();
            var arguments = host.Web?.Arguments.ToBuilder();
            int next = i + 1, position = values.Count;
            while (next < stores.Count && stores[next] is { Variable: null, Value: Instruction
                { Operation: BoundCall { ResultType: null, DispatchSlot: null,
                    Target: IrHostCallTarget { Member: { Operation: HostOperation.Write, Property: { } entry } } setter },
                  Children: [LdLoc { IsAddress: false } receiver, var value] } } &&
                receiver.Variable == target && !value.Reads(target))
            {
                // 自举 Shape 内部存储原值，Web 和业务 Shape 在边界处理标量。不能混接这两种签名。
                var write = setter.Web;
                if ((host.Web == null) != (write == null) ||
                    write is not (null or { Offset: 1, Parameters.Length: 1, Arguments.Length: 2 })) break;
                if (!positions.TryGetValue(entry.Key, out int index))
                {
                    // 平台选项只为实际提供的属性建键。对缺失的 __proto__ 写入会调用原型上的 setter。
                    if (entry.RequiresComputedKey) break;
                    index = entries.Count;
                    positions.Add(entry.Key, index);
                    entries.Add(entry);
                }
                else
                {
                    // 已求值的参数、重复写入或逆序初始化留在原处，不丢弃也不交换右值的副作用。
                    if (index < position || entries[index].Default == null) break;
                    entries[index] = entries[index] with { Default = null };
                }
                position = index + 1;
                values.Add(value);
                parameters?.Add(write!.Parameters[0]);
                arguments?.Add(write!.Arguments[1]);
                next++;
            }
            if (next == i + 1) continue;
            var signature = host.Web == null ? null : host.Web with
            {
                Parameters = parameters!.ToImmutable(), Arguments = arguments!.ToImmutable()
            };
            var merged = host with { Member = host.Member with { Entries = entries }, Web = signature };
            literal.Rewrite(call with { Target = merged, Arity = values.Count }, [.. values]);
            stores.RemoveRange(i + 1, next - i - 1);
            function.Rewrites++;
            changed = true;
        }
        return changed;
    }
}
