using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>在 ILSpy 变换前提取原始块、跨块操作数和数值运算，供同一次方法绑定使用。</summary>
/// <remarks>ILReader 已完成栈合并、类型调整和不可达块删除。内联和结构化会移动或消除这些
/// 节点，因此只记录当时的范围与类型，变换后不再读取节点。结束偏移可跨过指令前缀。</remarks>
internal sealed class ILAstSites(AssemblySet set, BindingTable? bindings = null)
{
    internal readonly List<(int Start, int End)> Blocks = [];
    internal bool RequiresClosedInput { get; private set; }
    internal void RecordGenericCondition() => RequiresClosedInput = true;
    private Dictionary<int, int>? closedJumps;
    internal void RecordJump(int end, int target) => (closedJumps ??= [])[end] = target;
    internal int? ClosedJump(int end) => closedJumps != null && closedJumps.TryGetValue(end, out int target) ? target : null;
    internal readonly Dictionary<int, BoundBinary> Arithmetic = [];
    /// <summary>按原指令的结束偏移关联操作数。没有唯一来源时 Producer 为 -1，绑定使用 ILSpy 的合并类型。</summary>
    internal readonly record struct Input(int Consumer, int Producer, IL.StackType Type);
    internal readonly List<Input> Inputs = [];
    private Dictionary<(int Block, IL.ILVariable Variable), int>? inputIndices;
    private Dictionary<int, (DispatchReceiver Receiver, List<int>? Origins)>? receivers;
    private Dictionary<int, ReceiverOrigin>? receiverOrigins;

    /// <summary>构造值和成功绑定的封闭实例委托可以排除 null。转发 this 则依赖调用方所有入口。</summary>
    internal enum ReceiverOrigin { Unknown, Constructed, ClosedDelegate, This }
    internal ReceiverOrigin ReceiverSource(int end) => receiverOrigins?.GetValueOrDefault(end) ?? ReceiverOrigin.Unknown;

    // 默认只沿同一基本块内先写后读、未取址的唯一定义追溯。ldftn 还必须只供这一次委托构造使用。
    internal static IL.ILInstruction Producer(IL.ILInstruction input) => TraceProducer(input, Trace.Local);

    private enum Trace { Local, Receiver, SinglePointerUse }

    private static IL.ILInstruction TraceProducer(IL.ILInstruction input, Trace mode)
    {
        HashSet<IL.ILVariable>? visited = null;
        while (input is IL.LdLoc { Variable: { Kind: IL.VariableKind.StackSlot or IL.VariableKind.Local,
            AddressCount: 0, StoreInstructions: [IL.StLoc { Parent: IL.Block block } write] } variable } &&
            (mode != Trace.SinglePointerUse || variable.LoadCount == 1))
        {
            var use = input;
            while (use.Parent is { } parent && parent is not IL.Block) use = parent;
            if (use.Parent == block)
            {
                if (write.ChildIndex >= use.ChildIndex) break;
            }
            else
            {
                // 这里只证明接收者来源，不移动或删除构造。分支可携带同一栈值进入后继。
                // 局部即使只有一次显式写入也可能读到隐式 null，除非入口写入支配该读点。
                if (mode != Trace.Receiver || use.Parent is not IL.Block consumer ||
                    block.Parent is not IL.BlockContainer region || consumer.Parent != region ||
                    !variable.IsSingleDefinition && !DominatesFromEntry(region, block, write) ||
                    !(visited ??= []).Add(variable)) break;
            }
            input = write.Value;
        }
        return input;

        // 入口中的 try/leave 等嵌套控制流可能在写入之前跳至后继。普通构造抛出的异常
        // 只能离开本容器，异常处理器的入口属于另一个容器。
        static bool DominatesFromEntry(IL.BlockContainer region, IL.Block block, IL.StLoc write)
        {
            if (block != region.EntryPoint || (uint)write.ChildIndex >= (uint)block.Instructions.Count) return false;
            for (int i = 0; i <= write.ChildIndex; i++)
                if ((block.Instructions[i].Flags & (IL.InstructionFlags.MayBranch | IL.InstructionFlags.ControlFlow)) != 0)
                    return false;
            return true;
        }
    }

