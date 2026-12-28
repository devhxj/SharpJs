using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换前提取原始块、跨块操作数和数值运算，供同一次方法绑定使用。</summary>
/// <remarks>ILReader 已完成栈合并、类型调整和不可达块删除。内联和结构化会移动或消除这些
/// 节点，因此只记录当时的范围与类型，变换后不再读取节点。结束偏移可跨过指令前缀。</remarks>
internal sealed class ILAstSites
{
    internal readonly List<(int Start, int End)> Blocks = [];
    internal readonly Dictionary<int, BoundBinary> Arithmetic = [];
    private readonly Dictionary<(int Block, IL.ILVariable Variable), (int Consumer, int Producer)> inputs = [];

    internal void Observe(IL.ILInstruction node)
    {
        switch (node)
        {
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
            if (!inputs.TryGetValue(key, out var input) || consumer.EndILOffset < input.Consumer)
                inputs[key] = (consumer.EndILOffset, producer);
            return;
        }
    }

    internal IEnumerable<(int Consumer, int Producer, IL.StackType Type)> Inputs =>
        inputs.Select(pair => (pair.Value.Consumer, pair.Value.Producer, pair.Key.Variable.StackType));
}
