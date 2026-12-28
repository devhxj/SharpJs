using SharpJs.Bindings.Generator;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

if (args is not [var output]) throw new ArgumentException("Expected <WhiteList.g.cs>");

static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, name + ".dll");

using var set = AssemblySet.Open(PathOf(ContractNames.WebAssembly));
var formatter = new TypeNameFormatter(set);
var writer = new WhiteListWriter();
var core = set.LoadFile(typeof(object).Assembly.Location);
// Core 中的特性签名引用 Runtime 定义的枚举，解码第一条声明前先打开所有生产映像。
var producers = ContractNames.Producers.Select(name => set.LoadFile(PathOf(name))).ToArray();
foreach (var assembly in producers)
{
    var mvid = BindingDeclarations.ModuleVersionId(assembly);
    var (table, optimizations) = BindingDeclarationReader.Read(assembly, formatter);
    writer.WriteProducer(assembly, mvid, table, optimizations);
    Console.WriteLine($"{assembly.Name}: {table.Types.Count} types, {table.Members.Count} members, " +
        $"{optimizations.Candidates.Count} candidates, {optimizations.Exclusions.Count} exclusions");
}
writer.WriteFramework(core, formatter);
writer.WriteFactories(set);
File.WriteAllText(output, writer.Finish());
File.WriteAllText(Path.Combine(Path.GetDirectoryName(output)!, "WebPlatform.g.cs"), WebPlatformWriter.Write(set.Main, formatter));
