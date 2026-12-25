using System.Collections.Immutable;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

internal readonly record struct SignatureBucketKey(
    bool IsInstance,
    int GenericArity,
    string DeclaringTypeBase,
    int DeclaringTypeArity,
    string MethodName,
    int ParamCount);

/// <summary>
/// Structural parser and matcher for canonical ECMA-335 method signatures emitted by
/// <see cref="Naming.MethodSignatureText"/>. Supports arbitrary open generic type and method
/// parameters (e.g. <c>T</c>, <c>K</c>, <c>V</c>, <c>TKey</c>, <c>TSource</c>, <c>!0</c>, <c>!!0</c>)
/// with zero hardcoded BCL type lists.
/// </summary>
internal sealed class SignatureTemplate
{
    private static readonly HashSet<string> PrimitiveKeywords = new(StringComparer.Ordinal)
    {
        "void", "bool", "char", "int8", "uint8", "int16", "uint16", "int32", "uint32",
        "int64", "uint64", "float32", "float64", "native int", "native uint",
        "string", "object", "typedref",
    };

    private SignatureTemplate(
        bool isInstance,
        int genericArity,
        TypeNode returnType,
        TypeNode declaringType,
        string declaringTypeBase,
        string methodName,
        ImmutableArray<TypeNode> parameters,
        HashSet<string> typeVariables)
    {
        IsInstance = isInstance;
        GenericArity = genericArity;
        ReturnType = returnType;
        DeclaringType = declaringType;
        DeclaringTypeBase = declaringTypeBase;
        MethodName = methodName;
        Parameters = parameters;
        TypeVariables = typeVariables;
        BucketKey = new SignatureBucketKey(
            isInstance,
            genericArity,
            declaringTypeBase,
            declaringType.Args.Length,
            methodName,
            parameters.Length);
    }

    public bool IsInstance { get; }
    public int GenericArity { get; }
    public TypeNode ReturnType { get; }
    public TypeNode DeclaringType { get; }
    public string DeclaringTypeBase { get; }
    public string MethodName { get; }
    public ImmutableArray<TypeNode> Parameters { get; }
    public HashSet<string> TypeVariables { get; }
    public SignatureBucketKey BucketKey { get; }
    public bool IsOpen => TypeVariables.Count > 0;

    public static bool TryParse(string fullSignature, bool inferTypeVars, out SignatureTemplate template)
    {
        template = null!;
        if (string.IsNullOrWhiteSpace(fullSignature) || !fullSignature.EndsWith(')'))
            return false;

        var pos = 0;
        var genericArity = 0;
        if (fullSignature.StartsWith("generic<", StringComparison.Ordinal))
        {
            var close = fullSignature.IndexOf('>', "generic<".Length);
            if (close < 0 || close + 1 >= fullSignature.Length || fullSignature[close + 1] != ' ')
                return false;
            if (!int.TryParse(fullSignature["generic<".Length..close], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out genericArity))
                return false;
            pos = close + 2;
        }

        var isInstance = false;
        if (fullSignature.AsSpan(pos).StartsWith("instance ", StringComparison.Ordinal))
        {
            isInstance = true;
            pos += "instance ".Length;
        }

        var sep = fullSignature.IndexOf("::", pos, StringComparison.Ordinal);
        if (sep < 0) return false;

        var openParen = fullSignature.IndexOf('(', sep + 2);
        if (openParen < 0 || openParen >= fullSignature.Length - 1) return false;

        var beforeSep = fullSignature[pos..sep];
        var lastSpace = FindLastTopLevelSpace(beforeSep);
        if (lastSpace <= 0) return false;

        var returnText = beforeSep[..lastSpace].Trim();
        var declaringText = beforeSep[(lastSpace + 1)..].Trim();
        var methodName = fullSignature[(sep + 2)..openParen].Trim();
        var paramsText = fullSignature[(openParen + 1)..^1];

        if (returnText.Length == 0 || declaringText.Length == 0 || methodName.Length == 0)
            return false;

        if (!TypeNode.TryParse(returnText, out var returnType) ||
            !TypeNode.TryParse(declaringText, out var declaringType))
            return false;

        var parameters = ImmutableArray<TypeNode>.Empty;
        if (!string.IsNullOrWhiteSpace(paramsText))
        {
            var parts = SplitTopLevelArgs(paramsText);
            var builder = ImmutableArray.CreateBuilder<TypeNode>(parts.Count);
            foreach (var part in parts)
            {
                if (!TypeNode.TryParse(part, out var paramNode))
                    return false;
                builder.Add(paramNode);
            }
            parameters = builder.MoveToImmutable();
        }

        var declaringTypeBase = Naming.StripArity(declaringType.Base);
        var typeVars = new HashSet<string>(StringComparer.Ordinal);
        if (inferTypeVars)
        {
            // Type parameters declared directly on the enclosing generic type (e.g. List<T>, Dictionary<TKey, TValue>, Box<!0>).
            foreach (var arg in declaringType.Args)
            {
                if (IsPotentialTypeVar(arg, declaringTypeBase))
                    typeVars.Add(arg.Base);
            }

            // Method-level type parameters declared via generic<N>.
            if (genericArity > 0)
            {
                CollectTypeVars(returnType, declaringTypeBase, typeVars);
                foreach (var param in parameters)
                    CollectTypeVars(param, declaringTypeBase, typeVars);
            }
        }

        template = new SignatureTemplate(isInstance, genericArity, returnType, declaringType, declaringTypeBase, methodName, parameters, typeVars);
        return true;
    }

