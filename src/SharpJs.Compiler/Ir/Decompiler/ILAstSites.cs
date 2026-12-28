using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换前提取原始块、跨块操作数和数值运算，供同一次方法绑定使用。</summary>
/// <remarks>ILReader 已完成栈合并、类型调整和不可达块删除。内联和结构化会移动或消除这些
/// 节点，因此只记录当时的范围与类型，变换后不再读取节点。结束偏移可跨过指令前缀。</remarks>
internal sealed class ILAstSites(AssemblySet set)
{
    internal readonly List<(int Start, int End)> Blocks = [];
    internal readonly Dictionary<int, BoundBinary> Arithmetic = [];
    /// <summary>按原指令的结束偏移关联操作数。没有唯一来源时 Producer 为 -1，绑定使用 ILSpy 的合并类型。</summary>
    internal readonly record struct Input(int Consumer, int Producer, IL.StackType Type);
    internal readonly List<Input> Inputs = [];
    private Dictionary<(int Block, IL.ILVariable Variable), int>? inputIndices;
    private Dictionary<int, Receiver>? receivers;

    /// <summary>同一站点的各来源取并集。未知来源不能用其他分支的已知类型代替。</summary>
    internal readonly record struct Receiver(bool Identity, ReceiverLimit[]? Sources);

    internal Receiver ReceiverAt(int end) => receivers?.GetValueOrDefault(end) ?? default;

    /// <summary>虚调用、虚方法取址和 Object.GetType 在 ILSpy 改写变量前共享同一组接收者来源。</summary>
    private void ObserveReceiver(int end, IL.ILInstruction value, IMethod slot)
    {
        var identity = !slot.IsStatic && slot.DeclaringType.IsKnownType(KnownTypeCode.Object) &&
            slot.Name == nameof(object.GetType) && slot.Parameters.Count == 0 && slot.ReturnType.IsKnownType(KnownTypeCode.Type);
        if (!identity && !slot.IsVirtual && !slot.IsOverride && !slot.IsAbstract &&
            slot.DeclaringType.Kind != TypeKind.Interface) return;
        var sources = ReceiverSources(value, slot.Compilation);
        if (identity || sources != null) (receivers ??= [])[end] = new(identity, sources);
    }

    private ReceiverLimit[]? ReceiverSources(IL.ILInstruction value, ICompilation compilation)
    {
        // 只沿 ILSpy 已建立的定义链取上界。局部的隐式初值为 null，不引入分派目标。
        // 形参有外部初值，取过地址的变量还可能经别名改写，两者都必须保留声明类型。
        // 常见的单一定义直接指向构造或形参。只有多来源和较长的定义链才需要工作栈。
        if (value is IL.LdLoc { Variable: { Kind: IL.VariableKind.StackSlot, AddressCount: 0,
            StoreInstructions: [IL.StLoc writeSlot] } }) value = writeSlot.Value;
        Stack<IL.ILInstruction>? pending = null;
        HashSet<IL.ILVariable>? visited = null;
        List<ReceiverLimit>? sources = null;
        var node = value;
        do
        {
            if (node is IL.LdNull) continue;
            if (node is IL.LdLoc { Variable: { Kind: IL.VariableKind.StackSlot or IL.VariableKind.Local,
                    AddressCount: 0, StoreInstructions.Count: > 0 } variable })
            {
                if (!(visited ??= []).Add(variable)) continue;
                foreach (var store in variable.StoreInstructions)
                {
                    if (store is not IL.StLoc write) return null;
                    (pending ??= new()).Push(write.Value);
                }
                continue;
            }
            var type = node is IL.Box box ? NullableType.GetUnderlyingType(box.Type) : node.InferType(compilation);
            if (type is ByReferenceType address) type = address.ElementType;
            bool exact = node is IL.NewObj || node is IL.Box && type.IsReferenceType == false;
            // ILSpy 可能借用了闭包尚未登记的映像。只在模块版本相同时复用其 TypeDef，
            // 将同一份解析结果交给可达性和调用绑定，避免两个阶段各按当时的已加载集合推断。
            if (type.GetDefinition() is not { ParentModule: { } module,
                    MetadataToken: { Kind: HandleKind.TypeDefinition } token } definition ||
                !exact && definition.KnownTypeCode == KnownTypeCode.Object ||
                set.ResolveImage(module.AssemblyName, null) is not { } image ||
                !ILSpyImageResolver.Matches(module.MetadataFile, image))
                return null;
            var source = new ReceiverLimit(image, (TypeDefinitionHandle)token, exact);
            if (sources == null && pending is not { Count: > 0 }) return [source];
            sources ??= [];
            if (!sources.Contains(source)) sources.Add(source);
        } while (pending != null && pending.TryPop(out node));
        return sources == null ? null : [.. sources];
    }

