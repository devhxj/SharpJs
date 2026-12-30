using Acornima;
using Ast = Acornima.Ast;
using SharpJs.Compiler;
using SharpJs.Compiler.Emit;

namespace Differential;

internal static partial class SharpJsLeg
{
    private static void AssertDtsConsistent(string caseName, CompilationResult result, Dictionary<string, Ast.Module> modules)
    {
        var byPath = result.Files.ToDictionary(static f => f.RelativePath, static f => f.Content, StringComparer.Ordinal);
        foreach (var (path, module) in modules)
        {
            var dtsPath = JsEmitter.DtsPathFor(path);
            if (!byPath.TryGetValue(dtsPath, out var dtsContent))
                throw new InvalidOperationException($"{caseName}: missing companion declaration {dtsPath} for {path}.");

            var jsFuncs = new Dictionary<string, int>(StringComparer.Ordinal);
            var dispatchFunctions = new List<Ast.FunctionDeclaration>();
            var jsVars = new HashSet<string>(StringComparer.Ordinal);
            var source = result.Reachability.Modules.Single(m => m.OutputPath == path);
            var declared = source.Exports.Where(m => m.Key.Kind == System.Reflection.Metadata.HandleKind.MethodDefinition)
                .Select(m => m.Value).ToArray();
            var publicNames = declared.SelectMany(m => new[] { m.Name, m.Implementation }).ToHashSet(StringComparer.Ordinal);
            foreach (var export in module.Body.OfType<Ast.ExportNamedDeclaration>())
            {
                // 跨模块使用的私有成员允许具名导出，但不能给分配结果再起一个对外别名。
                foreach (var spec in export.Specifiers)
                    if (spec.Local is not Ast.Identifier local || spec.Exported is not Ast.Identifier external ||
                        local.Name != external.Name)
                        throw new InvalidOperationException($"{caseName}: renamed export in {path}.");
                if (export.Declaration is Ast.FunctionDeclaration { Id: { } id } function &&
                    (publicNames.Contains(id.Name) || !id.Name.StartsWith("__set_", StringComparison.Ordinal)))
                {
                    jsFuncs.Add(id.Name, function.Params.Count);
                    if (function.Params.Any(p => p is Ast.RestElement))
                        dispatchFunctions.Add(function);
                }
                if (export.Declaration is Ast.VariableDeclaration variables)
                    foreach (var variable in variables.Declarations)
                        if (variable.Id is Ast.Identifier field) jsVars.Add(field.Name);
            }

            var dispatchers = dispatchFunctions.ToDictionary(f => f.Id!.Name, f => ReadDispatcher(f, path, jsFuncs), StringComparer.Ordinal);
            if (!publicNames.SetEquals(jsFuncs.Keys) ||
                dispatchers.Values.Sum(group => group.Count) != declared.Count(m => m.SignatureHash != null) ||
                declared.Any(m => m.SignatureHash != null && (!dispatchers.TryGetValue(m.Name, out var targets) ||
                    targets.GetValueOrDefault(m.SignatureHash) != m.Implementation)))
                throw new InvalidOperationException($"{caseName}: JS overload mismatch in {path}.");
            var (dtsFuncs, dtsVars) = ParseDtsExports(dtsContent, caseName, dtsPath, dispatchers);

            if (!jsVars.SetEquals(dtsVars))
                throw new InvalidOperationException($"{caseName}: .d.ts exported variable mismatch in {dtsPath}. JS=[{string.Join(",", jsVars)}] DTS=[{string.Join(",", dtsVars)}].");
            if (jsFuncs.Count != dtsFuncs.Count || jsFuncs.Any(kv => !dtsFuncs.TryGetValue(kv.Key, out var arity) || arity != kv.Value))
                throw new InvalidOperationException($"{caseName}: .d.ts exported function mismatch in {dtsPath}.");
        }
    }

    // 独立读取最终 JS 的分派边。即使两个实现都是 (number) => number，也必须逐个比对哈希和调用目标。
    internal static Dictionary<string, string> ReadDispatcher(Ast.FunctionDeclaration fn, string path,
        IReadOnlyDictionary<string, int> arities)
    {
        var cases = new Dictionary<string, string>(StringComparer.Ordinal);
        if (fn.Async || fn.Generator || fn.Params is not [Ast.Identifier hash, Ast.RestElement { Argument: Ast.Identifier args }] ||
            fn.Body.Body is not [Ast.SwitchStatement { Discriminant: Ast.Identifier selector } branches, Ast.ThrowStatement] ||
            hash.Name != selector.Name || branches.Cases.Count < 2)
            throw new InvalidOperationException($"Invalid overload dispatcher in {path}.");
        var implementations = new HashSet<string>(StringComparer.Ordinal);
        foreach (var branch in branches.Cases)
        {
            if (branch.Test is not Ast.StringLiteral tag ||
                branch.Consequent is not [Ast.IfStatement
                {
                    Test: Ast.BinaryExpression
                    {
                        Operator: Operator.StrictEquality,
                        Left: Ast.MemberExpression { Computed: false, Object: Ast.Identifier receiver, Property: Ast.Identifier { Name: "length" } },
                        Right: Ast.NumericLiteral length
                    },
                    Consequent: Ast.ReturnStatement { Argument: Ast.CallExpression
                        { Callee: Ast.Identifier target, Arguments: [Ast.SpreadElement { Argument: Ast.Identifier rest }] } },
                    Alternate: null
                }, Ast.BreakStatement { Label: null }] ||
                receiver.Name != args.Name || rest.Name != args.Name || target.Name == fn.Id?.Name ||
                !arities.TryGetValue(target.Name, out var arity) || length.Value != arity ||
                !implementations.Add(target.Name) || !cases.TryAdd(tag.Value, target.Name))
                throw new InvalidOperationException($"Invalid overload case in {path}.");
        }
        return cases;
    }

