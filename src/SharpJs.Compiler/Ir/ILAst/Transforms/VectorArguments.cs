using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在模块内证明私有函数只借用向量，求所有实参共有的元素布局和长度下界。</summary>
/// <remarks>验证阶段登记的调用点必须全部出现在结构化树中。方法指针、动态入口和模块外引用已由调用方排除。
/// 只传递存储证明，不移动调用、实参或数组写入。按实参位置分别分析，不能把相邻的数组也当成借用。</remarks>
internal sealed class VectorArguments(AssemblySet set)
{
    private sealed class CandidateMethod(IEnumerable<IrParameter> parameters, HashSet<IrModuleCallTarget> sites)
    {
        internal readonly IrParameter[] Parameters = [.. parameters];
        internal readonly HashSet<IrModuleCallTarget> Remaining = new(sites, ReferenceEqualityComparer.Instance);
        internal readonly List<(Body Owner, Instruction Call)> Calls = [];
        internal Body? Definition;
    }

    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), CandidateMethod> methods = [];
    internal bool IsEmpty => methods.Count == 0;

    internal void Candidate(LoadedAssembly image, MethodDefinitionHandle handle, IEnumerable<IrParameter> parameters,
        HashSet<IrModuleCallTarget> sites)
    {
        var arrays = parameters.Where(p => !p.IsByRef && TypeShapeInfo.IsSZArray(p.Type, out _)).ToArray();
        if (arrays.Length > 0 && sites.All(s => !s.IsCrossModule && !s.IsBoundary))
            methods.Add((image, handle), new(arrays, sites));
    }

    internal void Observe(LoadedAssembly image, MethodDefinitionHandle handle, StructuredMethodIr function)
    {
        var body = new Body(function, this);
        if (methods.TryGetValue((image, handle), out var method)) method.Definition = body;
        body.Scan();
    }

    internal void Run()
    {
        HashSet<Body> changed = [];
        foreach (var ((image, _), method) in methods)
        {
            if (method.Definition is not { } body || method.Remaining.Count != 0 || method.Calls.Count == 0) continue;
            foreach (var parameter in method.Parameters)
            {
                var input = body.Function.Parameters[parameter.Index];
                if (input is not { StoreCount: 0, AddressCount: 0 } ||
                    !TypeShapeInfo.IsSZArray(parameter.Type, out var element)) continue;
                IrArrayLayout? layout = null;
                int minimum = int.MaxValue;
                foreach (var (caller, call) in method.Calls)
                {
                    if (parameter.Index >= call.Children.Length ||
                        caller.Source(call.Children[parameter.Index]) is not { } source ||
                        !FrameworkTypeInfo.SameType(set, image, element, source.Layout.Element) ||
                        layout != null && layout.Storage != source.Layout.Storage)
                    {
                        layout = null;
                        break;
                    }
                    layout = source.Layout;
                    minimum = Math.Min(minimum, source.Minimum);
                }
                if (layout == null || !body.Borrow(input, layout, minimum)) continue;
                changed.Add(body);
                foreach (var (caller, call) in method.Calls)
                {
                    caller.Borrow(call, parameter.Index, layout);
                    changed.Add(caller);
                }
            }
        }
        foreach (var body in changed) body.Apply();
    }

    private sealed class Body(StructuredMethodIr function, VectorArguments group) : LexicalFlowVisitor
    {
        private readonly Dictionary<ILVariable, int> uses = [];
        private readonly Dictionary<ILVariable, int> elementAddresses = [];
        private readonly Dictionary<ILVariable, List<(List<StLoc> Stores, StLoc Address)>> addresses = [];
        private readonly List<Action> edits = [];
        private readonly LocalArrayAccess arrays = new(function);
        internal StructuredMethodIr Function => function;

        internal void Scan() => Visit(function.Body, Root);

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            foreach (var store in stores)
                if (store.Value is Instruction { Operation: BoundArrayElemRef, Children: [LdLoc { IsAddress: false,
                    Variable: { Kind: VariableKind.Parameter } parameter }, _] })
                {
                    if (!addresses.TryGetValue(parameter, out var list)) addresses.Add(parameter, list = []);
                    list.Add((stores, store));
                }
            base.VisitStores(stores, scope);
        }

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region) Visit(region.Body, scope);
            foreach (var child in instruction.Children) Read(child, scope);
            if (instruction is Instruction { Operation: BoundCall { DispatchSlot: null, SpreadLast: false,
                    Target: IrModuleCallTarget target } } call &&
                group.methods.TryGetValue((target.Assembly, target.Handle), out var method))
            {
                method.Remaining.Remove(target);
                method.Calls.Add((this, call));
            }
            if (LocalArrayAccess.ElementAccess(instruction) && instruction.Children[0] is LdLoc { IsAddress: false } load)
                uses[load.Variable] = uses.GetValueOrDefault(load.Variable) + 1;
            if (instruction is Instruction { Operation: BoundArrayElemRef { CloneStruct: false },
                    Children: [LdLoc { IsAddress: false } array, _] })
                elementAddresses[array.Variable] = elementAddresses.GetValueOrDefault(array.Variable) + 1;
        }

        internal (IrArrayLayout Layout, int Minimum)? Source(ILInstruction value)
        {
            // 只借出未暴露的局部存储。另一读点若交给宿主，缓冲区可能已经被转移。
            if (value is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [var definition] } slot } &&
                slot.LoadCount == uses.GetValueOrDefault(slot) + elementAddresses.GetValueOrDefault(slot) + 1)
                value = definition.Value;
            else if (LocalArrayAccess.EmptyLayout(value) is { } empty)
                return (empty, 0);
            if (value is not Instruction { Operation: BoundNewArray { Rank: 1, Layout.HasScalarElements: true } array } allocation)
                return null;
            return (array.Layout, array.InitializerCount > 0 ? array.InitializerCount :
                Math.Max(0, Int32Range.Of(allocation.Children[0])?.Min ?? 0));
        }

        internal bool Borrow(ILVariable input, IrArrayLayout layout, int minimum)
        {
            var cells = addresses.GetValueOrDefault(input);
            // 返回 ref 只把元素位置交给调用方。元素地址自己检查范围，可以保留该检查并省掉
            // 向量的身份登记。原生整数的内存解释仍要依赖登记的字节格式。
            int positions = elementAddresses.GetValueOrDefault(input);
            if (input.LoadCount != uses.GetValueOrDefault(input) + positions ||
                positions > (cells?.Count ?? 0) && layout.Storage.RequiresByteConversion) return false;
            if (cells != null)
            {
                List<Action> replacements = [];
                foreach (var (stores, address) in cells)
                {
                    if (Int32Range.Of(address.Value.Children[1]) is not { Min: >= 0 } index || index.Max >= minimum ||
                        CopyPropagation.BorrowElement(stores, address) is not { } replace) return false;
                    replacements.Add(replace);
                }
                edits.AddRange(replacements);
            }
            arrays.Parameter(input, layout, minimum);
            return true;
        }

        internal void Borrow(Instruction call, int index, IrArrayLayout layout)
        {
            // Empty 的缓存身份只有在所有使用点都不可能观察引用时才可消去。
            if (call.Children[index] is Instruction { Operation.RuntimeOperation: RuntimeOp.EmptyArray } empty)
            {
                var zero = new Instruction(new BoundLoadConst(StackType.Int32, 0), StackType.Int32, [], empty.Origin);
                empty.Rewrite(new BoundNewArray(1, layout), [zero]);
            }
            arrays.Borrow(call, 1, index);
        }

        internal void Apply()
        {
            if (edits.Count > 0)
            {
                foreach (var edit in edits) edit();
                new VariableAnalysis(function).Recount();
                new ILInlining.Neighbors(function, _ => false).Run();
                new VariableAnalysis(function).Recount();
                function.Temporaries.RemoveAll(v => v.LoadCount + v.StoreCount == 0);
            }
            arrays.Run();
            function.Complete(nameof(VectorArguments));
        }
    }
}
