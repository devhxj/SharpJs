using System.Collections.Immutable;

namespace SharpJs.Compiler.Bindings;

internal sealed partial class SignatureTemplate
{
    /// <summary>保留类型实参和有序修饰符，供模板匹配时对重复出现的同一变量做结构比较。</summary>
    internal sealed class TypeNode : IEquatable<TypeNode>
    {
        private TypeNode(string @base, ImmutableArray<TypeNode> args, string suffix)
        {
            Base = @base;
            Args = args;
            Suffix = suffix;
        }

        public string Base { get; }
        public ImmutableArray<TypeNode> Args { get; }
        public string Suffix { get; }

        /// <summary>还原声明元数。嵌套 TypeSpec 的实参包含外层参数，外层名称本身仍带元数。</summary>
        public string DefinitionName
        {
            get
            {
                if (Args.IsEmpty) return Base + Suffix;
                var arity = Args.Length;
                var start = 0;
                while (Base.IndexOf('/', start) is var end && end >= 0)
                {
                    var tick = Base.LastIndexOf('`', end, end - start + 1);
                    if (tick > start && int.TryParse(Base.Substring(tick + 1, end - tick - 1), out var outer))
                        arity -= outer;
                    start = end + 1;
                }
                return (arity > 0 ? Metadata.SignatureSyntax.StripArity(Base) + "`" + arity : Base) + Suffix;
            }
        }

        public TypeNode WithSuffix(string suffix)
            => string.Equals(Suffix, suffix, StringComparison.Ordinal) ? this : new TypeNode(Base, Args, suffix);

        public static bool TryParse(string raw, out TypeNode node)
        {
            node = null!;
            var text = raw.Trim();
            if (text.Length == 0) return false;

            // Peel trailing array/byref/pointer modifiers (e.g. "T[]&", "int32[,]", "char*").
            var end = text.Length;
            while (end > 0)
            {
                var last = text[end - 1];
                if (last is '&' or '*')
                {
                    end--;
                    continue;
                }
                if (last == ']')
                {
                    var openBracket = text.LastIndexOf('[', end - 1);
                    if (openBracket < 0) return false;
                    var isArraySuffix = true;
                    for (var i = openBracket + 1; i < end - 1; i++)
                        if (text[i] != ',') { isArraySuffix = false; break; }
                    if (!isArraySuffix) break;
                    end = openBracket;
                    continue;
                }
                break;
            }

            var core = text.Substring(0, end).Trim();
            var suffix = text.Substring(end);
            if (core.Length == 0) return false;

            if (core[core.Length - 1] == '>')
            {
                var angleOpen = FindMatchingOpenAngle(core);
                if (angleOpen < 0) return false;
                // Metadata names such as <PrivateImplementationDetails> are
                // identifiers in their own right and carry no type arguments.
                if (angleOpen == 0)
                {
                    node = new TypeNode(core, ImmutableArray<TypeNode>.Empty, suffix);
                    return true;
                }
                var baseName = core.Substring(0, angleOpen).Trim();
                var argsText = core.Substring(angleOpen + 1, core.Length - angleOpen - 2);
                if (!TryParseTypeList(argsText, out var args)) return false;
                node = new TypeNode(baseName, args, suffix);
                return true;
            }

            node = new TypeNode(core, ImmutableArray<TypeNode>.Empty, suffix);
            return true;
        }

        private static int FindMatchingOpenAngle(string core)
        {
            var depth = 0;
            for (var i = core.Length - 1; i >= 0; i--)
            {
                var c = core[i];
                if (c == '>') depth++;
                else if (c == '<')
                {
                    depth--;
                    if (depth == 0) return i;
                }
            }
            return -1;
        }

        public bool Equals(TypeNode? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (!string.Equals(Base, other.Base, StringComparison.Ordinal) ||
                !string.Equals(Suffix, other.Suffix, StringComparison.Ordinal) ||
                Args.Length != other.Args.Length)
                return false;
            for (var i = 0; i < Args.Length; i++)
                if (!Args[i].Equals(other.Args[i])) return false;
            return true;
        }

        public override bool Equals(object? obj) => obj is TypeNode other && Equals(other);

        public override int GetHashCode()
        {
            var hash = (Base, Suffix, Args.Length).GetHashCode();
            foreach (var arg in Args) hash = (hash, arg).GetHashCode();
            return hash;
        }
    }
}
