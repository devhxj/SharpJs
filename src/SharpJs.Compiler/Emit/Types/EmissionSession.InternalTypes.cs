using System.Collections.Immutable;
using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class EmissionSession
    {
        private enum Initialization { None, StaticBlock, AtModuleLoad, OnAccess }

        /// <summary>先确定闭合类型的依赖，归属确定后才在目标模块内分配导入别名并生成类。</summary>
        private sealed record InternalTypePlan(ReachedType Type, string Name, string? BaseName, bool HasLayout,
            bool IsStruct, bool PreciseInitialization, List<string> Tags, ModuleScope Imports,
            IEnumerable<DispatchBridge> Bridges, List<InternalFieldPlan> InstanceFields, List<InternalFieldPlan> StaticFields)
        {
            public HashSet<string> Users { get; } = new(StringComparer.Ordinal);
            public HashSet<string> InitializerReads { get; } = new(StringComparer.Ordinal);
            public List<(IrMethod Method, bool IsCctor, string? Factory)> Methods { get; } = [];
            public Initialization Initializer { get; private set; }
            public bool RegisterDynamicType { get; private set; }
            public StructComparison? Comparison { get; private set; }
            // beforefieldinit 允许推迟到首次字段访问，即使访问来自委托或其他类型的初始化器。
            // 没有静态存储也没有精确触发点时，才保留模块求值期间的提前执行。
            public bool InitializeAtModuleLoad => !PreciseInitialization && StaticFields.Count == 0;

            // 只有实例默认值也独立时，空构造器才足以证明可以在类声明处创建自身实例。
            public bool CanAllocateDuringDeclaration(string factory) =>
                BaseName == null && InstanceFields.All(static field => !field.RequiresConstruction) &&
                Methods.Any(m => m.Factory == factory && VerifiedMethodSemantics.Read(m.Method).IsEmptyConstructor);

            /// <summary>合成成员没有对应的调用指令。类方法确定后，在依赖闭包收敛前登记它们的操作。</summary>
            public void PlanGeneratedMembers(ReachabilityResult graph)
            {
                if (Methods.FirstOrDefault(static method => method.IsCctor).Method is { } cctor)
                {
                    Initializer = !PreciseInitialization &&
                        VerifiedMethodSemantics.Read(cctor).WritesOnlyInitialValues(Name, CanAllocateDuringDeclaration)
                        ? Initialization.StaticBlock
                        : InitializeAtModuleLoad ? Initialization.AtModuleLoad : Initialization.OnAccess;
                    if (Initializer == Initialization.OnAccess) Imports.UseHelper(RuntimeOp.TypeInitializationError);
                }
                RegisterDynamicType = graph.DynamicTypes?.Contains(Type.DisplayName) == true;
                if (RegisterDynamicType) Imports.UseHelper(RuntimeOp.DynamicRegisterType);
                if (!IsStruct || !graph.StructComparisons.TryGetValue(Name, out var comparison)) return;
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
                    if (field.Writable) names.Add(field.SetterName);
                }
                foreach (var (method, _) in entry.Methods) names.Add(method.JsName);
            }
            var scope = NewScope(names);
            foreach (var (type, baseName) in OrderInternalTypes())
            {
                var moduleImports = CreateModuleScope(string.Empty);
                var asm = type.Assembly;
                var metadata = asm.Metadata;
                var def = metadata.GetTypeDefinition(type.Handle);
                var typeArgs = type.TypeArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : type.TypeArgs;
                var typeInst = typeArgs.IsEmpty ? Instantiation.Empty : new Instantiation(typeArgs, ImmutableArray<TypeInfo>.Empty);
                var jsClass = TypePlan.InternalTypeJsName(asm, type.Handle, typeArgs);
                var framework = FrameworkAssembly.IsFramework(asm);
                var hasLayout = framework ? reachability.FrameworkBodies.HasLayout(asm, type.Handle, typeInst.Key)
                    : !WebProjection.IsHost(asm, type.Handle) && frontend.Session.Records.Resolve(asm, type.Handle, formatter) == null;
                var isStruct = hasLayout && TypeFacts.IsValueTypeDefinition(set, asm, type.Handle, formatter);
                var typeTags = hasLayout ? TypeFacts.CollectAssignableTypeTags(set, asm, type.Handle, formatter, typeArgs,
                    reachability.TypeTests)
                    : [Naming.TypeWithArgs(asm.TypeName(type.Handle), typeArgs)];
                var (instanceFields, staticFields) = PlanInternalFields(type, typeInst, moduleImports, hasLayout);

                var preciseInitialization = TypeFacts.HasPreciseInitializer(metadata, def);
                var item = new InternalTypePlan(type, jsClass, baseName, hasLayout, isStruct, preciseInitialization,
                    typeTags, moduleImports, bridges[jsClass], instanceFields, staticFields);
                result.Add(item);
                if (baseName != null) moduleImports.ReferencedTypes.Add(baseName);
                foreach (var bridge in item.Bridges)
                    if (bridge.DefaultOwner is { } owner) moduleImports.ReferencedTypes.Add(owner);
                var initializerReads = item.InitializerReads;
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

                        // 只有提前执行的 .cctor 直接参与 ES 模块求值期间的读边检查。
                        if (framework) frontend.Bindings.ObserveManaged(ir);
                        moduleImports.CollectImports(ir, isCctor && item.InitializeAtModuleLoad ? initializerReads : null);

                        // 抽象类的实例构造器供派生类调用，不能为它生成独立的分配入口。
                        item.Methods.Add((ir, isCctor, isCtor && (def.Attributes & System.Reflection.TypeAttributes.Abstract) == 0
                            ? TypePlan.MangledFactoryName(mDef.DecodeSignature(formatter, mInst)) : null));
                    }
                }
                item.PlanGeneratedMembers(reachability);
            }
            return result;
        }

        private void BuildClasses(IEnumerable<InternalTypePlan> types, Dictionary<string, ModuleEmitPlan> plans)
        {
            foreach (var item in types)
            {
                if (!catalog.TypeOwners.TryGetValue(item.Name, out var path)) continue;
                var plan = plans[path];
                var moduleImports = plan.Imports;
                var typeStatements = plan.Classes;
                var jsClass = item.Name;
                var typeTags = item.Tags;
                var hasLayout = item.HasLayout;
                var isStruct = item.IsStruct;
                var preciseInitialization = item.PreciseInitialization;
                var instanceFields = item.InstanceFields;
                var staticFields = item.StaticFields;
                var lazy = item.Initializer == Initialization.OnAccess;
                foreach (var field in instanceFields.Concat(staticFields)) field.Initialize(moduleImports);
                var displayTag = typeTags[0];
                var members = new List<Node>();
                if (hasLayout)
                {
                    members.Add(FieldOf("$type", Literal(displayTag), isStatic: false));
                    members.Add(FieldOf("$types", new ArrayExpression(NodeList.From<Expression?>(
                        typeTags.Select(static t => (Expression?)Literal(t)).ToArray())), isStatic: false));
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
                    AddStructMethods(members, item, moduleImports);

                foreach (var (ir, isCctor, factory) in item.Methods)
                {
                    if (isCctor)
                    {
                        var initializer = RenderIrBody(ir, moduleImports, isExport: false);
                        if (item.Initializer == Initialization.StaticBlock)
                            members.Add(new StaticBlock(initializer.Body));
                        else if (lazy)
                            AddLazyInitializer(members, jsClass, displayTag, staticFields, initializer, moduleImports);
                        else
                            plan.TypeInitializers.Add(InvokeInitializer(initializer));
                        continue;
                    }

                    var jsParamNames = ir.Parameters.Skip(ir.IsInstance ? 1 : 0).Select(static p => p.Name).ToList();
                    if (factory != null)
                        members.Add(ConstructorFactory(jsClass, factory, ir.JsName, jsParamNames));

                    var methodBody = RenderIrBody(ir, moduleImports, isExport: false);
                    if (lazy && preciseInitialization && (!ir.IsInstance || ir.IsConstructor || isStruct))
                        methodBody = BodyOf([InitializeType(jsClass), .. methodBody.Body]);
                    members.Add(MethodOf(ir.JsName, jsParamNames, methodBody, isStatic: !ir.IsInstance));
                }

                AddBridges(members, jsClass, item.Bridges);
                var declaration = ClassOf(jsClass, item.BaseName, members);
                typeStatements.Add(item.Users.Count > 1 ? ExportDeclaration(declaration) : declaration);
                if (item.RegisterDynamicType)
                {
                    typeStatements.Add(new NonSpecialExpressionStatement(moduleImports.RuntimeCall(
                        RuntimeOp.DynamicRegisterType, Literal(typeTags[0]), new Identifier(jsClass))));
                }
            }
        }
    }
}
