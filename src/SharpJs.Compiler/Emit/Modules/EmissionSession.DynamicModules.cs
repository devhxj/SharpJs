using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>动态绑定按声明查找重载，模块自身只保留一份可调用的函数引用。</summary>
    private sealed record DynamicModulePlan(string Tag, string Name)
    {
        internal List<DynamicRegistration> Members { get; } = [];
        internal SortedDictionary<string, IrModuleCallTarget> Functions { get; } = new(StringComparer.Ordinal);
    }

    private sealed partial class EmissionSession
    {
        private void PlanDynamicModule(ModuleEmitPlan plan, ModuleRecord module,
            ILookup<MethodDispatch.Owner, DynamicDeclaration> candidates)
        {
            var owner = new MethodDispatch.Owner(module.Assembly, module.TypeHandle, Instantiation.Empty);
            if (!candidates.Contains(owner)) return;
            var imports = plan.Imports;
            var tag = TypeFacts.RuntimeTypeTag(module.Assembly.DefinitionType(module.TypeHandle));
            var registration = new DynamicModulePlan(tag, imports.ReserveDeclaration("$dynamic"));
            plan.Dynamic.Add(registration);
            imports.UseHelper(RuntimeOp.DynamicRegisterType);
            imports.UseHelper(RuntimeOp.DynamicRegisterMember);
            foreach (var entry in candidates[owner])
            {
                var handle = (MethodDefinitionHandle)entry.Handle;
                var signature = module.Assembly.Metadata.GetMethodDefinition(handle).DecodeSignature(formatter, entry.Instance);
                var target = IrBuilder.ModuleCall(module, handle, entry.Instance, signature, formatter, frontend.Session.Structs,
                    producer: false, cross: false);
                registration.Members.Add(DescribeDynamicMethod(owner, entry, target.JsName, imports));
                // 约束失败的候选只参与重载选择。其余候选持有函数引用，不能被折叠进某个直接调用者。
                if (!entry.SatisfiesConstraints || !registration.Functions.TryAdd(target.JsName, target)) continue;
                imports.LocalReferences.Add(target.JsName);
                imports.CollectModuleCall(target, addressTaken: true);
            }
        }

        /// <summary>函数声明在模块初始化前已建立。动态调用只需导入该模块的求值副作用，无需导出私有函数。</summary>
        private void BuildDynamicModule(ModuleEmitPlan plan, DynamicModulePlan registration)
        {
            var imports = plan.Imports;
            var properties = new List<Node>();
            foreach (var (name, target) in registration.Functions)
            {
                Expression function = new Identifier(name);
                if (target.Web != null)
                {
                    // 动态调用持有 CIL 值。公开函数若有边界转换，沿用直接调用的投影和数组身份恢复。
                    var names = new JsNameScope(imports.Reserved);
                    var parameters = target.ParameterMarshals.Select(_ => new Identifier(names.AllocateNumbered("$arg"))).ToArray();
                    function = new ArrowFunctionExpression(NodeList.From<Node>(parameters),
                        RenderCall(target, imports, [.. parameters]), true, false);
                }
                // 简写属性和计算键都按自有数据属性写入，包括名为 __proto__ 的业务函数。
                bool shorthand = function is Identifier;
                properties.Add(new ObjectProperty(PropertyKind.Init, shorthand ? function : Literal(name), function,
                    computed: !shorthand, shorthand, method: false));
            }
            var owner = new Identifier(registration.Name);
            plan.Classes.Add(new VariableDeclaration(VariableDeclarationKind.Const,
                NodeList.From(new VariableDeclarator(owner, new ObjectExpression(NodeList.From(properties))))));
            plan.Classes.Add(new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.DynamicRegisterType,
                Literal(registration.Tag), owner)));
            RegisterDynamicMembers(registration.Members, registration.Name, imports, plan.Classes);
        }
    }
}
