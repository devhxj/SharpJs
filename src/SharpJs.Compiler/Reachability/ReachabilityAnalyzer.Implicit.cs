using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

/// <summary>JSON 发射所需的属性名和 getter 槽。Boolean 指示发射器按布尔值写出该结果。</summary>
internal sealed record JsonGetter(string Name, string Method, bool Boolean);

public static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly Dictionary<string, List<JsonGetter>> _jsonGetters = new(StringComparer.Ordinal);
        private readonly HashSet<string> _equalityTypes = new(StringComparer.Ordinal);
        private readonly HashSet<string> _fieldEquality = new(StringComparer.Ordinal);

        /// <summary>从框架调用的封闭签名发现用户代码中没有直接调用点的回调。</summary>
        /// <remarks>调用方先检查引用程序集。字典只用键参与相等比较，LINQ 和元组还需检查方法实参。</remarks>
        private void DiscoverImplicitCalls(TypeInfo parent, string name, string declaration, MethodSignature<TypeInfo> signature,
            Instantiation site, ModuleRecord module)
        {
            if (MethodDispatch.ConfiguredOperation(parent, name, signature) != null)
                RecordVirtualSlot(MethodDispatch.AsyncDeclaration(set, parent.Args[0], name));

            var definition = parent.DefinitionName;
            if (site.MethodArgs is [var root] && Bindings.WhiteList.Runtime.CilCalls.TryGetValue(declaration, out var intrinsic)
                && intrinsic.Operation == Ir.RuntimeOp.BclJsonSerialize)
                DiscoverJson(root, module);
            else if (definition is "System.Collections.Generic.EqualityComparer`1" or
                "System.Collections.Generic.Dictionary`2" or "System.Collections.Generic.HashSet`1" &&
                site.TypeArgs is [var key, ..])
                DiscoverEquality(key, module);
            else if (NullableTypeInfo.IsStaticHelper(parent) || definition == typeof(Enumerable).FullName ||
                FrameworkTypeInfo.IsValueTuple(parent))
                foreach (var argument in site.MethodArgs.Concat(site.TypeArgs)) DiscoverEquality(argument, module);
        }

        private MethodDispatch.Owner? UserType(TypeInfo type)
        {
            if (type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var assembly, out var handle) ||
                FrameworkAssembly.IsFramework(assembly.Name)) return null;
            return new MethodDispatch.Owner(assembly, handle, new(type.Args, []));
        }

        /// <summary>为运行时 $equals 桥选择 IEquatable&lt;T&gt; 的实现或 Equals(object) 重写，结构体可回退到逐字段比较。</summary>
        private void DiscoverEquality(TypeInfo type, ModuleRecord module)
        {
            if (FrameworkTypeInfo.IsValueTuple(type))
                foreach (var argument in type.Args) DiscoverEquality(argument, module);
            if (UserType(type) is not { } owner || !_equalityTypes.Add(owner.ClassName)) return;
            var implementation = MethodDispatch.ImplicitCallback(set, _formatter, owner, typeof(IEquatable<>),
                nameof(object.Equals), type);
            if (implementation == null)
            {
                foreach (var method in owner.Definition.GetMethods())
                {
                    var candidate = new MethodDispatch.Method(owner, method);
                    if (!candidate.Overrides || candidate.Name != nameof(object.Equals)) continue;
                    var signature = candidate.Definition.DecodeSignature(_formatter, owner.Inst);
                    if (signature is not { Header.IsInstance: true, GenericParameterCount: 0, ReturnType.Display: "bool",
                        ParameterTypes: [{ Display: "object" }] }) continue;
                    implementation = candidate;
                    break;
                }
            }
            if (implementation is { } callback)
            {
                EnqueueMethod(ResolvedMethod.From(callback), "equality", module);
                _bridges.Add(new InterfaceBridge(owner.ClassName, "$equals", callback.Slot(set, _formatter), 1, null));
                return;
            }
            // ValueType.Equals compares the instance fields when a struct
            // supplies neither IEquatable<T> nor its own Equals(object).
            if (!TypeFacts.IsStructType(set, type, _formatter)) return;
            _fieldEquality.Add(owner.ClassName);
            foreach (var fieldHandle in owner.Definition.GetFields())
            {
                var field = owner.Assembly.Metadata.GetFieldDefinition(fieldHandle);
                if ((field.Attributes & System.Reflection.FieldAttributes.Static) == 0)
                    DiscoverEquality(field.DecodeSignature(_formatter, owner.Inst), module);
            }
        }

        /// <summary>从派生类向基类收集公开实例属性，保留同名属性中最派生的 getter。</summary>
        private void DiscoverJson(TypeInfo type, ModuleRecord module)
        {
            if (type.Source == TypeSource.Other && type.Args is [var element])
            {
                DiscoverJson(element, module);
                return;
            }
            if (UserType(type) is not { } root) return;
            // 先登记再递归到属性类型，允许对象图包含自身或相互引用。
            var getters = new List<JsonGetter>();
            if (!_jsonGetters.TryAdd(root.ClassName, getters)) return;
            MarkTypeInfo(type, root.Assembly.Metadata, module);
            foreach (var owner in root.Hierarchy(set, _formatter))
            {
                var metadata = owner.Assembly.Metadata;
                foreach (var property in owner.Definition.GetProperties())
                {
                    var row = metadata.GetPropertyDefinition(property);
                    var getter = row.GetAccessors().Getter;
                    if (getter.IsNil) continue;
                    var method = new MethodDispatch.Method(owner, getter);
                    if ((method.Definition.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public) continue;
                    var signature = method.Definition.DecodeSignature(_formatter, owner.Inst);
                    if (!signature.Header.IsInstance || !signature.ParameterTypes.IsEmpty) continue;
                    var name = metadata.GetString(row.Name);
                    if (getters.Any(g => g.Name == name)) continue;
                    getters.Add(new(name, method.Slot(set, _formatter), signature.ReturnType.Display == "bool"));
                    EnqueueMethod(ResolvedMethod.From(method), "json", module);
                    DiscoverJson(signature.ReturnType, module);
                }
            }
        }

        private void EnqueueAsyncStateMachine(TypeInfo smType, MetadataReader metadata, ModuleRecord module)
        {
            MarkTypeInfo(smType, metadata, module);
            if (DefinitionOf(smType, metadata) is not { } smDef) return;
            var smInst = new Instantiation(smType.Args, []);
            if (enableRta) AllocateType(smDef.Assembly, smDef.Handle, smInst, module);
            // 构建器只隐式调用 IAsyncStateMachine.MoveNext；同名辅助方法和其他接口成员仍需真实调用点。
            var owner = new MethodDispatch.Owner(smDef.Assembly, smDef.Handle, smInst);
            if (MethodDispatch.ImplicitCallback(set, _formatter, owner, typeof(System.Runtime.CompilerServices.IAsyncStateMachine),
                nameof(System.Runtime.CompilerServices.IAsyncStateMachine.MoveNext)) is { } callback)
                EnqueueMethod(ResolvedMethod.From(callback), "async-sm", module);
        }

        private bool IsIteratorImplementation(MethodItem item, ResolvedMethod target)
        {
            var metadata = item.Assembly.Metadata;
            var method = metadata.GetMethodDefinition(item.Handle);
            if (method.GetGenericParameters().Count != 0) return false;
            var result = method.DecodeSignature(_formatter, item.Inst).ReturnType;
            if (SuspensionShape.Classify(result).Kind is not (StateMachineKind.Iterator or StateMachineKind.AsyncIterator))
                return false;
            // 返回协议只能筛出候选。特性里的 System.Type 使用反射嵌套名，须与实际构造的类型一致。
            foreach (var handle in method.GetCustomAttributes())
            {
                var attr = metadata.GetCustomAttribute(handle);
                if (Ir.StateMachineAdoption.AttributeTypeName(metadata, attr.Constructor) is not
                    (Ir.StateMachineAdoption.IteratorAttribute or Ir.StateMachineAdoption.AsyncIteratorAttribute)) continue;
                var blob = metadata.GetBlobReader(attr.Value);
                if (blob.RemainingBytes >= 3 && blob.ReadUInt16() == 1 &&
                    blob.ReadSerializedString() == item.Assembly.TypeName(target.DeclaringType).Replace('/', '+'))
                    return true;
            }
            return false;
        }
    }
}
