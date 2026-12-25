using SharpJs.Bindings.Generator;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

if (args is not [var output]) throw new ArgumentException("Expected <WhiteList.g.cs>");

static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, name + ".dll");

using var set = AssemblySet.Open(PathOf(ContractNames.WebAssembly));
var formatter = new TypeNameFormatter(set);
var writer = new WhiteListWriter();
var core = set.LoadFile(typeof(object).Assembly.Location);
// 生成顺序决定 Find 的分支和分析器索引的枚举顺序，独立于扫描时的覆盖优先级。
foreach (var name in new[] { ContractNames.WebAssembly, ContractNames.CoreBindingsAssembly, ContractNames.RuntimeAssembly })
{
    var assembly = set.LoadFile(PathOf(name));
    var mvid = BindingDeclarations.ModuleVersionId(assembly);
    var table = BindingDeclarations.Read(assembly, formatter);
    table.ExpandSpecializations(core, formatter);
    writer.WriteProducer(name, mvid, table);
    Console.WriteLine($"{name}: {table.Types.Count} types, {table.Members.Count} members, {table.Hosts.Count} host calls");
}
writer.WriteFramework(core, formatter);
writer.WriteFactories(set);
File.WriteAllText(output, writer.Finish());
