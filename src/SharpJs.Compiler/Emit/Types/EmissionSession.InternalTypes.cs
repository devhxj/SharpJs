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
        /// <summary>先确定闭合类型的依赖，归属确定后才在目标模块内分配导入别名并生成类。</summary>
        private sealed record InternalTypePlan(ReachedType Type, string Name, string? BaseName, bool HasLayout,
            bool IsStruct, bool PreciseInitialization, List<string> Tags, ModuleScope Imports,
            IEnumerable<DispatchBridge> Bridges, List<InternalFieldPlan> InstanceFields, List<InternalFieldPlan> StaticFields)
        {
            public HashSet<string> Users { get; } = new(StringComparer.Ordinal);
            public HashSet<string> InitializerReads { get; } = new(StringComparer.Ordinal);
            public List<(IrMethod Method, bool IsCctor, string? Factory)> Methods { get; } = [];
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
                var typeTags = hasLayout ? TypeFacts.CollectAssignableTypeTags(set, asm, type.Handle, formatter, typeArgs)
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

                    // 构造器随类实例化。普通方法仅保留可达且声明类型实参匹配的实例。
                    // 静态容器只提供可达的成员，不能连带翻译整个框架类型的其他构造器。
                    IEnumerable<Instantiation> instantiations = !framework && hasLayout && (isCtor || isCctor)
                        ? [typeInst]
                        : reachedPrivateMethods[(asm, mh)]
                            .Where(rm => TypeArgumentKey(rm.Inst.TypeArgs) == typeInstKey)
                            .Select(static rm => rm.Inst);
                    foreach (var mInst in instantiations)
                    {
                        if (framework && !reachability.FrameworkBodies.Contains(asm, mh, mInst)) continue;
                        if (!emittedMethodKeys.Add((mh, mInst.Key))) continue;
                        var ir = Lower(scope, null, asm, mh, mInst);
                        if (ir is null) continue;

                        // 延迟初始化的 .cctor 在首次访问时运行。只有立即执行的 static 块
                        // 才能在 ES 模块求值期间读到循环依赖上的未初始化字段。
                        if (framework) frontend.Bindings.ObserveManaged(ir);
                        moduleImports.CollectImports(ir, isCctor && !preciseInitialization ? initializerReads : null);

                        item.Methods.Add((ir, isCctor, isCtor
                            ? TypePlan.MangledFactoryName(mDef.DecodeSignature(formatter, mInst)) : null));
                    }
                }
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
                foreach (var field in instanceFields.Concat(staticFields)) field.Initialize(moduleImports, formatter);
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
                    if (preciseInitialization) AddInitializedField(members, jsClass, sf);
                    else members.Add(FieldOf(sf.JsName, sf.InitExpression, isStatic: true));
                }
                foreach (var inf in instanceFields)
                    members.Add(FieldOf(inf.JsName, inf.InitExpression, isStatic: false));

                if (isStruct)
                    AddStructMethods(members, jsClass, instanceFields, moduleImports);

                foreach (var (ir, isCctor, factory) in item.Methods)
                {
                    if (isCctor)
                    {
                        var initializer = RenderIrBody(ir, moduleImports, isExport: false);
                        if (preciseInitialization)
                            AddLazyInitializer(members, jsClass, displayTag, staticFields, initializer, moduleImports);
                        else
                            members.Add(EagerInitializer(initializer));
                        continue;
                    }

                    var jsParamNames = ir.Parameters.Skip(ir.IsInstance ? 1 : 0).Select(static p => p.Name).ToList();
                    if (factory != null)
                        members.Add(ConstructorFactory(jsClass, factory, ir.JsName, jsParamNames));

                    var methodBody = RenderIrBody(ir, moduleImports, isExport: false);
                    if (preciseInitialization && (!ir.IsInstance || factory != null || isStruct))
                        methodBody = BodyOf([InitializeType(jsClass), .. methodBody.Body]);
                    members.Add(MethodOf(ir.JsName, jsParamNames, methodBody, isStatic: !ir.IsInstance));
                }

                AddBridges(members, jsClass, item.Bridges);
                var declaration = ClassOf(jsClass, item.BaseName, members);
                typeStatements.Add(item.Users.Count > 1 ? ExportDeclaration(declaration) : declaration);
                if (reachability.DynamicTypes?.Contains(item.Type.DisplayName) == true)
                {
                    moduleImports.UseHelper(RuntimeOp.DynamicRegisterType);
                    typeStatements.Add(new NonSpecialExpressionStatement(moduleImports.RuntimeCall(
                        RuntimeOp.DynamicRegisterType, Literal(typeTags[0]), new Identifier(jsClass))));
                }
            }
        }
    }
}
