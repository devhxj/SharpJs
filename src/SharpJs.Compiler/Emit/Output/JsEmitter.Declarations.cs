using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>复用 JS 的成员顺序与公开性。只有成功恢复成生成器的方法才声明迭代接口。</summary>
    private static string RenderDts(ModuleEmitPlan plan, IReadOnlySet<IrMethod> iterators)
    {
        var sb = new StringBuilder();
        foreach (var field in plan.Fields)
        {
            if (!field.IsPublic) continue;
            var kw = field.IsLiteral ? "const" : "let";
            sb.Append("export ").Append(kw).Append(' ').Append(field.JsName).Append(": ").Append(field.Marshal.DtsType).Append(";\n");
        }
        foreach (var (ir, isExport) in plan.Methods)
        {
            if (!isExport) continue;
            sb.Append("export function ").Append(ir.JsName);
            if (ir.GenericParameterCount > 0)
            {
                sb.Append('<');
                for (var g = 0; g < ir.GenericParameterCount; g++)
                {
                    if (g > 0) sb.Append(", ");
                    sb.Append('T').Append(g);
                }
                sb.Append('>');
            }
            sb.Append('(');
            for (var i = 0; i < ir.Parameters.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(ir.Parameters[i].Name).Append(": ").Append(ir.Parameters[i].Marshal.DtsType);
            }
            var result = ir.ReturnMarshal.DtsType;
            if (iterators.Contains(ir))
            {
                var wrapper = MarshallingTable.IteratorInterface(SuspensionShape.Classify(ir.ReturnType));
                var item = ir.ReturnType.Args is [var element] ? MarshallingTable.For(element).DtsType : "unknown";
                result = $"{wrapper}<{item}>";
            }
            sb.Append("): ").Append(result).Append(";\n");
        }
        return sb.ToString();
    }

    /// <summary>按实际实现身份关联存活的调用、委托和默认值工厂，导出名只在所属文件内唯一。</summary>
    private static Dictionary<string, Dictionary<string, string>> BindingDocumentation(
        List<ModuleEmitPlan> plans, HashSet<BindingEntry> emitted)
    {
        var byMethod = emitted.OrderBy(e => e.FullSignature, StringComparer.Ordinal)
            .ThenBy(e => e.TargetAssembly, StringComparer.Ordinal)
            .ToLookup(e => (e.SelfHosted!.Assembly, e.SelfHosted.Handle));
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (var plan in plans)
        {
            if (plan.IsEntry) continue;
            foreach (var (ir, _) in plan.Methods)
            {
                if (ir.Assembly == null) continue;
                var rows = byMethod[(ir.Assembly, ir.MethodHandle)].ToArray();
                if (rows.Length == 0) continue;
                if (!result.TryGetValue(plan.ModulePath, out var docs))
                    result.Add(plan.ModulePath, docs = new(StringComparer.Ordinal));
                docs.Add(ir.JsName, RenderBindingJsDoc(rows, ir));
            }
        }
        return result;
    }

    private static string RenderBindingJsDoc(BindingEntry[] rows, IrMethod ir)
    {
        var sb = new StringBuilder();
        sb.Append("/**\n");
        foreach (var entry in rows)
        {
            sb.Append(" * ").Append(EscapeJsDoc(entry.FullSignature)).Append('\n');
            if (!string.IsNullOrWhiteSpace(entry.FidelityNote))
                sb.Append(" * ").Append(EscapeJsDoc(entry.FidelityNote)).Append('\n');
            if (!string.IsNullOrWhiteSpace(entry.DifferentialCase))
                sb.Append(" * Diff: `").Append(EscapeJsDoc(entry.DifferentialCase)).Append("`\n");
        }
        if (rows[0].SelfHosted?.SourceName is { Length: > 0 } source)
            sb.Append(" * Source: `").Append(EscapeJsDoc(source)).Append("`\n");
        foreach (var p in ir.Parameters)
            sb.Append(" * @param {").Append(p.Marshal.DtsType).Append("} ").Append(p.Name).Append('\n');
        sb.Append(" * @returns {").Append(ir.ReturnMarshal.DtsType).Append("}\n");
        sb.Append(" */\n");
        return sb.ToString();
    }

    private static string EscapeJsDoc(string text)
        => text.Replace("\r\n", " ", StringComparison.Ordinal)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Replace("*/", "*\\/", StringComparison.Ordinal);
}
