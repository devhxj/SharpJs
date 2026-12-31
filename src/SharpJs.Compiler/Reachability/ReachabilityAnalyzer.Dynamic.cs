using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Reachability;

/// <summary>动态站点访问的源成员。读属性、读字段及调用同名方法各有独立的操作身份。</summary>
internal readonly record struct DynamicMember(RuntimeOp Operation, string Name);

/// <summary>参与一次推断的实参身份。不同实参组合可以共用同一个闭合实现，但只有当前组合能选择它。</summary>
internal readonly record struct DynamicInference(ImmutableArray<TypeInfo?> Sources)
{
    public bool Equals(DynamicInference other) => Sources.AsSpan().SequenceEqual(other.Sources.AsSpan());

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var source in Sources.AsSpan()) hash.Add(source);
        return hash.ToHashCode();
    }
}

/// <summary>重载选择按声明槽进行，只有调用才在实际接收者上进行虚分派。声明可以是抽象方法。</summary>
internal readonly record struct DynamicDeclaration(DynamicMember Member, EntityHandle Handle, Instantiation Instance, DynamicMemberKind Kind,
    bool SatisfiesConstraints = true, DynamicInference Inference = default, string? CallingContext = null, DynamicCallLayout? Layout = null);

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        // 站点保留显式的泛型实参和静态接收者。只凭名字会把不相关的静态方法和同名泛型实例带入闭包。
        private readonly record struct DynamicRequest(DynamicMember Member, int Arity, Instantiation Arguments,
            MethodDispatch.Owner? StaticTarget, TypeInfo? CallingContext, string? Names);

        private readonly HashSet<DynamicRequest> _dynamicRequests = [];
        private readonly HashSet<TypeInfo> _dynamicArguments = [];
        private readonly HashSet<(ReachedType, DynamicRequest)> _dynamicMatches = [];
        private readonly HashSet<(MethodDispatch.Owner Owner, DynamicDeclaration Declaration)> _dynamicMembers = [];
        private readonly HashSet<string> _dynamicTypes = new(StringComparer.Ordinal);
        private readonly HashSet<(LoadedAssembly Assembly, MethodDefinitionHandle Method, string Type)> _registrations = [];
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle, Instantiation)> _dynamicMethods = [];

        /// <summary>同一方法可以多次引用 binder 工厂。每个闭合实例只登记一次已恢复的动态站点。</summary>
        private void RecordDynamicSites(MethodItem site)
        {
            if (!_dynamicMethods.Add((site.Assembly, site.Handle, site.Inst))) return;
            var signature = new ILSpySignature(set, site.Inst);

            // 动态构造和静态调用只携带类型标签，仍须让调用点依赖注册该类型的声明。
            MethodDispatch.Owner? Register(ICSharpCode.Decompiler.TypeSystem.IType target, bool create)
            {
                var type = signature.Close(target);
                if (type.Owner is not { } image || type.Handle is not { Kind: HandleKind.TypeDefinition } handle ||
                    FrameworkAssembly.IsFramework(image)) return null;
                if (set.Find(image.Name) == null) set.LoadFile(image.Path);
                var owner = new MethodDispatch.Owner(image, (TypeDefinitionHandle)handle, new(type.Args, []));
                var name = TypeFacts.RuntimeTypeTag(type);
                if (create) AllocateType(image, owner.Type, owner.Inst, site.Module);
                else
                {
                    RecordType(image, owner.Type, type.Args);
                    RecordDependency(site.Module, image, owner.Type, name);
                }
                _dynamicTypes.Add(name);
                _registrations.Add((site.Assembly, site.Handle, name));
                return owner;
            }

            foreach (var (node, operation) in session.BorrowInput(site.Assembly, site.Handle, site.Inst).Tree.Dependencies.DynamicSites)
            {
                // 即使实值为 null，binder 指定的静态类型也参与引用转换。登记签名而非猜测实例原型。
                if (node is IL.DynamicInstruction instruction)
                {
                    for (int index = 0; index < node.Children.Count; index++)
                    {
                        var info = instruction.GetArgumentInfoOfChild(index);
                        if (info.HasFlag(IL.CSharpArgumentInfoFlags.UseCompileTimeType))
                            _dynamicArguments.Add(signature.Close(info.CompileTimeType));
                    }
                }

                void Request(string name, int arity, Instantiation? arguments = null, MethodDispatch.Owner? target = null)
                {
                    var context = target != null && node is IL.DynamicInvokeMemberInstruction { CallingContext: { } caller }
                        ? signature.Close(caller) : null;
                    var request = new DynamicRequest(new(operation, name), arity, arguments ?? Instantiation.Empty, target, context,
                        ILAstTranslation.DynamicNames(node));
                    _dynamicRequests.Add(request);
                    if (node is IL.DynamicInvokeMemberInstruction { TypeArguments.Count: 0 } invoke && arity > 0)
                    {
                        if (!_inferenceSites.TryGetValue(request, out var sites)) _inferenceSites.Add(request, sites = []);
                        sites.Add((site, invoke));
                    }
                }

                switch (node)
                {
                    case IL.DynamicInvokeConstructorInstruction ctor:
                        if (Register(ctor.Type, create: true) is { } owner)
                            Request(".ctor", ctor.Arguments.Count, target: owner);
                        break;
                    case IL.DynamicInvokeMemberInstruction invoke:
                        var arguments = new Instantiation([], [.. invoke.TypeArguments.Select(signature.Close)]);
                        if (invoke.StaticTargetType == null)
                            Request(invoke.Name, invoke.Arguments.Count - 1, arguments);
                        else if (Register(invoke.StaticTargetType, create: false) is { } target)
                        {
                            foreach (var declaration in target.Hierarchy(set, _formatter))
                            {
                                RecordType(declaration.Assembly, declaration.Type, declaration.Inst.TypeArgs);
                                Request(invoke.Name, invoke.Arguments.Count, arguments, declaration);
                            }
                        }
                        break;
                    case IL.DynamicGetMemberInstruction { Name: { } getName }:
                        Request(getName, operation == RuntimeOp.DynamicSetMember ? 1 : 0);
                        break;
                    case IL.DynamicSetMemberInstruction { Name: { } setName }: Request(setName, 1); break;
                    case IL.DynamicGetIndexInstruction get:
                        Request("", get.Arguments.Count - (operation == RuntimeOp.DynamicSetIndex ? 0 : 1));
                        break;
                    case IL.DynamicSetIndexInstruction put: Request("", put.Arguments.Count - 1); break;
                    case IL.DynamicIsEventInstruction { Name: { } name }: Request(name, 1); break;
                }
            }
        }

        private void DiscoverDynamicMembers()
        {
            // 入队静态方法可能补登记声明类型。本轮使用快照，新类型留给下一轮。
            foreach (var type in _types.Values.ToArray())
            {
                var assembly = type.Assembly;
                if (FrameworkAssembly.IsFramework(assembly) || bindings.IsProducer(assembly) || WebProjection.IsPlatform(assembly)) continue;
                bool module = catalog.ByType.ContainsKey((set.IndexOf(assembly), type.Token));
                var owner = new MethodDispatch.Owner(assembly, type.Handle, new(type.TypeArgs, []));
                foreach (var request in _dynamicRequests)
                {
                    if (request.StaticTarget is { } target ? target != owner : module) continue;
                    if (!_dynamicMatches.Add((type, request))) continue;
                    DiscoverDynamicMember(owner, request);
                }
            }
            // 后续入队的方法可能给先前的动态参数增加实际来源。对新闭合实例复用同一入队与去重逻辑。
            DiscoverInferredMethods();
        }

        private void IncludeDynamic(MethodDispatch.Owner owner, DynamicRequest request,
            MethodDefinitionHandle handle, Instantiation instance, DynamicMemberKind kind, DynamicCallLayout? layout,
            DynamicInference inference = default)
        {
            var target = new ResolvedMethod(owner.Assembly, handle, instance, owner.Type);
            var root = MethodDispatch.ClassSlot(set, _formatter, target.Declaration);
            if (FrameworkAssembly.IsFramework(root.Owner.Assembly)) root = target.Declaration;
            var declaring = root.Owner with { Inst = root.Owner.Inst with { MethodArgs = [] } };
            var valid = instance.MethodArgs.IsEmpty || MethodConstraints.Satisfied(set, _formatter,
                root.Owner.Assembly, root.Definition, root.Owner.Inst);
            var caller = request.CallingContext;
            var context = caller != null && (root.Definition.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public
                ? TypeFacts.RuntimeTypeTag(caller) : null;
            _dynamicMembers.Add((declaring, new(request.Member, root.Handle, root.Owner.Inst, kind, valid, inference, context, layout)));
            // 失败的实例只登记签名。提前移除会误选次优重载，编译方法体又会把非法实参传给约束调用。
            if (!valid) return;
            // 同一声明槽可能有多个实现。每个实现都须独立入队，不能按已登记的槽剪掉重写。
            // 静态模块的调用边按真实调用者登记。入队时不能从任意首个模块再添一条伪边。
            var module = catalog.ByType.GetValueOrDefault((set.IndexOf(owner.Assembly),
                System.Reflection.Metadata.Ecma335.MetadataTokens.GetToken(owner.Type)));
            EnqueueMethod(target, "dynamic", module ?? catalog.Roots[0]);
        }

        /// <summary>从实际声明选择候选，不根据发射后的名称猜测成员或访问器。闭合签名由发射器随最终槽名一起登记。</summary>
        private void DiscoverDynamicMember(MethodDispatch.Owner owner, DynamicRequest request)
        {
            var assembly = owner.Assembly;
            var metadata = assembly.Metadata;
            var definition = owner.Definition;
            var member = request.Member;
            var inst = owner.Inst with { MethodArgs = request.Arguments.MethodArgs };
            bool constructor = member.Operation == RuntimeOp.DynamicInvokeConstructor;

            // 同一声明可以同时从模块内部和外部动态调用。非公开候选必须保留 binder 的调用上下文，
            // 不能让一个合法的私有调用把该重载开放给其余站点。
            bool Accessible(MethodAttributes attributes) => (attributes & MethodAttributes.MemberAccessMask) switch
            {
                MethodAttributes.Public => true,
                MethodAttributes.Assembly or MethodAttributes.FamORAssem => request.CallingContext?.Owner == assembly,
                MethodAttributes.Private => request.CallingContext is { } caller && caller.Owner == assembly &&
                    caller.Handle == owner.Type,
                _ => false
            };

            void Method(MethodDefinitionHandle handle)
            {
                if (handle.IsNil) return;
                var method = metadata.GetMethodDefinition(handle);
                if (method.RelativeVirtualAddress == 0 ||
                    !Accessible(method.Attributes) ||
                    method.Attributes.HasFlag(MethodAttributes.Static) != (request.StaticTarget != null && !constructor)) return;
                int arity = method.GetGenericParameters().Count;
                bool infer = arity > 0 && inst.MethodArgs.IsEmpty && _inferenceSites.ContainsKey(request);
                if (!infer && arity != inst.MethodArgs.Length) return;
                var signature = method.DecodeSignature(_formatter, inst);
                foreach (var layout in DynamicCallLayout.Bind(assembly, _formatter, method, signature.ParameterTypes,
                    request.Arity, request.Names))
                {
                    if (infer)
                        _inferenceCandidates.Add((owner, request, handle, signature.GenericParameterCount,
                            layout?.Project(signature.ParameterTypes) ?? signature.ParameterTypes, layout));
                    else IncludeDynamic(owner, request, handle, inst, DynamicMemberKind.Method, layout);
                }
            }

            if (member.Operation is RuntimeOp.DynamicInvokeMember or RuntimeOp.DynamicInvokeConstructor)
            {
                foreach (var handle in definition.GetMethods())
                    if (metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, member.Name)) Method(handle);
                return;
            }
            if (member.Operation == RuntimeOp.DynamicIsEvent)
            {
                foreach (var handle in definition.GetEvents())
                {
                    var ev = metadata.GetEventDefinition(handle);
                    if (metadata.StringComparer.Equals(ev.Name, member.Name)) Method(ev.GetAccessors().Adder);
                }
                return;
            }

            bool indexed = member.Operation is RuntimeOp.DynamicGetIndex or RuntimeOp.DynamicSetIndex;
            bool write = member.Operation is RuntimeOp.DynamicSetIndex or RuntimeOp.DynamicSetMember;
            foreach (var handle in definition.GetProperties())
            {
                var property = metadata.GetPropertyDefinition(handle);
                // C# 索引器可以有自定义元数据名。普通属性则必须按原名匹配，包括隐藏的同名属性。
                if (indexed != (property.DecodeSignature(_formatter, inst).ParameterTypes.Length != 0) ||
                    !indexed && !metadata.StringComparer.Equals(property.Name, member.Name)) continue;
                var accessors = property.GetAccessors();
                Method(write ? accessors.Setter : accessors.Getter);
            }
            if (indexed) return;
            foreach (var handle in definition.GetFields())
            {
                var field = metadata.GetFieldDefinition(handle);
                if (!metadata.StringComparer.Equals(field.Name, member.Name) ||
                    (field.Attributes & (FieldAttributes.FieldAccessMask | FieldAttributes.Static)) != FieldAttributes.Public ||
                    write && field.Attributes.HasFlag(FieldAttributes.InitOnly)) continue;
                if (_dynamicMembers.Add((owner, new(member, handle, inst, DynamicMemberKind.Field))))
                    MarkField(assembly, handle, inst, catalog.Roots[0]);
            }
        }
    }
}
