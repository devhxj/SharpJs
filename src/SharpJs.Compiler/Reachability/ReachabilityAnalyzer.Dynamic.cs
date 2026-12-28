using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly HashSet<string> _dynamicNames = new(StringComparer.Ordinal);
        private readonly HashSet<string> _dynamicTypes = new(StringComparer.Ordinal);
        private readonly HashSet<(LoadedAssembly Assembly, MethodDefinitionHandle Method, string Type)> _registrations = [];
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> _dynamicMethods = [];

        /// <summary>同一方法可以多次引用 binder 工厂。每个定义只从已恢复的树中提取一次候选名。</summary>
        private void RecordDynamicSites(MethodItem site)
        {
            if (!_dynamicMethods.Add((site.Assembly, site.Handle)) ||
                session.BorrowInput(site.Assembly, site.Handle).Tree.Function is not { } function) return;

            // 动态构造和静态调用只携带类型标签，仍须让调用点依赖注册该类型的声明。
            void Register(string name)
            {
                _dynamicTypes.Add(name);
                _registrations.Add((site.Assembly, site.Handle, name));
            }
            foreach (var node in function.Descendants)
            {
                switch (node)
                {
                    case IL.DynamicInvokeConstructorInstruction ctor:
                        Register(ctor.Type.ReflectionName.Replace('+', '/'));
                        break;
                    case IL.DynamicInvokeMemberInstruction invoke:
                        _dynamicNames.Add(invoke.Name);
                        if (invoke.StaticTargetType != null)
                            Register(invoke.StaticTargetType.ReflectionName.Replace('+', '/'));
                        break;
                    case IL.DynamicGetMemberInstruction get: _dynamicNames.Add("get_" + get.Name); break;
                    case IL.DynamicSetMemberInstruction put: _dynamicNames.Add("set_" + put.Name); break;
                    case IL.DynamicGetIndexInstruction: _dynamicNames.Add("get_Item"); break;
                    case IL.DynamicSetIndexInstruction: _dynamicNames.Add("set_Item"); break;
                    case IL.DynamicIsEventInstruction ev:
                        _dynamicNames.Add("add_" + ev.Name);
                        _dynamicNames.Add("remove_" + ev.Name);
                        break;
                }
            }
        }

        private void DiscoverDynamicMembers()
        {
            // 入队静态方法可能补登记声明类型。本轮使用快照，新类型留给下一轮。
            foreach (var type in _types.Values.ToArray())
            {
                var assembly = type.Assembly;
                if (FrameworkAssembly.IsFramework(assembly) || _moduleByType.ContainsKey((set.IndexOf(assembly), type.Token))) continue;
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