    internal static (Dictionary<string, int> Functions, HashSet<string> Variables) ParseDtsExports(
        string content, string caseName, string path, Dictionary<string, Dictionary<string, string>>? dispatchers = null)
    {
        var functions = new Dictionary<string, int>(StringComparer.Ordinal);
        var variables = new HashSet<string>(StringComparer.Ordinal);
        var signatures = new Dictionary<string, string>(StringComparer.Ordinal);
        var selected = new Dictionary<string, string>(StringComparer.Ordinal);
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
                var open = rest.IndexOf('(', nameEnd);
                if (open < 0 || !TryCountParameters(rest.AsSpan(open + 1), out int arity))
                    throw new InvalidOperationException($"{caseName}: malformed declaration in {path}: {line}");
                if (dispatchers != null && dispatchers.TryGetValue(name, out var cases))
                {
                    // 去掉签名选择参数后，类型参数、业务参数、可空性和返回类型必须与实际实现完全相同。
                    var start = rest.IndexOf(": \"", open, StringComparison.Ordinal);
                    var end = start >= 0 ? rest.IndexOf('"', start + 3) : -1;
                    if (start <= open + 1 || end <= start + 3 || end + 1 >= rest.Length ||
                        rest.AsSpan(open + 1, start - open - 1).ContainsAny(',', '(', ')') ||
                        !cases.TryGetValue(rest[(start + 3)..end], out var target) || rest[end + 1] is not (',' or ')'))
                        throw new InvalidOperationException($"{caseName}: missing overload signature in {path}: {line}");
                    var tail = rest[end + 1] == ')' ? end + 1 : end + 2;
                    if (!selected.TryAdd(target, rest[nameEnd..(open + 1)] + rest[tail..].TrimStart()))
                        throw new InvalidOperationException($"{caseName}: duplicate overload in {path}: {line}");
                    functions.TryAdd(name, 2); // hash, ...args
                }
                else if (!functions.TryAdd(name, arity) || !signatures.TryAdd(name, rest[nameEnd..]))
                    throw new InvalidOperationException($"{caseName}: malformed or duplicate declaration in {path}: {line}");
                continue;
            }
            var variableRest = line.StartsWith("export let ", StringComparison.Ordinal)
                ? line["export let ".Length..]
                : line.StartsWith("export const ", StringComparison.Ordinal)
                    ? line["export const ".Length..] : string.Empty;
            if (variableRest.Length > 0)
            {
                var end = variableRest.IndexOf(':');
                if (end <= 0 || !variables.Add(variableRest[..end].Trim()))
                    throw new InvalidOperationException($"{caseName}: malformed or duplicate declaration in {path}: {line}");
            }
        }
        if (dispatchers != null && (dispatchers.Values.Sum(group => group.Count) != selected.Count ||
            selected.Any(pair => signatures.GetValueOrDefault(pair.Key) != pair.Value)))
            throw new InvalidOperationException($"{caseName}: inconsistent overload declaration in {path}.");
        return (functions, variables);
    }

    // 只读取本项目 .d.ts 的参数边界。委托的 => 不结束泛型，字符串枚举中的逗号、引号
    // 和括号是值的一部分。遇到不成对的括号必须失败，不能截断后继续检查参数个数。
    private static bool TryCountParameters(ReadOnlySpan<char> text, out int count)
    {
        count = 0;
        var delimiters = new Stack<char>();
        bool quoted = false;
        bool hasParameter = false;
        for (int i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '\\') i++;
                else if (c == '"') quoted = false;
                continue;
            }
            if (char.IsWhiteSpace(c)) continue;
            if (c == ')' && delimiters.Count == 0)
            {
                if (hasParameter) count++;
                else if (count != 0) return false;
                return text[(i + 1)..].TrimStart().StartsWith(":");
            }
            if (c == ',' && delimiters.Count == 0)
            {
                if (!hasParameter) return false;
                count++;
                hasParameter = false;
                continue;
            }
            hasParameter = true;
            switch (c)
            {
                case '"': quoted = true; break;
                case '<': delimiters.Push('>'); break;
                case '(': delimiters.Push(')'); break;
                case '[': delimiters.Push(']'); break;
                case '{': delimiters.Push('}'); break;
                case '>' when i > 0 && text[i - 1] == '=': break;
                case '>' or ')' or ']' or '}':
                    if (!delimiters.TryPop(out var expected) || c != expected) return false;
                    break;
            }
        }
        return false;
    }
}
