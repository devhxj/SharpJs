#!/usr/bin/env dotnet
#:include ../../tests/Infrastructure/TestRuntime.cs
#:include ../../src/SharpJs.Compiler/Ir/Verification/PrimitiveStorage.Layout.cs
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:project ../../src/SharpJs.Compiler/SharpJs.Compiler.csproj
#:include ../../tests/Infrastructure/ApplicationReferences.cs
#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpJs.Compiler;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Web;

// 按清单与实际发布的 Web 映像交叉验证。一个方法对应一个静态类型明确的 CIL 调用点。
// 只比较 CLR 枚举序列化的数字无法发现字符串枚举错误，故额外在独立 Node 中执行所有导出。
const string root = "src/SharpJs.Web/webidl";
using var inventory = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "webidl.inventory.json")));
var declarations = inventory.RootElement.GetProperty("files").EnumerateArray()
    .SelectMany(file => file.GetProperty("declarations").EnumerateArray()).ToArray();
var web = typeof(ChunkAttribute).Assembly;
var types = web.GetExportedTypes();
var enums = types.Where(t => t.IsEnum).ToArray();
var shapes = types.Where(t => t.IsClass &&
    (t.IsDefined(typeof(ShapeAttribute), inherit: false) || typeof(IShapeObject).IsAssignableFrom(t)))
    .ToDictionary(t => t.Name, StringComparer.Ordinal);
var required = 0;
var idlEnums = 0;
foreach (var declaration in declarations)
{
    var name = declaration.GetProperty("name").GetString();
    var payload = declaration.GetProperty("payload");
    switch (declaration.GetProperty("kind").GetString())
    {
        case "enum":
            var type = enums.Single(t => t.GetCustomAttribute<WireAttribute>()?.Name == name);
            var tokens = payload.GetProperty("values").EnumerateArray().Select(v => v.GetProperty("value").GetString());
            if (!IsString(type) || !tokens.SequenceEqual(Fields(type).Select(Wire)))
                throw new InvalidDataException($"枚举 {name} 与 WebIDL 声明不一致。");
            idlEnums++;
            break;
        case "dictionary":
            foreach (var field in payload.GetProperty("members").EnumerateArray())
            {
                if (!field.GetProperty("required").GetBoolean()) continue;
                var key = field.GetProperty("name").GetString();
                var shape = shapes[name!];
                var property = shape.GetProperties().Single(p => Wire(p) == key);
                var parameters = shape.GetConstructors().Single().GetParameters();
                if (parameters.Single(p => p.Name == property.Name).IsOptional)
                    throw new InvalidDataException($"{name}.{key} 必须显式提供。");
                required++;
            }
            break;
    }
}
Console.WriteLine($"WebIDL 枚举 {idlEnums}，必填字段 {required}。");
var source = new StringBuilder("[SharpJs.Web.Chunk(\"check.mjs\")] public static class Check {\n");
var expectations = new Dictionary<string, object>();
var signatures = new Dictionary<string, string>();
// 仅用于比对声明文件。保留 MIME 类型中的 '+' 等字符，与独立 JS 文件的字面量拼写一致。
var literalOptions = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
foreach (var type in enums)
{
    // 与手写上游声明单独核对。FractionalSecondDigits 的别名虽然是数字字符串，调用方仍须传数值。
    if (type.DeclaringType == typeof(Intl) && IsString(type) == (type == typeof(Intl.FractionalSecondDigits)))
        throw new InvalidDataException($"Intl 枚举 {type} 的值域与上游声明不一致。");
    var fields = Fields(type);
    var isText = IsString(type);
    var resultType = isText
        ? string.Join(" | ", fields.Select(Wire).Distinct(StringComparer.Ordinal)
            .Select(token => JsonSerializer.Serialize(token, literalOptions)))
        : "number";
    foreach (var field in fields)
    {
        var method = "Enum" + expectations.Count;
        var owner = TypeName(type);
        source.AppendLine($"public static {owner} {method}() => {owner}.@{field.Name};");
        expectations.Add(method, isText ? Wire(field) : field.GetRawConstantValue()!);
        signatures.Add(method, resultType);
    }
}

// 含接口分支的 union 不能实现 IUnion，直接读取生成器及同步脚本各自的声明文件。
var inputs = Directory.GetFiles(Path.Combine(root, "generate"), "Unions.cs", SearchOption.AllDirectories)
    .Order(StringComparer.Ordinal).Append("src/SharpJs.Web/internal/UnionTypes.cs");