    private void RecordReceiver(int end, IL.ILInstruction receiver)
    {
        var origin = TraceProducer(receiver, Trace.Receiver) switch
        {
            IL.NewObj { Method.DeclaringType.Kind: TypeKind.Class } => ReceiverOrigin.Constructed,
            IL.LdLoc { Variable: { Kind: IL.VariableKind.Parameter, Index: -1, Type.IsReferenceType: true,
                AddressCount: 0, StoreInstructions.Count: 0 } } => ReceiverOrigin.This,
            _ => ReceiverOrigin.Unknown
        };
        if (origin != ReceiverOrigin.Unknown) (receiverOrigins ??= [])[end] = origin;
    }

    /// <summary>只有每条构造或装箱路径都能解析为同一闭合实例时，才允许按它选择重写。</summary>
    /// <remarks>站点随定义共享，实参由调用方提供。未知来源会使整个上界失效，不能只保留成功解析的分支。</remarks>
    internal DispatchReceiver ReceiverAt(int end, IlMethodBody body, MemberContext members)
    {
        if (receivers == null || !receivers.TryGetValue(end, out var recorded)) return default;
        var (receiver, origins) = recorded;
        if (origins == null) return WithFactoryResults(receiver, members);

        var sources = new List<ReceiverLimit>(receiver.Sources ?? []);
        foreach (int offset in origins)
        {
            var type = ConstructedType(body.ReferenceEndingAt(offset), members);
            if (type == null || type.IsGenericParameter || TypeFacts.IsOpenGeneric(type.Args) ||
                !TypeFacts.TryResolve(set, members.Assembly, type, out var image, out var definition))
                return new(receiver.Identity, null);
            if (!sources.Any(s => s.Exact && s.Matches(set, image, definition, type.Args)))
                sources.Add(new(image, definition, true, type.Args));
        }
        return WithFactoryResults(new(receiver.Identity, [.. sources]), members);
    }

    // using 和普通接口调用可直接来自 newobj，也可能来自被异步状态机提升的字段。
    // 保留原上界和类型身份，只为带有托管返回类的绑定补充其实际载体。两端使用同一套来源。
    private DispatchReceiver WithFactoryResults(DispatchReceiver receiver, MemberContext members)
    {
        if (bindings == null || receiver.Sources == null) return receiver;
        List<ReceiverLimit>? expanded = null;
        foreach (var source in receiver.Sources)
        {
            if (!bindings.IsRuntimeInterceptedType(source.Assembly, source.Type)) continue;
            foreach (var result in bindings.FactoryResults(source.Assembly, source.Type, members.Formatter))
            {
                if (!TypeFacts.TryResolve(set, members.Assembly, result, out var assembly, out var type)) continue;
                var candidate = new ReceiverLimit(assembly, type, false, result.Args);
                expanded ??= [.. receiver.Sources];
                if (!expanded.Contains(candidate)) expanded.Add(candidate);
            }
        }
        return expanded == null ? receiver : new(receiver.Identity, [.. expanded]);
    }

    private TypeInfo? ConstructedType(IlInstruction? site, MemberContext members)
    {
        if (site?.OpCode == ILOpCode.Newobj) return members.Method(site.Entity).Parent;
        if (site?.OpCode != ILOpCode.Box || members.TypeOperand(site.Entity) is not { } type) return null;
        if (NullableTypeInfo.TryGetUnderlying(set, type, out var underlying)) type = underlying;
        // box !!T 对引用类型保持原对象，运行时类型可以比 T 更窄。
        return TypeFacts.IsValueType(set, type, members.Formatter) ? type : null;
    }

