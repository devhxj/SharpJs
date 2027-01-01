using System.Collections.Immutable;
using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

using SharpJs.Compiler.Dispatching;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        private enum Initialization { None, StaticBlock, AtModuleLoad, OnAccess }

        /// <summary>先确定闭合类型的依赖，归属确定后才在目标模块内分配导入别名并生成类。</summary>
        private sealed record InternalTypePlan(ReachedType Type, string Key, string? BaseKey, bool HasLayout,
            bool IsStruct, bool PreciseInitialization, List<string> Tags, ModuleScope Imports,
            List<BridgePlan> Bridges, List<InternalFieldPlan> InstanceFields, List<InternalFieldPlan> StaticFields)
        {
            // 首选名在模块归属确定后才可消歧。所有引用在此之前仅持有 Key。
            public string Name { get; set; } = TypePlan.InternalTypeJsName(Type.Assembly, Type.Handle);
            public bool Exported { get; set; }
            public bool ArrayValue { get; init; }
            public bool PrivateSlot { get; init; }
            public HashSet<string> Users { get; } = new(StringComparer.Ordinal);
            public List<(IrMethod Method, bool IsCctor, string? Factory)> Methods { get; } = [];
            public Initialization Initializer { get; private set; }
            public bool SharedInitializer { get; set; }
            public bool RegistersInstances => HasLayout &&
                !Type.Assembly.Metadata.GetTypeDefinition(Type.Handle).Attributes.HasFlag(System.Reflection.TypeAttributes.Abstract);
            public bool RegisterDynamicType { get; private set; }
            public List<DynamicRegistration>? DynamicMembers { get; set; }
            public StructComparison? Comparison { get; private set; }
            public (StructProjection.Layout Layout, ImmutableArray<StructProjection.Member> Members)? Boundary { get; set; }
            // beforefieldinit 允许推迟到首次字段访问，即使访问来自委托或其他类型的初始化器。
            // 没有静态存储也没有精确触发点时，才保留模块求值期间的提前执行。
            public bool InitializeAtModuleLoad => !PreciseInitialization && StaticFields.Count == 0;

            // 只有实例默认值也独立时，空构造器才足以证明可以在类声明处创建自身实例。
            public bool CanAllocateDuringDeclaration(string factory) =>
                BaseKey == null && InstanceFields.All(static field => !field.RequiresConstruction) &&
                Methods.Any(m => m.Factory == factory && VerifiedMethodSemantics.Read(m.Method).IsEmptyConstructor);

            /// <summary>合成成员没有对应的调用指令。类方法确定后，在依赖闭包收敛前登记它们的操作。</summary>
            public void PlanGeneratedMembers(ReachabilityResult graph)
            {
                if (PrivateSlot && (!RegistersInstances || ArrayValue || BaseKey != null || IsStruct ||
                    !Type.Assembly.Metadata.GetTypeDefinition(Type.Handle).Attributes.HasFlag(System.Reflection.TypeAttributes.Sealed) ||
                    InstanceFields.Count != 0 || StaticFields.Count != 0 || Bridges.Count != 0 ||
                    Methods is not [{ Factory: not null } factory] || !VerifiedMethodSemantics.Read(factory.Method).IsEmptyConstructor))
                    throw new InvalidDataException($"Expected a sealed, stateless private slot carrier: {Key}.");
                if (RegistersInstances && !ArrayValue && !PrivateSlot)
                {
                    // 单一构造器的参数可能与合成的登记调用处于同一作用域。
                    // 在分配导入别名前登记这次使用，避免形参遮蔽运行时函数。
                    var factories = Methods.Where(static m => m.Factory != null).Take(2).ToArray();
                    if (!IsStruct && factories is [var factoryEntry]) Imports.UseInMethod(factoryEntry.Method, RuntimeOp.RegisterType);
                    else Imports.UseHelper(RuntimeOp.RegisterType);
                }
                if (Methods.FirstOrDefault(static method => method.IsCctor).Method is { } cctor)
                {
                    Initializer = !PreciseInitialization &&
                        VerifiedMethodSemantics.Read(cctor).WritesOnlyInitialValues(Key, CanAllocateDuringDeclaration)
                        ? Initialization.StaticBlock
                        : InitializeAtModuleLoad ? Initialization.AtModuleLoad : Initialization.OnAccess;
                    if (Initializer != Initialization.StaticBlock) Imports.UseHelper(RuntimeOp.TypeInitializationError);
                }
                RegisterDynamicType = graph.DynamicTypes?.Contains(Type.RuntimeTag) == true;
                if (RegisterDynamicType) Imports.UseHelper(RuntimeOp.DynamicRegisterType);
                if (!IsStruct || !graph.StructComparisons.TryGetValue(Key, out var comparison)) return;
                Comparison = comparison;
                if (comparison.Compare && comparison.Fields.Count != 0) Imports.UseHelper(RuntimeOp.FieldEquals);
                if (comparison.HashCount == 0) return;
                Imports.UseHelper(RuntimeOp.ValueHash);
                if (comparison.Fields.Take(comparison.HashCount).Any(f => f.Copy)) Imports.UseHelper(RuntimeOp.CopyValue);
            }
        }

        private List<InternalTypePlan> PlanInternalTypes(IEnumerable<ModuleEmitPlan> plans)
        {
            var result = new List<InternalTypePlan>();
            var bridges = reachability.DispatchBridges.ToLookup(b => b.Class, StringComparer.Ordinal);
            // 归属要在验证方法体后才可知，形参不能遮蔽任何可能在同一作用域直接引用的模块符号。
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in plans)
            {
                foreach (var field in entry.Fields)
                {
                    names.Add(field.JsName);
                    if (field.SetterName != null) names.Add(field.SetterName);
                }
                foreach (var (method, _) in entry.Methods) names.Add(method.JsName);
            }
            foreach (var (type, baseKey) in OrderInternalTypes())
            {
                var moduleImports = CreateModuleScope(string.Empty);
                var asm = type.Assembly;
                var metadata = asm.Metadata;
                var def = metadata.GetTypeDefinition(type.Handle);
                var typeArgs = type.TypeArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : type.TypeArgs;
                var typeInst = typeArgs.IsEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
                var typeKey = TypePlan.InternalTypeKey(asm, type.Handle, typeArgs);
                // 本类方法可能直接读取静态存储，构造工厂也会在自己的形参范围内引用本类。
                var name = TypePlan.InternalTypeJsName(asm, type.Handle);
                var scope = NewScope(new HashSet<string>(names, StringComparer.Ordinal) { name });
                var framework = FrameworkAssembly.IsFramework(asm);
                var hasLayout = framework ? reachability.FrameworkBodies.HasLayout(asm, type.Handle, typeInst.Key)
                    : !WebProjection.IsHost(asm, type.Handle) && frontend.Session.Shapes.Resolve(asm, type.Handle, formatter) == null;
                var isStruct = hasLayout && TypeFacts.IsValueTypeDefinition(set, asm, type.Handle, formatter);
                var typeTags = hasLayout ? TypeFacts.CollectAssignableTypeTags(set, asm, type.Handle, formatter, typeArgs,
                    reachability.TypeTests)
                    : [type.RuntimeTag];
                var (instanceFields, staticFields) = PlanInternalFields(type, typeInst, moduleImports, hasLayout);

                var preciseInitialization = TypeFacts.HasPreciseInitializer(metadata, def);
                var item = new InternalTypePlan(type, typeKey, baseKey, hasLayout, isStruct, preciseInitialization,
                    typeTags, moduleImports, PlanBridges(bridges[typeKey], moduleImports), instanceFields, staticFields)
                {
                    ArrayValue = bindings.ImplementsBuiltIn<IArrayValue>(asm, type.Handle),
                    PrivateSlot = bindings.ImplementsBuiltIn<IPrivateSlot>(asm, type.Handle)
                };
                result.Add(item);
                if (baseKey != null) moduleImports.ReferencedTypes.Add(baseKey);
                var typeInstKey = typeInst.Key;
                var emittedMethodKeys = new HashSet<(MethodDefinitionHandle, string)>();
                foreach (var mh in def.GetMethods())
                {
                    var mDef = metadata.GetMethodDefinition(mh);
                    if (mDef.RelativeVirtualAddress == 0) continue;
                    var rawName = metadata.GetString(mDef.Name);
                    var isCtor = rawName == ".ctor";
                    var isCctor = rawName == ".cctor";

                    // 布局只决定默认值的创建。用户构造器和静态构造器也必须先经闭包发现，
                    // 否则会编译未调用的重载，或发射没有登记其传递依赖的实现。
                    var instantiations = reachedPrivateMethods[(asm, mh)]
                        .Where(rm => TypeArgumentKey(rm.Inst.TypeArgs) == typeInstKey)
                        .Select(static rm => rm.Inst);
                    foreach (var mInst in instantiations)
                    {
                        if (framework && !reachability.FrameworkBodies.Contains(asm, mh, mInst)) continue;
                        if (!emittedMethodKeys.Add((mh, mInst.Key))) continue;
                        var ir = Lower(scope, null, asm, mh, mInst);
                        if (ir is null) continue;

                        // 所有已验证的托管方法都可提供行为证明。是否适用由白名单的声明范围和闭合签名决定。
                        frontend.Bindings.ObserveManaged(ir);
                        moduleImports.CollectImports(ir);

                        // 抽象类的实例构造器供派生类调用，不能为它生成独立的分配入口。
                        item.Methods.Add((ir, isCctor, isCtor && (def.Attributes & System.Reflection.TypeAttributes.Abstract) == 0
                            ? frontend.Session.MemberNames.Factory(asm, mh, mInst) : null));
                    }
                }
                if (reachability.DynamicMembers is { } dynamicMembers)
                    PlanDynamicMembers(item, typeInst, dynamicMembers);
            }
            foreach (var item in result) item.PlanGeneratedMembers(reachability);
            // 任一方法都可能是最后发现的委托边界。全部绑定完成后再登记嵌套转换依赖。
            foreach (var item in result)
            {
                if (!requirements.Structures.TryGetValue(item.Key, out var layout)) continue;
                // 转换方法归属于结构体的最终模块。入站数组的工厂和类型依赖也应随该模块移动。
                var boundaries = new IrBuilder.BoundaryContext(set, frontend.Session, layout.Assembly, formatter, bindings, NewScope());
                var members = layout.Members.Select(field =>
                    field with { Marshal = boundaries.Inbound(field.Type, field.Marshal) }).ToImmutableArray();
                item.Boundary = (layout, members);
                foreach (var field in members) item.Imports.CollectProjection(field.Marshal);
            }
            return result;
        }

        /// <summary>只有一个可达的引用类型构造器，且它只由 newobj 调用时，可以直接使用 JS constructor。</summary>
        /// <remarks>派生类的 super() 只建立布局，不能提前运行基类的 CIL。结构体的 default、
        /// 动态构造、显式调用和重载也依赖分离的分配与初始化入口。</remarks>
        private InstanceUsage PlanNativeConstructors(IEnumerable<InternalTypePlan> types)
        {
            var instances = new InstanceUsage();
            var resumes = frontend.RecoveredResumes();
            var bases = types.Select(static t => t.BaseKey).ToHashSet(StringComparer.Ordinal);
            foreach (var type in types)
            {
                if (resumes.Count != 0 && catalog.TypeOwners.ContainsKey(type.Key))
                    foreach (var (method, _, _) in type.Methods)
                        if (resumes.Remove(method)) instances.TrackResume(method, type.Key);
                if (!type.RegistersInstances || type.IsStruct || bases.Contains(type.Key) ||
                    type.DynamicMembers?.Exists(static m => m.Member.Operation == RuntimeOp.DynamicInvokeConstructor) == true)
                    continue;
                var constructors = type.Methods.Where(static m => m.Factory != null).Take(2).ToArray();
                if (constructors is not [var entry] ||
                    reachability.UncheckedReceivers?.Contains((type.Type.Assembly, entry.Method.MethodHandle)) != false)
                    continue;
                requirements.NativeConstructors.Add((type.Key, entry.Factory!));
                if (!type.Exported && type.BaseKey == null && type.Bridges.Count == 0 &&
                    !type.RegisterDynamicType && type.DynamicMembers == null && catalog.TypeOwners.ContainsKey(type.Key))
                    instances.Track(type.Key, type.Methods.Select(static m => m.Method));
            }
            frontend.AnalyzeInstances(instances);
            return instances;
        }

        private Dictionary<Acornima.Ast.MethodDefinition, ModulePruning.Registration> BuildClasses(
            IEnumerable<InternalTypePlan> types, Dictionary<string, ModuleEmitPlan> plans, InstanceUsage instances)
        {
            var conditional = new Dictionary<Acornima.Ast.MethodDefinition, ModulePruning.Registration>(ReferenceEqualityComparer.Instance);
            var cloneTypes = reachability.BoundReferences.Any(static entry => entry.Binding.RuntimeOperation == RuntimeOp.MemberwiseClone)
                ? types.ToDictionary(static t => t.Key, StringComparer.Ordinal) : null;
            foreach (var item in types)
            {
                if (!catalog.TypeOwners.TryGetValue(item.Key, out var target)) continue;
                var (path, jsClass) = target;
                var plan = plans[path];
                var moduleImports = plan.Imports;
                var typeStatements = plan.Classes;
                var typeTags = item.Tags;
                var isStruct = item.IsStruct;
                var preciseInitialization = item.PreciseInitialization;
                var instanceFields = item.InstanceFields;
                var staticFields = item.StaticFields;
                var lazy = item.Initializer == Initialization.OnAccess;
                foreach (var field in instanceFields.Concat(staticFields)) field.Initialize(moduleImports);
                var displayTag = typeTags[0];
                var members = new List<Node>();
                List<Statement>? constructorBody = null;
                Statement? registerInstance = null;
                List<string> constructorParameters = [];
                if (item.RegistersInstances)
                {
                    var body = constructorBody = new List<Statement>();
                    if (item.PrivateSlot) members.Add(PrivateSlotKey());
                    if (item.ArrayValue)
                    {
                        // ArraySpeciesCreate 默认按结果长度调用派生构造器。固定布局的值只允许自身工厂构造。
                        members.Add(new Acornima.Ast.PropertyDefinition(Member(Global("Symbol"), "species"), Global("Array"),
                            computed: true, isStatic: true, NodeList.Empty<Decorator>()));
                    }
                    if (item.BaseKey != null || item.ArrayValue)
                        body.Add(new NonSpecialExpressionStatement(Invoke(new Super())));
                }
                // 原生构造器本身不能证明 this 不逃逸。只有全部使用点均在本地时才可省略登记。
                if (constructorBody != null && !item.ArrayValue && !item.PrivateSlot && !instances.LocalOnly(item.Key))
                {
                    var tags = new ArrayExpression(NodeList.From<Expression?>(
                        typeTags.Select(static t => (Expression?)Literal(t)).ToArray()));
                    // 外部程序集的标识带限定名，Object.ToString 只展示类型名。
                    var display = Naming.TypeWithArgs(item.Type.Assembly.TypeName(item.Type.Handle), item.Type.TypeArgs);
                    Expression[] registration = [new ThisExpression(), tags, Member(new Identifier(jsClass), "prototype"),
                        isStruct ? Member(new Identifier(jsClass), "$copy") : Null()];
                    if (display != displayTag) registration = [.. registration, Literal(display)];
                    if (!isStruct && cloneTypes != null)
                    {
                        // 通过基类调用 MemberwiseClone 也必须按运行时派生类型复制所有值字段。
                        // 使用原字段分配结果，隐藏字段和装箱引用不依赖 JS 值的形状。
                        var fields = new List<Expression?>();
                        for (var owner = item; owner != null; owner = owner.BaseKey is { } key ? cloneTypes.GetValueOrDefault(key) : null)
                            foreach (var field in owner.InstanceFields)
                                if (field.IsStruct) fields.Add(Literal(field.JsName));
                        if (fields.Count != 0)
                        {
                            if (display == displayTag) registration = [.. registration, Null()];
                            registration = [.. registration, new ArrayExpression(NodeList.From(fields))];
                        }
                    }
                    registerInstance = new NonSpecialExpressionStatement(moduleImports.RuntimeCall(RuntimeOp.RegisterType, registration));
                    constructorBody.Add(registerInstance);
                }
                foreach (var sf in staticFields)
                {
                    if (lazy) AddInitializedField(members, jsClass, sf);
                    else if (sf.RequiresConstruction)
                    {
                        // 静态值的初始化可能递归构造后声明的类，不能在 JS 的 class 求值期间读取它。
                        members.Add(FieldOf(sf.JsName, null, isStatic: true));
                        plan.StaticDefaults.Add(new NonSpecialExpressionStatement(
                            Assign(Member(new Identifier(jsClass), sf.JsName), sf.InitExpression)));
                    }
                    else members.Add(FieldOf(sf.JsName, sf.InitExpression, isStatic: true));
                }
                foreach (var inf in instanceFields)
                    members.Add(FieldOf(inf.JsName, inf.InitExpression, isStatic: false));

                if (isStruct)
                {
                    AddStructMethods(members, item, moduleImports);
                    if (item.Boundary is { } boundary)
                        AddBoundaryMethods(members, boundary.Layout, boundary.Members, moduleImports);
                }

                foreach (var (ir, isCctor, factory) in item.Methods)
                {
                    if (isCctor)
                    {
                        var initializer = RenderIrBody(ir, moduleImports, isExport: false);
                        if (item.Initializer == Initialization.StaticBlock && !item.SharedInitializer)
                            members.Add(new StaticBlock(initializer.Body));
                        else if (lazy)
                            AddLazyInitializer(members, jsClass, displayTag, staticFields, initializer, moduleImports,
                                item.SharedInitializer ? item.Key : null);
                        else
                            plan.TypeInitializers.Add(InvokeInitializer(item.SharedInitializer
                                ? moduleImports.SharedInitializer(item.Key, initializer) : initializer, moduleImports, displayTag));
                        continue;
                    }

                    var jsParamNames = ir.Parameters.Skip(ir.IsInstance ? 1 : 0).Select(static p => p.Name).ToList();
                    var methodBody = RenderIrBody(ir, moduleImports, isExport: false);
                    if (lazy && preciseInitialization && (!ir.IsInstance || ir.IsConstructor || isStruct))
                        methodBody = BodyOf([InitializeType(jsClass), .. methodBody.Body]);
                    if (factory != null)
                    {
                        if (moduleImports.UsesNativeConstructor(item.Key, factory))
                        {
                            constructorParameters = jsParamNames;
                            constructorBody!.AddRange(methodBody.Body);
                            continue;
                        }
                        members.Add(ConstructorFactory(jsClass, factory, ir.JsName, jsParamNames));
                    }
                    members.Add(MethodOf(ir.JsName, jsParamNames, methodBody, isStatic: !ir.IsInstance));
                }

                if (constructorBody is { Count: > 0 })
                {
                    var constructor = MethodOf("constructor", constructorParameters, BodyOf(constructorBody),
                        isStatic: false, PropertyKind.Constructor);
                    members.Insert(0, constructor);
                    // 只按语句身份删除这里生成的登记。保留构造器本来的语句及其位置，
                    // 避免依赖导入名、语句顺序或猜测用户构造器的效果。
                    if (registerInstance != null && instances.ConditionalObservers(item.Key) is { } observers)
                    {
                        var body = constructorBody.Count == 1 ? null : MethodOf("constructor", constructorParameters,
                            BodyOf(constructorBody.Where(s => s != registerInstance)), isStatic: false, PropertyKind.Constructor);
                        conditional.Add(constructor, new(observers.Select(key => catalog.TypeOwners[key]).ToArray(), body));
                    }
                }
                AddBridges(members, item.Key, item.Bridges, moduleImports);
                var parent = item.ArrayValue ? nameof(Array) : item.BaseKey == null ? null : moduleImports.TypeName(item.BaseKey);
                var declaration = ClassOf(jsClass, parent, members);
                typeStatements.Add(item.Exported ? ExportDeclaration(declaration) : declaration);
                if (item.RegisterDynamicType)
                {
                    typeStatements.Add(new NonSpecialExpressionStatement(moduleImports.RuntimeCall(
                        RuntimeOp.DynamicRegisterType, Literal(typeTags[0]), new Identifier(jsClass))));
                }
                if (item.DynamicMembers is { } registrations)
                    RegisterDynamicMembers(registrations, jsClass, moduleImports, typeStatements);
            }
            return conditional;
        }
    }
}
