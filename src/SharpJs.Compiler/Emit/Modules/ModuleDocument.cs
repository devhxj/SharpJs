using System.Globalization;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

/// <summary>One ESTree per file. Diagnostics inspect exactly the tree handed to the printer.</summary>
internal sealed record ModuleDocument(
    string Path, Module Program, bool HasTopLevelAwait, IReadOnlySet<string>? InitializerReads,
    IReadOnlyDictionary<int, string>? LeadingTrivia)
{
    public string Print(SourceMapWriter? map)
    {
        using var output = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        Program.WriteJavaScript(new Formatter(output, LeadingTrivia, map), AstToJavaScriptOptions.Default);
        return output.ToString();
    }

    private sealed class Formatter : KnRJavaScriptTextFormatter
    {
        private static readonly KnRJavaScriptTextFormatterOptions OptionsForModules = new() { Indent = "  " };
        private readonly StringWriter _writer;
        private readonly SourceMapWriter? _map;
        private readonly IReadOnlyDictionary<int, string>? _trivia;

        public Formatter(StringWriter writer, IReadOnlyDictionary<int, string>? trivia, SourceMapWriter? map) : base(writer, OptionsForModules)
            => (_writer, _trivia, _map) = (writer, trivia, map);

        public override void StartExpression(ExpressionFlags flags, ref WriteContext context)
        {
            base.StartExpression(flags, ref context);
            if (_map == null || context.NodePropertyName == null) return;
            var node = context.NodePropertyHasListValue ? context.GetNodePropertyListItem<Node>() :
                context.GetNodePropertyValue<Node>();
            if (node is CallExpression or NewExpression or AssignmentExpression && node.UserData is SourcePosition origin)
                _map.Mark(_writer.GetStringBuilder().Length, origin);
        }

        public override void StartStatementListItem(int index, int count, StatementFlags flags, ref WriteContext context)
        {
            base.StartStatementListItem(index, count, flags, ref context);
            if (context.Node is Module && _trivia is not null && _trivia.TryGetValue(index, out var prefix))
                _writer.Write(prefix);
            if (_map is not null && context.GetNodePropertyListItem<Node>().UserData is SourcePosition origin)
                _map.Mark(_writer.GetStringBuilder().Length, origin);
        }
    }

    /// <summary>按顶层语句索引附加空行和 JSDoc，组装用于模块图分析和打印的同一棵树。</summary>
    /// <remarks>后续若增删语句，必须同步重排 LeadingTrivia，否则注释和源码映射会错位。</remarks>
    internal sealed class Builder
    {
        private readonly List<Statement> _body = [];
        private Dictionary<int, string>? _trivia;
        private string _prefix = string.Empty;
        private bool _hasAwait;

        public void BlankLine() => _prefix += "\n";

        public void Add(Statement statement, string? jsDoc = null)
        {
            if (_prefix.Length != 0 || jsDoc is not null)
            {
                (_trivia ??= []).Add(_body.Count, _prefix + jsDoc);
                _prefix = string.Empty;
            }
            _body.Add(statement);
        }

        public void AddAsset(IEnumerable<Statement> statements, string jsDoc)
        {
            _prefix += jsDoc;
            foreach (var statement in statements)
            {
                statement.UserData = new EstreeOptimizer.ExternalAssetMarker();
                _hasAwait |= ContainsTopLevelAwait(statement);
                Add(statement);
            }
        }

        // Only externally supplied JS can introduce arbitrary top-level expressions.
        private static bool ContainsTopLevelAwait(Node root)
        {
            var pending = new Stack<Node>();
            pending.Push(root);
            while (pending.TryPop(out var node))
            {
                if (node is FunctionDeclaration or FunctionExpression or ArrowFunctionExpression) continue;
                if (node is AwaitExpression or ForOfStatement { Await: true }) return true;
                foreach (var child in node.ChildNodes) pending.Push(child);
            }
            return false;
        }

        public ModuleDocument Build(string path, IReadOnlySet<string>? reads = null, bool hasAwait = false)
            => new(path, EstreeOptimizer.Optimize(new Module(NodeList.From(_body.ToArray()))), hasAwait || _hasAwait, reads, _trivia);
    }
}