    /// <summary>虚调用、虚方法取址和 Object.GetType 在 ILSpy 改写变量前共享同一组接收者来源。</summary>
    private void ObserveReceiver(int end, IL.ILInstruction value, IMethod slot)
    {
        var identity = !slot.IsStatic && slot.DeclaringType.IsKnownType(KnownTypeCode.Object) &&
            slot.Name == nameof(object.GetType) && slot.Parameters.Count == 0 && slot.ReturnType.IsKnownType(KnownTypeCode.Type);
        if (!identity && !slot.IsVirtual && !slot.IsOverride && !slot.IsAbstract &&
            slot.DeclaringType.Kind != TypeKind.Interface) return;
        var (sources, origins) = ReceiverSources(value, slot.Compilation);
        if (identity || sources != null || origins != null) (receivers ??= [])[end] = (new(identity, sources), origins);
    }

    private (ReceiverLimit[]? Sources, List<int>? Origins) ReceiverSources(IL.ILInstruction value, ICompilation compilation)
    {
        List<int>? origins = null;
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
                    if (store is not IL.StLoc write) return default;
                    (pending ??= new()).Push(write.Value);
                }
                continue;
            }
            var type = node is IL.Box box ? NullableType.GetUnderlyingType(box.Type) : node.InferType(compilation);
            if (type is ByReferenceType address) type = address.ElementType;
            bool exact = node is IL.NewObj || node is IL.Box && type.IsReferenceType == false;
            // 开放形参尚无 TypeDef，两个闭合实例也可能共享一个 TypeDef。保留每个生产者，
            // 由 ReceiverAt 在代入实参后统一合并，避免提前丢失某条分支。
            if (node is IL.Box && type is ITypeParameter || exact && type.GetDefinition() is { TypeParameterCount: > 0 })
            {
                (origins ??= []).Add(node.EndILOffset);
                continue;
            }
            // ILSpy 可能借用了闭包尚未登记的映像。只在模块版本相同时复用其 TypeDef，
            // 将同一份解析结果交给可达性和调用绑定，避免两个阶段各按当时的已加载集合推断。
            if (type.GetDefinition() is not { ParentModule: { } module,
                    MetadataToken: { Kind: HandleKind.TypeDefinition } token } definition ||
                !exact && definition.KnownTypeCode == KnownTypeCode.Object ||
                set.ResolveImage(module.AssemblyName, null) is not { } image ||
                !ILSpyImageResolver.Matches(module.MetadataFile, image))
                return default;
            var source = new ReceiverLimit(image, (TypeDefinitionHandle)token, exact);
            if (sources == null && pending is not { Count: > 0 }) return ([source], origins);
            sources ??= [];
            if (!sources.Contains(source)) sources.Add(source);
        } while (pending != null && pending.TryPop(out node));
        return (sources?.ToArray(), origins);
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
            case IL.LdTypeToken:
                RequiresClosedInput = true;
                break;
            case IL.CallVirt { Arguments.Count: > 0 } call:
                ObserveReceiver(call.EndILOffset, call.Arguments[0], call.Method);
                break;
            case IL.Call { Arguments.Count: > 0, Method.IsStatic: false } direct:
                if (direct.Method.DeclaringType.IsKnownType(KnownTypeCode.Object))
                    ObserveReceiver(direct.EndILOffset, direct.Arguments[0], direct.Method);
                if (!direct.Method.IsConstructor) RecordReceiver(direct.EndILOffset, direct.Arguments[0]);
                break;
            case IL.NewObj { Method.DeclaringType: { Kind: TypeKind.Delegate } type, Arguments: [_, var pointer] }
                when TraceProducer(pointer, Trace.SinglePointerUse) is IL.LdFtn { Method.IsStatic: false } function &&
                    type.GetDelegateInvokeMethod() is { } invoke && invoke.Parameters.Count == function.Method.Parameters.Count:
                // 这个指针只交给捕获 this 的构造器。空目标在构造时已经抛出 ArgumentException。
                // 开放实例的 Invoke 还显式接收 this，共用指针也可能被 calli 传入空接收者。
                (receiverOrigins ??= [])[function.EndILOffset] = ReceiverOrigin.ClosedDelegate;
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
