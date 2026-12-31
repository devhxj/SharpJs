using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using MethodAttributes = System.Reflection.MethodAttributes;

namespace SharpJs.Compiler.Reachability;

/// <summary>JSON 可见的 CLR 属性名、已分派 getter 和该属性的标量边界表示。</summary>
internal sealed record JsonGetter(string Name, string Method, MarshalSpec Result);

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
    internal sealed partial class State
    {
        private readonly HashSet<TypeInfo> _jsonTypes = [];
        private readonly Dictionary<string, List<JsonGetter>> _jsonGetters = new(StringComparer.Ordinal);
        private readonly HashSet<(string Class, bool ObjectComparison)> _equalityTypes = [];
        private readonly Dictionary<string, TypeInfo> _comparisonPayloads = new(StringComparer.Ordinal);
        private readonly Dictionary<string, TypeInfo> _objectComparerTypes = new(StringComparer.Ordinal);
        private readonly Dictionary<RuntimeOp, ModuleRecord> _objectComparerUses = [];
        private readonly Dictionary<string, (TypeInfo Type, ModuleRecord Module)> _comparisonInputs = new(StringComparer.Ordinal);
        private readonly Dictionary<string, StructComparison> _structComparisons = new(StringComparer.Ordinal);
        private readonly List<TypeInfo> _keyUses = [];
        private readonly List<(TypeInfo Element, MethodDispatch.ComparerSlots Slots)> _storedComparers = [];

        /// <summary>仅当闭合键存在查找或写入时，才让保存的比较器参与虚分派。工厂和消费点可以按任意顺序到达。</summary>
        private void RecordKeyUse(TypeInfo element, LoadedAssembly from)
        {
            if (_keyUses.Any(key => FrameworkTypeInfo.SameType(set, from, key, element))) return;
            _keyUses.Add(element);
            foreach (var (key, slots) in _storedComparers)
                if (FrameworkTypeInfo.SameType(set, from, key, element)) RecordKeySlots(slots);
        }

        /// <summary>通过集合接口操作字典时用 K 查桶，再按 V 比较。普通序列仍按整个元素查找。</summary>
        /// <remarks>只有可能委托给源集合的操作才需要这些回调。显式比较器重载和以键值对为键的集合
        /// 都不能让字典的 K 或 V 额外进入调用闭包。</remarks>
        private void DiscoverCollectionKey(TypeInfo element, TypeInfo source, ModuleRecord module)
        {
            RecordKeyUse(element, module.Assembly);
            if (!FrameworkTypeInfo.IsKeyValuePair(set, module.Assembly, element) ||
                source.Args is not [var input] || !FrameworkTypeInfo.SameType(set, module.Assembly, input, element) ||
                !(FrameworkTypeInfo.IsCoreIdentity(set, module.Assembly, source, typeof(ICollection<>).FullName!) ||
                  FrameworkTypeInfo.IsCoreIdentity(set, module.Assembly, source, typeof(IEnumerable<>).FullName!))) return;

            var key = element.Args[0];
            RecordKeyUse(key, module.Assembly);
            RecordComparisonInput(key, module);
            DiscoverEquality(key, module);
            DiscoverHash(key, module);
            DiscoverEquality(element.Args[1], module);
        }

        private void RecordStoredComparer(TypeInfo element, MethodDispatch.ComparerSlots slots, LoadedAssembly from)
        {
            if (_storedComparers.Any(row => FrameworkTypeInfo.SameType(set, from, row.Element, element))) return;
            _storedComparers.Add((element, slots));
            if (_keyUses.Any(key => FrameworkTypeInfo.SameType(set, from, key, element))) RecordKeySlots(slots);
        }

        private void RecordKeySlots(MethodDispatch.ComparerSlots slots)
        {
            RecordVirtualSlot(slots.Equality);
            RecordVirtualSlot(slots.Hash);
        }

        /// <summary>从框架调用的封闭签名发现用户代码中没有直接调用点的回调。</summary>
        /// <remarks>自举导入所需的比较器由声明提供。此处只处理有独立调用点语义的语言协议。</remarks>
        private void DiscoverImplicitCalls(TypeInfo parent, string name, MethodSignature<TypeInfo> signature,
            Instantiation site, TypeInfo? receiver, ModuleRecord module)
        {
            if (MethodDispatch.ConfiguredOperation(parent, name, signature) != null)
                RecordVirtualSlot(MethodDispatch.AsyncDeclaration(set, parent.Args[0], name));

            if (NullableTypeInfo.IsStaticHelper(parent) && name == nameof(object.Equals) && site.MethodArgs is [var element])
                DiscoverEquality(element, module);
            var value = receiver != null && FrameworkTypeInfo.IsObject(set, module.Assembly, parent) ? receiver : parent;
            switch (MethodDispatch.ComponentOperation(set, module.Assembly, value, name, signature))
            {
                case RuntimeOp.ValueEquals or RuntimeOp.ValueEqualsObject: DiscoverEquality(value, module); break;
                case RuntimeOp.ValueHash: DiscoverHash(value, module); break;
                case RuntimeOp.ValueToString: DiscoverText(value, module); break;
            }
        }

        private MethodDispatch.Owner? UserType(TypeInfo type)
        {
            if (type.Owner == null || !TypeFacts.TryResolve(set, type.Owner, type, out var assembly, out var handle) ||
                FrameworkAssembly.IsFramework(assembly)) return null;
            return new MethodDispatch.Owner(assembly, handle, new(type.Args, []));
        }

        /// <summary>非泛型比较器的 object 参数不包含 T。只有工厂与相应消费点同时可达时才需要 T 的回调。</summary>
        private void RecordObjectComparerType(TypeInfo type)
        {
            if (NullableTypeInfo.TryGetUnderlying(set, type, out var underlying)) type = underlying;
            if (!_objectComparerTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type)) return;
            foreach (var (operation, module) in _objectComparerUses) DiscoverObjectComparison(type, operation, module);
        }

        private void RecordObjectComparerUse(RuntimeOp operation, ModuleRecord module)
        {
            if (!_objectComparerUses.TryAdd(operation, module)) return;
            foreach (var type in _objectComparerTypes.Values) DiscoverObjectComparison(type, operation, module);
        }

        private void DiscoverObjectComparison(TypeInfo type, RuntimeOp operation, ModuleRecord module)
        {
            // 拆箱前执行与 isinst 相同的检查。程序可能只在非泛型接口内观察到这个类型。
            _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(type), type);
            if (DefinitionOf(type, module.Assembly.Metadata) is { } tested)
                CheckShape(tested.Assembly, tested.Handle, observation: operation.ToString());
            if (operation == RuntimeOp.ValueEquals) DiscoverEquality(type, module);
            else DiscoverHash(type, module);
        }

        /// <summary>工厂可以通过逆变接口接收更窄的实参。到达顺序不影响闭包，只为实际比较的引用配对。</summary>
        /// <remarks>例如 EqualityComparer&lt;object&gt; 用于 Item 时应登记 Item 的对象重写，
        /// 不能改用 IEquatable&lt;Item&gt;，也不能让所有无关记录都放弃字面量表示。</remarks>
        private void RecordComparisonPayload(TypeInfo type)
        {
            RecordObjectComparerType(type);
            if (TypeFacts.IsValueType(set, type, _formatter) ||
                !_comparisonPayloads.TryAdd(TypeFacts.RuntimeTypeTag(type), type)) return;
            foreach (var (input, module) in _comparisonInputs.Values)
                DiscoverVariantEquality(type, input, module);
        }

        private void RecordComparisonInput(TypeInfo type, ModuleRecord module)
        {
            if (TypeFacts.IsValueType(set, type, _formatter) ||
                !_comparisonInputs.TryAdd(TypeFacts.RuntimeTypeTag(type), (type, module))) return;
            foreach (var payload in _comparisonPayloads.Values)
                DiscoverVariantEquality(payload, type, module);
        }

        private void DiscoverVariantEquality(TypeInfo payload, TypeInfo input, ModuleRecord module)
        {
            if (FrameworkTypeInfo.SameType(set, module.Assembly, payload, input) ||
                !TypeVariance.ReferenceConversion(set, _formatter, module.Assembly, input, payload)) return;
            if (UserType(payload) is { } owner && MethodDispatch.ImplicitCallback(set, _formatter, owner,
                    typeof(IEquatable<>), nameof(object.Equals), payload, virtualDispatch: true) is { } contract &&
                DefinitionOf(input, module.Assembly.Metadata) is { } source)
                RecordVirtualSlot(contract, "$equals:" + TypeFacts.RuntimeTypeTag(payload),
                    [new(source.Assembly, source.Handle, false, input.Args)]);
            else DiscoverEquality(input, module, objectComparison: true);
        }

        /// <summary>按声明的 T 选择强类型接口或对象虚槽，不能让派生类碰巧实现的其他接口接管调用。</summary>
        private void DiscoverEquality(TypeInfo type, ModuleRecord module, bool objectComparison = false)
        {
            if (NullableTypeInfo.TryGetUnderlying(set, type, out var element)) type = element;
            if (FrameworkTypeInfo.IsKeyValuePair(set, module.Assembly, type))
            {
                // KeyValuePair 沿用 ValueType.Equals，字段按对象槽比较。
                foreach (var field in type.Args) DiscoverEquality(field, module, objectComparison: true);
                return;
            }
            if (FrameworkTypeInfo.IsValueTuple(type))
            {
                foreach (var argument in type.Args) DiscoverEquality(argument, module);
                return;
            }
            var user = UserType(type);
            if (user is { } owner)
            {
                if (!_equalityTypes.Add((owner.ClassKey, objectComparison))) return;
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
            if (FrameworkTypeInfo.IsKeyValuePair(set, module.Assembly, type))
            {
                DiscoverHash(type.Args[0], module);
                if (!TypeFacts.IsValueType(set, type.Args[0], _formatter)) DiscoverHash(type.Args[1], module);
                return;
            }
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
            if (FrameworkTypeInfo.IsComponentValue(set, module.Assembly, type))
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

        private static string ObjectCallbackSlot(RuntimeOp operation) => operation switch
        {
            RuntimeOp.ObjectEquals => "$objectEquals",
            RuntimeOp.ObjectHash => "$hashCode",
            RuntimeOp.ObjectString => "$objectString",
            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };

        /// <summary>比较器和字段可能通过基类、接口或 object 观察任意派生实现。复用常规的虚槽配对。</summary>
        private void RecordObjectCallback(TypeInfo type, RuntimeOp operation, ModuleRecord module)
        {
            if (ObjectSlot(operation) is not { } slot) return;
            var bridge = ObjectCallbackSlot(operation);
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
            if (!_structComparisons.TryGetValue(owner.ClassKey, out var plan))
            {
                plan = new();
                _structComparisons.Add(owner.ClassKey, plan);
                var metadata = owner.Assembly.Metadata;
                foreach (var handle in owner.Definition.GetFields())
                {
                    var field = metadata.GetFieldDefinition(handle);
                    if ((field.Attributes & System.Reflection.FieldAttributes.Static) != 0) continue;
                    var type = field.DecodeSignature(_formatter, owner.Inst);
                    var name = session.MemberNames.Field(owner.Assembly, handle, owner.Inst.TypeArgs);
                    plan.Fields.Add(new(name, type, TypeFacts.NeedsValueCopy(set, type, _formatter)));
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
            if (!_jsonTypes.Add(type)) return;
            if (TypeShapeInfo.IsSZArray(type, out var element) ||
                NullableTypeInfo.TryGetUnderlying(set, type, out element))
            {
                DiscoverJson(element, module);
                return;
            }
            if (UserType(type) is not { } root)
            {
                // 容器本身没有用户 getter。按真实声明展开闭合 IEnumerable<T>，
                // 字典枚举结果是 KeyValuePair<K,V>，序列化属性来自 V。
                if (type.Args.IsEmpty || type.Owner == null ||
                    !TypeFacts.TryResolve(set, type.Owner, type, out var image, out var definition) ||
                    !FrameworkAssembly.IsFramework(image)) return;
                if (FrameworkTypeInfo.IsKeyValuePair(set, image, type))
                {
                    DiscoverJson(type.Args[1], module);
                    return;
                }
                foreach (var contract in TypeFacts.AssignableTypes(set, image, definition, _formatter, type.Args, interfacesOnly: true))
                    if (contract.Args is [var item] &&
                        FrameworkTypeInfo.IsCoreIdentity(set, image, contract, typeof(IEnumerable<>).FullName!))
                        DiscoverJson(item, module);
                return;
            }
            if (CheckShape(root.Assembly, root.Type)) return;
            // 先登记再递归到属性类型，允许对象图包含自身或相互引用。
            var getters = new List<JsonGetter>();
            if (!_jsonGetters.TryAdd(root.ClassKey, getters)) return;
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
                    getters.Add(new(name, session.MemberNames.Slot(method), MarshallingTable.Storage(signature.ReturnType, _formatter)));
                    EnqueueMethod(ResolvedMethod.From(method), "json", module);
                    DiscoverJson(signature.ReturnType, module);
                }
            }
        }

        private void EnqueueAsyncCallback(MethodDispatch.BuilderCallback callback, MetadataReader metadata, ModuleRecord module)
        {
            if (callback.Receiver is not { } receiver) return;
            MarkTypeInfo(receiver, metadata, module);
            if (callback.Target is not { } target) return;
            if (TypeFacts.IsInterfaceDefinition(target.Owner.Assembly, target.Owner.Type))
            {
                RecordVirtualSlot(target);
                return;
            }
            // 值类型状态机和等待器可能由 initobj 初始化，没有可供 RTA 发现的 newobj。
            if (DefinitionOf(receiver, metadata) is { } definition)
                AllocateType(definition.Assembly, definition.Handle, new(receiver.Args, []), module);
            EnqueueMethod(ResolvedMethod.From(target), "async-sm", module);
        }

        private bool ProcessIterator(MethodItem item, ResolvedMethod target)
        {
            var metadata = item.Assembly.Metadata;
            var method = metadata.GetMethodDefinition(item.Handle);
            var kind = SuspensionShape.Classify(method.DecodeSignature(_formatter, item.Inst).ReturnType).Kind;
            if (kind is not (StateMachineKind.Iterator or StateMachineKind.AsyncIterator) ||
                kind == StateMachineKind.AsyncIterator && item.DeclaringType != item.Module.TypeHandle ||
                StateMachineDeclaration.Read(item.Assembly, item.Handle, _formatter) is not { } machine ||
                machine.Kind != kind || machine.CloseIterator(item.Assembly, target.Declaration.Owner) is not { } state) return false;
            // 只沿恢复正文中的调用展开。状态机本身的构造、字段与合成跳转不会进入模块图。
            if (session.RecoverStateMachine(item.Assembly, item.Handle, machine) is { } iterator)
            {
                FollowTreeSites(item, iterator.Body.Dependencies);
                var members = session.Members(item.Assembly, machine.Type, state, _formatter);
                foreach (var region in iterator.Regions)
                {
                    var part = new MethodItem(item.Assembly, region.Method, machine.Type, state, item.Module);
                    var input = session.BorrowInput(part.Assembly, part.Handle);
                    foreach (var site in region.Sites.Values.Where(s => s.HasToken).DistinctBy(site => site.Offset))
                        FollowReference(part, members, input, site);
                }
            }
            return true;
        }
    }
}
