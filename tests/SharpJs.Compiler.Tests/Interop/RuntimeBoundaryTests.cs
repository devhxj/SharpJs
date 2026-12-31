using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Acornima;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using Xunit;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Tests;

public sealed class RuntimeBoundaryTests
{
    [Theory]
    [InlineData("get_Value", false, true, "")]
    [InlineData("get_Value", true, true, "i")]
    [InlineData("get_HasValue", true, true, "")]
    [InlineData("GetValueOrDefault", true, false, "")]
    [InlineData("GetValueOrDefault", true, true, "ii")]
    [InlineData("GetValueOrDefault", true, true, "s")]
    [InlineData("Other", true, true, "")]
    [InlineData(".ctor", true, true, "i")]
    public void NullableIntrinsicRequiresTheCompleteInstanceSignature(string name, bool instance, bool intResult, string arguments)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("NullableMismatch", b =>
        {
            var definition = b.AddTypeRef(b.CoreLib, "System", "Nullable`1");
            var closed = b.AddTypeSpec(t => t.GenericInstantiation(definition, 1, true).AddArgument().Int32());
            var parameters = arguments.Select<char, Action<SignatureTypeEncoder>>(code =>
                code == 's' ? p => p.String() : p => p.Int32()).ToArray();
            var signature = b.MethodSig(instance, 0, result =>
            {
                if (intResult) result.Type().Int32();
                else result.Type().String();
            }, parameters);
            var target = b.AddMemberRef(closed, name, signature);
            b.AddStaticClass("", "Api", [new("Read", b.VoidMethodSig(false, 0), Body: il =>
            {
                if (instance && name != ".ctor") il.OpCode(ILOpCode.Ldnull);
                foreach (var arg in arguments)
                    if (arg == 's') il.OpCode(ILOpCode.Ldnull);
                    else il.LoadConstantI4(1);
                il.OpCode(name == ".ctor" ? ILOpCode.Newobj : ILOpCode.Call);
                il.Token(target);
                il.OpCode(ILOpCode.Pop);
                il.OpCode(ILOpCode.Ret);
            }, MaxStack: 3)], modulePath: "api.js");
        });
        var diagnostics = new List<Diagnostic>();
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        Assert.Null(method);
        var error = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.UnmappedApi, error.Id);
        Assert.Contains(name, error.Message);
        Assert.Contains("Nullable", error.Message);
        Assert.Contains("Read", error.Message);
        Assert.Contains("IL_", error.Message);
    }

    [Theory]
    [InlineData(ILOpCode.Ldftn, ".ctor", true)]
    [InlineData(ILOpCode.Ldftn, ".cctor", false)]
    [InlineData(ILOpCode.Ldvirtftn, "Read", false)]
    public void InvalidFunctionPointersAreRejectedAtTheLoadSite(ILOpCode opcode, string name, bool instance)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Pointer", b =>
        {
            var target = b.AddMemberRef(b.ObjectRef, name, b.VoidMethodSig(instance, 0));
            b.AddStaticClass("", "Api", [new("Take", b.VoidMethodSig(false, 0), Body: il =>
            {
                if (opcode == ILOpCode.Ldvirtftn) il.OpCode(ILOpCode.Ldnull);
                il.OpCode(opcode);
                il.Token(target);
                il.OpCode(ILOpCode.Pop);
                il.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js");
        });
        var diagnostics = new List<Diagnostic>();
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1),
            new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        Assert.Null(method);
        var error = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticIds.InvalidIL, error.Id);
        Assert.Contains("Take", error.Message);
        Assert.Contains(name, error.Message);
        Assert.Contains(opcode == ILOpCode.Ldvirtftn ? "IL_0001" : "IL_0000", error.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BuilderUsesMethodImplAndRejectsAnUnrelatedMoveNext(bool implements)
    {
        // C# 会给显式实现加接口名前缀。合法的 MethodImpl 可以指向任意名称，且同名公开方法仍然独立。
        using var fixture = new MetadataFixture();
        TypeDefinitionHandle machine = default;
        MethodDefinitionHandle advance = default;
        var path = fixture.WriteAssembly("Machines", b =>
        {
            const string ns = "System.Runtime.CompilerServices";
            var builder = b.AddTypeRef(b.CoreLib, ns, "AsyncTaskMethodBuilder");
            var contract = b.AddTypeRef(b.CoreLib, ns, "IAsyncStateMachine");
            var signature = b.VoidMethodSig(true, 0);
            const MethodAttributes slot = MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.NewSlot;
            machine = b.AddClass(System.Reflection.TypeAttributes.Sealed, "", "Machine", [
                new("MoveNext", signature, MethodAttributes.Public, AssemblyBuilder.RetBody),
                new("SetStateMachine", b.VoidMethodSig(true, 0, p => p.Type(contract, false)),
                    MethodAttributes.Public | slot, AssemblyBuilder.RetBody),
                new("Advance", signature, MethodAttributes.Private | slot, AssemblyBuilder.RetBody)
            ], addModuleAttr: false);
            advance = b.LastMethodHandle();
            if (implements)
            {
                b.Metadata.AddInterfaceImplementation(machine, contract);
                b.Metadata.AddMethodImplementation(machine, advance, b.AddMemberRef(contract, "MoveNext", signature));
            }

            var blob = new BlobBuilder();
            new BlobEncoder(blob).MethodSignature(SignatureCallingConvention.Default, 1, true)
                .Parameters(1, r => r.Void(), p => p.AddParameter().Type(isByRef: true).GenericMethodTypeParameter(0));
            var start = b.AddMemberRef(builder, "Start", b.Metadata.GetOrAddBlob(blob));
            var invoke = b.AddMethodSpec(start, p => p.Type(machine, false));
            b.AddStaticClass("", "Api", [new("Run", b.VoidMethodSig(false, 0,
                p => p.Type(builder, true), p => p.Type(machine, false)), Body: enc =>
            {
                enc.LoadArgumentAddress(0);
                enc.LoadArgumentAddress(1);
                enc.Call(invoke);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js");
        });

        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);
        if (!implements)
        {
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("IAsyncStateMachine.MoveNext"));
            return;
        }
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var reached = Assert.Single(result.Reachability.Methods, m => m.Assembly == set.Main &&
            set.Main.Metadata.GetMethodDefinition(m.Handle).GetDeclaringType() == machine);
        Assert.Equal(advance, reached.Handle);
        Assert.Contains(".Advance()", Assert.Single(result.Files, f => f.RelativePath == "api.js").Content);
    }

    [Theory]
    [InlineData(true, "InlineArray5`1", true)]
    [InlineData(false, "InlineArray5`1", false)]
    [InlineData(true, "InlineArrayLookalike`1", false)]
    public void InlineArrayRequiresAResolvedDefinition(bool framework, string name, bool recognized)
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
    public void DelegateRequiresAResolvedDefinition(bool framework, string name, bool recognized)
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
    [InlineData("System.Span", "a", null, "T[]", true)]
    [InlineData("System.Span", "aii", null, "T[], int32, int32", true)]
    [InlineData("System.ReadOnlySpan", "a", null, "T[]")]
    [InlineData("System.ReadOnlySpan", "aii", null, "T[], int32, int32")]
    [InlineData("System.Decimal", "d", null)]
    [InlineData("System.Decimal", "ii", null)]
    [InlineData("System.Span", "i", null)]
    [InlineData("System.Span", "iai", null)]
    [InlineData("System.Span", "adi", null)]
    [InlineData("System.Span", "aid", null)]
    [InlineData("System.Index", "ii", null)]
    [InlineData("Other.External", "", null)]
    public void ConstructorUsesOnlySupportedSignatures(string type, string shape, object? expectedOperation,
        string? parametersText = null, bool writableArray = false)
    {
        var helper = (RuntimeOp?)expectedOperation;
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Constructors", b =>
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
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), formatter, bindings, diagnostics);
        if (parametersText is not null)
        {
            Assert.Empty(diagnostics);
            Assert.NotNull(method);
            var bound = Assert.Single(Assert.Single(method.Blocks).Ops.OfType<IrCall>());
            var declaring = type.EndsWith("Span", StringComparison.Ordinal) ? type + "<T>" : type;
            var imported = Assert.IsType<IrBoundCallTarget>(bound.Target).Binding;
            Assert.Equal($"instance void {declaring}::.ctor({parametersText})", imported.FullSignature);
            Assert.NotNull(imported.SelfHosted);
            var original = Enumerable.Range(0, shape.Length);
            if (writableArray)
            {
                Assert.Equal(new ImportArguments(ImportPayload.ArrayElement), imported.ExtraArguments);
                var element = Assert.Single(method.Blocks.Single().Ops.OfType<IrLoadConst>());
                Assert.Null(element.Value);
                Assert.Equal(original.Append(element.Slot), bound.ArgSlots);
            }
            else
            {
                Assert.Equal(default(ImportArguments), imported.ExtraArguments);
                Assert.Equal(original, bound.ArgSlots);
            }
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
        var ops = Assert.Single(method.Blocks).Ops;
        if (shape.Length == 0)
        {
            var factory = Assert.Single(ops.OfType<IrRuntimeCall>());
            Assert.Equal(helper, factory.Operation);
            Assert.Empty(factory.ArgSlots);
            return;
        }
        var call = Assert.Single(ops.OfType<IrCall>());
        var binding = Assert.IsType<IrBoundCallTarget>(call.Target).Binding;
        Assert.Equal(BindingKind.Import, binding.Kind);
        Assert.Equal(helper, binding.RuntimeOperation);
        Assert.Equal(WhiteList.Bcl.Operations[helper.Value].Method, binding.SelfHosted?.Definition);
        Assert.Equal(Enumerable.Range(0, shape.Length), call.ArgSlots);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InternalDeclarationsRejectIncompleteMetadata(bool member)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("Registration", b =>
        {
            // 手写损坏的元数据，模拟缺少固定参数的构造签名。正常生产者只通过 ProducerFixture.Emit 生成。
            var reference = b.Metadata.AddAssemblyReference(b.Metadata.GetOrAddString(typeof(SharpJs.BCL.Contracts.Op).Assembly.GetName().Name!),
                typeof(SharpJs.BCL.Contracts.Op).Assembly.GetName().Version!, default, default, 0, default);
            var attr = b.AddTypeRef(reference, "SharpJs.BCL.Contracts", "JazorAttribute");
            var op = b.AddTypeRef(reference, "SharpJs.BCL.Contracts", "Op");
            var ctor = b.AddMemberRef(attr, ".ctor", b.VoidMethodSig(true, 0, p => p.Type(op, true), p => p.String()));
            b.AddStaticClass("", "Module", [new("Run", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], addModuleAttr: false);
            var blob = new BlobBuilder();
            blob.WriteUInt16(1);
            blob.WriteInt32((int)SharpJs.BCL.Contracts.Op.Allowed);
            blob.WriteSerializedString(member ? "void Demo::Run()" : "Demo");
            blob.WriteUInt16(0);
            var owner = member ? MetadataTokens.MethodDefinitionHandle(1) : MetadataTokens.EntityHandle(0x20000001);
            b.Metadata.AddCustomAttribute(owner, ctor, b.Metadata.GetOrAddBlob(blob));
        });
        var error = Assert.Throws<InvalidDataException>(() => ProducerFixture.Read(set, set.Main));
        Assert.Contains("Invalid Jazor constructor in Registration", error.Message);
    }

    [Fact]
    public void GeneratorRejectsACompleteCopyOfTheInternalContract()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Imitation.dll");
            Infrastructure.TranslationTest.EmitAssembly(path, SharpJs.Tests.LookalikeMetadata.Definitions + """
                internal static class Rules
                {
                    [Jazor(Op.Inline, "int32 System.Math::Abs(int32)", "0")]
                    public static extern int Test(int value);
                }
                """);
            using var set = AssemblySet.Open(path);
            var error = Assert.Throws<InvalidDataException>(() => ProducerFixture.Read(set, set.Main));
            Assert.Contains("Invalid Jazor constructor in Imitation", error.Message);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void Manifest_NestedAwaitersRetainTheirEnclosingGenericArity()
    {
        using var set = AssemblySet.Open(typeof(Task).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var formatter = new TypeNameFormatter(set);
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        var files = BindingManifestGenerator.Generate(set,
            ["System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter",
             "System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter"],
            formatter, table, diagnostics);

        Assert.Empty(diagnostics);
        var plain = Assert.Single(files, f => f.RelativePath == "module/ConfiguredTaskAwaitable_ConfiguredTaskAwaiterModule.cs");
        var generic = Assert.Single(files, f => f.RelativePath == "module/ConfiguredTaskAwaitableT1_ConfiguredTaskAwaiterModule.cs");
        Assert.Contains("instance void System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter::GetResult()", plain.Content);
        Assert.Contains("instance TResult System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<TResult>::GetResult()", generic.Content);
        Assert.Contains("// [Import]", plain.Content);
        Assert.Contains("// [Import]", generic.Content);
    }

    [Fact]
    public void InvalidClosedAdaptersIdentifyTheCallerAndInstruction()
    {
        // 保留真实导入实现和输入 IL，只替换待校验的声明，确保失败来自闭合调用点。
        using var fixture = new MetadataFixture();
        MethodDefinitionHandle method = default;
        using var set = fixture.OpenSingle("AdapterCalls", b =>
        {
            var task = b.AddTypeRef(b.CoreLib, "System.Threading.Tasks", "Task");
            var delay = b.AddMemberRef(task, "Delay",
                b.MethodSig(false, 0, r => r.Type().Type(task, false), p => p.Int32()));
            b.AddStaticClass("", "Api", [new("Schedule", b.VoidMethodSig(false, 0), Body: enc =>
            {
                enc.LoadConstantI4(1);
                enc.Call(delay);
                enc.OpCode(ILOpCode.Pop);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "api.js");
            method = b.LastMethodHandle();
        });
        const string signature = "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)";
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        Assert.True(bindings.TryGet(signature, out var original));
        Assert.NotNull(original.SelfHosted);
        Assert.NotNull(IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            method, formatter, bindings, diagnostics));
        Assert.Empty(diagnostics);

        void Reject(BindingEntry entry, string reason, string id = DiagnosticIds.InvalidContractArgument)
        {
            var errors = new List<Diagnostic>();
            Assert.Null(IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
                method, formatter, new BindingTable([entry]), errors));
            var error = Assert.Single(errors);
            Assert.Equal(id, error.Id);
            Assert.Contains("Schedule", error.Message);
            Assert.Contains("IL_0001", error.Message);
            Assert.Contains(signature, error.Message);
            Assert.Contains(reason, error.Message);
        }

        const string missing = DiagnosticIds.UnmappedApi;
        var compile = original with { Kind = BindingKind.Compile, SelfHosted = null };
        Reject(original with { SelfHosted = null }, "缺少自举实现", missing);
        Reject(compile with { RuntimeOperation = null }, "缺少编译操作", missing);
        Reject(compile with { RuntimeOperation = RuntimeOp.NewException }, "需要 newobj", missing);
        Reject(compile, "缺少调用点编译规则", missing);
        Reject(original with { ExtraArguments = new(ImportPayload.ArrayElement) }, "首个形参");
        Reject(original with { ExtraArguments = new(ImportPayload.ArrayFactory) }, "返回类型必须为一维向量");
        Reject(original with { ExtraArguments = new(ImportPayload.AsyncArrayFactory) }, "需要任务结果");
        Reject(original with { ExtraArguments = new(ImportPayload.Sequence) }, "序列的闭合元素类型");
        Reject(original with { ExtraArguments = new(ImportPayload.ResultType), ResultDefinition = typeof(List<>).FullName },
            "工厂与返回值匹配的闭合类型");
        Reject(original with { ExtraArguments = new(Comparer: ComparerUse.Slots), Comparison = new(0, -1) },
            "比较器的闭合接口");
    }

    [Fact]
    public void ExplicitRefusalWinsOverTheRuntimeCatalog()
    {
        const string signature = "System.Threading.Tasks.Task System.Threading.Tasks.Task::Delay(int32)";
        var refusal = new BindingEntry(signature, "", "disabled", Kind: BindingKind.Reject);
        using var set = AssemblySet.Open(typeof(Task).Assembly.Location);
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics).Merge([refusal]);
        Assert.Empty(diagnostics);
        Assert.True(table.TryGet(signature, out var match));
        Assert.Same(refusal, match);
        Assert.True(table.TryGet("System.Threading.Tasks.Task System.Threading.Tasks.Task::get_CompletedTask()", out var completed));
        Assert.Equal(BindingKind.Import, completed.Kind);
        Assert.Equal("CreateCompletedTask", completed.SelfHosted?.ExportName);
        Assert.True(table.TryGet("string System.String::Concat(string, string)", out _));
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
        Assert.Equal(2, files.Length);
        Assert.DoesNotContain(files, file => file.RelativePath == "JazorContract.cs");
        var source = Assert.Single(files, f => f.RelativePath == "module/ApiModule.cs").Content;
        Assert.Contains("A.Api::Read", source);
        Assert.Contains("extern object ", source);
        Assert.Contains("string[] arg0, sbyte arg1, ushort arg2, float arg3, nint arg4, nuint arg5", source);
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.UnmappedApi && d.Message.Contains("C.Missing", StringComparison.Ordinal));
        Assert.Contains(diagnostics, d => d.Id == DiagnosticIds.DuplicateModulePath && d.Message.Contains("B.Api", StringComparison.Ordinal));
    }

    [Fact]
    public void RawSites_PreserveBothOpcodeWidthsAndLongArgumentIndexes()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("WideArgs", b => b.AddStaticClass("", "Api",
            [new("Read", b.VoidMethodSig(false, 0, Enumerable.Repeat<Action<SignatureTypeEncoder>>(p => p.Int32(), 258).ToArray()),
                Body: enc => { enc.LoadArgument(257); enc.OpCode(ILOpCode.Pop); enc.OpCode(ILOpCode.Ret); })], modulePath: "api.js"));
        var body = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1));
        var load = body.Instructions[0];
        Assert.Equal("ldarg", load.Mnemonic);
        Assert.Equal(257, load.Integer);
        Assert.Equal(4, load.Size);
        Assert.Equal(ILOpCode.Pop, body.Instructions[1].OpCode);
        Assert.Equal(1, body.Instructions[1].Size);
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

    [Theory]
    [InlineData("Get", "static")]
    [InlineData("Get", "generic")]
    [InlineData("Get", "varargs")]
    [InlineData("Get", "explicit")]
    [InlineData("Get", "indices")]
    [InlineData("Get", "indexType")]
    [InlineData("Get", "return")]
    [InlineData("Address", "byValue")]
    [InlineData("Address", "referent")]
    [InlineData("Set", "value")]
    [InlineData("Set", "return")]
    [InlineData(".ctor", "call")]
    [InlineData(".ctor", "indices")]
    [InlineData("Get", "newobj")]
    public void RectangularArrayMembersRequireTheExactSignature(string member, string mismatch)
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BadArray", b =>
        {
            var array = b.AddTypeSpec(t => t.Array(e => e.Int32(), s => s.Shape(2, [], [])));
            var count = member == "Set" ? 3 : mismatch == "indices" ? 1 : 2;
            var blob = new BlobBuilder();
            var signature = new BlobEncoder(blob).MethodSignature(
                mismatch == "varargs" ? SignatureCallingConvention.VarArgs : SignatureCallingConvention.Default,
                mismatch == "generic" ? 1 : 0, mismatch != "static");
            signature.Parameters(count, ret =>
            {
                if (member is "Set" or ".ctor" && mismatch != "return") ret.Void();
                else if (mismatch == "referent") ret.Type(true).String();
                else if (mismatch == "return") ret.Type().String();
                else ret.Type().Int32();
            }, args =>
            {
                if (mismatch == "indexType") args.AddParameter().Type().Int64();
                else args.AddParameter().Type().Int32();
                if (count > 1) args.AddParameter().Type().Int32();
                if (count == 3)
                {
                    if (mismatch == "value") args.AddParameter().Type().String();
                    else args.AddParameter().Type().Int32();
                }
            });
            var bytes = blob.ToArray();
            if (mismatch == "explicit") bytes[0] |= (byte)SignatureAttributes.ExplicitThis;
            var target = b.AddMemberRef(array, member, b.Metadata.GetOrAddBlob(bytes));
            b.AddStaticClass("", "Api", [new("Access", b.VoidMethodSig(false, 0), Body: il =>
            {
                bool create = member == ".ctor" && mismatch != "call" || mismatch == "newobj";
                if (!create && mismatch != "static") il.OpCode(ILOpCode.Ldnull);
                for (int i = 0; i < count; i++) il.LoadConstantI4(i);
                il.OpCode(create ? ILOpCode.Newobj : ILOpCode.Call);
                il.Token(target);
                if (create || member is "Get" or "Address" || mismatch == "return") il.OpCode(ILOpCode.Pop);
                il.OpCode(ILOpCode.Ret);
            }, MaxStack: 4)], modulePath: "api.js");
        });
        var diagnostics = new List<Diagnostic>();
        var method = IrBuilder.Build(set, null, set.Main, new Dictionary<(int, int), Modules.ModuleRecord>(),
            MetadataTokens.MethodDefinitionHandle(1), new TypeNameFormatter(set), BindingTable.Default, diagnostics);
        Assert.Null(method);
        var error = Assert.Single(diagnostics);
        Assert.Contains("Access", error.Message);
        Assert.Contains("IL_", error.Message);
        if (mismatch == "call")
        {
            // ILReader rejects the array constructor invoked as an ordinary method before binding.
            Assert.Equal(DiagnosticIds.InvalidIL, error.Id);
            Assert.Contains("Stack underflow", error.Message);
        }
        else
        {
            Assert.Equal(DiagnosticIds.UnsupportedIL, error.Id);
            Assert.Contains("::" + member, error.Message);
        }
    }
}
