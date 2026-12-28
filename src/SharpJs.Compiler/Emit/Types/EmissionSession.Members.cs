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
    private sealed record InternalFieldPlan(string JsName, Metadata.TypeInfo Type, bool IsStruct, bool HasLayout, bool RequiresConstruction)
    {
        // 默认值工厂可能需要导入，必须等模块局部别名确定后再生成表达式。
        public Expression InitExpression { get; private set; } = null!;
        public void Initialize(ModuleScope imports) => InitExpression = imports.Initializer(Type);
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
                if (!hasLayout && !isStatic) continue;
                var name = metadata.GetString(f.Name);
                var fType = f.DecodeSignature(formatter, typeInst);
                var isVt = TypeFacts.NeedsValueCopy(set, fType, formatter);
                var plan = moduleImports.CollectDefault(fType);
                if (isVt && !isStatic && plan.Layout == null) moduleImports.UseHelper(RuntimeOp.CopyValue);
                var jsName = isStatic ? TypePlan.MangledStaticFieldName(name) : TypePlan.MangledInstanceFieldName(name);
                var fields = isStatic ? staticFields : instanceFields;
                fields.Add(new InternalFieldPlan(jsName, fType, isVt, plan.Layout != null, plan.RequiresConstruction));
            }

            instanceFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            staticFields.Sort(static (l, r) => string.CompareOrdinal(l.JsName, r.JsName));
            return (instanceFields, staticFields);
        }

        private void AddStructMethods(List<Node> members, string jsClass,
            List<InternalFieldPlan> instanceFields, ModuleScope moduleImports)
        {
            // 省略目标时独立复制，写回时复用原存储。已有的 this 可能指向嵌套字段，
            // 因此逐层复用值字段的目标，普通引用字段只复制引用。
            var cloneBody = new StatementBuilder();
            cloneBody.Add(new NonSpecialExpressionStatement(new AssignmentExpression(
                Operator.NullishCoalescingAssignment, new Identifier("$c"), NewExpressionOf(jsClass))));
            foreach (var inf in instanceFields)
            {
                var source = Member(new ThisExpression(), inf.JsName);
                var target = Member(new Identifier("$c"), inf.JsName);
                Expression cloneValue = !inf.IsStruct ? source :
                    inf.HasLayout ? Invoke(Member(source, "$clone"), target)
                    : moduleImports.RuntimeCall(RuntimeOp.CopyValue, source, target);
                cloneBody.Add(new NonSpecialExpressionStatement(Assign(target, cloneValue)));
            }
            cloneBody.Add(new ReturnStatement(new Identifier("$c")));
            members.Add(MethodOf("$clone", ["$c"], BodyOf(cloneBody.Items), isStatic: false));
            if (!reachability.StructComparisons.TryGetValue(jsClass, out var plan)) return;
            if (plan.Compare) AddFieldEquality(members, plan, moduleImports);
            if (plan.HashCount > 0) AddFieldHash(members, plan, moduleImports);
        }

        private static void AddFieldEquality(List<Node> members, StructComparison plan, ModuleScope moduleImports)
        {
            if (plan.Fields.Count != 0) moduleImports.UseHelper(RuntimeOp.FieldEquals);
            var checks = new StatementBuilder();
            foreach (var field in plan.Fields)
            {
                var name = TypePlan.MangledInstanceFieldName(field.Name);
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
            moduleImports.UseHelper(RuntimeOp.ValueHash);
            var body = new StatementBuilder();
            for (int i = 0; i < plan.HashCount; i++)
            {
                var field = plan.Fields[i];
                var read = Member(new ThisExpression(), TypePlan.MangledInstanceFieldName(field.Name));
                if (field.Copy) moduleImports.UseHelper(RuntimeOp.CopyValue);
                Expression value = field.Copy ? moduleImports.RuntimeCall(RuntimeOp.CopyValue, read) : read;
                var hash = new ReturnStatement(moduleImports.RuntimeCall(RuntimeOp.ValueHash, value,
                    Literal(TypeFacts.ComparisonTag(field.Type))));
                body.Add(i == plan.HashCount - 1 ? hash : new IfStatement(NullishTest(read, present: true), hash, null));
            }
            members.Add(MethodOf("$hashCode", [], BodyOf(body.Items), isStatic: false));
        }

        private void AddBridges(List<Node> members, string jsClass, IEnumerable<DispatchBridge> bridges)
        {
            if (reachability.JsonGetters.TryGetValue(jsClass, out var getters))
            {
                var properties = new List<Node>();
                foreach (var getter in getters)
                {
                    Expression read = Invoke(Member(new ThisExpression(), getter.Method));
                    if (getter.Boolean) read = Unary(Operator.LogicalNot, Unary(Operator.LogicalNot, read));
                    // 普通对象字面量中的 __proto__ 会设置原型，计算属性才能保留同名数据字段。
                    properties.Add(new ObjectProperty(PropertyKind.Init, Literal(getter.Name), read,
                        computed: getter.Name == "__proto__", shorthand: false, method: false));
                }
                members.Add(MethodOf("toJSON", [], BodyOf([new ReturnStatement(
                    new ObjectExpression(NodeList.From<Node>(properties)))]), isStatic: false));
            }

            foreach (var bridge in bridges)
            {
                var parameters = Enumerable.Range(0, bridge.Arity).Select(static i => "$a" + i).ToArray();
                var args = parameters.Select(static name => (Expression)new Identifier(name)).ToArray();
                var call = bridge.DefaultOwner is { } owner
                    ? Invoke(PrototypeCall(owner, bridge.Method), [new ThisExpression(), .. args])
                    : Invoke(Member(new ThisExpression(), bridge.Method), args);
                members.Add(MethodOf(bridge.Slot, parameters, BodyOf([new ReturnStatement(call)]), isStatic: false));
            }
        }
    }
}
