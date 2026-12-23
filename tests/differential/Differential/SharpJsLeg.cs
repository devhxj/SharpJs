using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using Acornima;
using Ast = Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.NodeHost;

namespace Differential;

/// <summary>
/// The SharpJs leg: compiles the corpus DLL to ES2022 ESM + .d.ts, checks determinism, module-graph isomorphism,
/// and .d.ts consistency, then executes every case step under Node with metadata-driven canonical formatting.
/// </summary>
internal static partial class SharpJsLeg
{
    public static IReadOnlyList<string> Run(CaseFile file, string outputDirectory, bool sourceMap = false)
    {
        var path = CoreClrLeg.LocateAssembly(file) ?? throw new FileNotFoundException($"{file.Name}: build the case first; no assembly under bin/Release.");
        var searchDirs = new[] { Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory };

        CompilationResult first;
        CompilationResult second;
        string plan;
        using (var set1 = AssemblySet.Open(path, searchDirs))
        {
            first = SharpJsCompiler.Compile(set1, sourceMap: sourceMap);
            if (!first.Success)
                throw new InvalidOperationException($"{file.Name}: SharpJs compilation failed:\n{string.Join("\n", first.Diagnostics)}");
            plan = BuildPlan(file, set1, first);
        }
        using (var set2 = AssemblySet.Open(path, searchDirs))
            second = SharpJsCompiler.Compile(set2, sourceMap: sourceMap);

        AssertDeterministic(file.Name, first, second);
        var modules = ParseModules(file.Name, first);
        AssertOutputGraph(file.Name, first, modules);
        modules = modules.Where(static p => IsUserModule(p.Key)).ToDictionary(StringComparer.Ordinal);
        AssertModuleGraphIsomorphic(file.Name, first, modules);
        AssertDtsConsistent(file.Name, first, modules);

        if (Directory.Exists(outputDirectory)) Directory.Delete(outputDirectory, recursive: true);
        first.WriteTo(outputDirectory);

        var runnerPath = Path.Combine(outputDirectory, "__runner.mjs");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "runner.mjs"), runnerPath);
        File.WriteAllText(Path.Combine(outputDirectory, "__steps.json"), plan);

        return ExecuteNode(runnerPath);
    }

    private static void AssertDeterministic(string caseName, CompilationResult first, CompilationResult second)
    {
        if (!first.ModuleDependencies.SequenceEqual(second.ModuleDependencies))
            throw new InvalidOperationException($"{caseName}: non-deterministic module dependencies.");
        if (first.Files.Length != second.Files.Length)
            throw new InvalidOperationException($"{caseName}: non-deterministic output file count ({first.Files.Length} vs {second.Files.Length}).");

        for (var i = 0; i < first.Files.Length; i++)
        {
            if (first.Files[i].RelativePath != second.Files[i].RelativePath || first.Files[i].Content != second.Files[i].Content)
                throw new InvalidOperationException($"{caseName}: non-deterministic output for {first.Files[i].RelativePath}.");
        }
    }

    private static Dictionary<string, Ast.Module> ParseModules(string caseName, CompilationResult result)
    {
        var parser = new Parser(new ParserOptions { EcmaVersion = EcmaVersion.ES2022 });
        var modules = new Dictionary<string, Ast.Module>(StringComparer.Ordinal);
        foreach (var file in result.Files)
        {
            if (!file.RelativePath.EndsWith(".js", StringComparison.OrdinalIgnoreCase) &&
                !file.RelativePath.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                var module = parser.ParseModule(file.Content, file.RelativePath);
                modules.Add(file.RelativePath, module);
            }
            catch (ParseErrorException exception)
            {
                throw new InvalidOperationException($"{caseName}: invalid ES2022 in {file.RelativePath}: {exception.Message}", exception);
            }
        }
        return modules;
    }

    // Independently reconstruct static edges from printed ESM, including generated files.
    // Keep the CIL-to-user-module comparison below as a separate, stronger semantic check.
    private static void AssertOutputGraph(string caseName, CompilationResult result, Dictionary<string, Ast.Module> modules)
    {
        var actual = new HashSet<ModuleDependency>();
        foreach (var (path, module) in modules)
        {
            foreach (var statement in module.Body)
            {
                var specifier = statement switch
                {
                    Ast.ImportDeclaration i => i.Source.Value,
                    Ast.ExportNamedDeclaration e => e.Source?.Value,
                    Ast.ExportAllDeclaration e => e.Source.Value,
                    _ => null,
                };
                if (specifier is null || !IsRelative(specifier)) continue;
                var target = ResolveRelativePosix(path, specifier);
                if (modules.ContainsKey(target)) actual.Add(new ModuleDependency(path, target));
                else if (target is TypePlan.InternalTypesModulePath or BindingTable.SelfHostedModulePath or BindingTable.RuntimeModulePath)
                    throw new InvalidOperationException($"{caseName}: missing generated dependency {path} -> {target}.");
            }
        }
        if (!actual.SetEquals(result.ModuleDependencies))
            throw new InvalidOperationException($"{caseName}: planned and printed ESM graphs differ. " +
                $"Missing [{string.Join(", ", result.ModuleDependencies.Except(actual))}], " +
                $"unexpected [{string.Join(", ", actual.Except(result.ModuleDependencies))}].");
    }

    private static void AssertModuleGraphIsomorphic(string caseName, CompilationResult result, Dictionary<string, Ast.Module> modules)
    {
        var csharpEdges = result.Reachability.Edges
            .Select(static e => (From: JsNaming.NormalizePosix(e.FromModule), To: JsNaming.NormalizePosix(e.ToModule)))
            .ToHashSet();

        var jsEdges = new HashSet<(string From, string To)>();
        foreach (var (path, module) in modules)
        {
            foreach (var import in module.Body.OfType<Ast.ImportDeclaration>())
            {
                if (!IsRelative(import.Source.Value)) continue;
                var resolved = ResolveRelativePosix(path, import.Source.Value);
                if (modules.ContainsKey(resolved)) jsEdges.Add((path, resolved));
            }
        }

        if (!csharpEdges.SetEquals(jsEdges))
        {
            var csText = string.Join(", ", csharpEdges.OrderBy(static e => e).Select(static e => $"{e.From}->{e.To}"));
            var jsText = string.Join(", ", jsEdges.OrderBy(static e => e).Select(static e => $"{e.From}->{e.To}"));
            throw new InvalidOperationException($"{caseName}: module graph mismatch. C#=[{csText}] JS=[{jsText}].");
        }
    }

    private static void AssertDtsConsistent(string caseName, CompilationResult result, Dictionary<string, Ast.Module> modules)
    {
        var byPath = result.Files.ToDictionary(static f => f.RelativePath, static f => f.Content, StringComparer.Ordinal);
        foreach (var (path, module) in modules)
        {
            var dtsPath = JsEmitter.DtsPathFor(path);
            if (!byPath.TryGetValue(dtsPath, out var dtsContent))
                throw new InvalidOperationException($"{caseName}: missing companion declaration {dtsPath} for {path}.");

            var jsFuncs = new Dictionary<string, int>(StringComparer.Ordinal);
            var jsVars = new HashSet<string>(StringComparer.Ordinal);
            foreach (var export in module.Body.OfType<Ast.ExportNamedDeclaration>())
            {
                if (export.Declaration is Ast.FunctionDeclaration { Id: { } id } function &&
                    !id.Name.StartsWith("__set_", StringComparison.Ordinal))
                    jsFuncs.Add(id.Name, function.Params.Count);
                if (export.Declaration is Ast.VariableDeclaration variables)
                    foreach (var variable in variables.Declarations)
                        if (variable.Id is Ast.Identifier field) jsVars.Add(field.Name);
            }

            var (dtsFuncs, dtsVars) = ParseDtsExports(dtsContent, caseName, dtsPath);

            if (!jsVars.SetEquals(dtsVars))
                throw new InvalidOperationException($"{caseName}: .d.ts exported variable mismatch in {dtsPath}. JS=[{string.Join(",", jsVars)}] DTS=[{string.Join(",", dtsVars)}].");
            if (jsFuncs.Count != dtsFuncs.Count || jsFuncs.Any(kv => !dtsFuncs.TryGetValue(kv.Key, out var arity) || arity != kv.Value))
                throw new InvalidOperationException($"{caseName}: .d.ts exported function mismatch in {dtsPath}.");
        }
    }

    private static (Dictionary<string, int> Functions, HashSet<string> Variables) ParseDtsExports(
        string content, string caseName, string path)
    {
        var functions = new Dictionary<string, int>(StringComparer.Ordinal);
        var variables = new HashSet<string>(StringComparer.Ordinal);
        foreach (var raw in content.Split('\n'))
        {
            var line = raw.Trim();
            if (!line.StartsWith("export ", StringComparison.Ordinal)) continue;
            if (line.StartsWith("export function ", StringComparison.Ordinal))
            {
                var rest = line["export function ".Length..];
                var nameEnd = rest.IndexOfAny(['<', '(']);
                if (nameEnd <= 0) throw new InvalidOperationException($"{caseName}: malformed declaration in {path}: {line}");
                var name = rest[..nameEnd];
                if (name.StartsWith("__set_", StringComparison.Ordinal))
                    throw new InvalidOperationException($"{caseName}: internal setter {name} leaked into {path}.");
                var open = rest.IndexOf('(', nameEnd);
                var close = rest.IndexOf(')', open + 1);
                if (open < 0 || close < open) throw new InvalidOperationException($"{caseName}: malformed declaration in {path}: {line}");
                functions[name] = CountParameters(rest[(open + 1)..close]);
                continue;
            }
            var variableRest = line.StartsWith("export let ", StringComparison.Ordinal)
                ? line["export let ".Length..]
                : line.StartsWith("export const ", StringComparison.Ordinal)
                    ? line["export const ".Length..] : string.Empty;
            if (variableRest.Length > 0)
            {
                var end = variableRest.IndexOf(':');
                if (end > 0) variables.Add(variableRest[..end].Trim());
            }
        }
        return (functions, variables);
    }

    private static string BuildPlan(CaseFile file, AssemblySet set, CompilationResult result)
    {
        var formatter = new TypeNameFormatter(set);
        var moduleByName = result.Reachability.Modules.ToDictionary(static m => SimpleTypeName(m.TypeName), StringComparer.Ordinal);
        var modules = result.Reachability.Modules.OrderBy(static m => m.OutputPath, StringComparer.Ordinal)
            .ToDictionary(static m => SimpleTypeName(m.TypeName),
                static m => JsNaming.RelativeSpecifier("__runner.mjs", m.OutputPath), StringComparer.Ordinal);
        var steps = new List<object>();

        for (var sequence = 0; sequence < file.Steps.Count; sequence++)
        {
            var step = file.Steps[sequence];
            var module = moduleByName[step.Module];
            var member = JsNaming.EscapeModuleMember(step.Member);
            var prefix = $"{sequence}\t{step.Display} => ";
            var metadata = module.Assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            if (step.IsField)
            {
                var fieldHandle = typeDef.GetFields().First(h => metadata.GetString(metadata.GetFieldDefinition(h).Name) == step.Member);
                var fieldType = metadata.GetFieldDefinition(fieldHandle).DecodeSignature(formatter, Instantiation.Empty);
                var tag = CanonicalTagOf(fieldType.Display);
                steps.Add(new { module = step.Module, member, prefix, tag, args = (object?)null });
                continue;
            }

            var methodHandle = typeDef.GetMethods().First(h =>
            {
                var md = metadata.GetMethodDefinition(h);
                if (metadata.GetString(md.Name) != step.Member) return false;
                return md.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length == step.Arguments.Count;
            });
            var methodDef = metadata.GetMethodDefinition(methodHandle);
            var sig = methodDef.DecodeSignature(formatter, Instantiation.Empty);

            var inferredTags = sig.GenericParameterCount > 0
                ? step.Arguments.Select(InferLiteralTag).ToArray()
                : null;

            var jsArgs = new List<object>(step.Arguments.Count);
            for (var i = 0; i < step.Arguments.Count; i++)
            {
                var paramTag = sig.ParameterTypes[i].Source == TypeSource.GenericMethodParameter && inferredTags is not null
                    ? inferredTags[sig.ParameterTypes[i].GenericParameterIndex]
                    : CanonicalTagOf(sig.ParameterTypes[i].Display);
                jsArgs.Add(new { tag = paramTag, value = ArgumentValue(step.Arguments[i], paramTag) });
            }

            var rawRetType = sig.ReturnType;
            var isAsync = false;
            if (rawRetType.Display is "System.Threading.Tasks.Task" or "System.Threading.Tasks.ValueTask")
            {
                isAsync = true;
                rawRetType = new SharpJs.Compiler.Metadata.TypeInfo("void", TypeSource.Other);
            }
            else if ((rawRetType.Display.StartsWith("System.Threading.Tasks.Task<", StringComparison.Ordinal) ||
                      rawRetType.Display.StartsWith("System.Threading.Tasks.ValueTask<", StringComparison.Ordinal)) && rawRetType.Args.Length == 1)
            {
                isAsync = true;
                rawRetType = rawRetType.Args[0];
            }

            var retTag = rawRetType.Source == TypeSource.GenericMethodParameter && inferredTags is not null
                ? inferredTags[rawRetType.GenericParameterIndex]
                : CanonicalTagOf(rawRetType.Display);

            steps.Add(new { module = step.Module, member, prefix, tag = retTag, isAsync, args = jsArgs });
        }
        return System.Text.Json.JsonSerializer.Serialize(new { modules, steps });
    }

    private static IReadOnlyList<string> ExecuteNode(string runnerPath)
    {
        var result = NodeHostClient.RunFile(runnerPath);
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"embedded LibNode failed (exit {result.ExitCode}):\n{result.Stderr}");
        return result.Stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    }

    private static string SimpleTypeName(string fullName)
    {
        var dot = fullName.LastIndexOf('.');
        return dot < 0 ? fullName : fullName[(dot + 1)..];
    }

    private static string CanonicalTagOf(string display) => display switch
    {
        "void" => "void",
        "bool" => "bool",
        "char" => "char",
        "int8" => "int8",
        "uint8" => "uint8",
        "int16" => "int16",
        "uint16" => "uint16",
        "int32" => "int32",
        "uint32" => "uint32",
        "int64" or "native int" => "int64",
        "uint64" or "native uint" => "uint64",
        "float32" => "float32",
        "float64" => "float64",
        "decimal" or "System.Decimal" => "decimal",
        "string" => "string",
        _ => "unsupported:" + display,
    };

    private static string InferLiteralTag(string literal)
    {
        if (literal.Length >= 2 && literal[0] == '"' && literal[^1] == '"') return "string";
        if (literal.Length >= 3 && literal[0] == '\'' && literal[^1] == '\'') return "char";
        if (literal is "true" or "false") return "bool";
        var suffix = literal[^1];
        if (suffix is 'f' or 'F') return "float32";
        if (suffix is 'd' or 'D') return "float64";
        if (suffix is 'L' or 'l') return "int64";
        if (suffix is 'U' or 'u') return "uint32";
        return literal.Contains('.') || literal.Contains('e', StringComparison.OrdinalIgnoreCase) ? "float64" : "int32";
    }

    private static object? ArgumentValue(string literal, string tag)
    {
        if (literal == "null") return null;
        return tag switch
        {
            "string" or "char" => CaseFile.UnescapeLiteral(literal[1..^1]),
            "bool" => bool.Parse(literal),
            "int64" or "uint64" => literal.TrimEnd('L', 'l', 'U', 'u'),
            "float32" => literal.TrimEnd('f', 'F'),
            "float64" => literal.TrimEnd('d', 'D'),
            "decimal" => DecimalParts(literal),
            _ => literal.TrimEnd('U', 'u'),
        };
    }

    private static object DecimalParts(string literal)
    {
        var value = decimal.Parse(literal.TrimEnd('m', 'M'), NumberStyles.Number, CultureInfo.InvariantCulture);
        var bits = decimal.GetBits(value);
        var mag = ((System.Numerics.BigInteger)(uint)bits[2] << 64) | ((System.Numerics.BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
        var isNeg = (bits[3] & unchecked((int)0x80000000)) != 0;
        var scale = (bits[3] >> 16) & 0xFF;
        var signed = isNeg ? -mag : mag;
        return new { v = signed.ToString(CultureInfo.InvariantCulture), s = scale };
    }

    private static bool IsUserModule(string path)
        => path != TypePlan.InternalTypesModulePath && path != BindingTable.SelfHostedModulePath && path != BindingTable.RuntimeModulePath &&
           (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase));

    private static bool IsRelative(string specifier) =>
        specifier.StartsWith("./", StringComparison.Ordinal) || specifier.StartsWith("../", StringComparison.Ordinal);

    private static string ResolveRelativePosix(string fromFile, string specifier)
    {
        var suffix = specifier.AsSpan().IndexOfAny('?', '#');
        if (suffix >= 0) specifier = specifier[..suffix];
        var fromDir = Path.GetDirectoryName(fromFile.Replace('/', Path.DirectorySeparatorChar)) ?? string.Empty;
        specifier = Uri.UnescapeDataString(specifier);
        var combined = Path.GetFullPath(Path.Combine("root", fromDir, specifier.Replace('/', Path.DirectorySeparatorChar)));
        var root = Path.GetFullPath("root");
        return Path.GetRelativePath(root, combined).Replace('\\', '/');
    }

    private static int CountParameters(string text)
    {
        var trimmed = text.Trim();
        if (trimmed.Length == 0) return 0;
        var depth = 0;
        var count = 1;
        foreach (var c in trimmed)
        {
            if (c is '<' or '(' or '{' or '[') depth++;
            else if (c is '>' or ')' or '}' or ']') depth--;
            else if (c == ',' && depth == 0) count++;
        }
        return count;
    }
}
