using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using System.Reflection.PortableExecutable;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class RuntimeBoundaryTests
{
    [Theory]
    [InlineData(true, "InlineArray5`1", true)]
    [InlineData(false, "InlineArray5`1", false)]
    [InlineData(true, "InlineArrayLookalike`1", false)]
    public void UnresolvedInlineArrayRequiresFrameworkIdentityAndMetadataName(bool framework, string name, bool recognized)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Buffers", b =>
        {
            var scope = framework ? b.CoreLib : b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("Vendor"),
                new Version(1, 0, 0, 0), default, default, 0, default);
            var definition = b.AddTypeRef(scope, "System.Runtime.CompilerServices", name);
            var buffer = b.AddTypeSpec(p => p.GenericInstantiation(definition, 1, true).AddArgument().Int32());
            b.AddStaticClass("", "Api", [new("Reset", b.VoidMethodSig(false, 0, p =>
                p.GenericInstantiation(definition, 1, true).AddArgument().Int32()), Body: enc =>
            {
                enc.LoadArgumentAddress(0);
                enc.OpCode(ILOpCode.Initobj);
                enc.Token(buffer);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js");
        });
        var diagnostics = new List<Diagnostic>();
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        if (!recognized)
        {
            Assert.Null(method);
            Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UnmappedApi);
            return;
        }
        Assert.Empty(diagnostics);
        Assert.NotNull(method);
        Assert.Contains(Assert.Single(method.Blocks).Ops, op => op is IrRuntimeCall { Operation: RuntimeOp.InlineArrayCreate });
    }

    [Theory]
    [InlineData(true, "Action`1", true)]
    [InlineData(false, "Action`1", false)]
    [InlineData(true, "Action`18", false)]
    public void UnresolvedDelegateUsesTheDeclaredAssemblyAndArity(bool framework, string name, bool recognized)
    {
        TypeReferenceHandle handle = default;
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Delegates", b =>
        {
            var scope = framework ? b.CoreLib : b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString("Vendor"),
                new Version(1, 0, 0, 0), default, default, 0, default);
            handle = b.AddTypeRef(scope, "System", name);
        });
        var formatter = new TypeNameFormatter(set);
        var type = formatter.GetTypeFromReference(set.Main.Metadata, handle, 0);
        Assert.Equal(recognized, TypePlan.IsDelegateType(set, set.Main, type, formatter));
    }

    [Theory]
    [InlineData("System.Decimal", "i", null, "int32")]
    [InlineData("System.Decimal", "l", null, "int64")]
    [InlineData("System.Decimal", "u", null, "uint32")]
    [InlineData("System.Decimal", "q", null, "uint64")]
    [InlineData("System.Decimal", "iiibB", null, "int32, int32, int32, bool, uint8")]
    [InlineData("System.Decimal", "iiibi", null)]
    [InlineData("System.Threading.Tasks.ValueTask", "", RuntimeOp.TaskCompleted)]
    [InlineData("System.Threading.Tasks.ValueTask", "t", RuntimeOp.ValueTaskWrap)]
    [InlineData("System.Threading.Tasks.ValueTask", "i", null)]
    [InlineData("System.InvalidCastException", "si", null)]
    [InlineData("System.ArgumentException", "ss", RuntimeOp.NewException)]
    // Index 与 Range 是普通 BCL：构造器解析为自托管绑定，不再经过运行时操作。
    [InlineData("System.Index", "ib", null, "int32, bool")]
    [InlineData("System.Range", "xx", null, "System.Index, System.Index")]
    [InlineData("System.ReadOnlySpan", "", RuntimeOp.SpanEmpty)]
    [InlineData("System.Span", "a", RuntimeOp.SpanFromArray)]
    [InlineData("System.ReadOnlySpan", "aii", RuntimeOp.SpanFromSlice)]
    [InlineData("System.Decimal", "d", null)]
    [InlineData("System.Decimal", "ii", null)]
    [InlineData("System.Span", "i", null)]
    [InlineData("System.Span", "iai", null)]
    [InlineData("System.Span", "adi", null)]
    [InlineData("System.Span", "aid", null)]
    [InlineData("System.Index", "ii", null)]
    [InlineData("Other.External", "", null)]
    public void ConstructorWithNoFrameworkResolution_UsesOnlySupportedSignatures(string type, string shape, RuntimeOp? helper, string? parametersText = null)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NoFramework", b =>
        {
            var dot = type.LastIndexOf('.');
            EntityHandle owner = b.AddTypeRef(b.CoreLib, type[..dot], type[(dot + 1)..]);
            if (type.EndsWith("Span", StringComparison.Ordinal))
            {
                var generic = b.AddTypeRef(b.CoreLib, "System", type[(dot + 1)..] + "`1");
                owner = b.AddTypeSpec(p => p.GenericInstantiation(generic, 1, true).AddArgument().Int32());
            }
            var task = b.AddTypeRef(b.CoreLib, "System.Threading.Tasks", "Task");
            var index = b.AddTypeRef(b.CoreLib, "System", "Index");
            Action<SignatureTypeEncoder> Parameter(char c) => c switch
            {
                'a' => p => p.SZArray().Int32(), 'b' => p => p.Boolean(), 'B' => p => p.Byte(),
                'i' => p => p.Int32(), 'l' => p => p.Int64(), 'u' => p => p.UInt32(), 'q' => p => p.UInt64(),
                'd' => p => p.Double(), 't' => p => p.Type(task, false), 'x' => p => p.Type(index, true),
                's' => p => p.String(),
                _ => throw new ArgumentOutOfRangeException(nameof(c))
            };
            var parameters = shape.Select(Parameter).ToArray();
            var ctor = b.AddMemberRef(owner, ".ctor", b.VoidMethodSig(true, 0, parameters));
            b.AddStaticClass("", "Api", [new("Create", b.VoidMethodSig(false, 0, parameters), Body: enc =>
            {
                for (var i = 0; i < shape.Length; i++) enc.LoadArgument(i);
                enc.OpCode(ILOpCode.Newobj);
                enc.Token(ctor);
                enc.OpCode(ILOpCode.Pop);
                enc.OpCode(ILOpCode.Ret);
            }, MaxStack: 5)], modulePath: "api.js");
        });
        var diagnostics = new List<Diagnostic>();
        var formatter = new TypeNameFormatter(set);
        var bindings = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics);
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), formatter, bindings, diagnostics);
        if (parametersText is not null)
        {
            Assert.Empty(diagnostics);
            Assert.NotNull(method);
            var bound = Assert.Single(Assert.Single(method.Blocks).Ops.OfType<IrCall>());
            Assert.Equal($"instance void {type}::.ctor({parametersText})", Assert.IsType<IrBoundCallTarget>(bound.Target).Binding.FullSignature);
            Assert.Equal(Enumerable.Range(0, shape.Length), bound.ArgSlots);
            return;
        }
        if (helper is null)
        {
            Assert.Null(method);
            Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains(type, StringComparison.Ordinal));
            return;
        }
        Assert.Empty(diagnostics);
        Assert.NotNull(method);
        if (helper == RuntimeOp.NewException)
        {
            var exception = Assert.Single(Assert.Single(method.Blocks).Ops.OfType<IrNewException>());
            Assert.Equal(type, exception.Types[0]);
            Assert.Equal(0, exception.MessageSlot);
            Assert.Equal(1, exception.ParameterSlot);
            return;
        }
        var call = Assert.Single(Assert.Single(method.Blocks).Ops.OfType<IrRuntimeCall>());
        Assert.Equal(helper, call.Operation);
        Assert.Equal(Enumerable.Range(0, shape.Length), call.ArgSlots);
    }

    [Fact]
    public void AssemblyBindingTypes_DiscardIncompleteOrEmptyRows()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Registration", b =>
        {
            var attr = b.AddTypeRef(b.CoreLib, "SharpJs.Bindings", "JazorAttribute");
            var owner = MetadataTokens.EntityHandle(0x20000001);
            void Register(BlobHandle signature, Action<BlobBuilder> write)
            {
                var ctor = b.AddMemberRef(attr, ".ctor", signature);
                var blob = new BlobBuilder();
                blob.WriteUInt16(1);
                write(blob);
                b.Metadata.AddCustomAttribute(owner, ctor, b.Metadata.GetOrAddBlob(blob));
            }
            var opAndText = b.VoidMethodSig(true, 0, p => p.Int32(), p => p.String());
            Register(opAndText, blob => { blob.WriteInt32(1); blob.WriteSerializedString("Demo.Money"); });
            Register(opAndText, blob => { blob.WriteInt32(1); blob.WriteSerializedString(""); });
            Register(opAndText, blob => { blob.WriteInt32(1); blob.WriteSerializedString(null); });
            Register(opAndText, blob => { blob.WriteInt32(1); });
            Register(opAndText, blob => { blob.WriteInt32(0); blob.WriteSerializedString("Demo.Refused"); });
            Register(b.VoidMethodSig(true, 0), _ => { });
            Register(b.VoidMethodSig(true, 0, p => p.Int32()), blob => blob.WriteInt32(1));
        });
        var (_, types) = BindingScanner.ScanAssembly(set.Main, new TypeNameFormatter(set));
        Assert.Equal(["Demo.Money"], types);
    }

    [Fact]
    public void Manifest_NestedAwaitersRetainTheirEnclosingGenericArity()
    {
        using var set = AssemblySet.Open(typeof(Task).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var formatter = new TypeNameFormatter(set);
        var table = BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics);
        var files = BindingManifestGenerator.Generate(set,
            ["System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter",
             "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter"],
            formatter, table, diagnostics);

        Assert.Empty(diagnostics);
        var plain = Assert.Single(files, f => f.RelativePath == "module/ConfiguredTaskAwaitable_ConfiguredTaskAwaiterModule.cs");
        var generic = Assert.Single(files, f => f.RelativePath == "module/ConfiguredTaskAwaitableT1_ConfiguredTaskAwaiterModule.cs");
        Assert.Contains("instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::GetResult()", plain.Content);
        Assert.Contains("instance TResult System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::GetResult()", generic.Content);
        Assert.Contains("// [Compile]", plain.Content);
        Assert.Contains("// [Compile]", generic.Content);
    }

    [Fact]
    public void ExplicitRefusalWinsOverTheRuntimeCatalogWithoutEnablingCoreBindings()
    {
        const string signature = "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)";
        var refusal = new BindingEntry(signature, "", "", "disabled", Status: BindingStatus.Refused, Kind: BindingKind.Discard);
        using var set = AssemblySet.Open(typeof(Task).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadAndScan(set, new BindingTable([refusal]), new TypeNameFormatter(set),
            diagnostics, includeCoreBindings: false);
        Assert.Empty(diagnostics);
        Assert.True(table.TryGet(signature, out var match));
        Assert.Same(refusal, match);
        Assert.True(table.TryGet("System.Threading.Tasks.Task System.Threading.Tasks.Task::get_CompletedTask()", out var completed));
        Assert.Equal(BindingKind.Compile, completed.Kind);
        Assert.False(table.TryGet("string System.String::Concat(string, string)", out _));
    }

    [Fact]
    public void Manifest_ReportsMissingAndAmbiguousTypesWithoutOverwritingTheFirstScaffold()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Manifest", b =>
        {
            var sig = b.MethodSig(false, 0, r => r.Type().Object(), p => p.SZArray().String(),
                p => p.SByte(), p => p.UInt16(), p => p.Single(), p => p.IntPtr(), p => p.UIntPtr());
            b.AddStaticClass("A", "Api", [new("Read", sig, Body: enc =>
            {
                enc.OpCode(ILOpCode.Ldnull);
                enc.OpCode(ILOpCode.Ret);
            })], addModuleAttr: false);
            b.AddStaticClass("B", "Api", [], addModuleAttr: false);
        });
        var diagnostics = new List<Diagnostic>();
        var files = BindingManifestGenerator.Generate(set, ["B.Api", "C.Missing", "A.Api"], new TypeNameFormatter(set),
            BindingTable.Default, diagnostics);
        Assert.Equal(3, files.Length);
        Assert.Contains(files, file => file.RelativePath == "JazorContract.cs");
        var source = Assert.Single(files, f => f.RelativePath == "module/ApiModule.cs").Content;
        Assert.Contains("A.Api::Read", source);
        Assert.Contains("extern object ", source);
        Assert.Contains("string[] arg0, sbyte arg1, ushort arg2, float arg3, nint arg4, nuint arg5", source);
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("C.Missing", StringComparison.Ordinal));
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.DuplicateModulePath && d.Message.Contains("B.Api", StringComparison.Ordinal));
    }

    [Fact]
    public void OpCodeInventory_CoversBothWidthsAndDecodesLongArgumentIndexes()
    {
        var codes = Enumerable.Range(0, 256).SelectMany(i => new[] { OpCodeTable.One((byte)i), OpCodeTable.Two((byte)i) })
            .OfType<IlOpCode>().ToArray();
        Assert.Equal(codes.Length, OpCodeTable.Count);
        Assert.Equal(codes.Length, codes.DistinctBy(c => c.Value).Count());
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("WideArgs", b => b.AddStaticClass("", "Api",
            [new("Read", b.VoidMethodSig(false, 0, Enumerable.Repeat<Action<SignatureTypeEncoder>>(p => p.Int32(), 258).ToArray()),
                Body: enc => { enc.LoadArgument(257); enc.OpCode(ILOpCode.Pop); enc.OpCode(ILOpCode.Ret); })], modulePath: "api.js"));
        var definition = set.Main.Metadata.GetMethodDefinition(MetadataTokens.MethodDefinitionHandle(1));
        var body = IlReader.Read(set.Main.PE.GetMethodBody(definition.RelativeVirtualAddress));
        var load = body.Instructions[0];
        Assert.Equal("ldarg", load.OpCode.Mnemonic);
        Assert.Equal(257, load.Operand.Integer);
        Assert.Equal(4, load.Size);
    }

    [Fact]
    public void LiteralRoundTrip_ProtectsControlCharactersAndUnpairedSurrogates()
    {
        const string value = "a\t\n\r\\\"\0\u2028\u2029\ud800";
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Literals", b => b.AddStaticClass("", "Api",
            [new("Read", b.MethodSig(false, 0, r => r.Type().String()), Body: enc =>
            {
                enc.LoadString(b.Metadata.GetOrAddUserString(value));
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js"));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var text = Assert.Single(result.Files, f => f.RelativePath == "api.js").Content;
        var parsed = new Parser().ParseModule(text);
        var literal = Assert.Single(Strings(parsed));
        Assert.Equal(value, literal.Value);

        static IEnumerable<Acornima.Ast.StringLiteral> Strings(Acornima.Ast.Node node)
        {
            if (node is Acornima.Ast.StringLiteral s) yield return s;
            foreach (var child in node.ChildNodes)
            foreach (var item in Strings(child))
                yield return item;
        }
    }
}
