using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        /// <summary>按闭合类型实例去重。JS 在 class 声明时求值 extends，必须先发射可达的基类。</summary>
        private List<(ReachedType Type, string? BaseName)> OrderInternalTypes()
        {
            var byKey = new Dictionary<(int Assembly, int Token, string InstKey), ReachedType>();
            foreach (var type in reachability.Types)
            {
                if (FrameworkAssembly.IsFramework(type.Assembly))
                {
                    if (reachability.FrameworkBodies.HasOwner(type.Assembly, type.Handle, type.InstantiationKey))
                        byKey.TryAdd((set.IndexOf(type.Assembly), type.Token, type.InstantiationKey), type);
                    continue;
                }
                if (bindings.IsRuntimeInterceptedType(type.DisplayName, framework: false, type.Assembly.Name)) continue;
                if (frontend.Session.Records.Resolve(type.Assembly, type.Handle, formatter) != null) continue;
                if (WebProjection.IsHost(type.Assembly, type.Handle))
                {
                    if (type.Assembly.Metadata.GetTypeDefinition(type.Handle).GetMethods()
                        .Any(m => reachedPrivateMethods.Contains((type.Assembly, m))))
                        byKey.TryAdd((set.IndexOf(type.Assembly), type.Token, type.InstantiationKey), type);
                    continue;
                }
                var isInterface = TypeFacts.IsInterfaceDefinition(type.Assembly, type.Handle);
                if (reachability.IteratorImplementations is not null || isInterface)
                {
                    var name = TypePlan.InternalTypeJsName(type.Assembly, type.Handle, type.TypeArgs);
                    if (reachability.IteratorImplementations?.Contains(name) == true) continue;
                    if (isInterface &&
                        !reachability.DispatchBridges.Any(b => b.DefaultOwner == name) &&
                        reachability.StaticInterfaceTypes?.Contains(name) != true) continue;
                }
                if (TypeFacts.IsDelegateDefinition(set, type.Assembly, type.Handle, formatter)) continue;
                if (TypeShape.IsInlineArray(type.Assembly, type.Handle, formatter)) continue;
                var def = type.Assembly.Metadata.GetTypeDefinition(type.Handle);
                if (def.GetGenericParameters().Count > 0 && type.TypeArgs.IsDefaultOrEmpty) continue;
                if (TypeFacts.IsOpenGeneric(type.TypeArgs)) continue;
                var assembly = set.IndexOf(type.Assembly);
                if (catalog.ByType.ContainsKey((assembly, type.Token))) continue;
                byKey.TryAdd((assembly, type.Token, type.InstantiationKey), type);
            }

            var ordered = new List<(ReachedType Type, string? BaseName)>(byKey.Count);
            var visited = new HashSet<ReachedType>(ReferenceEqualityComparer.Instance);
            foreach (var type in byKey.Values.OrderBy(static t => t.Assembly.Name, StringComparer.Ordinal)
                .ThenBy(static t => t.DisplayName, StringComparer.Ordinal)
                .ThenBy(static t => t.InstantiationKey, StringComparer.Ordinal))
                Visit(type);
            return ordered;

            void Visit(ReachedType type)
            {
                if (!visited.Add(type)) return;
                string? baseName = null;
                if (TypeFacts.HasDirectBaseInSameSet(set, type.Assembly, type.Handle, formatter,
                    out var baseAsm, out var baseDef, out var baseArgs, type.TypeArgs, includeFramework: true) &&
                    (!FrameworkAssembly.IsFramework(baseAsm) ||
                     reachability.FrameworkBodies.HasLayout(baseAsm, baseDef, TypeArgumentKey(baseArgs))))
                {
                    var key = (set.IndexOf(baseAsm), MetadataTokens.GetToken(baseDef), TypeArgumentKey(baseArgs));
                    if (byKey.TryGetValue(key, out var baseType))
                    {
                        Visit(baseType);
                        baseName = TypePlan.InternalTypeJsName(baseAsm, baseDef, baseArgs);
                    }
                }
                else
                {
                    // 无托管布局的框架基类没有 JS 原型。第一层用户异常需要原生 Error 的内部槽，后代沿用用户继承链。
                    var parent = type.Assembly.Metadata.GetTypeDefinition(type.Handle).BaseType;
                    if (!parent.IsNil && bindings.IsExceptionBase(TokenResolver.TypeOf(type.Assembly, parent, formatter,
                        new(type.TypeArgs, [])))) baseName = nameof(Web.Error);
                }
                ordered.Add((type, baseName));
            }
        }

        private static string TypeArgumentKey(ImmutableArray<TypeInfo> args) =>
            args.IsDefaultOrEmpty ? string.Empty : new Instantiation(args, []).Key;
    }
}
