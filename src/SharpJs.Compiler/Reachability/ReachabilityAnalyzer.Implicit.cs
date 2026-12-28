using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

/// <summary>JSON 发射所需的属性名和 getter 槽。Boolean 指示发射器按布尔值写出该结果。</summary>
internal sealed record JsonGetter(string Name, string Method, bool Boolean);

/// <summary>按元数据声明顺序保存闭合字段。相等遍历全部字段，默认散列只尝试到第一个值类型字段。</summary>
/// <remarks>可达性和发射使用同一范围，JS 字段的排序不能改变用户重写被调用的顺序。</remarks>
internal sealed class StructComparison
{
    internal readonly record struct Field(string Name, TypeInfo Type, bool Copy);
    internal List<Field> Fields { get; } = [];
    internal bool Compare { get; set; }
    internal int HashCount { get; set; } = -1;
}

internal static partial class ReachabilityAnalyzer
{
    private sealed partial class State
    {
        private readonly Dictionary<string, List<JsonGetter>> _jsonGetters = new(StringComparer.Ordinal);
        private readonly HashSet<(string Class, bool ObjectComparison)> _equalityTypes = [];
        private readonly Dictionary<string, StructComparison> _structComparisons = new(StringComparer.Ordinal);

        /// <summary>从框架调用的封闭签名发现用户代码中没有直接调用点的回调。</summary>
        /// <remarks>自举导入所需的比较器由声明提供。此处只处理有独立调用点语义的语言协议。</remarks>
        private void DiscoverImplicitCalls(TypeInfo parent, string name, MethodSignature<TypeInfo> signature,
            Instantiation site, TypeInfo? receiver, ModuleRecord module)
        {
            if (MethodDispatch.ConfiguredOperation(parent, name, signature) != null)
                RecordVirtualSlot(MethodDispatch.AsyncDeclaration(set, parent.Args[0], name));

            if (MethodDispatch.Comparer(set, parent.Owner ?? module.Assembly, parent, name, signature) is { } comparer)
            {
                if (comparer.Operation == RuntimeOp.EqualityComparerHash) DiscoverHash(comparer.Element, module);
                if (comparer.Operation == RuntimeOp.EqualityComparerEquals) DiscoverEquality(comparer.Element, module);
                return;
            }
            if (NullableTypeInfo.IsStaticHelper(parent) && name == nameof(object.Equals) && site.MethodArgs is [var element])
                DiscoverEquality(element, module);
            var tuple = receiver != null && FrameworkTypeInfo.IsObject(set, module.Assembly, parent) ? receiver : parent;
            switch (MethodDispatch.TupleOperation(set, module.Assembly, tuple, name, signature))
            {
                case RuntimeOp.ValueEquals or RuntimeOp.ValueEqualsObject: DiscoverEquality(tuple, module); break;
                case RuntimeOp.ValueHash: DiscoverHash(tuple, module); break;
                case RuntimeOp.ValueToString: DiscoverText(tuple, module); break;
            }
        }

        private MethodDispatch.Owner? UserType(TypeInfo type)
        {
            if (type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var assembly, out var handle) ||
                FrameworkAssembly.IsFramework(assembly)) return null;
            return new MethodDispatch.Owner(assembly, handle, new(type.Args, []));
        }

