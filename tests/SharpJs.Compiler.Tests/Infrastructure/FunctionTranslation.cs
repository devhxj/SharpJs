using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using Xunit;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>从同一方法取得 ILSpy 树和已验证的站点。每次读取独立树，允许针对单个表达式检查变换后的绑定约束。</summary>
internal sealed class FunctionTranslation : IDisposable
{
    private readonly AssemblySet _set;
    private readonly ILAstSession _session;
    private readonly Dictionary<string, MethodDefinitionHandle> _methods;
    private readonly TypeNameFormatter _formatter;
    internal LoadedAssembly Image => _set.Main;

    internal FunctionTranslation(Type owner)
    {
        _set = AssemblySet.Open(owner.Assembly.Location, [AppContext.BaseDirectory, TestRuntime.Directory]);
        _session = new ILAstSession(_set, execution: true);
        _formatter = new TypeNameFormatter(_set);
        var reader = Image.Metadata;
        Assert.True(Image.TryFindType(owner.FullName!.Replace('+', '/'), out var handle));
        _methods = reader.GetTypeDefinition(handle).GetMethods().ToDictionary(h =>
            reader.GetString(reader.GetMethodDefinition(h).Name));
    }

    internal (ILAstMethodResult Source, BoundMethod Bindings) Read(string method, bool builtIns = false)
    {
        var handle = _methods[method];
        var diagnostics = new List<Diagnostic>();
        var bindings = builtIns ? BindingScanner.LoadBuiltIns(_set, diagnostics) : BindingTable.Default;
        var verified = IrBuilder.Build(_set, null, Image, new Dictionary<(int, int), ModuleRecord>(),
            handle, _formatter, bindings, diagnostics);
        Assert.True(verified is not null, string.Join("\n", diagnostics));
        var tree = _session.Read(Image, handle, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(tree.Function != null, tree.Failure?.Reason);
        return (tree, new BoundMethod(verified, null));
    }

    // 与生产管线共用验证时的程序集集合，保证元素赋值与宿主参数展开能核对闭合类型身份。
    internal static StructuredMethodIr Translate(ILAstMethodResult source, BoundMethod bindings) =>
        new ILAstTranslation(source, bindings, new BindingFacts(assemblies: bindings.Types?.Set), null).Translate();

    internal static IL.Leave Return(ILAstMethodResult source) =>
        Assert.Single(source.Function!.Descendants.OfType<IL.Leave>(), branch => branch.IsLeavingFunction);

    internal static ILInstruction Result(ILAstMethodResult source, BoundMethod bindings)
    {
        var method = Translate(source, bindings);
        var exit = Assert.Single(method.Blocks, b => b.Exit.End is MethodReturn { HasValue: true }).Exit;
        return Assert.Single(exit.Children);
    }

    public void Dispose()
    {
        _session.Dispose();
        _set.Dispose();
    }
}
