using System.Collections.Immutable;
using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>只登记动态站点命中的闭合声明。保留声明槽，执行时从实际接收者的原型读取重写。</summary>
    private sealed record DynamicRegistration(DynamicMember Member, string? Slot, bool Static, DynamicMemberKind Kind,
        ImmutableArray<TypeInfo> TypeArguments, ImmutableArray<TypeInfo> Parameters, TypeInfo? Result,
        ImmutableArray<TypeInfo> OpenParameters = default, DynamicInference Inference = default, string? CallingContext = null,
        DynamicCallLayout? Layout = null, IrArrayLayout? Rest = null);

    private sealed partial class EmissionSession
    {
        private void PlanDynamicMembers(InternalTypePlan item, Instantiation instance,
            ILookup<MethodDispatch.Owner, DynamicDeclaration> candidates)
        {
            var assembly = item.Type.Assembly;
            var owner = new MethodDispatch.Owner(assembly, item.Type.Handle, instance);
            foreach (var entry in candidates[owner])
            {
                if (entry.Kind == DynamicMemberKind.Field)
                {
                    var field = item.InstanceFields.Single(f => f.Handle == entry.Handle);
                    var write = entry.Member.Operation == RuntimeOp.DynamicSetMember;
                    (item.DynamicMembers ??= []).Add(new(entry.Member, field.JsName, false, entry.Kind, [],
                        write ? [field.Type] : [], write ? null : field.Type));
                    continue;
                }
                var method = new MethodDispatch.Method(owner with { Inst = entry.Instance }, (MethodDefinitionHandle)entry.Handle);
                var slot = entry.Member.Operation == RuntimeOp.DynamicInvokeConstructor
                    ? frontend.Session.MemberNames.Factory(assembly, method.Handle, entry.Instance) : frontend.Session.MemberNames.Slot(method);
                (item.DynamicMembers ??= []).Add(DescribeDynamicMethod(owner, entry, slot, item.Imports));
            }
            if (item.DynamicMembers != null) item.Imports.UseHelper(RuntimeOp.DynamicRegisterMember);
        }

        private DynamicRegistration DescribeDynamicMethod(MethodDispatch.Owner owner, DynamicDeclaration entry, string slot,
            ModuleScope imports)
        {
            var method = owner.Assembly.Metadata.GetMethodDefinition((MethodDefinitionHandle)entry.Handle);
            var signature = method.DecodeSignature(formatter, entry.Instance);
            var factory = entry.Member.Operation == RuntimeOp.DynamicInvokeConstructor;
            bool inferred = entry.Kind == DynamicMemberKind.InferredMethod;
            var layout = entry.Layout;
            IrArrayLayout? rest = null;
            if (layout is { Expanded: true })
            {
                var boundaries = new IrBuilder.BoundaryContext(set, frontend.Session, owner.Assembly, formatter, bindings, NewScope());
                var vector = signature.ParameterTypes[^1];
                rest = boundaries.Inbound(vector, MarshallingTable.Storage(vector, formatter)).InboundArray!;
                imports.CollectArray(rest, 1);
            }
            ImmutableArray<TypeInfo> Project(ImmutableArray<TypeInfo> types) => layout?.Project(types) ?? types;
            return new(entry.Member, entry.SatisfiesConstraints ? slot : null, factory || !signature.Header.IsInstance, entry.Kind,
                inferred ? [] : entry.Instance.MethodArgs, Project(signature.ParameterTypes), signature.ReturnType,
                inferred ? Project(method.DecodeSignature(formatter, owner.Inst).ParameterTypes) : [],
                entry.Inference, entry.CallingContext, layout, rest);
        }

        private void RegisterDynamicMembers(List<DynamicRegistration> registrations, string owner, ModuleScope imports,
            List<Statement> statements)
        {
            var parameters = registrations.SelectMany(entry => entry.Parameters).Distinct().ToArray();
            var arguments = parameters.Union(reachability.DynamicArguments).ToArray();
            var sources = parameters.ToDictionary(t => t, t => TypeVariance.ConversionSources(set, formatter, t, arguments));
            foreach (var entry in registrations)
                statements.Add(RegisterDynamicMember(entry, owner, imports, sources));
        }

        /// <summary>调用点和声明共享闭合类型标签。值存储另列，保留 Nullable 的空值和引用参数的装箱身份。</summary>
        private Statement RegisterDynamicMember(DynamicRegistration entry, string jsClass, ModuleScope imports,
            IReadOnlyDictionary<TypeInfo, ImmutableArray<string>> sources)
        {
            DynamicStorage Storage(TypeInfo type) => TypeVariance.StorageForDynamic(set, formatter, type);

            Expression owner = entry.Static ? new Identifier(jsClass) : Member(new Identifier(jsClass), "prototype");
            static Expression Tags(ImmutableArray<TypeInfo> types, Func<TypeInfo, Expression> tag) =>
                types.IsEmpty ? Null() : new ArrayExpression(NodeList.From<Expression?>(types.Select(tag)));

            Expression ParameterStorage(TypeInfo type, int index)
            {
                var storage = Storage(type);
                if (!entry.OpenParameters.IsDefaultOrEmpty && MethodInference.Participate(entry.OpenParameters[index]))
                    storage |= DynamicStorage.Inferred;
                return Integer((int)storage);
            }

            Expression Conversions(TypeInfo type) => sources[type].IsEmpty ? Null() :
                new ArrayExpression(NodeList.From<Expression?>(sources[type].Select(t => Literal(t))));

            var result = entry.Result;
            return new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.DynamicRegisterMember, [
                owner, Integer((int)entry.Member.Operation), Literal(entry.Member.Name), entry.Slot == null ? Null() : Literal(entry.Slot), Integer((int)entry.Kind),
                Tags(entry.TypeArguments, t => Literal(TypeFacts.RuntimeTypeTag(t))),
                Tags(entry.Parameters, t => Literal(TypeFacts.ComparisonTag(t))),
                entry.Parameters.IsEmpty ? Null() : new ArrayExpression(NodeList.From<Expression?>(entry.Parameters.Select(ParameterStorage))),
                result != null && Storage(result) != DynamicStorage.Reference ? Literal(TypeFacts.ComparisonTag(result)) : Null(),
                entry.Parameters.Any(t => !sources[t].IsEmpty) ? Tags(entry.Parameters, Conversions) : Null(),
                entry.Inference.Sources.IsDefaultOrEmpty ? Null() : new ArrayExpression(NodeList.From<Expression?>(
                    entry.Inference.Sources.Select(t => t == null ? (Expression)Null() : Literal(TypeFacts.RuntimeTypeTag(t))))),
                entry.CallingContext == null ? Null() : Literal(entry.CallingContext), ExprBoolean(entry.Static),
                .. ArgumentAdapter(entry, imports)]));
        }

        // 适配器只读取已经转换好的实参快照。默认值和 params 数组只交给胜出的候选。
        private static Expression[] ArgumentAdapter(DynamicRegistration entry, ModuleScope imports)
        {
            if (entry.Layout is not { } layout) return [];
            var args = new Identifier("args");
            var rest = new Identifier("rest");
            var values = new List<Expression?>();
            foreach (var p in layout.Fixed)
                values.Add(p.Argument < 0 ? Constant(p.Default) :
                    new MemberExpression(args, Integer(p.Argument), computed: true, optional: false));
            if (layout.Expanded) values.Add(rest);
            var adapter = new ArrowFunctionExpression(NodeList.From<Node>(layout.Expanded ? [args, rest] : [args]),
                new ArrayExpression(NodeList.From(values)), true, false);
            return [layout.Names == null ? Null() : Literal(layout.Names), adapter, ExprBoolean(layout.Omitted),
                entry.Rest == null ? Null() : imports.ArrayFactory(entry.Rest), Integer(layout.RestCount)];
        }
    }
}
