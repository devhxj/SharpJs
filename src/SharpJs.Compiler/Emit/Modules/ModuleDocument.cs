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
    public string Print(SourceMapWriter? map, IReadOnlyDictionary<string, string>? exportDocs = null)
    {
        using var output = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        Program.WriteJavaScript(new Formatter(output, LeadingTrivia, map, exportDocs), AstToJavaScriptOptions.Default);
        return output.ToString();
    }

    private sealed class Formatter : KnRJavaScriptTextFormatter
    {
        private static readonly KnRJavaScriptTextFormatterOptions OptionsForModules = new() { Indent = "  " };
        private readonly StringWriter _writer;
        private readonly SourceMapWriter? _map;
        private readonly IReadOnlyDictionary<int, string>? _trivia;
        private readonly IReadOnlyDictionary<string, string>? _exportDocs;

        public Formatter(StringWriter writer, IReadOnlyDictionary<int, string>? trivia, SourceMapWriter? map,
            IReadOnlyDictionary<string, string>? exportDocs) : base(writer, OptionsForModules)
            => (_writer, _trivia, _map, _exportDocs) = (writer, trivia, map, exportDocs);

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
            // 所有模块完成降级后才知道一个共享导出对应哪些声明。在记录源码位置前插入注释。
            if (context.Node is Module && _exportDocs != null && context.GetNodePropertyListItem<Node>() is
                ExportNamedDeclaration { Declaration: FunctionDeclaration { Id: { } id } } &&
                _exportDocs.TryGetValue(id.Name, out var doc)) _writer.Write(doc);
            if (_map is not null && context.GetNodePropertyListItem<Node>().UserData is SourcePosition origin)
                _map.Mark(_writer.GetStringBuilder().Length, origin);
        }
    }

    /// <summary>按顶层语句索引附加空行，组装用于模块图分析和打印的同一棵树。</summary>
    /// <remarks>后续若增删语句，必须同步重排 LeadingTrivia，否则注释和源码映射会错位。</remarks>
    internal sealed class Builder
    {
        private readonly List<Statement> _body = [];
        private Dictionary<int, string>? _trivia;
        private string _prefix = string.Empty;

        public void BlankLine() => _prefix += "\n";

        public void Add(Statement statement)
        {
            if (_prefix.Length != 0)
            {
                (_trivia ??= []).Add(_body.Count, _prefix);
                _prefix = string.Empty;
            }
            _body.Add(statement);
        }

        /// <summary>方法降级后才知道用到了哪些常量。放在导入之后、所有静态初始化之前，并移动原语句的空行。</summary>
        public void InsertConstants(IEnumerable<VariableDeclaration> declarations)
        {
            int index = 0;
            while (index < _body.Count && _body[index] is ImportDeclaration) index++;
            var constants = declarations.ToArray();
            _body.InsertRange(index, constants);
            _trivia = _trivia?.ToDictionary(p => p.Key < index ? p.Key : p.Key + constants.Length, p => p.Value) ?? [];
            if (index != 0) _trivia[index] = "\n";
            _trivia[index + constants.Length] = "\n";
        }

        // 顶层等待影响整个静态依赖环。嵌套函数在模块求值时尚未执行。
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
            => new(path, EstreeOptimizer.Optimize(new Module(NodeList.From(_body.ToArray()))), hasAwait || _body.Any(ContainsTopLevelAwait), reads, _trivia);
    }
}
