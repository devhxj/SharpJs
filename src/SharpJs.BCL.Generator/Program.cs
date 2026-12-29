using SharpJs.BCL.Generator;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

if (args is not [var output]) throw new ArgumentException("Expected <WhiteList.g.cs>");

static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, name + ".dll");

using var set = AssemblySet.Open(PathOf(ContractNames.WebAssembly));
var formatter = new TypeNameFormatter(set);
var writer = new WhiteListWriter();
var core = set.LoadFile(typeof(object).Assembly.Location);
var assembly = set.LoadFile(typeof(SharpJs.BCL.Contracts.JazorAttribute).Assembly.Location);
var (table, optimizations) = BindingDeclarationReader.Read(assembly, formatter);
writer.WriteProducer(assembly, BindingDeclarations.ModuleVersionId(assembly), table, optimizations);
Console.WriteLine($"{assembly.Name}: {table.Modules.Count} modules, {table.Types.Count} types, {table.Members.Count} members, " +
    $"{table.Operations.Count} operations, {optimizations.Candidates.Count} candidates, {optimizations.Exclusions.Count} exclusions");
writer.WriteFramework(core, formatter);
writer.WriteFactories(set);
File.WriteAllText(output, writer.Finish());
File.WriteAllText(Path.Combine(Path.GetDirectoryName(output)!, "WebPlatform.g.cs"), WebPlatformWriter.Write(set.Main, formatter));
