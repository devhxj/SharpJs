using Xunit;

namespace SharpJs.Tests;

/// <summary>外部模块负例共用同一份源码，确保 CIL 和 Roslyn 的诊断边界一致。</summary>
public static class ExternalModuleCases
{
    public static TheoryData<string, string> Invalid => new()
    {
        { """[Chunk("x.js", Import = "x")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = null)] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "../x.js")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "./x/../y.js")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "/x")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "C:/x.js")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = @"x\file")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "pkg name")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "pkg/")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "pkg//x")] public static class Bridge { }""", "SJS0001" },
        { """[Chunk(Import = "./app.js")] public static class Bridge { }""", "SJS0003" },
        { """[Chunk(Import = "./app.d.ts")] public static class Bridge { }""", "SJS0003" },
        { """[Chunk(Import = "./app.js/x")] public static class Bridge { }""", "SJS0003" },
        { """[Chunk(Import = "pkg")] public static class Bridge { public static int Body() => 1; }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { public static int Field; }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { static Bridge() { } }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { public static extern int Field { get; set; } }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { public static extern ref int Read(); }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { public static extern int Read(in int n); }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { [Wire("a.b")] public static extern int Read(); }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { [Snippet("1")] public static extern int Read(); }""", "SJS0014" },
        { """[Chunk(Import = "pkg")] public static class Bridge { [System.Runtime.InteropServices.DllImport("lib")] public static extern int P(); }""", "SJS0014" }
    };

    public static string WithEntry(string declaration) =>
        "using SharpJs.Web;\n" + declaration + "\n[Chunk(\"app.js\")] public static class Api { public static int Run() => 1; }";
}