var unions = inputs.SelectMany(path =>
{
    var unit = SyntaxFactory.ParseCompilationUnit(File.ReadAllText(path), options: new CSharpParseOptions(LanguageVersion.Preview));
    var scope = unit.Members.OfType<FileScopedNamespaceDeclarationSyntax>().Single();
    return scope.Members.OfType<StructDeclarationSyntax>().Select(d => web.GetType($"{scope.Name}.{d.Identifier.Text}", true)!);
}).ToArray();
var conversions = new StringBuilder();
int conversionCount = 0;
foreach (var union in unions)
{
    foreach (var op in union.GetMethods().Where(m => m.Name == "op_Implicit" && m.ReturnType == union))
    {
        var branch = op.GetParameters().Single().ParameterType;
        var name = $"Union{conversionCount++}";
        source.AppendLine($"public static {TypeName(union)} {name}({TypeName(branch)} value) => value;");
        if (branch == typeof(decimal))
        {
            // JS 不能直接构造托管 decimal。经 CIL 创建值后交给被测转换。
            source.AppendLine($"public static {TypeName(union)} {name}Decimal() => {name}(1.25m);");
            conversions.AppendLine($"assert.equal(module.{name}Decimal(), 1.25, '{name}');");
            continue;
        }
        // 文本枚举数组会在边界转换值域，只比较内容。其他引用类型须直接传递原对象。
        if (branch.IsArray && branch.GetElementType() is { IsEnum: true } element && IsString(element))
        {
            var token = JsonSerializer.Serialize(Wire(Fields(element).First()));
            conversions.AppendLine($"assert.deepStrictEqual(module.{name}([{token}]), [{token}], '{name}');");
            continue;
        }
        // 从真实 CLR 基元取得布局。用外部创建的视图验证零拷贝，普通 Array 不能冒充 TypedArray。
        if (branch.IsSZArray && branch.GetElementType() is { IsPrimitive: true } primitive &&
            PrimitiveStorage.FromCode(Enum.Parse<System.Reflection.Metadata.PrimitiveTypeCode>(primitive.Name)).TypedArray is { } view)
        {
            conversions.AppendLine($$"""
                {
                    const v = {{view}}.of(7);
                    assert.strictEqual(module.{{name}}(v), v, '{{name}}: {{view}}');
                    assert.throws(() => module.{{name}}([7]), { name: "System.InvalidCastException" });
                }
                """);
            continue;
        }
        string value = branch.IsEnum ? JsonSerializer.Serialize(Wire(Fields(branch).First()))
            : branch == typeof(string) ? "'text'" : branch == typeof(bool) ? "true"
            : branch == typeof(SharpJs.Web.BigInt) ? "7n"
            : branch.IsPrimitive || branch == typeof(Number) ? "7"
            : branch.IsArray ? "[]" : "Object.freeze({})";
        conversions.AppendLine($"{{ const v = {value}; assert.strictEqual(module.{name}(v), v, '{name}: {branch.Name}'); }}");
    }
}
source.AppendLine("}");
var temp = Directory.CreateTempSubdirectory("sharpjs-web-");
try
{
    var path = Path.Combine(temp.FullName, "Check.dll");
    var references = SharpJs.Tests.ApplicationReferences.Default;
    var compilation = CSharpCompilation.Create("Check", [CSharpSyntaxTree.ParseText(source.ToString(),
        new CSharpParseOptions(LanguageVersion.Preview))], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release));
    var emit = compilation.Emit(path);
    if (!emit.Success) throw new InvalidDataException(string.Join("\n", emit.Diagnostics.Take(10)));
    using var set = AssemblySet.Open(path, [AppContext.BaseDirectory, SharpJs.Tests.TestRuntime.Directory]);
    var result = SharpJsCompiler.Compile(set);
    if (!result.Success) throw new InvalidDataException(string.Join("\n", result.Diagnostics.Take(10)));
    var output = temp.CreateSubdirectory("output").FullName;
    result.WriteTo(output);
    var emitted = File.ReadAllLines(Path.Combine(output, "check.d.mts")).ToHashSet(StringComparer.Ordinal);
    foreach (var (method, resultType) in signatures)
        if (!emitted.Contains($"export function {method}(): {resultType};"))
            throw new InvalidDataException($"类型声明与 {method} 的枚举值域 {resultType} 不一致。");
    var check = Path.Combine(output, "verify.mjs");
    File.WriteAllText(check, $$"""
        import assert from "node:assert/strict";
        import * as module from "./check.mjs";
        for (const [name, value] of Object.entries({{JsonSerializer.Serialize(expectations)}}))
            assert.equal(module[name](), value, name);
        {{conversions}}
        """);
    using var node = Process.Start(new ProcessStartInfo("node") { ArgumentList = { check } })!;
    await node.WaitForExitAsync();
    if (node.ExitCode != 0) return 1;
    Console.WriteLine($"执行 {expectations.Count} 个枚举导出、{unions.Length} 个联合类型的 {conversionCount} 个隐式转换。");
}
finally { temp.Delete(true); }
return 0;

static bool IsString(Type type) => type.IsDefined(typeof(SharpJs.Web.StringAttribute));
static string Wire(MemberInfo member) => member.GetCustomAttribute<WireAttribute>()?.Name ?? member.Name;
static FieldInfo[] Fields(Type type) => type.GetFields(BindingFlags.Public | BindingFlags.Static);
static string TypeName(Type type)
{
    if (type.IsArray) return TypeName(type.GetElementType()!) + "[]";
    var name = type.FullName!.Replace('+', '.');
    return !type.IsGenericType ? "global::" + name :
        "global::" + name[..name.IndexOf((char)96)] + "<" + string.Join(", ", type.GetGenericArguments().Select(TypeName)) + ">";
}