    public bool TryMatch(SignatureTemplate candidate, out int concreteMatches, out int boundVarCount)
    {
        concreteMatches = 0;
        boundVarCount = 0;
        if (IsInstance != candidate.IsInstance ||
            GenericArity != candidate.GenericArity ||
            !string.Equals(DeclaringTypeBase, candidate.DeclaringTypeBase, StringComparison.Ordinal) ||
            DeclaringType.Args.Length != candidate.DeclaringType.Args.Length ||
            !string.Equals(MethodName, candidate.MethodName, StringComparison.Ordinal) ||
            Parameters.Length != candidate.Parameters.Length)
            return false;

        var bindings = new Dictionary<string, TypeNode>(StringComparer.Ordinal);
        for (var i = 0; i < DeclaringType.Args.Length; i++)
        {
            if (!MatchType(DeclaringType.Args[i], candidate.DeclaringType.Args[i], bindings, ref concreteMatches))
                return false;
        }
        if (!MatchType(ReturnType, candidate.ReturnType, bindings, ref concreteMatches))
            return false;
        for (var i = 0; i < Parameters.Length; i++)
        {
            if (!MatchType(Parameters[i], candidate.Parameters[i], bindings, ref concreteMatches))
                return false;
        }

        boundVarCount = bindings.Count;
        return true;
    }

    private bool MatchType(TypeNode pattern, TypeNode candidate, Dictionary<string, TypeNode> bindings, ref int concreteMatches)
    {
        if (pattern.Args.Length == 0 && TypeVariables.Contains(pattern.Base))
        {
            // Strip only the modifiers required by the template. In T[]& matched
            // against int32[][]&, T is int32[]. T itself cannot be a byref or pointer.
            if (!candidate.Suffix.EndsWith(pattern.Suffix, StringComparison.Ordinal)) return false;
            var remaining = candidate.Suffix[..^pattern.Suffix.Length];
            if (remaining.AsSpan().ContainsAny('&', '*')) return false;
            if (pattern.Suffix.Length > 0) concreteMatches++;
            var candidateInner = candidate.WithSuffix(remaining);
            if (bindings.TryGetValue(pattern.Base, out var existing))
                return existing.Equals(candidateInner);
            bindings[pattern.Base] = candidateInner;
            return true;
        }

        if (!string.Equals(pattern.Suffix, candidate.Suffix, StringComparison.Ordinal) ||
            !string.Equals(pattern.Base, candidate.Base, StringComparison.Ordinal) ||
            pattern.Args.Length != candidate.Args.Length)
            return false;

        concreteMatches++;
        for (var i = 0; i < pattern.Args.Length; i++)
        {
            if (!MatchType(pattern.Args[i], candidate.Args[i], bindings, ref concreteMatches))
                return false;
        }
        return true;
    }

    private static bool IsPotentialTypeVar(TypeNode node, string declaringTypeBase)
    {
        if (node.Args.Length != 0 || node.Base.Length == 0)
            return false;
        if (node.Base[0] == '!')
            return true;
        return !PrimitiveKeywords.Contains(node.Base) &&
               !node.Base.Contains('.') &&
               !node.Base.Contains('/') &&
               !node.Base.StartsWith("method ", StringComparison.Ordinal) &&
               !string.Equals(node.Base, declaringTypeBase, StringComparison.Ordinal);
    }

    private static void CollectTypeVars(TypeNode node, string declaringTypeBase, HashSet<string> target)
    {
        if (IsPotentialTypeVar(node, declaringTypeBase))
            target.Add(node.Base);
        foreach (var arg in node.Args)
            CollectTypeVars(arg, declaringTypeBase, target);
    }

    private static int FindLastTopLevelSpace(string text)
    {
        var depth = 0;
        for (var i = text.Length - 1; i >= 0; i--)
        {
            var c = text[i];
            if (c is '>' or ')' or ']') depth++;
            else if (c is '<' or '(' or '[') depth--;
            else if (c == ' ' && depth == 0) return i;
        }
        return -1;
    }

    private static List<string> SplitTopLevelArgs(string text)
    {
        var result = new List<string>();
        var depth = 0;
        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c is '<' or '(' or '[') depth++;
            else if (c is '>' or ')' or ']') depth--;
            else if (c == ',' && depth == 0)
            {
                result.Add(text[start..i].Trim());
                start = i + 1;
            }
        }
        if (start < text.Length)
            result.Add(text[start..].Trim());
        return result;
    }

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

            var core = text[..end].Trim();
            var suffix = text[end..];
            if (core.Length == 0) return false;

            if (core.EndsWith('>'))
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
                var baseName = core[..angleOpen].Trim();
                var argsText = core[(angleOpen + 1)..^1];
                var argParts = SplitTopLevelArgs(argsText);
                if (argParts.Count == 0) return false;
                var builder = ImmutableArray.CreateBuilder<TypeNode>(argParts.Count);
                foreach (var part in argParts)
                {
                    if (!TryParse(part, out var argNode)) return false;
                    builder.Add(argNode);
                }
                node = new TypeNode(baseName, builder.MoveToImmutable(), suffix);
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
            var hash = new HashCode();
            hash.Add(Base, StringComparer.Ordinal);
            hash.Add(Suffix, StringComparer.Ordinal);
            hash.Add(Args.Length);
            foreach (var arg in Args) hash.Add(arg);
            return hash.ToHashCode();
        }
    }
}
