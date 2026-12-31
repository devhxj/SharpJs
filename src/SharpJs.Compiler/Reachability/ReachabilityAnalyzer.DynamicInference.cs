using System.Collections.Immutable;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        private readonly Dictionary<DynamicRequest, List<(MethodItem Site, IL.DynamicInvokeMemberInstruction Invoke)>> _inferenceSites = [];
        private readonly List<(MethodDispatch.Owner Owner, DynamicRequest Request, MethodDefinitionHandle Handle,
            int Arity, ImmutableArray<TypeInfo> Parameters, DynamicCallLayout? Layout)> _inferenceCandidates = [];
        private readonly HashSet<(ResolvedMethod Method, DynamicInference Inference, TypeInfo? Caller, DynamicCallLayout? Layout)> _inferredMethods = [];

        // dynamic 形参在 CIL 中只剩 object。登记调用边，不为普通程序遍历第二遍方法树。
        // 同一方法体可能以多个泛型实例运行，追溯实参时必须切换回调用者的闭合上下文。
        private readonly Dictionary<ResolvedMethod, List<(MethodItem Caller, ILAstMethodResult Tree, int End)>> _argumentSources = [];

        private void RecordArgumentSources(MethodItem caller, ResolvedMethod target, RawCall call, ILAstMethodResult tree, int end)
        {
            if (FrameworkAssembly.IsFramework(target.Assembly) || bindings.IsProducer(target.Assembly) ||
                WebProjection.IsPlatform(target.Assembly)) return;
            foreach (var parameter in call.Signature.ParameterTypes)
            {
                if (!FrameworkTypeInfo.IsObject(set, caller.Assembly, parameter)) continue;
                if (!_argumentSources.TryGetValue(target, out var calls)) _argumentSources.Add(target, calls = []);
                calls.Add((caller, tree, end));
                return;
            }
        }

        /// <summary>按原始 IL 调用站点追溯装箱和构造来源。循环赋值和递归调用共享访问集合，null 不提供类型界。</summary>
        private IEnumerable<TypeInfo?> ArgumentSources(MethodItem site, IL.ILInstruction value)
        {
            var pending = new Stack<(MethodItem, IL.ILInstruction)>();
            var seen = new HashSet<(IL.ILInstruction, Instantiation)>();
            pending.Push((site, value));
            while (pending.TryPop(out var next))
            {
                var (caller, node) = next;
                if (!seen.Add((node, caller.Inst))) continue;
                if (node is IL.LdNull) { yield return null; continue; }
                if (node is IL.IfInstruction choice)
                {
                    pending.Push((caller, choice.FalseInst));
                    pending.Push((caller, choice.TrueInst));
                    continue;
                }
                if (node is IL.LdLoc { Variable: var variable })
                {
                    foreach (var store in variable.StoreInstructions.OfType<IL.StLoc>())
                        pending.Push((caller, store.Value));
                    if (variable is { Kind: IL.VariableKind.Parameter, Index: >= 0 } &&
                        _argumentSources.TryGetValue(new(caller.Assembly, caller.Handle, caller.Inst, caller.DeclaringType), out var calls))
                    {
                        foreach (var (parent, tree, end) in calls)
                        {
                            if (tree.Function == null) continue;
                            foreach (var call in tree.Function.Descendants.OfType<IL.CallInstruction>())
                            {
                                if ((tree.OriginalRanges.TryGetValue(call, out var range) ? range.End : call.EndILOffset) != end)
                                    continue;
                                int index = variable.Index.Value + (call is IL.NewObj || call.Method.IsStatic ? 0 : 1);
                                if (index < call.Arguments.Count) pending.Push((parent, call.Arguments[index]));
                            }
                        }
                    }
                    if (variable.StoreCount > 0) continue;
                }
                if (session.BorrowInput(caller.Assembly, caller.Handle, caller.Inst).Tree.Function?.Method is not { } method) continue;
                var type = node switch
                {
                    IL.Box box => box.Type,
                    IL.DynamicInvokeConstructorInstruction ctor => ctor.Type,
                    _ => node.InferType(method.Compilation)
                };
                if (type.Kind is TypeKind.Unknown or TypeKind.Null or TypeKind.Dynamic) continue;
                var closed = new ILSpySignature(set, caller.Inst).Close(type);
                if (NullableTypeInfo.TryGetUnderlying(set, closed, out var element))
                {
                    // 装箱后的 Nullable<T> 只有 null 和 T 两种运行时身份。
                    yield return null;
                    closed = element;
                }
                if (!FrameworkTypeInfo.IsObject(set, caller.Assembly, closed)) yield return closed;
            }
        }

        private IEnumerable<DynamicInference> InferenceInputs(MethodItem site, IL.DynamicInvokeMemberInstruction invoke,
            ImmutableArray<TypeInfo> parameters)
        {
            var types = new ILSpySignature(set, site.Inst);
            var inputs = new TypeInfo?[parameters.Length][];
            for (int i = 0; i < parameters.Length; i++)
            {
                if (!MethodInference.Participate(parameters[i])) continue;
                // ILSpy 从 Arguments 中移除了静态接收者，ArgumentInfo 仍保留它的 binder 标志。
                var info = invoke.ArgumentInfo[i + 1];
                var argument = invoke.Arguments[i + (invoke.StaticTargetType == null ? 1 : 0)];
                inputs[i] = info.HasFlag(IL.CSharpArgumentInfoFlags.UseCompileTimeType)
                    ? [types.Close(info.CompileTimeType)] : [.. ArgumentSources(site, argument).Distinct()];
                if (inputs[i].Length == 0) yield break;
            }

            // 每个闭合声明只保存参与推断的实参。按需枚举，避免同时分配所有组合的中间数组。
            var current = new TypeInfo?[parameters.Length];
            var indices = new int[parameters.Length];
            while (true)
            {
                for (int i = 0; i < parameters.Length; i++)
                    if (inputs[i] is { } choices) current[i] = choices[indices[i]];
                yield return new([.. current]);
                int next = indices.Length;
                while (--next >= 0)
                {
                    if (inputs[next] == null) continue;
                    if (++indices[next] < inputs[next].Length) break;
                    indices[next] = 0;
                }
                if (next < 0) yield break;
            }
        }

        private void DiscoverInferredMethods()
        {
            foreach (var (owner, request, handle, arity, parameters, layout) in _inferenceCandidates)
            foreach (var (site, invoke) in _inferenceSites[request])
            foreach (var input in InferenceInputs(site, invoke, parameters))
            {
                var inference = new MethodInference(set, _formatter, owner.Assembly, arity);
                var arguments = inference.Infer(parameters, input.Sources);
                if (arguments.IsEmpty) continue;
                var instance = new Instantiation(owner.Inst.TypeArgs, arguments);
                if (!_inferredMethods.Add((new(owner.Assembly, handle, instance, owner.Type), input, request.CallingContext, layout))) continue;

                // 没有为某个参数提供界不等于允许该参数通过。例：从第二个实参推得 T=int 后，
                // 第一个实参 null 仍不能传给 T。约束失败则留到重载选择之后处理。
                var closed = owner.Assembly.Metadata.GetMethodDefinition(handle).DecodeSignature(_formatter, instance);
                var projected = layout?.Project(closed.ParameterTypes) ?? closed.ParameterTypes;
                bool Applicable(int i)
                {
                    if (!MethodInference.Participate(parameters[i])) return true;
                    var parameter = projected[i];
                    return input.Sources[i] is { } source
                        ? TypeVariance.ImplicitArgument(set, _formatter, owner.Assembly, source, parameter)
                        : !TypeFacts.IsValueType(set, parameter, _formatter) || NullableTypeInfo.IsNullable(set, parameter);
                }
                if (Enumerable.Range(0, request.Arity).All(Applicable))
                    IncludeDynamic(owner, request, handle, instance, DynamicMemberKind.InferredMethod, layout, input);
            }
        }
    }
}
