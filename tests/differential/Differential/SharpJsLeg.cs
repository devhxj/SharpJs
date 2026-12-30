using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using Ast = Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.NodeHost;
using SharpJs.Tooling;

namespace Differential;

/// <summary>
/// The SharpJs leg: compiles the corpus DLL to ES2022 ESM + .d.ts, checks determinism, module-graph isomorphism,
/// and .d.ts consistency, then executes every case step under Node with metadata-driven canonical formatting.
/// </summary>
internal static partial class SharpJsLeg
{
    public static IReadOnlyList<string> Run(CaseFile file, IReadOnlyList<StepBinding> bindings, string outputDirectory,
        bool sourceMap = false)
    {
        var path = CoreClrLeg.LocateAssembly(file) ?? throw new FileNotFoundException($"{file.Name}: build the case first; no assembly under bin/Release.");
        var searchDirs = SharpJs.Tests.TestRuntime.SearchDirectories(path);

        CompilationResult first;
        CompilationResult second;
        string plan;
        using (var set1 = AssemblySet.Open(path, searchDirs))
        {
            first = SharpJsCompiler.Compile(set1, sourceMap: sourceMap);
            if (!first.Success)
                throw new InvalidOperationException($"{file.Name}: SharpJs compilation failed:\n{string.Join("\n", first.Diagnostics)}");
            plan = BuildPlan(file, bindings, first);
        }
        using (var set2 = AssemblySet.Open(path, searchDirs))
            second = SharpJsCompiler.Compile(set2, sourceMap: sourceMap);

        AssertDeterministic(file.Name, first, second);
        // 只有翻译阶段能区分未恢复的 CIL 栈槽、求值快照和碰巧名为 s2 的局部量。
        foreach (var method in first.MethodTranslations)
            if (method.UnresolvedStackSlots != 0)
                throw new InvalidDataException($"{file.Name} {method.Method} has {method.UnresolvedStackSlots} unresolved stack slots.");
        var modules = ParseModules(file.Name, first);
        AssertOutputGraph(file.Name, first, modules);
        modules = modules.Where(p => !first.GeneratedModules.Contains(p.Key)).ToDictionary(StringComparer.Ordinal);
        AssertModuleGraphIsomorphic(file.Name, first, modules);
        AssertDtsConsistent(file.Name, first, modules);

        if (Directory.Exists(outputDirectory)) Directory.Delete(outputDirectory, recursive: true);
        first.WriteTo(outputDirectory);

        var runnerPath = Path.Combine(outputDirectory, "__runner.mjs");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "runner.mjs"), runnerPath);
        File.WriteAllText(Path.Combine(outputDirectory, "__steps.json"), plan);

        return ExecuteNode(runnerPath, file, bindings);
    }

    private static void AssertDeterministic(string caseName, CompilationResult first, CompilationResult second)
    {
        if (first.GeneratedModules != second.GeneratedModules || !first.ModuleDependencies.SequenceEqual(second.ModuleDependencies))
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
                else if (result.GeneratedModules.Contains(target))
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

    private static string BuildPlan(CaseFile file, IReadOnlyList<StepBinding> bindings, CompilationResult result)
    {
        var declared = result.Reachability.Modules.ToDictionary(m => SimpleTypeName(m.TypeName), StringComparer.Ordinal);
        var modules = declared.OrderBy(static p => p.Value.OutputPath, StringComparer.Ordinal)
            .ToDictionary(static p => p.Key, static p => JsNaming.RelativeSpecifier("__runner.mjs", p.Value.OutputPath),
                StringComparer.Ordinal);
        var steps = file.Steps.Select((step, sequence) =>
        {
            var binding = bindings[sequence];
            if (!declared[step.Module].Exports.TryGetValue(MetadataTokens.EntityHandle(binding.MemberToken), out var export))
                throw new InvalidOperationException($"{step.Display}: no allocated export.");
            return new
            {
                module = step.Module,
                member = export.Name,
                hash = export.SignatureHash,
                prefix = step.Prefix(sequence),
                tag = binding.ReturnTag,
                isAsync = binding.IsAsync,
                observeOutput = step.ObserveOutput,
                take = step.Take,
                args = step.IsField ? null : binding.ParameterTags.Select((tag, i) =>
                    new { tag, value = ArgumentValue(step.Arguments[i], tag) }),
            };
        });
        return System.Text.Json.JsonSerializer.Serialize(new { modules, steps });
    }

    private static IReadOnlyList<string> ExecuteNode(string runnerPath, CaseFile file, IReadOnlyList<StepBinding> bindings)
    {
        var result = NodeHostClient.RunFile(runnerPath);
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"embedded LibNode failed (exit {result.ExitCode}):\n{result.Stderr}");
        var lines = result.Stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length != bindings.Count)
            throw new InvalidOperationException($"{file.Name}: expected {bindings.Count} observations, got {lines.Length}.");
        for (var i = 0; i < lines.Length; i++)
        {
            var tag = bindings[i].ReturnTag;
            if (tag is not ("float32" or "float64" or "int64" or "uint64")) continue;
            var prefix = file.Steps[i].Prefix(i) + tag + ":";
            // 异常和类型错误保留原始记录。JS Number 的最短十进制表示可以精确往返到 double。
            // 即使声明为 Single 也不能再舍入，否则会掩盖漏掉的 fround。
            if (lines[i].StartsWith(prefix, StringComparison.Ordinal))
                lines[i] = prefix + Canonical.FormatFloat(double.Parse(lines[i].AsSpan(prefix.Length),
                    NumberStyles.Float, CultureInfo.InvariantCulture));
        }
        return lines;
    }

    private static string SimpleTypeName(string fullName)
    {
        var dot = fullName.LastIndexOf('.');
        return dot < 0 ? fullName : fullName[(dot + 1)..];
    }

    private static object? ArgumentValue(string literal, string tag)
    {
        if (literal == "null") return null;
        return tag switch
        {
            "string" or "char" => CaseFile.UnescapeLiteral(literal[1..^1]),
            "bool" => bool.Parse(literal),
            "int64" or "uint64" => literal.TrimEnd('L', 'l', 'U', 'u'),
            "float32" or "float64" => literal.TrimEnd('f', 'F', 'd', 'D'),
            "decimal" => DecimalParts(literal),
            _ => literal.TrimEnd('L', 'l', 'U', 'u'),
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
        return new { v = signed.ToString(CultureInfo.InvariantCulture), s = scale, negativeZero = isNeg && mag.IsZero };
    }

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
}
