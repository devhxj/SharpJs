using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

/// <summary>将上游浏览器导入和回调的封送声明投影到 SharpJs.Web，保留回调体和每个实参。</summary>
/// <remarks>两个示例和独立的模板对照共用此转换。在没有 WebAssembly 的环境中，
/// 只读取不带堆同步的公开签名。字节缓冲区的签名和生命周期由互操作补丁一起变更。</remarks>
internal sealed class BrowserBindings
{
    private readonly List<string> callbacks = [];
    public int Imports { get; private set; }
    public int Callbacks => callbacks.Count;

    public string CallbackModule() =>
        "#nullable enable\n[SharpJs.Web.Chunk(\"callbacks.js\")]\npublic static class Callbacks\n{\n"
        + string.Join("\n", callbacks) + "\n}\n";

    /// <summary>仅替换 NetWasm 程序入口的导出标注。原始方法体负责创建、启动和释放 Application。</summary>
    public static string Entry(string path)
    {
        var source = SourceText.From(File.ReadAllText(path));
        var program = CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes()
            .OfType<ClassDeclarationSyntax>().Single(c => c.Identifier.Text == "Program");
        var changes = new List<TextChange> { new(new TextSpan(program.SpanStart, 0), "[SharpJs.Web.Chunk(\"browser.js\")]\n") };
        var exports = new HashSet<string>(StringComparer.Ordinal) { "start", "stop" };
        foreach (var method in program.Members.OfType<MethodDeclarationSyntax>())
        {
            if (Attribute(method, "JSExport") is not
                { ArgumentList.Arguments: [{ Expression: LiteralExpressionSyntax name }], Parent: AttributeListSyntax marker }
                || !exports.Remove(name.Token.ValueText))
                throw new InvalidDataException("Unexpected browser entry point in " + path);
            changes.Add(new(marker.Span, $"[SharpJs.Web.Wire({name})]"));
        }
        if (exports.Count > 0) throw new InvalidDataException("Missing browser entry point in " + path);
        return source.WithChanges(changes).ToString();
    }

    // D2 规定 SharpJs 不解释 [JSImport]/[JSExport]。只在已锁定的互操作类型上替换声明，
    // 回调体留在原类型里，导出入口只转交同一组参数。每个调用仍由 SharpJs 正常分析。
    public void Project(string path)
    {
        var source = SourceText.From(File.ReadAllText(path));
        var tree = CSharpSyntaxTree.ParseText(source);
        var changes = new List<TextChange>();
        foreach (var type in tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var ns = type.Ancestors().OfType<FileScopedNamespaceDeclarationSyntax>().SingleOrDefault()?.Name.ToString();
            var owner = ns + "." + type.Identifier.Text;
            var module = owner switch
            {
                "AwAUI.Browser.Interop.BrowserInterop" or "AwAUI.Browser.BrowserNativeViewInterop"
                    or "AwAUI.Browser.BrowserTextInputHints" => "awaui-browser.js",
                "AwAUI.Rhi.WebGL.Interop.WebGLInterop" => "awaui-webgl.js",
                _ => null
            };
            if (module != null)
            {
                var declaration = new StringBuilder($"[SharpJs.Web.Chunk(Import = \"./{module}\")]\ninternal static class {type.Identifier}\n{{\n");
                foreach (var member in type.Members)
                {
                    // 模块名和 URL 已由静态导入指定。原版只在 JSHost.ImportAsync 和标注中引用这两个常量。
                    if (member is FieldDeclarationSyntax { Declaration.Variables: [var field] } &&
                        field.Identifier.Text is "DefaultModuleUrl" or "ModuleName") continue;
                    if (member is not MethodDeclarationSyntax { Body: null, ExpressionBody: null } method ||
                        Attribute(method, "JSImport")?.ArgumentList?.Arguments is not [{ Expression: LiteralExpressionSyntax name }, _])
                        throw new InvalidDataException("Unexpected member in " + owner);
                    Imports++;
                    declaration.Append($"    [SharpJs.Web.Wire({name})] internal static extern {method.ReturnType} {method.Identifier}{method.ParameterList};\n");
                }
                changes.Add(new(type.Span, declaration.Append('}').ToString()));
            }
            if (owner is not ("AwAUI.Browser.Interop.BrowserCallbacks" or "AwAUI.Rhi.WebGL.Interop.WebGLCallbacks")) continue;
            changes.Add(new(type.Modifiers.Single(m => m.IsKind(SyntaxKind.InternalKeyword)).Span, "public"));
            foreach (var method in type.Members.OfType<MethodDeclarationSyntax>())
            {
                if (Attribute(method, "JSExport")?.Parent is not AttributeListSyntax { Attributes.Count: 1 } marker) continue;
                changes.Add(new(marker.Span, ""));
                changes.Add(new(method.Modifiers.Single(m => m.IsKind(SyntaxKind.InternalKeyword)).Span, "public"));
                string parameters = string.Join(", ", method.ParameterList.Parameters.Select(p => p.Identifier.Text));
                callbacks.Add($"    public static {method.ReturnType} {method.Identifier}{method.ParameterList} => global::{owner}.{method.Identifier}({parameters});");
            }
        }
        if (changes.Count != 0) File.WriteAllText(path, source.WithChanges(changes).ToString());
    }

    private static AttributeSyntax? Attribute(MethodDeclarationSyntax method, string name) =>
        method.AttributeLists.SelectMany(list => list.Attributes).SingleOrDefault(a => a.Name.ToString() == name);
}
