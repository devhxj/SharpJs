using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using Disguiser.Cil;
using Disguiser.Cil.Bindings;
using Disguiser.Cil.Emit;
using Disguiser.Cil.Metadata;
using Disguiser.Cil.Modules;

namespace Differential;

/// <summary>
/// The Disguiser leg: compiles the corpus DLL to ES2022 ESM + .d.ts, checks determinism, module-graph isomorphism,
/// and .d.ts consistency, then executes every case step under Node with metadata-driven canonical formatting.
/// </summary>
internal static partial class DisguiserLeg
{
    public static IReadOnlyList<string> Run(CaseFile file, string outputDirectory)
    {
        var path = CoreClrLeg.LocateAssembly(file) ?? throw new FileNotFoundException($"{file.Name}: build the case first; no assembly under bin/Release.");
        var searchDirs = new[] { Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory };

        CompilationResult first;
        CompilationResult second;
        string runnerScript;
        using (var set1 = AssemblySet.Open(path, searchDirs))
        {
            first = DisguiserCompiler.Compile(set1);
            if (!first.Success)
                throw new InvalidOperationException($"{file.Name}: Disguiser compilation failed:\n{string.Join("\n", first.Diagnostics)}");
            runnerScript = BuildRunnerScript(file, set1, first, outputDirectory);
        }
        using (var set2 = AssemblySet.Open(path, searchDirs))
            second = DisguiserCompiler.Compile(set2);

        AssertDeterministic(file.Name, first, second);
        AssertModuleGraphIsomorphic(file.Name, first);
        AssertDtsConsistent(file.Name, first);

        if (Directory.Exists(outputDirectory)) Directory.Delete(outputDirectory, recursive: true);
        first.WriteTo(outputDirectory);

        var runnerPath = Path.Combine(outputDirectory, "__runner.mjs");
        File.WriteAllText(runnerPath, runnerScript, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        return ExecuteNode(runnerPath);
    }

    private static void AssertDeterministic(string caseName, CompilationResult first, CompilationResult second)
    {
        if (first.Files.Length != second.Files.Length)
            throw new InvalidOperationException($"{caseName}: non-deterministic output file count ({first.Files.Length} vs {second.Files.Length}).");

        for (var i = 0; i < first.Files.Length; i++)
        {
            if (first.Files[i].RelativePath != second.Files[i].RelativePath || first.Files[i].Content != second.Files[i].Content)
                throw new InvalidOperationException($"{caseName}: non-deterministic output for {first.Files[i].RelativePath}.");
        }
    }

    private static void AssertModuleGraphIsomorphic(string caseName, CompilationResult result)
    {
        var csharpEdges = result.Reachability.Edges
            .Select(static e => (From: JsNaming.NormalizePosix(e.FromModule), To: JsNaming.NormalizePosix(e.ToModule)))
            .ToHashSet();

        var jsEdges = new HashSet<(string From, string To)>();
        foreach (var file in result.Files)
        {
            if (!file.RelativePath.EndsWith(".js", StringComparison.OrdinalIgnoreCase)) continue;
            if (file.RelativePath == TypePlan.InternalTypesModulePath) continue;
            foreach (Match match in ImportRegex().Matches(file.Content))
            {
                var specifier = match.Groups[1].Value;
                var resolved = ResolveRelativePosix(file.RelativePath, specifier);
                if (resolved == BindingTable.RuntimeModulePath || resolved == TypePlan.InternalTypesModulePath) continue;
                jsEdges.Add((file.RelativePath, resolved));
            }
        }

        if (!csharpEdges.SetEquals(jsEdges))
        {
            var csText = string.Join(", ", csharpEdges.OrderBy(static e => e).Select(static e => $"{e.From}->{e.To}"));
            var jsText = string.Join(", ", jsEdges.OrderBy(static e => e).Select(static e => $"{e.From}->{e.To}"));
            throw new InvalidOperationException($"{caseName}: module graph mismatch. C#=[{csText}] JS=[{jsText}].");
        }
    }

    private static void AssertDtsConsistent(string caseName, CompilationResult result)
    {
        var byPath = result.Files.ToDictionary(static f => f.RelativePath, static f => f.Content, StringComparer.Ordinal);
        foreach (var file in result.Files)
        {
            if (!file.RelativePath.EndsWith(".js", StringComparison.OrdinalIgnoreCase)) continue;
            if (file.RelativePath == TypePlan.InternalTypesModulePath) continue;
            var dtsPath = JsEmitter.DtsPathFor(file.RelativePath);
            if (!byPath.TryGetValue(dtsPath, out var dtsContent))
                throw new InvalidOperationException($"{caseName}: missing companion declaration {dtsPath} for {file.RelativePath}.");

            var jsFuncs = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Match match in JsExportFuncRegex().Matches(file.Content))
            {
                var name = match.Groups[1].Value;
                if (name.StartsWith("__set_", StringComparison.Ordinal)) continue;
                jsFuncs[name] = CountParameters(match.Groups[2].Value);
            }
            var jsVars = JsExportVarRegex().Matches(file.Content).Select(static m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

            var dtsFuncs = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Match match in DtsExportFuncRegex().Matches(dtsContent))
            {
                var name = match.Groups[1].Value;
                if (name.StartsWith("__set_", StringComparison.Ordinal))
                    throw new InvalidOperationException($"{caseName}: internal setter {name} leaked into {dtsPath}.");
                dtsFuncs[name] = CountParameters(match.Groups[2].Value);
            }
            var dtsVars = DtsExportVarRegex().Matches(dtsContent).Select(static m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

            if (!jsVars.SetEquals(dtsVars))
                throw new InvalidOperationException($"{caseName}: .d.ts exported variable mismatch in {dtsPath}. JS=[{string.Join(",", jsVars)}] DTS=[{string.Join(",", dtsVars)}].");
            if (jsFuncs.Count != dtsFuncs.Count || jsFuncs.Any(kv => !dtsFuncs.TryGetValue(kv.Key, out var arity) || arity != kv.Value))
                throw new InvalidOperationException($"{caseName}: .d.ts exported function mismatch in {dtsPath}.");
        }
    }

    private static string BuildRunnerScript(CaseFile file, AssemblySet set, CompilationResult result, string outputDirectory)
    {
        var formatter = new TypeNameFormatter(set);
        var moduleByName = result.Reachability.Modules.ToDictionary(static m => SimpleTypeName(m.TypeName), StringComparer.Ordinal);
        var sb = new StringBuilder();
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        var idx = 0;

        foreach (var module in result.Reachability.Modules.OrderBy(static m => m.OutputPath, StringComparer.Ordinal))
        {
            var alias = "m" + idx++.ToString(CultureInfo.InvariantCulture);
            aliases[SimpleTypeName(module.TypeName)] = alias;
            var fullPath = Path.Combine(outputDirectory, JsNaming.NormalizePosix(module.OutputPath).Replace('/', Path.DirectorySeparatorChar));
            var url = new Uri(fullPath).AbsoluteUri;
            sb.Append("import * as ").Append(alias).Append(" from ").Append(JsQuote(url)).Append(";\n");
        }

        sb.Append("""

function fmt(tag, value) {
  if (tag === "void") return "void";
  if (value === null) return "null";
  if (tag === "bool") return "bool:" + (value ? "true" : "false");
  if (tag === "char") return "char:" + JSON.stringify(value);
  if (tag === "decimal") return "decimal:" + value.toString();
  if (tag === "string") return "string:" + JSON.stringify(value);
  if (tag === "float32" || tag === "float64") {
    if (Number.isNaN(value)) return tag + ":NaN";
    if (value === Infinity) return tag + ":Infinity";
    if (value === -Infinity) return tag + ":-Infinity";
    return tag + ":" + String(value);
  }
  return tag + ":" + String(value);
}

async function callStep(tag, isAsync, fn) {
  try {
    const val = isAsync ? await fn() : fn();
    return fmt(tag, val);
  } catch (err) {
    return "ex:" + (err && err.$type ? err.$type : (err && err.name ? err.name : "Error"));
  }
}

const out = [];

""");

        for (var sequence = 0; sequence < file.Steps.Count; sequence++)
        {
            var step = file.Steps[sequence];
            var module = moduleByName[step.Module];
            var alias = aliases[step.Module];
            var prefix = $"{sequence}\t{step.Display} => ";
            var metadata = module.Assembly.Metadata;
            var typeDef = metadata.GetTypeDefinition(module.TypeHandle);

            if (step.IsField)
            {
                var fieldHandle = typeDef.GetFields().First(h => metadata.GetString(metadata.GetFieldDefinition(h).Name) == step.Member);
                var fieldType = metadata.GetFieldDefinition(fieldHandle).DecodeSignature(formatter, Instantiation.Empty);
                var tag = CanonicalTagOf(fieldType.Display);
                sb.Append("out.push(").Append(JsQuote(prefix)).Append(" + fmt(").Append(JsQuote(tag)).Append(", ").Append(alias).Append('.').Append(JsNaming.EscapeIdentifier(step.Member)).Append("));\n");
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

            var jsArgs = new List<string>(step.Arguments.Count);
            for (var i = 0; i < step.Arguments.Count; i++)
            {
                var paramTag = sig.ParameterTypes[i].Source == TypeSource.GenericMethodParameter && inferredTags is not null
                    ? inferredTags[sig.ParameterTypes[i].GenericParameterIndex]
                    : CanonicalTagOf(sig.ParameterTypes[i].Display);
                jsArgs.Add(FormatJsArgument(step.Arguments[i], paramTag));
            }

            var rawRetType = sig.ReturnType;
            var isAsync = false;
            if (rawRetType.Display is "System.Threading.Tasks.Task" or "System.Threading.Tasks.ValueTask")
            {
                isAsync = true;
                rawRetType = new Disguiser.Cil.Metadata.TypeInfo("void", TypeSource.Other);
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

            var callExpr = $"{alias}.{JsNaming.EscapeIdentifier(step.Member)}({string.Join(", ", jsArgs)})";
            sb.Append("out.push(").Append(JsQuote(prefix)).Append(" + await callStep(").Append(JsQuote(retTag)).Append(", ").Append(isAsync ? "true" : "false").Append(", () => ").Append(callExpr).Append("));\n");
        }

        sb.Append("process.stdout.write(out.join(\"\\n\") + \"\\n\");\n");
        return sb.ToString();
    }

    private static IReadOnlyList<string> ExecuteNode(string runnerPath)
    {
        var start = new ProcessStartInfo("node", $"\"{runnerPath}\"")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            CreateNoWindow = true,
        };
        using var process = Process.Start(start) ?? throw new InvalidOperationException("failed to start node.");
        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"node failed (exit {process.ExitCode}):\n{stderr}");
        return stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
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

    private static string FormatJsArgument(string literal, string tag)
    {
        if (literal == "null") return "null";
        return tag switch
        {
            "string" => JsQuote(Regex.Unescape(literal[1..^1])),
            "char" => JsQuote(Regex.Unescape(literal[1..^1])),
            "bool" => literal,
            "int64" or "uint64" => literal.TrimEnd('L', 'l', 'U', 'u') + "n",
            "float32" => $"Math.fround({literal.TrimEnd('f', 'F')})",
            "float64" => literal.TrimEnd('d', 'D'),
            "decimal" => FormatDecimalJsObject(literal),
            _ => literal.TrimEnd('U', 'u'),
        };
    }

    private static string FormatDecimalJsObject(string literal)
    {
        var value = decimal.Parse(literal.TrimEnd('m', 'M'), NumberStyles.Number, CultureInfo.InvariantCulture);
        var bits = decimal.GetBits(value);
        var mag = ((System.Numerics.BigInteger)(uint)bits[2] << 64) | ((System.Numerics.BigInteger)(uint)bits[1] << 32) | (uint)bits[0];
        var isNeg = (bits[3] & unchecked((int)0x80000000)) != 0;
        var scale = (bits[3] >> 16) & 0xFF;
        var signed = isNeg ? -mag : mag;
        return $"{{ $type: \"System.Decimal\", v: {signed.ToString(CultureInfo.InvariantCulture)}n, s: {scale.ToString(CultureInfo.InvariantCulture)} }}";
    }

    private static string ResolveRelativePosix(string fromFile, string specifier)
    {
        var fromDir = Path.GetDirectoryName(fromFile.Replace('/', Path.DirectorySeparatorChar)) ?? string.Empty;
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

    private static string JsQuote(string text)
    {
        var sb = new StringBuilder(text.Length + 2).Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.Append('"').ToString();
    }

    [GeneratedRegex(@"^import\s+\{[^}]*\}\s+from\s+""([^""]+)"";", RegexOptions.Multiline)]
    private static partial Regex ImportRegex();

    [GeneratedRegex(@"^export\s+function\s+([A-Za-z0-9_$]+)\s*\(([^)]*)\)", RegexOptions.Multiline)]
    private static partial Regex JsExportFuncRegex();

    [GeneratedRegex(@"^export\s+(?:let|const)\s+([A-Za-z0-9_$]+)\b", RegexOptions.Multiline)]
    private static partial Regex JsExportVarRegex();

    [GeneratedRegex(@"^export\s+function\s+([A-Za-z0-9_$]+)(?:<[^>]*>)?\s*\(([^)]*)\)", RegexOptions.Multiline)]
    private static partial Regex DtsExportFuncRegex();

    [GeneratedRegex(@"^export\s+(?:let|const)\s+([A-Za-z0-9_$]+)\s*:", RegexOptions.Multiline)]
    private static partial Regex DtsExportVarRegex();
}
