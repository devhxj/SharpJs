using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Reachability;

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly HashSet<string> _dynamicNames = new(StringComparer.Ordinal);
        private readonly HashSet<string> _dynamicTypes = new(StringComparer.Ordinal);
        private readonly HashSet<MethodItem> _dynamicSites = [];

        /// <summary>从 ILSpy 恢复的动态调用点提取候选名，再与本轮可达类型匹配。</summary>
        /// <remarks>IL 只引用 binder 工厂。已解析的调用点可清空，名称和静态目标必须保留给后续发现的类型。</remarks>
        private void DiscoverDynamicMembers()
        {
            if (_dynamicSites.Count > 0)
            {
                using var session = new Ir.ILAstSession(set, execution: true);
                foreach (var site in _dynamicSites)
                {
                    var tree = session.Read(site.Assembly, site.Handle);
                    if (tree.Function == null) continue;
                    foreach (var node in tree.Function.Descendants)
                    {
                        switch (node)
                        {
                            case ICSharpCode.Decompiler.IL.DynamicInvokeConstructorInstruction ctor:
                                _dynamicTypes.Add(ctor.Type.ReflectionName.Replace('+', '/'));
                                break;
                            case ICSharpCode.Decompiler.IL.DynamicInvokeMemberInstruction invoke:
                                _dynamicNames.Add(invoke.Name);
                                if (invoke.StaticTargetType != null)
                                    _dynamicTypes.Add(invoke.StaticTargetType.ReflectionName.Replace('+', '/'));
                                break;
                            case ICSharpCode.Decompiler.IL.DynamicGetMemberInstruction get: _dynamicNames.Add("get_" + get.Name); break;
                            case ICSharpCode.Decompiler.IL.DynamicSetMemberInstruction put: _dynamicNames.Add("set_" + put.Name); break;
                            case ICSharpCode.Decompiler.IL.DynamicGetIndexInstruction: _dynamicNames.Add("get_Item"); break;
                            case ICSharpCode.Decompiler.IL.DynamicSetIndexInstruction: _dynamicNames.Add("set_Item"); break;
                            case ICSharpCode.Decompiler.IL.DynamicIsEventInstruction ev:
                                _dynamicNames.Add("add_" + ev.Name);
                                _dynamicNames.Add("remove_" + ev.Name);
                                break;
                        }
                    }
                }
                _dynamicSites.Clear();
            }
            // 入队静态方法可能补登记声明类型。本轮使用快照，新类型留给下一轮。
            foreach (var type in _types.Values.ToArray())
            {
                var assembly = type.Assembly;
                if (FrameworkAssembly.IsFramework(assembly.Name) || _moduleByType.ContainsKey((set.IndexOf(assembly), type.Token))) continue;
                var metadata = assembly.Metadata;
                var inst = new Instantiation(type.TypeArgs, []);
                var registration = _dynamicTypes.Contains(type.DisplayName);
                foreach (var handle in metadata.GetTypeDefinition(type.Handle).GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    if (method.RelativeVirtualAddress == 0 || method.GetGenericParameters().Count != 0 ||
                        (method.Attributes & System.Reflection.MethodAttributes.MemberAccessMask) != System.Reflection.MethodAttributes.Public)
                        continue;
                    var name = metadata.GetString(method.Name);
                    if (name == ".ctor" ? !registration : !_dynamicNames.Contains(name)) continue;
                    EnqueueMethod(new ResolvedMethod(assembly, handle, inst, type.Handle), "dynamic", modules[0]);
                }
            }
        }
    }
}
