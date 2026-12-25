using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>Only external binding assets enter through the module parser.</summary>
    private static List<Statement>? ParseJsAsset(BindingEntry binding, List<Diagnostics.Diagnostic> diagnostics)
    {
        var name = binding.OriginalRuntimeExport ?? binding.RuntimeExport;
        try
        {
            var program = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 })
                .ParseModule(binding.RuntimeCode, name);
            var statements = new List<Statement>();
            var found = false;
            foreach (var node in program.Body)
            {
                if (node is ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } fn } && id.Name == name)
                {
                    found = true;
                    if (binding.RuntimeExport != name)
                    {
                        // Preserve local references, including recursion and shadowed parameters.
                        statements.Add(fn);
                        var alias = new ExportSpecifier(id, new Identifier(binding.RuntimeExport));
                        statements.Add(new ExportNamedDeclaration(null, NodeList.From(alias), null, NodeList.Empty<ImportAttribute>()));
                        continue;
                    }
                }
                statements.Add(node);
            }
            if (found) return statements;
            diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                $"外部绑定缺少导出函数 '{name}'。"));
        }
        catch (ParseErrorException exception)
        {
            diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                $"外部绑定 '{name}' 的 ES2022 模块无效：{exception.Message}"));
        }
        return null;
    }
}
