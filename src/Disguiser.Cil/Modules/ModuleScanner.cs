using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Disguiser.Cil.Diagnostics;
using Disguiser.Cil.Metadata;

namespace Disguiser.Cil.Modules;

/// <summary>A class marked <c>[ECMAScriptModule]</c>: one output module (GOAL D1). <see cref="OutputPath"/> is empty when the attribute gave none.</summary>
public sealed record ModuleRecord(LoadedAssembly Assembly, TypeDefinitionHandle TypeHandle, int TypeToken, string TypeName, string OutputPath);

/// <summary>Pipeline stage [2]: finds module classes by attribute full name (GOAL §4.1).</summary>
public static class ModuleScanner
{
    public const string AttributeFullName = "ECMAScript.ECMAScriptModuleAttribute";

    public static List<ModuleRecord> Scan(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var modules = new List<ModuleRecord>();
        foreach (var assembly in set.Assemblies)
        {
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
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UndecodableAttribute, DiagnosticSeverity.Warning, $"模块类 {assembly.Name}::{typeName} 的 [ECMAScriptModule] 特性参数无法完整解码。"));

                var path = attribute.ArgumentsComplete && attribute.Arguments.Length > 0 ? attribute.Arguments[0] as string : null;
                if (string.IsNullOrEmpty(path))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 没有输出路径；GOAL §4.1 只定义带路径的 ECMAScriptModule。"));

                modules.Add(new ModuleRecord(assembly, handle, MetadataTokens.GetToken(handle), typeName, path ?? string.Empty));
            }
        }

        modules.Sort(static (left, right) =>
        {
            var byAssembly = string.CompareOrdinal(left.Assembly.Name, right.Assembly.Name);
            return byAssembly != 0 ? byAssembly : string.CompareOrdinal(left.TypeName, right.TypeName);
        });

        foreach (var group in modules.Where(module => module.OutputPath.Length > 0).GroupBy(module => module.OutputPath, StringComparer.Ordinal))
        {
            if (group.Count() < 2) continue;
            var names = string.Join("、", group.Select(module => module.Assembly.Name + "::" + module.TypeName));
            diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error, $"输出路径 {group.Key} 被多个模块类共用：{names}。"));
        }

        return modules;
    }
}
