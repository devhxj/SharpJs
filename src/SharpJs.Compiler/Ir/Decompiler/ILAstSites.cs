using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换前提取原始块、跨块操作数和数值运算，供同一次方法绑定使用。</summary>
/// <remarks>ILReader 已完成栈合并、类型调整和不可达块删除。内联和结构化会移动或消除这些
/// 节点，因此只记录当时的范围与类型，变换后不再读取节点。结束偏移可跨过指令前缀。</remarks>
internal sealed class ILAstSites
{
    internal readonly List<(int Start, int End)> Blocks = [];
    internal readonly Dictionary<int, BoundBinary> Arithmetic = [];
    /// <summary>按原指令的结束偏移关联操作数。没有唯一来源时 Producer 为 -1，绑定使用 ILSpy 的合并类型。</summary>
    internal readonly record struct Input(int Consumer, int Producer, IL.StackType Type);
    internal readonly List<Input> Inputs = [];
    private Dictionary<(int Block, IL.ILVariable Variable), int>? inputIndices;
    private Dictionary<int, TypeDefinitionHandle>? hostReceivers;
    /// <summary>Object.GetType 的静态接收类型。没有唯一类型定义时由闭包保守保留可能的业务记录。</summary>
    internal List<ITypeDefinition?>? IdentityReceivers { get; private set; }

    /// <summary>虚调用的令牌可能只指向基类。保留 ILSpy 确认的封闭宿主接收者，供闭包和调用绑定共用。</summary>
    /// <remarks>原始栈槽只保存栈类别。沿唯一写入取实际类型，合流处不假定某个分支的具体类型。</remarks>
    private void ObserveReceiver(int end, IL.ILInstruction value, IMethod slot)
    {
        // Object.GetType 不走虚槽，但也会观察到接收者的具体类型。与虚调用共用
        // ILSpy 的来源和类型推断，避免把同名业务方法或相邻的记录都当作目标。
        var identity = !slot.IsStatic && slot.DeclaringType.IsKnownType(KnownTypeCode.Object) &&
            slot.Name == nameof(object.GetType) && slot.Parameters.Count == 0 && slot.ReturnType.IsKnownType(KnownTypeCode.Type);
        if (!identity && (!slot.IsVirtual || slot.DeclaringType.Kind == TypeKind.Interface)) return;
        if (value is IL.LdLoc { Variable: { Kind: IL.VariableKind.StackSlot, StoreCount: 1 } variable } &&
            variable.StoreInstructions.FirstOrDefault() is IL.StLoc source) value = source.Value;
        var type = value.InferType(slot.Compilation);
        if (type is ByReferenceType address) type = address.ElementType;
        if (identity)
        {
            if (type.Kind is TypeKind.Class or TypeKind.Interface or TypeKind.TypeParameter or TypeKind.Unknown)
                (IdentityReceivers ??= []).Add(type.GetDefinition());
            return;
        }
        if (type.GetDefinition() is not
            { TypeParameterCount: 0, MetadataToken: { Kind: HandleKind.TypeDefinition } token,
              ParentModule: { AssemblyName: var name, MetadataFile.Metadata: var metadata } } ||
            !WebProjection.IsPlatform(name, metadata)) return;
        (hostReceivers ??= [])[end] = (TypeDefinitionHandle)token;
    }

    internal TypeDefinitionHandle HostReceiver(int end) => hostReceivers?.GetValueOrDefault(end) ?? default;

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
