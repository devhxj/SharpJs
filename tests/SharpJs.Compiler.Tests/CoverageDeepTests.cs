using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using Xunit;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Tests;

public sealed class CoverageDeepTests
{
    [Fact]
    public void Compile_AllCorpora_ExercisesCompilerPathsInCoverageProcess()
    {
        var root = FindRepositoryRoot();
        var webDirectory = Path.Combine(root, "src", "SharpJs.Web", "bin", "Release", "net11.0");
        var scenarioDirectories = Directory.GetDirectories(Path.Combine(root, "tests", "corpus"))
            .Where(static directory => File.Exists(Path.Combine(directory, "case.txt")))
            .Order(StringComparer.Ordinal);

        foreach (var directory in scenarioDirectories)
        {
            var projectName = Path.GetFileName(directory);
            var assemblyName = File.ReadLines(Path.Combine(directory, "case.txt"))
                .Select(static line => line.Trim())
                .FirstOrDefault(static line => line.StartsWith("assembly:", StringComparison.Ordinal))
                ?.Split(':', 2)[1].Trim();
            if (string.IsNullOrEmpty(assemblyName)) assemblyName = projectName + ".dll";
            var assemblyPath = Path.Combine(directory, "bin", "Release", "net11.0", assemblyName);
            Assert.True(File.Exists(assemblyPath), $"Scenario assembly was not built: {assemblyPath}");
            using var set = AssemblySet.Open(assemblyPath, [Path.GetDirectoryName(assemblyPath)!, webDirectory, AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, $"{projectName}: {string.Join("; ", result.Diagnostics)}");
        }
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "SharpJs.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("Could not locate SharpJs.slnx from the test output directory.");
    }

    [Fact]
    public void IrMethod_Format_RendersOpAndTerminatorFamilies()
    {
        var binding = new BindingEntry("sig", "export", "note");
        var method = new IrMethod
        {
            DisplayName = "Demo::Run", JsName = "Run", IsInstance = false, IsConstructor = false, GenericParameterCount = 2,
            ReturnType = TypeInfo.Void, ReturnMarshal = MarshallingTable.For(TypeInfo.Void), Parameters = [], Locals = [], MaxStackSlots = 8,
            Blocks =
            [
                new IrBlock(0, 0,
                [
                    new IrLoadConst(0, StackType.Int32, 1),
                    new IrLoadArg(1, StackType.Object, 0, "arg0", false),
                    new IrStoreArg(0, "arg0", 0, StackType.Int32, false),
                    new IrLoadLocal(2, StackType.Int32, 0, false),
                    new IrStoreLocal(0, 2, StackType.Int32, false),
                    new IrMakeRef(3, new IrNamedReferenceTarget("arg0"), MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
                    new IrMakeModuleFieldRef(3, "m.js", "x", null),
                    new IrMakeFieldRef(3, 0, "F", false, false, false, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
                    new IrLoadIndirect(4, StackType.Int32, 3, false),
                    new IrStoreIndirect(3, 4, false, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
                    new IrLoadStaticField(4, StackType.Int32, "S", null, false, false, null, false),
                    new IrStoreStaticField("S", "S", null, false, false, null, 4, StackType.Int32, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other)), false),
                    new IrLoadField(4, StackType.Int32, 0, "F", false, false, false),
                    new IrStoreField(0, "F", 4, false, false, false, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
                    new IrNewObj(4, "T", "$new", [0], false),
                    new IrInitObj(0, "T", false),
                    new IrBox(4, 0, "System.Int32", true),
                    new IrUnboxAny(4, StackType.Int32, 0, "System.Int32", true),
                    new IrIsInst(4, 0, "System.String"),
                    new IrCastClass(4, 0, "System.String"),
                    new IrBinary(4, StackType.Int32, IrBinaryOp.Add, 0, 1),
                    new IrUnary(4, StackType.Int32, IrUnaryOp.Neg, 0),
                    new IrConv(4, StackType.Int64, IrConvKind.I8, 0, StackType.Int32),
                    new IrCopy(4, StackType.Int32, 0),
                    new IrCall(4, StackType.Int32, new IrBoundCallTarget(binding), [0, 1]),
                    new IrCall(4, StackType.Int32, new IrModuleCallTarget(null!, default, "f", "m.js", true, MarshallingTable.For(TypeInfo.Void), []), []),
                    new IrCall(4, StackType.Int32, new IrInternalStaticCallTarget(null!, default, "T", "M"), []),
                    new IrCall(4, StackType.Int32, new IrInstanceCallTarget(null!, default, "T", "M", true, false, false, false, null, false, false), []),
                    new IrCall(null, null, new IrInstanceCallTarget(null!, default, "T", "M", false, false, false, false, null, false, false), []),
                    new IrRuntimeCall(4, StackType.Int32, RuntimeOp.DivI4, [0, 1]),
                    new IrRuntimeCall(null, null, RuntimeOp.HandlerLeave, []),
                    new IrLoadFunction(4, false, "T::M", null,
                        new IrInvocation([], [new IrCall(null, null, new IrBoundCallTarget(binding), [])])),
                    new IrNewDelegate(4, 0, 1, "System.Action", 0),
                    new IrInvokeDelegate(4, StackType.Int32, 0, [1]),
                    new IrInvokeDelegate(null, null, 0, []),
                    new IrNewArray(4, [0], new(new TypeInfo("int32", TypeSource.Other), "Int32Array", null)),
                    new IrArrayLength(4, 0),
                    new IrLoadElem(4, StackType.Int32, 0, 1, false, "i4"),
                    new IrStoreElem(0, 1, 2, false, MarshallingTable.For(new TypeInfo("int32", TypeSource.Other))),
                    new IrArrayElemRef(4, 0, 1, false),
                    new IrThrow(0),
                    new IrLoadException(4),
                    new IrNewException(4, ["System.Exception", "System.Object"], "message", null, null, null),
                    new IrRuntimeCall(4, StackType.Object, RuntimeOp.ExceptionMessage, [0]),
                    new IrRuntimeCall(4, StackType.Object, RuntimeOp.NullCheck, [0]),
                    new IrRethrow(),
                    new IrEndFinally(),
                    new IrEndFilter(0),
                ], new IrSwitch(0, [0], 0)),
            ],
        };
        var text = method.Format();
        Assert.Contains("method Demo::Run generic<2>", text, StringComparison.Ordinal);
        Assert.Contains("bound:", text, StringComparison.Ordinal);
        Assert.Contains("newdel", text, StringComparison.Ordinal);
        Assert.Contains("endfilter", text, StringComparison.Ordinal);
        Assert.Contains("switch", text, StringComparison.Ordinal);
        Assert.Contains("runtime HandlerLeave()", text, StringComparison.Ordinal);
        Assert.Contains("invoke s0()", text, StringComparison.Ordinal);
        var unknown = new IrMethod
        {
            DisplayName = "Unknown", JsName = "Unknown", IsInstance = false, IsConstructor = false, GenericParameterCount = 0,
            ReturnType = TypeInfo.Void, ReturnMarshal = MarshallingTable.For(TypeInfo.Void), Parameters = [], Locals = [], MaxStackSlots = 1,
            Blocks = [new IrBlock(0, 0, [new IrUnknownOp()], new IrReturn(null))],
        };
        Assert.Contains("IrUnknown", unknown.Format(), StringComparison.Ordinal);
    }

    [Fact]
    public void IrMethod_Format_CoversReturnJumpLeaveBranches()
    {
        static IrMethod Make(IrTerminator terminator) => new()
        {
            DisplayName = "D", JsName = "D", IsInstance = false, IsConstructor = false, GenericParameterCount = 0,
            ReturnType = TypeInfo.Void, ReturnMarshal = MarshallingTable.For(TypeInfo.Void), Parameters = [], Locals = [], MaxStackSlots = 1,
            Blocks = [new IrBlock(0, 0, [], terminator)],
        };
        var baseMethod = Make(new IrReturn(0));
        Assert.True(baseMethod.IsSingleBlock);
        Assert.Contains("ret s0", baseMethod.Format(), StringComparison.Ordinal);
        Assert.Contains("ret\n", Make(new IrReturn(null)).Format(), StringComparison.Ordinal);
        Assert.Contains("br B1", Make(new IrJump(1)).Format(), StringComparison.Ordinal);
        Assert.Contains("leave B2", Make(new IrLeave(2, 0)).Format(), StringComparison.Ordinal);
        Assert.Contains("brtrue", Make(new IrBranchIf(0, true, 1, 2)).Format(), StringComparison.Ordinal);
        Assert.Contains("brfalse", Make(new IrBranchIf(0, false, 1, 2)).Format(), StringComparison.Ordinal);
        Assert.Contains("bEq", Make(new IrBranchCmp(0, 1, StackType.Int32, IrCmpKind.Eq, 2, 3)).Format(), StringComparison.Ordinal);
        var unknownTerminator = Make(new IrUnknownTerminator());
        Assert.Contains("IrUnknown", unknownTerminator.Format(), StringComparison.Ordinal);
    }

    [Fact]
    public void IlFormatter_RendersAllOperandKindsAndFloats()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("FormatMod", b =>
        {
            var type = b.AddTypeRef(b.CoreLib, "System", "Exception");
            var locals = b.AddStandaloneSignature([0x07, 0x01, 0x08]); // locals (int32)
            b.AddStaticClass("", "M", [new("F", b.VoidMethodSig(false, 0), MaxStack: 7, LocalSignature: locals,
                Body: enc =>
                {
                    var start = enc.DefineLabel();
                    var filter = enc.DefineLabel();
                    var handler = enc.DefineLabel();
                    var other = enc.DefineLabel();
                    var cleanup = enc.DefineLabel();
                    var end = enc.DefineLabel();
                    enc.MarkLabel(start);
                    var second = enc.DefineLabel();
                    enc.LoadConstantI4(-42);
                    enc.OpCode(ILOpCode.Pop);
                    enc.MarkLabel(second);
                    enc.LoadConstantI4(1024);
                    enc.OpCode(ILOpCode.Stloc_s);
                    enc.CodeBuilder.WriteByte(0);
                    enc.LoadConstantI8(123);
                    enc.OpCode(ILOpCode.Pop);
                    enc.LoadConstantR4(float.NaN);
                    enc.OpCode(ILOpCode.Pop);
                    enc.LoadConstantR8(double.PositiveInfinity);
                    enc.OpCode(ILOpCode.Pop);
                    enc.LoadConstantR8(double.NegativeInfinity);
                    enc.OpCode(ILOpCode.Pop);
                    enc.LoadConstantR8(1.5);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldtoken);
                    enc.Token(type);
                    enc.OpCode(ILOpCode.Pop);
                    enc.LoadConstantI4(2);
                    var table = enc.Switch(2);
                    table.Branch(start);
                    table.Branch(second);
                    enc.Branch(ILOpCode.Leave_s, end);
                    enc.MarkLabel(filter);
                    enc.OpCode(ILOpCode.Pop);
                    enc.OpCode(ILOpCode.Ldc_i4_1);
                    enc.OpCode(ILOpCode.Endfilter);
                    enc.MarkLabel(handler);
                    enc.OpCode(ILOpCode.Pop);
                    enc.Branch(ILOpCode.Leave_s, end);
                    enc.MarkLabel(other);
                    enc.OpCode(ILOpCode.Pop);
                    enc.Branch(ILOpCode.Leave_s, end);
                    enc.MarkLabel(cleanup);
                    enc.OpCode(ILOpCode.Endfinally);
                    enc.MarkLabel(end);
                    enc.OpCode(ILOpCode.Ret);
                    enc.ControlFlowBuilder!.AddFilterRegion(start, filter, handler, other, filter);
                    enc.ControlFlowBuilder.AddCatchRegion(start, filter, other, cleanup, type);
                    enc.ControlFlowBuilder.AddFinallyRegion(start, cleanup, cleanup, end);
                })], modulePath: "f.js");
        });
        var body = new IlMethodBody(set.Main, MetadataTokens.MethodDefinitionHandle(1));
        var text = IlFormatter.FormatBody(set.Main, body, new TypeNameFormatter(set));
        Assert.Contains(".maxstack 7", text, StringComparison.Ordinal);
        Assert.Contains(".locals init", text, StringComparison.Ordinal);
        Assert.Contains("NaN", text, StringComparison.Ordinal);
        Assert.Contains("Infinity", text, StringComparison.Ordinal);
        Assert.Contains("-Infinity", text, StringComparison.Ordinal);
        Assert.Contains("filter IL_", text, StringComparison.Ordinal);
        Assert.Contains("System.Exception", text, StringComparison.Ordinal);
        Assert.Contains("finally IL_", text, StringComparison.Ordinal);
        Assert.Contains("(IL_0000, IL_0003)", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TypePlan_ClassifiesAllPrimitiveTagsAndValueTypes()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("PlanMod", b => b.AddStaticClass("", "M",
            [new("F", b.VoidMethodSig(false, 0), Body: AssemblyBuilder.RetBody)], modulePath: "m.js"));
        var formatter = new TypeNameFormatter(set);
        foreach (var name in new[] { "bool", "char", "int8", "uint8", "int16", "uint16", "int32", "uint32", "int64", "uint64", "float32", "float64", "native int", "native uint", "System.IntPtr", "System.UIntPtr", "System.Decimal" })
            Assert.True(TypePlan.IsValueType(set, new TypeInfo(name, TypeSource.Other), formatter), name);
        foreach (var (name, tag) in new[] { ("bool", "System.Boolean"), ("char", "System.Char"), ("int8", "System.SByte"), ("uint8", "System.Byte"), ("int16", "System.Int16"), ("uint16", "System.UInt16"), ("int32", "System.Int32"), ("uint32", "System.UInt32"), ("int64", "System.Int64"), ("uint64", "System.UInt64"), ("native int", "System.IntPtr"), ("native uint", "System.UIntPtr"), ("float32", "System.Single"), ("float64", "System.Double"), ("string", "System.String"), ("object", "System.Object") })
            Assert.Equal(tag, TypePlan.RuntimeTypeTag(new TypeInfo(name, TypeSource.Other)));
        Assert.False(TypePlan.IsPrimitiveValueType(new TypeInfo("System.Decimal", TypeSource.Other)));
    }

    [Fact]
    public void MarshallingTable_CoversArraysAndBoundaryWrappers()
    {
        var cases = new[]
        {
            ("bool", ValueKind.Boolean), ("int8", ValueKind.Int32), ("uint8", ValueKind.UInt32), ("int16", ValueKind.Int32),
            ("uint16", ValueKind.UInt32), ("int32", ValueKind.Int32), ("uint32", ValueKind.UInt32), ("int64", ValueKind.Int64),
            ("uint64", ValueKind.UInt64), ("native int", ValueKind.NativeInt), ("native uint", ValueKind.NativeUInt),
            ("float32", ValueKind.Float32), ("float64", ValueKind.Float64), ("char", ValueKind.Char), ("string", ValueKind.String),
            ("object", ValueKind.Object), ("System.Threading.Tasks.Task", ValueKind.Object), ("System.Threading.Tasks.ValueTask", ValueKind.Object),
        };
        foreach (var (name, kind) in cases) Assert.Equal(kind, MarshallingTable.For(new TypeInfo(name, TypeSource.Other)).Kind);
        var taskOfInt = MarshallingTable.For(new TypeInfo("System.Threading.Tasks.Task<int32>", TypeSource.Other, GenericArgs: [new TypeInfo("int32", TypeSource.Other)]));
        Assert.Equal("Promise<number>", taskOfInt.DtsType);
        var valueTaskOfInt = MarshallingTable.For(new TypeInfo("System.Threading.Tasks.ValueTask<int32>", TypeSource.Other, GenericArgs: [new TypeInfo("int32", TypeSource.Other)]));
        Assert.Equal("Promise<number>", valueTaskOfInt.DtsType);
        var arrays = new[] { "bool[]", "int8[]", "uint8[]", "int16[]", "uint16[]", "int32[]", "uint32[]", "int64[]", "uint64[]", "float32[]", "float64[]", "char[]", "string[]", "object[]", "native int[]", "native uint[]", "System.Decimal[]" };
        foreach (var display in arrays)
        {
            var elem = new TypeInfo(display[..^2], TypeSource.Other);
            var spec = MarshallingTable.For(new TypeInfo(display, TypeSource.Other, GenericArgs: [elem]));
            Assert.NotEqual(ValueKind.Void, spec.Kind);
        }
        Assert.Equal("Int32Array", MarshallingTable.For(new TypeInfo("int32[]", TypeSource.Other, GenericArgs: [new TypeInfo("int32", TypeSource.Other)])).DtsType);
        Assert.Equal("Array<unknown>", MarshallingTable.For(new TypeInfo("int32[]", TypeSource.Other)).DtsType);
    }

    [Fact]
    public void TypePlan_AndMarshallingTable_CoverBoundaryBranches()
    {
        using var fixture = new MetadataFixture();
        using var set = fixture.OpenSingle("BoundaryMod", b =>
        {
            var stringRef = b.AddTypeRef(b.CoreLib, "System", "String");
            var stringCtor = b.AddMemberRef(stringRef, ".ctor", b.VoidMethodSig(true, 0));
            b.AddClass(TypeAttributes.Public | TypeAttributes.Sealed, "", "Derived",
                [new(".ctor", b.VoidMethodSig(true, 0), Attributes: MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, Body: AssemblyBuilder.CallRetBody(stringCtor))],
                addModuleAttr: false);
        });
        var formatter = new TypeNameFormatter(set);
        var values = new[]
        {
            new TypeInfo("bool", TypeSource.Other), new TypeInfo("char", TypeSource.Other),
            new TypeInfo("int8", TypeSource.Other), new TypeInfo("uint8", TypeSource.Other),
            new TypeInfo("int16", TypeSource.Other), new TypeInfo("uint16", TypeSource.Other),
            new TypeInfo("int32", TypeSource.Other), new TypeInfo("uint32", TypeSource.Other),
            new TypeInfo("int64", TypeSource.Other), new TypeInfo("uint64", TypeSource.Other),
            new TypeInfo("native int", TypeSource.Other), new TypeInfo("native uint", TypeSource.Other),
            new TypeInfo("float32", TypeSource.Other), new TypeInfo("float64", TypeSource.Other),
            new TypeInfo("string", TypeSource.Other), new TypeInfo("object", TypeSource.Other),
        };
        foreach (var value in values)
        {
            var spec = MarshallingTable.For(value);
            Assert.NotEmpty(spec.DtsType);
            _ = TypePlan.IsValueType(set, value, formatter);
            _ = TypePlan.IsPrimitiveValueType(value);
            _ = TypePlan.IsStructType(set, value, formatter);
            _ = TypePlan.RuntimeTypeTag(value);
        }
        Assert.False(TypePlan.IsOpenGeneric(default));
        Assert.True(TypePlan.IsOpenGeneric([new TypeInfo("!!0", TypeSource.GenericMethodParameter, GenericParameterIndex: 0)]));
        Assert.True(TypePlan.IsOpenGeneric([new TypeInfo("System.Collections.Generic.List<!!0>", TypeSource.Other, GenericArgs: [new TypeInfo("!!0", TypeSource.GenericMethodParameter, GenericParameterIndex: 0)])]));
        Assert.True(TypePlan.IsFrameworkAssembly("System.Private.CoreLib"));
        Assert.False(TypePlan.IsFrameworkAssembly("MyAssembly"));
        Assert.Equal("System.Decimal", TypePlan.RuntimeTypeTag(new TypeInfo("System.Decimal", TypeSource.Other)));
        Assert.False(TypePlan.IsDelegateType(set, set.Main, new TypeInfo("int32", TypeSource.Other), formatter));
        Assert.False(TypePlan.IsStructType(set, new TypeInfo("System.Threading.Tasks.Task", TypeSource.Other), formatter));
        Assert.False(TypePlan.IsStructType(set, new TypeInfo("System.Threading.Tasks.ValueTask", TypeSource.Other), formatter));
        Assert.False(TypePlan.IsStructType(set, new TypeInfo("System.Decimal", TypeSource.Other), formatter));
        Assert.False(TypePlan.IsStructType(set, new TypeInfo("System.Span<int32>", TypeSource.Other), formatter));
        Assert.False(TypePlan.IsStructType(set, new TypeInfo("System.Range", TypeSource.Other), formatter));
    }

    private sealed record IrUnknownOp : IrOp;
    private sealed record IrUnknownTerminator : IrTerminator;
}
