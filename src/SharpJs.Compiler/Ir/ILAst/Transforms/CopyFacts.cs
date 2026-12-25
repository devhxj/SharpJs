namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>只在值类型的复制实现和存储别名都已验证时消去冗余复制。</summary>
/// <remarks>依赖最近一次变量分析。这里只移除复制包装，字段接收者和取址次数保持不变。</remarks>
internal static class CopyFacts
{
    // Only a compiler-owned local of the exact generated scalar-only type
    // can supply this proof. Never infer it from a JS helper's spelling.
    internal static void ConsolidateCopies(StructuredMethodIr function)
    {
        foreach (var local in function.Locals)
        {
            // A fresh scalar value has no nested references to detach.
            // Consuming the constructor result immediately cannot expose a
            // second alias. A reference cell or a user copy still needs Clone.
            if (local is { AddressCount: 0, Definitions: [var fresh] } &&
                function.Method.Locals[local.Index] is { HasScalarClone: true, StructInitJsType: { } type } &&
                fresh.Value is CopyValue { Children: [Instruction { Operation: BoundNewObj
                    { IsValueType: true } created } value] } && created.TypeJsName == type)
            {
                fresh.Children[0] = value;
                function.Rewrites++;
                function.Decisions.Add("copy: fresh scalar constructor");
                continue;
            }
            if (local.Definitions == null || !function.Method.Locals[local.Index].HasScalarClone) continue;
            foreach (var store in local.Definitions)
            {
                if (store.Value is not CopyValue { Children: [CopyValue { Children: [LdLoc
                        { Variable: { Kind: VariableKind.Local } from }] } copy] }) continue;
                var source = function.Method.Locals[from.Index];
                if (!source.HasScalarClone || source.StructInitJsType != function.Method.Locals[local.Index].StructInitJsType ||
                    from.Definitions?.Any(d => d.Value is not Instruction { Operation: BoundInitObj }) == true ||
                    from.AddressCount != 0 && from.FieldAddressCount != from.AddressCount)
                {
                    function.Decisions.Add("copy: unproven storage identity");
                    continue;
                }
                // Each expression has its own isolation boundary. A later
                // overwrite of the destination cannot expose the inner copy.
                store.Children[0] = copy;
                function.Rewrites++;
            }
        }
    }
}
