using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using Xunit;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Tests;

/// <summary>用已绑定的局部内存操作检查栈窗口优化所要求的精确字节布局与读写顺序。</summary>
public sealed class StackWindowTests
{
    [Fact]
    public void OnlyCompleteContiguousStoresCanReplaceTheByteBuffer()
    {
        var full = new Buffer(typeof(uint), 2);
        full.Write(0, Number(-1), typeof(int));
        full.Write(4, Number(3));
        var array = full.Apply();
        Assert.Equal("Uint32Array", Assert.IsType<BoundNewArray>(array.Operation).Layout.TypedArrayCtor);
        Assert.Equal([-1, 3], Constants(array));

        Reject(b => b.Write(0, Number(5))); // 部分初始化
        Reject(b => { b.Write(0, Number(1)); b.Write(0, Number(2)); });
        Reject(b => { b.Write(0, Number(1)); b.Write(2, Number(2)); });
        Reject(b => b.Write(0, Number(1), typeof(short)));
        Reject(b => b.Write(0, Number(1), typeof(float)));
        Reject(b => b.Write(0, Number(1), typeof(int)), typeof(float));
        Reject(b => b.Write(0, Number(1)), typeof(bool));
        Reject(b => b.Write(0, new LdLoc(b.Pointer)));
        Reject(b => b.Write(0, Number(1), address: Binary(IrBinaryOp.Sub, new LdLoc(b.Pointer), Number(0))));
        Reject(b => b.Write(0, Number(1), address: new LdLoc(new(VariableKind.StackSlot, StackType.NativeInt))));
        Reject(b => b.Write(0, Number(1), address: Binary(IrBinaryOp.Add,
            new LdLoc(new(VariableKind.StackSlot, StackType.NativeInt)), Number(0))));
    }

    [Fact]
    public void SizeProofRejectsOverflowsUnknownFactorsAndNegativeLengths()
    {
        var full = new Buffer(typeof(int), 2, Binary(IrBinaryOp.Mul, Number(2), Number(4)));
        full.Write(0, Number(1));
        full.Write(4, Number(2));
        Assert.Equal([1, 2], Constants(full.Apply()));

        Reject(WriteBoth, capacity: Binary(IrBinaryOp.Mul, Number(int.MaxValue), Number(2)));
        Reject(WriteBoth, capacity: Binary(IrBinaryOp.Mul, Number(4), Number(-1)));
        Reject(WriteBoth, capacity: Binary(IrBinaryOp.Mul, Number(-2), Number(-4)));
        Reject(WriteBoth, capacity: Binary(IrBinaryOp.Add, Number(4), Number(4)));
        Reject(WriteBoth, capacity: Number(4));

        static void WriteBoth(Buffer buffer)
        {
            buffer.Write(0, Number(1));
            buffer.Write(4, Number(2));
        }
    }

    [Fact]
    public void WideWindowsKeepEveryBitAndAcceptEitherSignOfTheSameStoreWidth()
    {
        var wide = Constant(9007199254740993L, StackType.Int64);
        var input = new LdLoc(new(VariableKind.Parameter, StackType.Int64));
        var full = new Buffer(typeof(ulong), 2);
        full.Write(0, wide, typeof(long));
        full.Write(8, input);
        var array = full.Apply();
        Assert.Equal("BigUint64Array", Assert.IsType<BoundNewArray>(array.Operation).Layout.TypedArrayCtor);
        Assert.Same(wide, array.Children[0]);
        Assert.Same(input, array.Children[1]);

        var wrong = new Buffer(typeof(long), 1);
        wrong.Write(0, Constant(1d, StackType.Float64), typeof(double));
        wrong.AssertUnchanged();
    }

    [Fact]
    public void NativeWindowsOnlyElideByteConversionForExactWordExtensions()
    {
        var full = new Buffer(typeof(nint), 2);
        full.Write(0, Native(IrConvKind.I, Number(-7)));
        full.Write(8, Native(IrConvKind.U, Number(-1)));
        var array = full.Apply();
        Assert.Equal("Float64Array", Assert.IsType<BoundNewArray>(array.Operation).Layout.TypedArrayCtor);
        Assert.Equal([IrConvKind.I, IrConvKind.U], array.Children.Select(
            child => Assert.IsType<BoundConv>(Assert.IsType<Instruction>(child).Operation).Kind));

        // 单个存储已填满整个窗口。拒绝时能确定是值的来源不满足要求。
        foreach (var item in new ILInstruction[]
        {
            new LdLoc(new(VariableKind.Parameter, StackType.NativeInt)),
            Constant(1d, StackType.NativeInt),
            Native(IrConvKind.I, Constant(9007199254740993L, StackType.Int64)),
            Native(IrConvKind.OvfI, Number(1))
        })
        {
            var buffer = new Buffer(typeof(nint), 1);
            buffer.Write(0, item);
            buffer.AssertUnchanged();
        }
    }