        /// <summary>按声明的 T 选择强类型接口或对象虚槽，不能让派生类碰巧实现的其他接口接管调用。</summary>
        private void DiscoverEquality(TypeInfo type, ModuleRecord module, bool objectComparison = false)
        {
            if (NullableTypeInfo.TryGetUnderlying(set, type, out var element)) type = element;
            if (FrameworkTypeInfo.IsValueTuple(type))
            {
                foreach (var argument in type.Args) DiscoverEquality(argument, module);
                return;
            }
            var user = UserType(type);
            if (user is { } owner)
            {
                if (!_equalityTypes.Add((owner.ClassName, objectComparison))) return;
                if (!objectComparison && MethodDispatch.ImplicitCallback(set, _formatter, owner, typeof(IEquatable<>),
                    nameof(object.Equals), type, virtualDispatch: true) is { } contract)
                {
                    // 在同一继承链上可以分别实现 IEquatable<Base> 和 IEquatable<Derived>。
                    // 值类型没有派生类，只需一个无歧义的入口。
                    if (TypeFacts.IsValueType(set, type, _formatter))
                        EnqueueOverrideIfMatch(owner.Assembly, owner.Type, owner.Inst,
                            new(contract, "$equals", null, null), module);
                    else RecordVirtualSlot(contract, "$equals:" + TypeFacts.RuntimeTypeTag(type),
                        [new(owner.Assembly, owner.Type, false, type.Args)]);
                    return;
                }
            }
            RecordObjectCallback(type, RuntimeOp.ObjectEquals, module);
        }

        /// <summary>元组的每个分量和可空值的载荷都可能有自己的散列实现。</summary>
        private void DiscoverHash(TypeInfo type, ModuleRecord module)
        {
            if (NullableTypeInfo.TryGetUnderlying(set, type, out var element)) type = element;
            if (FrameworkTypeInfo.IsValueTuple(type))
            {
                foreach (var argument in type.Args.AsSpan(TypeFacts.TupleHashStart(type)..)) DiscoverHash(argument, module);
                return;
            }
            RecordObjectCallback(type, RuntimeOp.ObjectHash, module);
        }

        private void DiscoverText(TypeInfo type, ModuleRecord module)
        {
            if (NullableTypeInfo.TryGetUnderlying(set, type, out var element)) type = element;
            if (FrameworkTypeInfo.IsValueTuple(type))
            {
                foreach (var argument in type.Args) DiscoverText(argument, module);
                return;
            }
            RecordObjectCallback(type, RuntimeOp.ObjectString, module);
        }

        private readonly Dictionary<RuntimeOp, MethodDispatch.Method?> _objectSlots = [];

        private MethodDispatch.Method? ObjectSlot(RuntimeOp operation)
        {
            if (!_objectSlots.TryGetValue(operation, out var declaration))
                _objectSlots.Add(operation, declaration = MethodDispatch.ObjectSlot(set, _formatter, operation));
            return declaration;
        }

        /// <summary>比较器和字段可能通过基类、接口或 object 观察任意派生实现。复用常规的虚槽配对。</summary>
        private void RecordObjectCallback(TypeInfo type, RuntimeOp operation, ModuleRecord module)
        {
            if (ObjectSlot(operation) is not { } slot) return;
            var bridge = operation switch
            {
                RuntimeOp.ObjectEquals => "$objectEquals",
                RuntimeOp.ObjectHash => "$hashCode",
                RuntimeOp.ObjectString => "$objectString",
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };
            ReceiverLimit[]? sources = null;
            if (!FrameworkTypeInfo.IsObject(set, module.Assembly, type))
            {
                if (DefinitionOf(type, module.Assembly.Metadata) is not { } definition) return;
                var (assembly, handle) = definition;
                if (FrameworkAssembly.IsFramework(assembly) && !TypeFacts.IsInterfaceDefinition(assembly, handle) &&
                    (assembly.Metadata.GetTypeDefinition(handle).Attributes & System.Reflection.TypeAttributes.Sealed) != 0) return;
                // 值类型还可以来自字段默认值或在已有地址上调用 .ctor，没有独立的 newobj。
                if (TypeFacts.IsValueTypeDefinition(set, assembly, handle, _formatter))
                {
                    EnqueueOverrideIfMatch(assembly, handle, new(type.Args, []), new(slot, bridge, null, operation), module);
                    return;
                }
                sources = [new(assembly, handle, false, type.Args)];
            }
            RecordVirtualSlot(slot, bridge, sources, operation);
        }

