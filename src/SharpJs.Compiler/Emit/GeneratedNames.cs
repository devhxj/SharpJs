namespace SharpJs.Compiler.Emit;

// Decode only Roslyn's private implementation names. Keep every discriminator
// and the lexical owner so distinct lambdas and hoisted locals stay distinct.
// Runtime type tags, source positions and exported names use the CLR spelling.
internal static class GeneratedNames
{
    internal static string Type(string raw)
    {
        int separator = raw.LastIndexOf("/<", StringComparison.Ordinal);
        if (separator < 0) return raw;
        var nested = raw[(separator + 1)..];
        var owner = raw[..separator];
        if (nested.StartsWith("<>c__DisplayClass", StringComparison.Ordinal))
            return owner + "$Closure" + nested["<>c__DisplayClass".Length..];
        if (nested == "<>c") return owner + "$Lambdas";
        if (nested == "<>O") return owner + "$Delegates";
        var end = nested.LastIndexOf(">d__", StringComparison.Ordinal);
        return end > 1 ? owner + "$" + nested[1..end] + "$State" + nested[(end + 4)..] : raw;
    }

    internal static string Method(string raw)
    {
        if (!raw.StartsWith('<')) return raw;
        int marker = raw.IndexOf(">g__", StringComparison.Ordinal);
        int end = raw.LastIndexOf('|');
        if (marker > 1 && end > marker + 4)
            return "$local$" + raw[1..marker] + "$" + raw[(marker + 4)..end] + "$" + raw[(end + 1)..];
        marker = raw.IndexOf(">b__", StringComparison.Ordinal);
        return marker > 1 ? "$lambda$" + raw[1..marker] + "$" + raw[(marker + 4)..] : raw;
    }

    internal static string Field(string raw)
    {
        if (!raw.StartsWith('<')) return raw;
        switch (raw)
        {
            case "<>1__state": return "$state";
            case "<>2__current": return "$current";
            case "<>t__builder": return "$builder";
            case "<>4__this": return "$receiver";
            case "<>l__initialThreadId": return "$initialThreadId";
            case "<>9": return "$singleton";
        }
        if (raw.StartsWith("<>u__", StringComparison.Ordinal)) return "$awaiter" + raw[5..];
        if (raw.StartsWith("<>9__", StringComparison.Ordinal)) return "$callback" + raw[5..];
        int end = raw.IndexOf('>');
        if (end <= 1) return raw;
        var tail = raw.AsSpan(end + 1);
        if (tail.SequenceEqual("k__BackingField")) return "$backing$" + raw[1..end];
        if (tail.StartsWith("5__")) return "$local$" + raw[1..end] + "$" + tail[3..].ToString();
        if (tail.StartsWith("__") && int.TryParse(raw.AsSpan(1, end - 1), out _))
            return "$cached$" + tail[2..].ToString() + "$" + raw[1..end];
        return raw;
    }
}
