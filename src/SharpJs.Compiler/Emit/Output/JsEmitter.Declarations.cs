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
            if (iterators.Contains(ir) && ir.ReturnType.Args is [var element])
            {
                var wrapper = MarshallingTable.IteratorInterface(SuspensionShape.Classify(ir.ReturnType));
                result = $"{wrapper}<{MarshallingTable.For(element).DtsType}>";
            }
            sb.Append("): ").Append(result).Append(";\n");
        }
        return sb.ToString();
    }

    private static string RenderBindingJsDoc(BindingEntry entry, IrMethod? ir = null)
    {
        var sb = new StringBuilder();
        sb.Append("/**\n");
        sb.Append(" * ").Append(EscapeJsDoc(entry.FullSignature)).Append('\n');
        var hasNote = !string.IsNullOrWhiteSpace(entry.FidelityNote);
        var sourceName = entry.SelfHosted?.SourceName;
        var hasSource = !string.IsNullOrWhiteSpace(sourceName);
        var hasDiff = !string.IsNullOrWhiteSpace(entry.DifferentialCase);
        if (hasNote || hasSource || hasDiff)
        {
            sb.Append(" *\n");
            if (hasNote) sb.Append(" * ").Append(EscapeJsDoc(entry.FidelityNote)).Append('\n');
            if (hasSource) sb.Append(" * Source: `").Append(EscapeJsDoc(sourceName!)).Append("`\n");
            if (hasDiff) sb.Append(" * Diff: `").Append(EscapeJsDoc(entry.DifferentialCase)).Append("`\n");
        }
        if (ir is not null)
        {
            foreach (var p in ir.Parameters)
                sb.Append(" * @param {").Append(p.Marshal.DtsType).Append("} ").Append(p.Name).Append('\n');
            sb.Append(" * @returns {").Append(ir.ReturnMarshal.DtsType).Append("}\n");
        }
        sb.Append(" */\n");
        return sb.ToString();
    }

    private static string EscapeJsDoc(string text)
        => text.Replace("\r\n", " ", StringComparison.Ordinal)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Replace("*/", "*\\/", StringComparison.Ordinal);
}