    /// <summary>异常区域按树嵌套遍历，绑定按 IL 顺序进行。变换前排好块并释放临时的变量身份。</summary>
    internal void Complete()
    {
        Blocks.Sort();
        inputIndices = null;
    }

    internal void Observe(IL.ILInstruction node)
    {
        switch (node)
        {
            case IL.CallVirt { Arguments.Count: > 0 } call:
                ObserveReceiver(call.EndILOffset, call.Arguments[0], call.Method);
                break;
            case IL.Call { Arguments.Count: > 0, Method.IsStatic: false } direct when
                direct.Method.DeclaringType.IsKnownType(KnownTypeCode.Object):
                ObserveReceiver(direct.EndILOffset, direct.Arguments[0], direct.Method);
                break;
            case IL.LdVirtFtn pointer:
                ObserveReceiver(pointer.EndILOffset, pointer.Argument, pointer.Method);
                break;
            // try 的外层容器与第一个受保护块共用起点，只有内层块持有原始指令。
            case IL.Block { Kind: IL.BlockKind.ControlFlow, ILRangeIsEmpty: false } block
                when block.Instructions.FirstOrDefault() is not IL.TryInstruction:
                Blocks.Add((block.StartILOffset, block.EndILOffset));
                break;
            case IL.BinaryNumericInstruction { ILRangeIsEmpty: false } binary:
                Arithmetic[binary.EndILOffset] = ILAstTranslation.Arithmetic(binary,
                    binary.Sign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned);
                break;
            case IL.LdLoc { Variable.Kind: IL.VariableKind.StackSlot } load:
                ObserveInput(load);
                break;
        }
    }

    private void ObserveInput(IL.LdLoc load)
    {
        // 同一块内已经绑定过的值仍携带闭合类型和地址信息。只有来自块外的读取才需要
        // 从 ILSpy 导入。无原始站点的边转换由 ILAst 访问器直接消费，不能算作 CIL 操作数。
        IL.ILInstruction? consumer = null;
        for (IL.ILInstruction? parent = load; parent != null; parent = parent.Parent)
        {
            if (parent is not IL.Block block)
            {
                if (!parent.ILRangeIsEmpty) consumer ??= parent;
                continue;
            }
            if (consumer == null) return;
            int producer = -1;
            foreach (var store in load.Variable.StoreInstructions)
            {
                if (store is not IL.StLoc { ILRangeIsEmpty: false } source) continue;
                if (source.StartILOffset >= block.StartILOffset && source.EndILOffset <= consumer.StartILOffset)
                    return;
                if (load.Variable.StoreCount == 1) producer = source.EndILOffset;
            }
            // dup 与 ckfinite 可以先查看同一个值，后面的指令才真正消费它。
            var key = (block.StartILOffset, load.Variable);
            var input = new Input(consumer.EndILOffset, producer, load.Variable.StackType);
            // 同一指令的操作数按 ILSpy 子节点顺序入表，保留实例接收者和实参的相对位置。
            inputIndices ??= [];
            if (inputIndices.TryGetValue(key, out var index))
            {
                if (input.Consumer < Inputs[index].Consumer) Inputs[index] = input;
            }
            else
            {
                inputIndices.Add(key, Inputs.Count);
                Inputs.Add(input);
            }
            return;
        }
    }
}
