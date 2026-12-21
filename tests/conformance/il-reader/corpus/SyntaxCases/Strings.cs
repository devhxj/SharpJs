#define DEMO
#undef UNUSED
#nullable enable annotations
#nullable enable warnings
#pragma warning disable CS0168
#pragma warning restore CS0168
#pragma checksum "generated.cs" "{406ea660-64cf-4c82-b6f0-42d48172a799}" "00112233"
#region String cases
#if DEMO && !UNUSED
namespace SyntaxCases;
#elif UNUSED
inactive
#else
inactive
#endif
#line 10 "generated.cs"
#line hidden
#line default
#line (1, 1) - (1, 20) 1 "generated.cs"
#line default

/** <summary>Unicode and raw literals.</summary> */
public static class Strings
{
    public static bool Run()
    {
        char c = '\u002A';
        const int n = 0b_0010_1010;
        const string name = nameof(Strings);
        const string title = $"[{name}]";
        string regular = $"{n,2:D2}";
        string path = $@"a\{n}";
        string raw = """quote " and backslash \""";
        string block = """
            start
            end
            """;
        string inline = $$"""value = {{n}}""";
        string formatted = $"""
            {n}
            """;
        ReadOnlySpan<byte> utf8 = "42"u8;
        ReadOnlySpan<byte> utf8Raw = """42"""u8;
        ReadOnlySpan<byte> utf8Block = """
            42
            """u8;
        return c == '*' && n == 0x2A && regular == "42" && title == "[Strings]" &&
            path == @"a\42" && raw.EndsWith('\\') && block.StartsWith("start") &&
            inline == "value = 42" && formatted == "42" && utf8.SequenceEqual(utf8Raw) &&
            utf8.SequenceEqual(utf8Block) && '\e' == (char)27;
    }
}
#endregion
#nullable restore
