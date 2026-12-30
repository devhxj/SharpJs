using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using ParameterFlags = System.Reflection.GenericParameterAttributes;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class DeclarationTypes
    {
        private readonly HashSet<string> parameterNames = new(StringComparer.Ordinal);

        // 只有 TS 语法本身保留的名称在这里处理。库类型由使用它的声明登记。
        private static readonly HashSet<string> ReservedTypes = new(StringComparer.Ordinal)
        {
            "any", "bigint", "boolean", "never", "number", "object", "string", "symbol", "unknown",
            "keyof", "infer", "readonly", "unique"
        };

        private static string TypeIdentifier(string raw) =>
            ReservedTypes.Contains(raw) ? "$" + raw : JsIdentifier.Escape(raw);

        /// <summary>按实际引用保留 TS 全局类型，避免生成 type Array = { items: Array&lt;...&gt; } 的自捕获。</summary>
        internal string GlobalType(string name)
        {
            used.Reserve(name);
            return name;
        }

        /// <summary>按整个模块实际用到的类型分配稳定名称。只在存在重名或遮蔽时重写声明。</summary>
        /// <remarks>初次描述签名时可遇到递归布局以及稍后才出现的宿主类型。等依赖完整后再统一消歧，
        /// 避免把类型名按首次发现的先后次序分配给两个同名的值对象。</remarks>
        internal bool AllocateTypeNames()
        {
            bool changed = false;
            foreach (var (key, name) in used.Declare(names.Select(pair =>
            {
                var (image, handle, arguments) = pair.Key;
                return new JsDeclaration<Alias>(pair.Key, pair.Value, pair.Value,
                    image.Name + "|" + image.TypeName(handle) + arguments);
            })))
            {
                changed |= names[key] != name;
                names[key] = name;
            }
            if (!changed && !parameterNames.Overlaps(used.Names)) return false;
            definitions.Clear();
            emitted.Clear();
            return true;
        }

        internal (string Header, string[] Names) Parameters(IrMethod method) =>
            method.GenericParameterCount > 0 && method.Assembly is { } image
                ? Parameters(image, image.Metadata.GetMethodDefinition(method.MethodHandle).GetGenericParameters())
                : ("", []);

        /// <summary>先绑定整个形参表，再解析约束。签名、委托实参和约束中的同一序号始终引用同一个名字。</summary>
        private (string Header, string[] Names) Parameters(LoadedAssembly image, GenericParameterHandleCollection handles)
        {
            if (handles.Count == 0) return ("", []);
            var reader = image.Metadata;
            var parameters = handles.Select(reader.GetGenericParameter).OrderBy(p => p.Index).ToArray();
            var scope = new JsNameScope(used.Contains);
            var allocated = new string[parameters.Length];
            foreach (var (index, name) in scope.Declare(parameters.Select(parameter =>
            {
                var raw = reader.GetString(parameter.Name);
                var preferred = TypeIdentifier(raw.Length == 0 ? "T" + parameter.Index : raw);
                return new JsDeclaration<int>(parameter.Index, preferred, preferred, raw + "|" + parameter.Index);
            })))
            {
                allocated[index] = name;
                parameterNames.Add(name);
            }
            return ("<" + string.Join(", ", parameters.Select(Declare)) + ">", allocated);

            string Declare(GenericParameter parameter)
            {
                var name = allocated[parameter.Index];
                var bounds = new List<string>();
                foreach (var handle in parameter.GetConstraints())
                {
                    var type = TokenResolver.TypeOf(image, reader.GetGenericParameterConstraint(handle).Type,
                        formatter, Instantiation.Empty);
                    var bound = Describe(type, parameters: allocated);
                    if (bound != "unknown" && !bounds.Contains(bound)) bounds.Add(bound);
                }
                // struct 允许 number、bigint 等基元，只能证明不为 null。class 也可以是 string，
                // new() 和托管接口不保证 JS 端有构造器或原型，因此不能凭这些标记添加 object 约束。
                if (bounds.Count == 0 && (parameter.Attributes & ParameterFlags.NotNullableValueTypeConstraint) != 0)
                    bounds.Add("{}");
                return bounds.Count == 0 ? name : name + " extends " + string.Join(" & ", bounds);
            }
        }
    }
}
