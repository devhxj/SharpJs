using System.Collections.Immutable;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>从内部声明保留下来的目标范围。省略程序集时仅允许经过身份核实的框架类型。</summary>
internal interface IScopedSignature
{
    string Signature { get; }
    string? TargetAssembly { get; }
}

/// <summary>类型变量替换前后不变的签名部分。分桶只能筛选候选项，命中还要逐个匹配类型。</summary>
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
internal sealed partial class SignatureTemplate
{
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

    /// <summary>编译器与分析器共用的开放模板排序。调用方按签名字典序入桶，同分时保留第一项。</summary>
    internal static T? BestMatch<T>(SignatureTemplate candidate, List<(SignatureTemplate Template, T Entry)> bucket)
        where T : class
    {
        T? best = null;
        var bestConcrete = -1;
        var bestVars = int.MaxValue;
        foreach (var (template, entry) in bucket)
        {
            if (!template.TryMatch(candidate, out var concrete, out var variables)) continue;
            if (concrete > bestConcrete || concrete == bestConcrete && variables < bestVars)
            {
                best = entry;
                bestConcrete = concrete;
                bestVars = variables;
            }
        }
        return best;
    }

    /// <summary>将规范签名解析为结构化类型。仅对声明推断变量，查询端的类型按原样参与匹配。</summary>
    public static bool TryParse(string fullSignature, bool inferTypeVars, out SignatureTemplate template)
    {
        template = null!;
        if (string.IsNullOrWhiteSpace(fullSignature) || fullSignature[fullSignature.Length - 1] != ')')
            return false;

        var pos = 0;
        var genericArity = 0;
        if (fullSignature.StartsWith("generic<", StringComparison.Ordinal))
        {
            var close = fullSignature.IndexOf('>', "generic<".Length);
            if (close < 0 || close + 1 >= fullSignature.Length || fullSignature[close + 1] != ' ')
                return false;
            if (!int.TryParse(fullSignature.Substring("generic<".Length, close - "generic<".Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out genericArity))
                return false;
            pos = close + 2;
        }

        var isInstance = false;
        if (fullSignature.AsSpan(pos).StartsWith("instance ".AsSpan(), StringComparison.Ordinal))
        {
            isInstance = true;
            pos += "instance ".Length;
        }

        var sep = fullSignature.IndexOf("::", pos, StringComparison.Ordinal);
        if (sep < 0) return false;

        var openParen = fullSignature.IndexOf('(', sep + 2);
        if (openParen < 0 || openParen >= fullSignature.Length - 1) return false;

        var methodName = fullSignature.Substring(sep + 2, openParen - sep - 2).Trim();
        var paramsText = fullSignature.Substring(openParen + 1, fullSignature.Length - openParen - 2);

        if (methodName.Length == 0 ||
            !TryParseMemberTypes(fullSignature.AsSpan(pos, sep - pos), out var returnType, out var declaringType))
            return false;

        var parameters = ImmutableArray<TypeNode>.Empty;
        if (!string.IsNullOrWhiteSpace(paramsText) && !TryParseTypeList(paramsText, out parameters))
            return false;

        var declaringTypeBase = SignatureSyntax.StripArity(declaringType.Base);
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
        => TryMatch(candidate, BucketKey, out concreteMatches, out boundVarCount);

    private bool TryMatch(SignatureTemplate candidate, SignatureBucketKey expected, out int concreteMatches, out int boundVarCount)
    {
        concreteMatches = 0;
        boundVarCount = 0;
        if (expected != candidate.BucketKey)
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
            var remaining = candidate.Suffix.Substring(0, candidate.Suffix.Length - pattern.Suffix.Length);
            if (remaining.AsSpan().IndexOfAny('&', '*') >= 0) return false;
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
#if NETSTANDARD2_0
        // IDE 不加载元数据编译器，生成器已按同一 PrimitiveSignature 表输出关键字。
        if (WhiteList.PrimitiveNames.ContainsValue(node.Base)) return false;
#else
        if (PrimitiveSignature.IsKeyword(node.Base)) return false;
#endif
        return node.Base.IndexOf('.') < 0 &&
               node.Base.IndexOf('/') < 0 &&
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

    /// <summary>方法和字段共用双冒号前的类型对。类型实参中的空格不分隔声明类型。</summary>
    internal static bool TryParseMemberTypes(ReadOnlySpan<char> text, out TypeNode value, out TypeNode owner)
    {
        value = owner = null!;
        var split = FindLastTopLevelSpace(text);
        return split > 0 && TypeNode.TryParse(text.Slice(0, split).ToString(), out value) &&
            TypeNode.TryParse(text.Slice(split + 1).ToString(), out owner);
    }

    private static int FindLastTopLevelSpace(ReadOnlySpan<char> text)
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

    // 方法形参和泛型实参使用相同的分隔规则。嵌套实参及多维数组中的逗号属于类型本身。
    private static bool TryParseTypeList(string text, out ImmutableArray<TypeNode> types)
    {
        types = default;
        var parts = SplitTopLevelArgs(text);
        if (parts.Count == 0) return false;
        var builder = ImmutableArray.CreateBuilder<TypeNode>(parts.Count);
        foreach (var part in parts)
        {
            if (!TypeNode.TryParse(part, out var node)) return false;
            builder.Add(node);
        }
        types = builder.MoveToImmutable();
        return true;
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
                result.Add(text.Substring(start, i - start).Trim());
                start = i + 1;
            }
        }
        if (start < text.Length)
            result.Add(text.Substring(start).Trim());
        return result;
    }
}
