using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在模块内按所有实参证明私有函数收到的 i4 表示，以及借用向量的元素布局和长度下界。</summary>
/// <remarks>验证阶段登记的调用点必须全部出现在结构化树中。方法指针、动态入口和模块外引用已由调用方排除。
/// 只传递存储证明，不移动调用、实参或数组写入。按实参位置分别分析，不能把相邻的数组也当成借用。</remarks>
internal sealed class DirectArguments(AssemblySet set)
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
        var inputs = parameters.Where(p => !p.IsByRef && (TypeShapeInfo.IsSZArray(p.Type, out _) ||
            p is { StackType: StackType.Int32, Marshal.Kind: Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 })).ToArray();
        if (inputs.Length > 0 && sites.All(s => !s.IsCrossModule && !s.IsBoundary))
            methods.Add((image, handle), new(inputs, sites));
    }

    internal void Observe(LoadedAssembly image, MethodDefinitionHandle handle, StructuredMethodIr function, bool export)
    {
        var body = new Body(function, this, export);
        if (methods.TryGetValue((image, handle), out var method)) method.Definition = body;
        body.Scan();
    }

    internal void Run(DirectCallFacts facts)
    {
        HashSet<Body> changed = [];
        foreach (var ((image, _), method) in methods)
        {
            if (method.Definition is not { } body || method.Remaining.Count != 0 || method.Calls.Count == 0) continue;
            foreach (var parameter in method.Parameters)
            {
                var input = body.Function.Parameters[parameter.Index];
                if (parameter.StackType == StackType.Int32)
                {
                    if (input is { AddressCount: 0, LoadCount: > 0 } &&
                        method.Calls.All(site => parameter.Index < site.Call.Children.Length))
                        facts.ObserveInput(input, method.Calls.Select(site =>
                            (site.Owner.Function, site.Owner.Export, site.Call.Children[parameter.Index])));
                    continue;
                }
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

    private sealed class Body(StructuredMethodIr function, DirectArguments group, bool export) : VectorBorrowing(function)
    {
        internal bool Export => export;

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            base.Read(instruction, scope);
            if (instruction is Instruction { Operation: BoundCall { DispatchSlot: null, SpreadLast: false,
                    Target: IrModuleCallTarget target } } call &&
                group.methods.TryGetValue((target.Assembly, target.Handle), out var method))
            {
                method.Remaining.Remove(target);
                method.Calls.Add((this, call));
            }
        }
    }
}