        /// <summary>字段相等遵循对象槽。默认散列跳过空引用，但 Nullable 本身是值字段，即使无值也会结束查找。</summary>
        private void DiscoverStructComparison(MethodDispatch.Owner owner, RuntimeOp operation, ModuleRecord module)
        {
            if (!_structComparisons.TryGetValue(owner.ClassName, out var plan))
            {
                plan = new();
                _structComparisons.Add(owner.ClassName, plan);
                var metadata = owner.Assembly.Metadata;
                foreach (var handle in owner.Definition.GetFields())
                {
                    var field = metadata.GetFieldDefinition(handle);
                    if ((field.Attributes & System.Reflection.FieldAttributes.Static) != 0) continue;
                    var type = field.DecodeSignature(_formatter, owner.Inst);
                    plan.Fields.Add(new(metadata.GetString(field.Name), type, TypeFacts.NeedsValueCopy(set, type, _formatter)));
                }
            }
            // 在递归登记前写入状态，字段引用的类可能再次引出本类型的对象槽。
            if (operation == RuntimeOp.ObjectEquals && !plan.Compare)
            {
                plan.Compare = true;
                foreach (var field in plan.Fields) DiscoverEquality(field.Type, module, objectComparison: true);
            }
            if (operation == RuntimeOp.ObjectHash && plan.HashCount < 0)
            {
                var firstValue = plan.Fields.FindIndex(f => TypeFacts.IsValueType(set, f.Type, _formatter));
                plan.HashCount = firstValue < 0 ? plan.Fields.Count : firstValue + 1;
                for (int i = 0; i < plan.HashCount; i++) DiscoverHash(plan.Fields[i].Type, module);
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

        private void EnqueueAsyncStateMachine(MethodDispatch.BuilderCallback callback, MetadataReader metadata, ModuleRecord module)
        {
            if (callback.Receiver is not { } smType) return;
            MarkTypeInfo(smType, metadata, module);
            if (callback.Target is not { } target) return;
            if (TypeFacts.IsInterfaceDefinition(target.Owner.Assembly, target.Owner.Type))
            {
                RecordVirtualSlot(target);
                return;
            }
            // 值类型状态机通常由 initobj 初始化，没有可供 RTA 发现的 newobj。
            if (DefinitionOf(smType, metadata) is { } smDef)
                AllocateType(smDef.Assembly, smDef.Handle, new(smType.Args, []), module);
            EnqueueMethod(ResolvedMethod.From(target), "async-sm", module);
        }

        private bool ProcessIterator(MethodItem item, ResolvedMethod target)
        {
            var metadata = item.Assembly.Metadata;
            var method = metadata.GetMethodDefinition(item.Handle);
            if (method.GetGenericParameters().Count != 0) return false;
            var kind = SuspensionShape.Classify(method.DecodeSignature(_formatter, item.Inst).ReturnType).Kind;
            if (kind is not (StateMachineKind.Iterator or StateMachineKind.AsyncIterator) ||
                StateMachineDeclaration.Read(item.Assembly, item.Handle, _formatter) is not { } machine ||
                machine.Kind != kind || machine.Type != target.DeclaringType) return false;
            // 只沿恢复正文中的调用展开。状态机本身的构造、字段与合成跳转不会进入模块图。
            if (kind == StateMachineKind.Iterator &&
                session.Iterator(item.Assembly, item.Handle, machine) is { Regions.Count: > 0 } iterator)
            {
                var members = session.Members(item.Assembly, machine.Type, target.Inst, _formatter);
                foreach (var region in iterator.Regions)
                {
                    var part = new MethodItem(item.Assembly, region.Method, machine.Type, target.Inst, item.Module);
                    var input = session.BorrowInput(part.Assembly, part.Handle);
                    foreach (var site in region.Sites.Values.Where(s => s.HasToken).DistinctBy(site => site.Offset))
                        FollowReference(part, members, input, site);
                }
            }
            return true;
        }
    }
}
