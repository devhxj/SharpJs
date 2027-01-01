using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按闭合类型和构造工厂记录只读对象的分量。只有构造实参与字段一一对应时才可拆分。</summary>
/// <remarks>类型规划已排除静态初始化、基类布局、动态注册和字段默认构造。这里验证实际 CIL，
/// 不从匿名类型名称、属性名或 record 语法推断构造及取值效果。使用方仍须证明分配没有逃逸。</remarks>
internal sealed class ObjectComponents
{
    private readonly Dictionary<(string Owner, string Factory), Layout> layouts = [];

    /// <summary>自举依赖扩张后，可达的构造器和读取方法集合都可能变化。每轮类型规划重新验证。</summary>
    internal void BeginPlan() => layouts.Clear();

    internal sealed class Layout(string owner, IrMethod constructor)
    {
        private readonly Dictionary<string, int> fields = new(StringComparer.Ordinal);
        private readonly Dictionary<MethodDefinitionHandle, int> readers = [];
        internal int Arity => constructor.Parameters.Length - 1;
        internal IrParameter Input(int index) => constructor.Parameters[index + 1];

        internal bool Bind(int count, IEnumerable<IrMethod> methods)
        {
            if (!constructor.IsSingleBlock || Arity != count) return false;
            var code = VerifiedMethodSemantics.Read(constructor).Blocks[0].Operations;
            // Object::.ctor 已消去，只留下第一次 this 读取。之后必须恰好是逐项写入。
            if (code.Length != 1 + count * 3 || !Receiver(code[0])) return false;
            for (int i = 0; i < count; i++)
            {
                int start = 1 + i * 3;
                var input = Input(i);
                if (!Receiver(code[start]) || input.IsByRef || input.IsValueType ||
                    code[start + 1] is not BoundLoadArg { NeedsClone: false } arg ||
                    arg.Index != input.Index || arg.Type != input.StackType ||
                    code[start + 2] is not BoundStoreField { NeedsClone: false, ReceiverIsByRef: false,
                        ReceiverIsValueType: false, AssignedType: null } write ||
                    write.FieldMarshal.Kind != input.Marshal.Kind || write.FieldMarshal.StoresBoundaryValue ||
                    !Direct(input) || !fields.TryAdd(write.FieldJsName, i)) return false;
            }
            foreach (var method in methods)
                if (method.IsInstance && method.Parameters.Length == 1 && method.IsSingleBlock &&
                    method.GenericParameterCount == 0 &&
                    VerifiedMethodSemantics.Read(method).Blocks[0] is
                        { Transfer.HasValue: true, Operations: [var receiver, BoundLoadField { NeedsClone: false,
                            ReceiverIsByRef: false, ReceiverIsValueType: false } read] } &&
                    Receiver(receiver) && fields.TryGetValue(read.FieldJsName, out int index) &&
                    method.ReturnMarshal.Kind == Input(index).Marshal.Kind)
                    readers.Add(method.MethodHandle, index);
            return true;
        }

        private static bool Receiver(BoundOperation operation) =>
            operation is BoundLoadArg { Index: 0, Type: StackType.Object, NeedsClone: false };

        // 字段和局部之间必须能原样传递。需要 bool 规范化、浮点缩窄或值复制的布局仍由原构造器处理。
        private static bool Direct(IrParameter input) => input.StackType switch
        {
            StackType.Int32 => input.Marshal.Kind is ValueKind.Int32 or ValueKind.UInt32,
            StackType.Int64 => input.Marshal.Kind is ValueKind.Int64 or ValueKind.UInt64,
            StackType.Float64 => input.Marshal.Kind == ValueKind.Float64,
            StackType.Object => input.Marshal.Kind is ValueKind.Object or ValueKind.String or ValueKind.Other,
            _ => false
        };

        internal bool TryRead(BoundOperation operation, out int index)
        {
            index = -1;
            return operation switch
            {
                BoundLoadField { NeedsClone: false, ReceiverIsByRef: false, ReceiverIsValueType: false } field =>
                    fields.TryGetValue(field.FieldJsName, out index),
                BoundCall { Arity: 1, CloneReturn: false, SpreadLast: false, DispatchSlot: null,
                    Target: IrInstanceCallTarget { HasManagedOwner: true, ReceiverIsByRef: false, NativeReceiver: false,
                        ConstrainedNeedsBox: false } target } when target.DeclaringTypeKey == owner &&
                    target.Assembly == constructor.Assembly => readers.TryGetValue(target.Handle, out index),
                _ => false
            };
        }
    }

    internal void Register(string owner, string factory, IrMethod constructor, int count, IEnumerable<IrMethod> methods)
    {
        var layout = new Layout(owner, constructor);
        if (layout.Bind(count, methods)) layouts.Add((owner, factory), layout);
    }

    internal Layout? Resolve(BoundNewObj create) => create is { Arity: > 0, IsValueType: false } &&
        layouts.TryGetValue((create.TypeKey, create.FactoryName), out var layout) && layout.Arity == create.Arity
        ? layout : null;
}
