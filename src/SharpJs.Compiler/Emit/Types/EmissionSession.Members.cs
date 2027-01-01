using System.Reflection;
using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>内部字段的默认值表达式由普通类字段或延迟初始化器择一使用。</summary>
    private sealed record InternalFieldPlan(FieldDefinitionHandle Handle, string JsName, Metadata.TypeInfo Type, bool IsStruct, bool RequiresConstruction)
    {
        // 默认值工厂可能需要导入，必须等模块局部别名确定后再生成表达式。
        public Expression InitExpression { get; private set; } = null!;
        public void Initialize(ModuleScope imports) =>
            InitExpression = imports.Initializer(Type);
    }

    private sealed partial class EmissionSession
    {
        private (List<InternalFieldPlan> Instance, List<InternalFieldPlan> Static) PlanInternalFields(
            ReachedType type, Instantiation typeInst, ModuleScope moduleImports, bool hasLayout)
        {
            var asm = type.Assembly;
            var metadata = asm.Metadata;
            var def = metadata.GetTypeDefinition(type.Handle);
            var instanceFields = new List<InternalFieldPlan>();
            var staticFields = new List<InternalFieldPlan>();

            foreach (var fh in def.GetFields())
            {
                if (FrameworkAssembly.IsFramework(asm) && !reachability.FrameworkBodies.HasField(asm, fh, typeInst.Key))
                    continue;
                var f = metadata.GetFieldDefinition(fh);
                var isStatic = f.Attributes.HasFlag(FieldAttributes.Static);
                // ldtoken 和 ldsflda 所需的 RVA 字节已经由原映像投影。不能为未访问的
                // 数据块再构造一个全零结构体，尤其不能在循环导入期间读取它的类声明。
                if (isStatic && f.GetRelativeVirtualAddress() != 0 &&
                    !reachability.Fields.Any(field => field.Assembly == asm && field.Handle == fh)) continue;
                if (!hasLayout && !isStatic) continue;
                var fType = f.DecodeSignature(formatter, typeInst);
                var isVt = TypeFacts.NeedsValueCopy(set, fType, formatter);
                var plan = moduleImports.CollectDefault(fType);
                if (isVt && !isStatic) moduleImports.UseHelper(RuntimeOp.CopyValue);
                var jsName = frontend.Session.MemberNames.Field(asm, fh, typeInst.TypeArgs);
                var fields = isStatic ? staticFields : instanceFields;
                if (!isStatic && VectorStorage.IsWordPair(asm, type.Handle, fType))
                {
                    var (low, high) = VectorStorage.Words(jsName);
                    var word = formatter.GetPrimitiveType(PrimitiveTypeCode.Int32);
                    fields.Add(new(fh, low, word, false, false));
                    fields.Add(new(fh, high, word, false, false));
                    continue;
                }
                fields.Add(new InternalFieldPlan(fh, jsName, fType, isVt, plan.RequiresConstruction));
            }

            instanceFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            staticFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return (instanceFields, staticFields);
        }

        private static void AddStructMethods(List<Node> members, InternalTypePlan item, ModuleScope moduleImports)
        {
            // 省略目标时独立复制，写回时复用原存储。已有的 this 可能指向嵌套字段，
            // 因此逐层复用值字段的目标，普通引用字段只复制引用。
            var cloneBody = new StatementBuilder();
            cloneBody.Add(new NonSpecialExpressionStatement(new AssignmentExpression(
                Operator.NullishCoalescingAssignment, new Identifier("$c"), NewExpressionOf(moduleImports.TypeName(item.Key)))));
            foreach (var inf in item.InstanceFields)
            {
                var source = Member(new Identifier("$source"), inf.JsName);
                var target = Member(new Identifier("$c"), inf.JsName);
                Expression cloneValue = !inf.IsStruct ? source : moduleImports.RuntimeCall(RuntimeOp.CopyValue, source, target);
                cloneBody.Add(new NonSpecialExpressionStatement(Assign(target, cloneValue)));
            }
            cloneBody.Add(new ReturnStatement(new Identifier("$c")));
            members.Add(MethodOf("$copy", ["$source", "$c"], BodyOf(cloneBody.Items), isStatic: true));
            if (item.Comparison is not { } plan) return;
            if (plan.Compare) AddFieldEquality(members, plan, moduleImports);
            if (plan.HashCount > 0) AddFieldHash(members, plan, moduleImports);
        }

        private static void AddFieldEquality(List<Node> members, StructComparison plan, ModuleScope moduleImports)
        {
            var checks = new StatementBuilder();
            foreach (var field in plan.Fields)
            {
                var name = field.Name;
                var comparison = moduleImports.RuntimeCall(RuntimeOp.FieldEquals,
                    Member(new ThisExpression(), name), Member(new Identifier("$other"), name),
                    Literal(TypeFacts.ComparisonTag(field.Type)));
                checks.Add(new IfStatement(Unary(Operator.LogicalNot, comparison),
                    new ReturnStatement(ExprBoolean(false)), null));
            }
            checks.Add(new ReturnStatement(ExprBoolean(true)));
            members.Add(MethodOf("$fieldsEqual", ["$other"], BodyOf(checks.Items), isStatic: false));
        }

        /// <summary>字段在 ValueType.GetHashCode 中以装箱副本调用。引用字段保留身份，首个非空引用结束查找。</summary>
        private static void AddFieldHash(List<Node> members, StructComparison plan, ModuleScope moduleImports)
        {
            var body = new StatementBuilder();
            for (int i = 0; i < plan.HashCount; i++)
            {
                var field = plan.Fields[i];
                var read = Member(new ThisExpression(), field.Name);
                Expression value = field.Copy ? moduleImports.RuntimeCall(RuntimeOp.CopyValue, read) : read;
                var hash = new ReturnStatement(moduleImports.RuntimeCall(RuntimeOp.ValueHash, value,
                    Literal(TypeFacts.ComparisonTag(field.Type))));
                body.Add(i == plan.HashCount - 1 ? hash : new IfStatement(NullishTest(read, present: true), hash, null));
            }
            members.Add(MethodOf("$hashCode", [], BodyOf(body.Items), isStatic: false));
        }

        private sealed record BridgePlan(DispatchBridge Bridge, WebSignature? Callback, bool ProjectObject);

        /// <summary>桥接的依赖须在模块导入分配前确定。托管接口转发不经过 JS 边界。</summary>
        private List<BridgePlan> PlanBridges(IEnumerable<DispatchBridge> bridges, ModuleScope imports)
        {
            var plans = new List<BridgePlan>();
            foreach (var bridge in bridges)
            {
                if (bridge.DefaultOwner is { } owner) imports.ReferencedTypes.Add(owner);
                if (bridge.HostDeclaration is not { } host)
                {
                    plans.Add(new(bridge, null, false));
                    continue;
                }
                var signature = host.Definition.DecodeSignature(formatter, host.Owner.Inst);
                var project = TypeShapeInfo.IsPrimitive(signature.ReturnType, PrimitiveTypeCode.Object);
                if (project) imports.UseHelper(RuntimeOp.HostValue);
                var boundaries = new IrBuilder.BoundaryContext(set, frontend.Session, host.Owner.Assembly,
                    formatter, bindings, NewScope());
                var callback = boundaries.Callback(signature);
                imports.CollectProjection(callback);
                plans.Add(new(bridge, callback, project));
            }
            return plans;
        }

        private void AddBridges(List<Node> members, string typeKey, IEnumerable<BridgePlan> bridges, ModuleScope imports)
        {
            if (reachability.JsonGetters.TryGetValue(typeKey, out var getters))
            {
                var properties = new List<Node>();
                foreach (var getter in getters)
                {
                    Expression read = Invoke(Member(new ThisExpression(), getter.Method));
                    if (getter.Result.ProjectsValue) read = imports.WrapOutbound(read, getter.Result);
                    // 普通对象字面量中的 __proto__ 会设置原型，计算属性才能保留同名数据字段。
                    properties.Add(new ObjectProperty(PropertyKind.Init, Literal(getter.Name), read,
                        computed: getter.Name == "__proto__", shorthand: false, method: false));
                }
                members.Add(MethodOf("toJSON", [], BodyOf([new ReturnStatement(
                    new ObjectExpression(NodeList.From<Node>(properties)))]), isStatic: false));
            }

            foreach (var (bridge, callback, projectObject) in bridges)
            {
                var parameters = Enumerable.Range(0, bridge.Arity).Select(static i => "$a" + i).ToArray();
                var args = parameters.Select(static name => (Expression)new Identifier(name)).ToArray();
                if (callback != null)
                    for (var i = 0; i < args.Length; i++)
                        args[i] = imports.WrapInboundExpr(args[i], callback.Parameters[i]) ?? args[i];
                Expression call = bridge.DefaultOwner is { } owner
                    ? Invoke(PrototypeCall(imports.TypeName(owner), bridge.Method), [new ThisExpression(), .. args])
                    : Invoke(Member(new ThisExpression(), bridge.Method), args);
                if (callback != null)
                    call = projectObject ? imports.RuntimeCall(RuntimeOp.HostValue, call) : imports.WrapOutbound(call, callback.Result);
                members.Add(MethodOf(bridge.Slot, parameters, BodyOf([new ReturnStatement(call)]), isStatic: false));
            }
        }
    }
}
