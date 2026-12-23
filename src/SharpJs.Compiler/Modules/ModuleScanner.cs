using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>A class marked <c>[ESModule]</c>: one output module (GOAL D1). <see cref="OutputPath"/> is empty when the attribute gave none or an invalid path.</summary>
public sealed record ModuleRecord(LoadedAssembly Assembly, TypeDefinitionHandle TypeHandle, int TypeToken, string TypeName, string OutputPath);

/// <summary>Pipeline stage [2]: finds module classes by attribute full name (GOAL §4.1).</summary>
public static class ModuleScanner
{
    public const string AttributeFullName = "SharpJs.Web.ESModuleAttribute";

    public static List<ModuleRecord> Scan(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var modules = new List<ModuleRecord>();
        foreach (var assembly in set.Assemblies)
        {
            // The runtime assembly is a compiler support source. Its helpers are lowered on demand
            // into the canonical runtime.mjs module by JsEmitter.EmitRuntime.
            if (RuntimeModuleCatalog.IsRuntimeAssembly(assembly)) continue;
            foreach (var handle in assembly.Metadata.TypeDefinitions)
            {
                var definition = assembly.Metadata.GetTypeDefinition(handle);
                DecodedAttribute? attribute = null;
                foreach (var decoded in AttributeDecoder.Decode(assembly, definition.GetCustomAttributes(), formatter, AttributeFullName))
                {
                    attribute = decoded;
                    break;
                }
                if (attribute is null) continue;

                var typeName = assembly.TypeName(handle);
                var attributes = definition.Attributes;
                if (!attributes.HasFlag(TypeAttributes.Abstract) || !attributes.HasFlag(TypeAttributes.Sealed))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleNotStaticClass, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 不是静态类（需要 abstract + sealed）。"));

                if (!attribute.ArgumentsComplete)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UndecodableAttribute, DiagnosticSeverity.Warning, $"模块类 {assembly.Name}::{typeName} 的 [ESModule] 特性参数无法完整解码。"));

                var rawPath = attribute.ArgumentsComplete && attribute.Arguments.Length > 0 ? attribute.Arguments[0] as string : null;
                if (!JsNaming.TryValidateModulePath(rawPath, out var normalizedPath, out var reason))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 输出路径无效（{reason}）；GOAL §4.1 要求有效的相对路径。"));
                }

                modules.Add(new ModuleRecord(assembly, handle, MetadataTokens.GetToken(handle), typeName, normalizedPath));
            }
        }

        modules.Sort(static (left, right) =>
        {
            var byAssembly = string.CompareOrdinal(left.Assembly.Name, right.Assembly.Name);
            return byAssembly != 0 ? byAssembly : string.CompareOrdinal(left.TypeName, right.TypeName);
        });

        foreach (var (path, owners) in ModuleOutputPath.FindConflicts(modules, static module => module.OutputPath))
        {
            var names = string.Join("、", owners.Select(module => module.Assembly.Name + "::" + module.TypeName));
            diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error, $"输出路径 {path} 存在冲突，涉及模块类 {names}。"));
        }

        return modules;
    }
}