    [Theory]
    [InlineData(9007199254740992L, true)]
    [InlineData(-9007199254740992L, true)]
    [InlineData(9007199254740993L, false)]
    [InlineData(-9007199254740993L, false)]
    public void StaticBytesRequireExactNativeStorageButAlwaysFitInt64(long value, bool exact)
    {
        byte[] bytes = new byte[sizeof(long)];
        System.Buffers.Binary.BinaryPrimitives.WriteInt64LittleEndian(bytes, value);
        var raw = System.Text.Encoding.Latin1.GetString(bytes);
        var wide = new Buffer(typeof(long), 1);
        wide.Copy(Runtime(RuntimeOp.MemoryRvaPointer, StackType.NativeInt, raw));
        Assert.Equal(new BoundLoadConst(StackType.Int64, value), Element(wide));
        var native = new Buffer(typeof(nint), 1);
        native.Copy(Runtime(RuntimeOp.MemoryRvaPointer, StackType.NativeInt, raw));
        if (exact) Assert.Equal(new BoundLoadConst(StackType.NativeInt, (double)value), Element(native));
        else native.AssertUnchanged();

        static BoundLoadConst Element(Buffer buffer) =>
            Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(Assert.Single(buffer.Apply().Children)).Operation);
    }

    [Fact]
    public void StaticBlockCopyNeedsMatchingStorageAndTheFirstItemOfTheDataField()
    {
        const string bytes = "\u0002\0\0\0\u0003\0\0\0";
        var initialized = new Buffer(typeof(int), 2);
        initialized.Copy(Field("\0" + bytes));
        initialized.Write(4, Number(17));
        Assert.Equal([2, 17], Constants(initialized.Apply()));

        var direct = new Buffer(typeof(int), 2);
        direct.Copy(Runtime(RuntimeOp.MemoryRvaPointer, StackType.NativeInt, bytes));
        Assert.Equal([2, 3], Constants(direct.Apply()));

        Reject(b => b.Copy(Runtime(RuntimeOp.MemoryRvaPointer, StackType.NativeInt, bytes[..4])));
        Reject(b => b.Copy(Field("\0" + bytes, offset: 1)));
        Reject(b => b.Copy(Field("\0" + bytes, element: typeof(float))));
        Reject(b => b.Copy(Field(bytes)));
        Reject(b => b.Copy(Field("")));
        Reject(b => b.Copy(Field(null)));
        Reject(b => b.Copy(Field("\0" + bytes, operation: RuntimeOp.SpanFromArray)));
        Reject(b => b.Copy(Field("\0" + bytes, omitLayout: true)));
        Reject(b => b.Copy(Invoke(RuntimeOp.SpanItemRef, null, Number(0), Number(0))));
        Reject(b => b.Copy(Number(0)));
        Reject(b => { b.Copy(Field("\0" + bytes)); b.Write(1, Number(4)); });
        Reject(b => { b.Copy(Field("\0" + bytes)); b.Write(4, Number(1)); b.Write(0, Number(4)); });

        static Instruction Field(string? field, int offset = 0, Type? element = null,
            RuntimeOp operation = RuntimeOp.InitializeSpan, bool omitLayout = false)
        {
            var type = element ?? typeof(int);
            var layout = new IrArrayLayout(PrimitiveSignature.Decode(PrimitiveSignature.TagCode(type.FullName!)), null)
                { Storage = PrimitiveStorage.FromTag(type.FullName!) };
            var span = Invoke(operation, omitLayout ? null : layout, Constant(field, StackType.Object));
            return Invoke(RuntimeOp.SpanItemRef, null, span, Number(offset));
        }
    }

    [Fact]
    public void IndexEqualityNeedsTheSamePureOperandsAndRangeProofMustNotWrap()
    {
        var count = new ILVariable(VariableKind.Local, StackType.Int32);
        var offset = Binary(IrBinaryOp.Add, new LdLoc(count), Number(1));
        Assert.True(Int32Range.SameIndex(offset, Binary(IrBinaryOp.Add, new LdLoc(count), Number(1))));
        Assert.False(Int32Range.SameIndex(offset, Binary(IrBinaryOp.Sub, new LdLoc(count), Number(1))));
        Assert.False(Int32Range.SameIndex(offset, Binary(IrBinaryOp.Add, new LdLoc(count), Number(1), StackType.NativeInt)));
        Assert.False(Int32Range.SameIndex(offset, Binary(IrBinaryOp.Add, Number(0), Number(1))));
        Assert.False(Int32Range.SameIndex(offset, Binary(IrBinaryOp.Add, new LdLoc(count), Number(0))));
        Assert.Null(Int32Range.Of(Binary(IrBinaryOp.Add, Number(int.MaxValue), Number(1))));
        Assert.Null(Int32Range.Of(Binary(IrBinaryOp.Sub, Number(int.MinValue), Number(1))));
        Assert.Equal(new Int32Range(int.MinValue, int.MinValue), Int32Range.Of(Binary(IrBinaryOp.Sub, Number(int.MinValue + 1), Number(1))));
    }

    private static void Reject(Action<Buffer> configure, Type? type = null, ILInstruction? capacity = null)
    {
        var buffer = new Buffer(type ?? typeof(int), 2, capacity);
        configure(buffer);
        buffer.AssertUnchanged();
    }

    private static IEnumerable<int> Constants(Instruction array) => array.Children.Select(
        child => Assert.IsType<int>(Assert.IsType<BoundLoadConst>(Assert.IsType<Instruction>(child).Operation).Value));

    private static Instruction Number(int value) => Constant(value, StackType.Int32);
    private static Instruction Constant(object? value, StackType type) => new(new BoundLoadConst(type, value), type, [], null);
    private static Instruction Native(IrConvKind kind, ILInstruction input) =>
        new(new BoundConv(StackType.NativeInt, kind, input.ResultType!.Value), StackType.NativeInt, [input], null);
    private static Instruction Binary(IrBinaryOp op, ILInstruction a, ILInstruction b, StackType type = StackType.Int32) =>
        new(new BoundBinary(type, op, false), type, [a, b], null);
    private static Instruction Runtime(RuntimeOp op, StackType? type, string? tag, params ILInstruction[] args) =>
        new(new BoundRuntimeCall(type, op, args.Length, false) { ElementTag = tag }, type, args, null);
    private static Instruction Invoke(RuntimeOp op, IrArrayLayout? layout, params ILInstruction[] args)
    {
        var target = new IrBoundCallTarget(new BindingEntry("", "", "") { RuntimeOperation = op }) { ArrayFactory = layout };
        return new(new BoundCall(StackType.Object, target, args.Length, false), StackType.Object, args, null);
    }

    private sealed class Buffer
    {
        internal readonly ILVariable Pointer = new(VariableKind.StackSlot, StackType.NativeInt);
        private readonly List<StLoc> stores;
        private readonly StLoc view;
        private readonly Type type;
        private readonly int byteCount;

        internal Buffer(Type type, int length, ILInstruction? capacity = null)
        {
            this.type = type;
            byteCount = length * PrimitiveStorage.FromTag(type.FullName!).Width;
            var allocation = Runtime(RuntimeOp.MemoryLocAlloc, StackType.NativeInt, null, capacity ?? Number(byteCount));
            stores = [new(Pointer, allocation, null)];
            view = new(new(VariableKind.StackSlot, StackType.Object) { DeclareAtStore = true },
                Runtime(RuntimeOp.MemorySpanFromPointer, StackType.Object, type.FullName, new LdLoc(Pointer), Number(length)), null);
        }

        internal void Write(int offset, ILInstruction value, Type? element = null, ILInstruction? address = null)
        {
            address ??= offset == 0 ? new LdLoc(Pointer) : Binary(IrBinaryOp.Add, new LdLoc(Pointer), Number(offset), StackType.NativeInt);
            stores.Add(new(null, Runtime(RuntimeOp.MemoryStore, null, (element ?? type).FullName, address, value), null));
        }

        internal void Copy(ILInstruction data) => stores.Add(new(null,
            Runtime(RuntimeOp.MemoryBlockCopy, null, null, new LdLoc(Pointer), data, Number(byteCount)), null));

        internal Instruction Apply()
        {
            var pass = Prepare();
            Assert.True(pass.Run());
            Assert.Same(view, Assert.Single(stores));
            var result = Assert.IsType<Instruction>(view.Value);
            Assert.Equal(ArrayAccess.Direct, Assert.IsType<BoundNewArray>(result.Operation).Access);
            return result;
        }

        internal void AssertUnchanged()
        {
            var pass = Prepare();
            var before = stores.Select(s => s.Value).ToArray();
            Assert.False(pass.Run());
            Assert.Equal(before, stores.Select(s => s.Value));
        }

        private LocalSpanAccess Prepare()
        {
            stores.Add(view);
            var method = new StructuredMethodIr(new MethodSignature("Run", false, new("object", TypeSource.Other),
                new(ValueKind.Object, "object"), [], [], [], null));
            ILBlock block = new(stores, new Transfer(new MethodReturn(false), [], null));
            method.Blocks.Add(block);
            method.Body = new Operations(block);
            method.Temporaries.AddRange([Pointer, view.Variable!]);
            new VariableAnalysis(method).Recount();
            return new(method, new(method), LocalLists.Analyze(method));
        }
    }
}
