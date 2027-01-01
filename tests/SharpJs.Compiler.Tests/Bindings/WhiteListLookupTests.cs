using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;
using MethodAttributes = System.Reflection.MethodAttributes;
using TypeAttributes = System.Reflection.TypeAttributes;

namespace SharpJs.Compiler.Tests;

public sealed class WhiteListLookupTests
{
    [Fact]
    public void ConstrainedHashUsesTheActualOverrideAndHonorsBothRestrictions()
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var core = set.Main;
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        Assert.True(core.TryFindType("System.Object", out var root));
        var hash = Assert.Single(core.Metadata.GetTypeDefinition(root).GetMethods(), h =>
            core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, "GetHashCode"));
        var signature = core.Metadata.GetMethodDefinition(hash).DecodeSignature(formatter, Instantiation.Empty);
        var receiver = new TypeInfo("int32", TypeSource.Other);
        BindingEntry? Resolve(BindingTable bindings, bool constrained) => WhiteListLookup.Resolve(set, formatter, bindings,
            new(core.DefinitionType(root), "GetHashCode", signature, Instantiation.Empty), receiver, constrained).Entry;

        Assert.Equal(RuntimeOp.ObjectHash, Resolve(table, false)?.RuntimeOperation);
        var direct = Assert.IsType<BindingEntry>(Resolve(table, true));
        Assert.Equal(BindingKind.Inline, direct.Kind);
        Assert.Equal("instance int32 System.Int32::GetHashCode()", direct.FullSignature);
        var original = new BindingEntry("instance int32 System.Object::GetHashCode()", "", "blocked", Kind: BindingKind.Reject);
        var target = new BindingEntry(direct.FullSignature, "", "blocked", Kind: BindingKind.Reject);
        Assert.Same(target, Resolve(table.Merge([target]), true));
        Assert.Same(original, Resolve(table.Merge([original, target]), true));
    }

    [Fact]
    public void RawOperandsFollowTheCallingConventionOfTheDeclaredMethod()
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var core = set.Main;
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        Assert.True(core.TryFindType("System.Object", out var root));
        Assert.True(core.TryFindType("System.Char", out var character));
        var owner = core.DefinitionType(root);
        var receiver = core.DefinitionType(character);
        var getter = Assert.Single(core.Metadata.GetTypeDefinition(root).GetMethods(), h =>
            core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, "ToString"));
        var signature = core.Metadata.GetMethodDefinition(getter).DecodeSignature(formatter, Instantiation.Empty);
        WhiteListLookup.Result Resolve(BindingTable bindings, TypeInfo target) =>
            WhiteListLookup.Resolve(set, formatter, bindings, new(target, "ToString", signature, Instantiation.Empty), receiver);

        Assert.Null(Resolve(BindingTable.Default, owner).RawOperation);
        Assert.Equal(RuntimeOp.ObjectString, WhiteListLookup.Resolve(set, formatter, table,
            new(owner, "ToString", signature, Instantiation.Empty), null).RawOperation);
        Assert.Equal(BindingKind.Inline, Resolve(table, receiver).Entry?.Kind);
        Assert.Equal("String.fromCharCode(__arg1)", Resolve(table, receiver).Entry?.InlineTemplate);
        Assert.Equal(RuntimeOp.ObjectString, Resolve(table, owner).RawOperation);
        Assert.Same(Resolve(table, receiver).Entry, WhiteListLookup.Resolve(set, formatter, table,
            new(owner, "ToString", signature, Instantiation.Empty), receiver, constrained: true).Entry);
        var reject = new BindingEntry("instance string System.Char::ToString()", "", "blocked", Kind: BindingKind.Reject);
        Assert.Same(reject, Resolve(table.Merge([reject]), owner).Entry);
    }

    [Theory]
    [InlineData("System.SByte")]
    [InlineData("System.Byte")]
    [InlineData("System.Int16")]
    [InlineData("System.UInt16")]
    [InlineData("System.Int32")]
    [InlineData("System.UInt32")]
    [InlineData("System.Int64")]
    [InlineData("System.UInt64")]
    [InlineData("System.IntPtr")]
    [InlineData("System.UIntPtr")]
    public void IntegerTextInlinesOnlyTheParameterlessSignature(string name)
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var bindings = BindingScanner.LoadBuiltIns(set, []);
        Assert.True(set.Main.TryFindType(name, out var type));
        var members = new MemberContext(set.Main, type, Instantiation.Empty, formatter);
        var methods = set.Main.Metadata.GetTypeDefinition(type).GetMethods().Select(h => members.Method(h))
            .Where(m => m.Name == nameof(object.ToString) && m.Signature.Header.IsInstance).ToArray();
        var direct = Assert.Single(methods, m => m.Signature.ParameterTypes.IsEmpty);
        var binding = WhiteListLookup.Resolve(set, formatter, bindings, direct, null);
        Assert.Equal(BindingKind.Inline, binding.Entry?.Kind);
        Assert.Equal("language:bcl/IntegerText.cs", binding.Entry?.DifferentialCase);
        var formatted = Assert.Single(methods, m => m.Signature.ParameterTypes is [{ Display: "string" }]);
        Assert.NotSame(binding.Entry, WhiteListLookup.Resolve(set, formatter, bindings, formatted, null).Entry);
    }

    [Theory]
    [InlineData("Library", true)]
    [InlineData("Other", false)]
    public void RawStackUsesTheMemberScopeAndCannotBypassARefusal(string name, bool applies)
    {
        const string key = "void Gate::Start(object)";
        using var fixture = new MetadataFixture();
        var app = fixture.WriteAssembly(name, b => b.AddStaticClass("", "Gate",
            [new("Start", b.VoidMethodSig(false, 0, t => t.Object()), Body: AssemblyBuilder.RetBody),
             new("Start", b.VoidMethodSig(false, 1, t => t.Object()), Body: AssemblyBuilder.RetBody, GenericParams: ["T"])],
            addModuleAttr: false));
        var producer = Path.Combine(Path.GetDirectoryName(app)!, "Producer.dll");
        ProducerFixture.Emit(producer, """
            using SharpJs.BCL.Contracts;
            [SharpJs.Web.Chunk("gate.js")]
            static class Gates
            {
                [Jazor(Op.Compile, SharpJs.BCL.Contracts.RuntimeOp.MonitorAcquire, "void Gate::Start(object)",
                    TargetAssembly = "Library", RawStack = true, DifferentialCase = "gate")]
                public static void Enter(object key) { }
            }
            """);
        using var set = AssemblySet.Open(app);
        var table = new BindingTable(ProducerFixture.Read(set, set.LoadFile(producer)).Entries);
        var formatter = new TypeNameFormatter(set);
        Assert.True(set.Main.TryFindType("Gate", out var owner));
        var members = new MemberContext(set.Main, owner, Instantiation.Empty, formatter);
        var calls = set.Main.Metadata.GetTypeDefinition(owner).GetMethods().Select(h => members.Method(h)).ToArray();
        var start = Assert.Single(calls, c => c.Signature.GenericParameterCount == 0);
        var generic = Assert.Single(calls, c => c.Signature.GenericParameterCount == 1);
        Assert.Equal(key, start.FullSignature);
        Assert.Null(WhiteListLookup.Resolve(set, formatter, table, generic, null).Declaration);
        WhiteListLookup.Result Resolve(BindingTable entries) => WhiteListLookup.Resolve(set, formatter, entries, start, null);

        Assert.Null(Resolve(BindingTable.Default).Declaration);
        var lookup = Resolve(table);
        Assert.Null(lookup.Entry);
        Assert.Equal(applies ? RuntimeOp.MonitorAcquire : null, lookup.RawOperation);
        Assert.Equal(applies ? "gate" : null, lookup.Declaration?.DifferentialCase);
        var reject = new BindingEntry(key, "", "restricted", Kind: BindingKind.Reject) { TargetAssembly = name };
        var refused = Resolve(table.Merge([reject]));
        Assert.Null(refused.RawOperation);
        Assert.Same(reject, refused.Entry);
    }

    [Fact]
    public void BaseAndReceiverLookupRetainTheNearestDispatchSlot()
    {
        using var fixture = new MetadataFixture();
        var producer = Path.Combine(Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!, "Producer.dll");
        ProducerFixture.Emit(producer, """
            using SharpJs.BCL.Contracts;
            static class Messages
            {
                [Jazor(Op.Inline, "instance string System.Exception::get_Message()", "'adapter'")]
                public static extern string Message(object error);
                [Jazor(Op.Inline, "instance int32 System.Collections.ArrayList::get_Count()", "0")]
                public static extern int Count(object list);
            }
            """);
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var entries = ProducerFixture.Read(set, set.LoadFile(producer)).Entries;
        var table = new BindingTable(entries);
        var core = set.Main;
        Assert.True(core.TryFindType("System.Exception", out var type));
        var owner = core.DefinitionType(type);
        var handle = Assert.Single(core.Metadata.GetTypeDefinition(type).GetMethods(), h =>
            core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, "get_Message"));
        var signature = core.Metadata.GetMethodDefinition(handle).DecodeSignature(formatter, Instantiation.Empty);
        WhiteListLookup.Result Lookup(TypeInfo target, TypeInfo? receiver = null) =>
            WhiteListLookup.Resolve(set, formatter, table, new(target, "get_Message", signature, Instantiation.Empty), receiver);

        var expected = Assert.Single(entries, e => e.FullSignature.Contains("get_Message"));
        Assert.Same(expected, Lookup(owner).Entry);
        Assert.True(core.TryFindType("System.InvalidOperationException", out var derived));
        var inherited = Lookup(core.DefinitionType(derived));
        Assert.Same(expected, inherited.Entry);
        Assert.Equal(handle, inherited.InheritedDeclaration?.Handle);
        Assert.True(core.TryFindType("System.ArgumentException", out var overriding));
        var nearest = Lookup(core.DefinitionType(overriding));
        Assert.Same(expected, nearest.Entry);
        Assert.Equal(overriding, nearest.InheritedDeclaration?.Owner.Type);
        // 无原始绑定的接口调用可以用具体接收者重试。存在实现时不能截断原有分派。
        Assert.True(core.TryFindType("System.Collections.ICollection", out var contract));
        Assert.True(core.TryFindType("System.Collections.ArrayList", out var list));
        var getter = Assert.Single(core.Metadata.GetTypeDefinition(contract).GetMethods(), h =>
            core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, "get_Count"));
        var count = core.Metadata.GetMethodDefinition(getter).DecodeSignature(formatter, Instantiation.Empty);
        var retry = WhiteListLookup.Resolve(set, formatter, table,
            new(core.DefinitionType(contract), "get_Count", count, Instantiation.Empty, getter), core.DefinitionType(list));
        Assert.Same(Assert.Single(entries, e => e.FullSignature.Contains("get_Count")), retry.Entry);
    }

    [Theory]
    [InlineData("System.Private.CoreLib")]
    [InlineData("system.private.corelib")]
    [InlineData("Business")]
    public void ScopedResourceRequiresTheFrameworkIdentity(string assemblyName)
    {
        const string key = "string System.SR::get_Overflow_NegateTwosCompNum()";
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle(assemblyName, b => b.AddStaticClass("System", "SR", [], addModuleAttr: false));
        Assert.True(set.Main.TryFindType("System.SR", out var sr));
        var owner = set.Main.DefinitionType(sr);
        var diagnostics = new List<Diagnostic>();
        var bindings = BindingScanner.LoadBuiltIns(set, diagnostics);
        Assert.Empty(diagnostics);
        Assert.False(bindings.TryGet(set, owner, key, out _));
        Assert.False(WhiteListLookup.Scope(set, owner).IsFramework);

        // 显式限定的构造器、工厂和成员都不能只根据简单名接管同名业务类型。
        var entry = new BindingEntry("instance void System.SR::.ctor()", "", "")
        {
            TargetAssembly = "System.Private.CoreLib", DefaultValueFor = owner.Display
        };
        var table = new BindingTable([entry]);
        Assert.False(table.IsRuntimeInterceptedType(owner.Display, false, set.Main.Name));
        Assert.False(table.TryGetDefaultValue(set, owner, out _));
        using var core = AssemblySet.Open(typeof(object).Assembly.Location);
        Assert.True(core.Main.TryFindType("System.SR", out var real));
        var resolved = core.Main.DefinitionType(real);
        Assert.True(bindings.TryGet(core, resolved, key, out var row));
        Assert.Equal(BindingKind.Inline, row.Kind);
        Assert.Equal("\"Negating the minimum value of a twos complement number is invalid.\"", row.InlineTemplate);
        Assert.Null(row.SelfHosted);
        Assert.True(table.TryGetDefaultValue(core, resolved, out var factory));
        Assert.Same(entry, factory);
        Assert.True(table.IsRuntimeInterceptedType(resolved.Display, true, core.Main.Name));
    }

    // C# 通常把 MemberRef 写在基槽上。直接构造合法的派生声明引用，分别检查继承、重写与就近拒绝。
    [Theory]
    [InlineData("InvalidOperationException", null)]
    [InlineData("ArgumentOutOfRangeException", null)]
    [InlineData("ArgumentOutOfRangeException", "ArgumentException")]
    [InlineData("ArgumentOutOfRangeException", "ArgumentOutOfRangeException")]
    public void ReachabilityAndVerificationUseTheSameMessageDeclaration(string owner, string? refused)
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Messages", b =>
        {
            var derived = b.AddTypeRef(b.CoreLib, "System", owner);
            var message = b.AddMemberRef(derived, "get_Message", b.MethodSig(true, 0, r => r.Type().String()));
            b.AddStaticClass("", "Messages", [new("Read",
                b.MethodSig(false, 0, r => r.Type().String(), p => p.Type(derived, false)), Body: enc =>
                {
                    enc.LoadArgument(0);
                    enc.OpCode(ILOpCode.Callvirt);
                    enc.Token(message);
                    enc.OpCode(ILOpCode.Ret);
                })], modulePath: "messages.js");
        });
        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var key = $"instance string System.{refused ?? "Exception"}::get_Message()";
        var result = ProducerFixture.Compile(set, refused == null ? null :
            new BindingTable([new BindingEntry(key, "", "blocked", Kind: BindingKind.Reject)]));
        var hit = Assert.Single(result.Reachability.BoundReferences, b => b.FullSignature == key);
        Assert.DoesNotContain(result.Reachability.Methods, m => m.Assembly.Name == typeof(Exception).Assembly.GetName().Name);
        if (refused == null)
        {
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(BindingKind.Import, hit.Binding.Kind);
            Assert.Equal("GetExceptionMessage", hit.Binding.SelfHosted?.ExportName);
            Assert.Contains("GetExceptionMessage", Assert.Single(result.Files, f => f.RelativePath == "messages.js").Content);
        }
        else
        {
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, d => d.Id == DiagnosticIds.UnmappedApi &&
                d.Message.Contains(key) && d.Message.Contains("blocked"));
        }
    }

    [Fact]
    public async Task InheritedMemberReferenceStillInvokesUserOverride()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Inherited", b =>
        {
            var parent = b.AddTypeRef(b.CoreLib, "System", "InvalidOperationException");
            var ctor = b.VoidMethodSig(true, 0);
            var baseCtor = b.AddMemberRef(parent, ".ctor", ctor);
            var property = b.MethodSig(true, 0, r => r.Type().String());
            var message = b.AddMemberRef(parent, "get_Message", property);
            var child = b.AddClass(TypeAttributes.Public, "", "Failure", [
                new(".ctor", ctor, MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
                    enc =>
                    {
                        enc.LoadArgument(0);
                        enc.Call(baseCtor);
                        enc.OpCode(ILOpCode.Ret);
                    }),
                new("get_Message", property, MethodAttributes.Public | MethodAttributes.Virtual, enc =>
                {
                    enc.OpCode(ILOpCode.Ldnull);
                    enc.OpCode(ILOpCode.Ret);
                })
            ], addModuleAttr: false, baseType: parent);
            var create = b.AddMemberRef(child, ".ctor", ctor);
            b.AddStaticClass("", "Messages", [new("Read", b.MethodSig(false, 0, r => r.Type().String()), Body: enc =>
            {
                enc.OpCode(ILOpCode.Newobj);
                enc.Token(create);
                enc.OpCode(ILOpCode.Callvirt);
                enc.Token(message);
                enc.OpCode(ILOpCode.Ret);
            })], modulePath: "messages.mjs");
        });
        using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Path.GetDirectoryName(path)!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "read.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import assert from "node:assert/strict";
            import { Read } from "./messages.mjs";
            assert.equal(Read(), null);
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
    }

    [Fact]
    public void ClosedOverrideUsesBaseTemplateBeforeReceiverAndHonorsOpenRefusal()
    {
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var core = set.Main;
        Assert.True(core.TryFindType("System.Collections.Generic.GenericEqualityComparer`1", out var type));
        var handle = Assert.Single(core.Metadata.GetTypeDefinition(type).GetMethods(), h =>
        {
            var method = core.Metadata.GetMethodDefinition(h);
            return core.Metadata.StringComparer.Equals(method.Name, "Equals") &&
                method.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length == 2;
        });
        TypeInfo number = new("int32", TypeSource.Other);
        var owner = new TypeInfo(Naming.TypeWithArgs(core.TypeName(type), [number]),
            TypeSource.Definition, type, core, [number]);
        var signature = core.Metadata.GetMethodDefinition(handle).DecodeSignature(formatter, new([number], []));
        var full = Naming.MethodSignatureText(signature, owner.Display + "::Equals");
        const string open = "instance bool System.Collections.Generic.EqualityComparer<T>::Equals(T, T)";
        var refused = new BindingEntry(open, "", "blocked", Kind: BindingKind.Reject);
        var receiver = new TypeInfo("Receiver", TypeSource.Other);
        var alternative = new BindingEntry("instance bool Receiver::Equals(int32, int32)", "", "receiver");
        var table = new BindingTable([refused, alternative]);
        var call = new RawCall(owner, "Equals", signature, new([number], []), handle);
        var match = WhiteListLookup.Resolve(set, formatter, table, call, receiver);
        Assert.Same(refused, match.Entry);
        Assert.Equal("instance bool System.Collections.Generic.EqualityComparer<int32>::Equals(int32, int32)", match.Signature);
        var direct = new BindingEntry(full, "", "direct");
        // 派生类中直接声明的重载先于基类模板解析，两者的声明身份不同。
        Assert.Same(direct, WhiteListLookup.Resolve(set, formatter, table.Merge([direct]), call, receiver).Entry);
    }

    [Fact]
    public void HiddenGetTypeDoesNotInheritObjectRefusal()
    {
        using var set = AssemblySet.Open(typeof(Exception).Assembly.Location);
        var formatter = new TypeNameFormatter(set);
        var core = set.Main;
        Assert.True(core.TryFindType(typeof(Exception).FullName!, out var type));
        var method = Assert.Single(core.Metadata.GetTypeDefinition(type).GetMethods(),
            h => core.Metadata.StringComparer.Equals(core.Metadata.GetMethodDefinition(h).Name, nameof(GetType)));
        var signature = core.Metadata.GetMethodDefinition(method).DecodeSignature(formatter, Instantiation.Empty);
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics).Merge([new BindingEntry("instance System.Type System.Object::GetType()",
            "", "blocked", Kind: BindingKind.Reject)]);
        Assert.Empty(diagnostics);
        var lookup = WhiteListLookup.Resolve(set, formatter, table,
            new(core.DefinitionType(type), nameof(GetType), signature, Instantiation.Empty, method), null);
        Assert.Null(lookup.RawOperation);
        Assert.Equal("ObjectType", lookup.Entry?.SelfHosted?.ExportName);
    }
}
