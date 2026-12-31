using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        private readonly Dictionary<MethodItem, TaskSites> _taskSites = [];
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> _escapedTaskMethods = [];
        // 同一 MoveNext 定义会被多个泛型实例复用，必须沿闭合后的状态机找回原方法的形参。
        private readonly Dictionary<ResolvedMethod, MethodItem> _asyncEntries = [];

        private sealed class TaskSites
        {
            internal readonly Dictionary<int, TaskEffect> Effects = [];
            internal readonly Dictionary<int, ResolvedMethod> Helpers = [];
            internal readonly List<(int Offset, string Signature)> Results = [];
        }

        private TaskSites Sites(MethodItem item)
        {
            if (!_taskSites.TryGetValue(item, out var sites)) _taskSites.Add(item, sites = new());
            return sites;
        }

        /// <summary>仅私有非虚方法能从全部直接调用者继承完成事实。取址、表达式树等间接
        /// 入口无法枚举实际传入的任务，即使另有受保护的直接调用也必须从未知状态开始。</summary>
        private void RecordTaskCall(MethodItem caller, ResolvedMethod target, RawCall call, CallSite site)
        {
            if (caller.Assembly != target.Assembly || call.Signature.ParameterTypes.IsEmpty) return;
            var attributes = target.Declaration.Definition.Attributes;
            if ((attributes & (MethodAttributes.MemberAccessMask | MethodAttributes.Virtual | MethodAttributes.SpecialName)) !=
                MethodAttributes.Private) return;
            if (site.OpCode is not (ILOpCode.Call or ILOpCode.Callvirt) || site.Offset is not int offset)
            {
                _escapedTaskMethods.Add((target.Assembly, target.Handle));
                return;
            }
            foreach (var parameter in call.Signature.ParameterTypes)
                if (SuspensionShape.Classify(parameter).IsTask)
                {
                    Sites(caller).Helpers.Add(offset, target);
                    break;
                }
        }

        /// <summary>按真实的白名单命中记录站点。与框架 API 同名的用户方法不能产生事实。</summary>
        private void RecordTaskEffect(MethodItem item, CallSite site, BindingEntry binding, string signature)
        {
            var effect = binding.ExtraArguments.CompletionEffect(binding.RuntimeOperation);
            if (effect == TaskEffect.None) return;
            var sites = Sites(item);
            if (effect == TaskEffect.ReadResult) sites.Results.Add((site.Offset ?? -1, signature));
            if (site.Offset is not { } offset || site.OpCode is not (ILOpCode.Call or ILOpCode.Callvirt or ILOpCode.Newobj))
                return;
            sites.Effects.Add(offset, effect);
        }

        /// <summary>所有委托取址和状态机入口到齐后再校验。恢复视图只提供控制流，
        /// 任务身份仍须回到原始 MoveNext 中已解析的成员，无法证明的读取一律报告。</summary>
        private void VerifyTaskResults()
        {
            if (!_taskSites.Values.Any(s => s.Results.Count != 0)) return;
            var callbacks = ContinuationTargets();
            var methods = new Dictionary<ResolvedMethod, TaskFlow>();
            var checks = new List<(MethodItem Item, TaskFlow Flow, TaskSites Sites)>();
            TaskFlow Flow(ResolvedMethod target)
            {
                if (!methods.TryGetValue(target, out var flow))
                    methods.Add(target, flow = new() { Escapes = _escapedTaskMethods.Contains((target.Assembly, target.Handle)) });
                return flow;
            }

            foreach (var (item, sites) in _taskSites)
            {
                if (sites.Results.Count == 0 && sites.Helpers.Count == 0) continue;
                var original = session.BorrowInput(item.Assembly, item.Handle, item.Inst).Tree;
                var owner = item;
                RecoveredStateMachine? recovered = null;
                if (_asyncEntries.TryGetValue(new(item.Assembly, item.Handle, item.Inst, item.DeclaringType), out var entry) &&
                    entry.Assembly == item.Assembly &&
                    StateMachineDeclaration.Read(item.Assembly, entry.Handle, _formatter) is { Kind: StateMachineKind.Async } machine &&
                    machine.Type == item.DeclaringType &&
                    session.RecoverStateMachine(item.Assembly, entry.Handle, machine) is { } body && body.MoveNext == item.Handle)
                {
                    recovered = body;
                    owner = entry;
                }
                var flow = Flow(new(owner.Assembly, owner.Handle, owner.Inst, owner.DeclaringType));
                var calls = sites.Helpers.ToDictionary(p => p.Key, p => Flow(p.Value).RegisterCall());
                var proof = new TaskCompletionProof(original, recovered, sites.Effects, flow, calls);
                proof.Project(callbacks.Contains((owner.Assembly, owner.Handle)));
                if (sites.Results.Count > 0) checks.Add((item, flow, sites));
            }

            TaskFlow.Solve(methods.Values);
            foreach (var (item, flow, sites) in checks)
            {
                foreach (var (offset, signature) in sites.Results)
                {
                    if (flow.IsProven(offset)) continue;
                    string location = offset < 0 ? "" : $" IL_{offset:X4}";
                    diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"{item.Assembly.MethodDisplayName(item.Handle, _formatter, item.Inst)}{location} {signature} — {TaskFacts.Reason}"));
                }
                // 发射依赖还可能扩大闭包。保留读取站点，使新增的调用者也参与下一次求交。
            }
        }

        private HashSet<(LoadedAssembly, MethodDefinitionHandle)> ContinuationTargets()
        {
            var callbacks = new HashSet<(LoadedAssembly, MethodDefinitionHandle)>();
            foreach (var (item, sites) in _taskSites)
            {
                if (!sites.Effects.ContainsValue(TaskEffect.Continuation)) continue;
                var tree = session.BorrowInput(item.Assembly, item.Handle, item.Inst).Tree;
                if (tree.Function == null) continue;
                foreach (var call in tree.Function.Descendants.OfType<IL.CallInstruction>())
                {
                    if (!tree.OriginalRanges.TryGetValue(call, out var range) ||
                        sites.Effects.GetValueOrDefault(range.Start) != TaskEffect.Continuation ||
                        call.Arguments is not [_, var callback, ..]) continue;
                    if (TaskCompletionProof.InlineCallback(callback) is { } method &&
                        method.MetadataToken.Kind == HandleKind.MethodDefinition &&
                        ILSpyImageResolver.Matches(method.ParentModule?.MetadataFile, item.Assembly))
                        callbacks.Add((item.Assembly, (MethodDefinitionHandle)method.MetadataToken));
                }
            }
            return callbacks;
        }
    }
}
