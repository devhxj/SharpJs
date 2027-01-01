using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>每次发射共用一个只含不可变数据的叶模块。各使用者经过正常命名和模块链接，资源不随调用点复制。</summary>
    private sealed class ReflectionModule(GeneratedModulePaths paths)
    {
        private readonly HashSet<ImportPayload> _requested = [];
        internal bool Requested => _requested.Count != 0;
        internal string Path => field ??= paths.Claim("metadata.js");

        private readonly HashSet<ResourceUse> _resources = [];
        internal string Name(ReflectionInput input) => input.Table.ToString();

        internal void Request(ReflectionInput input, Instruction? parent)
        {
            _requested.Add(input.Table);
            if (input.Table == ImportPayload.ManifestResources) _resources.Add(ResourceUse.Resolve(parent));
        }

        /// <summary>程序集或键来自运行时值时保留所有可能命中。名称枚举只需要表顺序，不会拉入载荷。</summary>
        private readonly record struct ResourceUse(bool Entry, string? Tag, bool NamesOnly, string? Key)
        {
            internal static ResourceUse Resolve(Instruction? parent)
            {
                if (parent is not { Operation: BoundCall { Target: IrBoundCallTarget
                    { Binding.ExtraArguments.Payload: ImportPayload.ManifestResources } }, Children: [var source, ..] }) return default;
                var receiver = Value(source);
                bool entry = receiver is Instruction { Operation: BoundCall { Target: IrBoundCallTarget
                    { Binding.ExtraArguments.Payload: ImportPayload.EntryAssembly } } };
                string? tag = receiver is Instruction { Operation: BoundCall { Target: IrBoundCallTarget
                    { Binding.ExtraArguments.Payload: ImportPayload.ReflectionTypes } }, Children: [var type, ..] }
                    && Value(type) is Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.TypeToken },
                        Children: [Instruction { Operation: BoundLoadConst { Value: string token } }, ..] } ? token : null;
                // 清单绑定已验证为无参枚举或一个字符串键，最后一个操作数是清单本身。
                var names = parent.Children.Length == 2;
                var key = !names && Value(parent.Children[1]) is Instruction { Operation: BoundLoadConst { Value: string literal } }
                    ? literal : null;
                return new(entry, tag, names, key);
            }

            private static ILInstruction Value(ILInstruction input)
            {
                for (int i = 0; i < 16; i++)
                {
                    if (input is Instruction { Operation: BoundCall { Target: IrInlineCallTarget { Template.IsIdentity: true } },
                        Children: [var argument] }) input = argument;
                    else if (input is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true,
                        InitializedBeforeUse: true, Definitions: [{ Value: var stored }] } }) input = stored;
                    else break;
                }
                return input;
            }
        }

        internal ModuleDocument Emit(AssemblySet set, TypeNameFormatter formatter, ReachabilityResult reached)
        {
            var output = new ModuleDocument.Builder();
            var types = new ReflectionCatalog(set, formatter);
            var assemblies = new Dictionary<LoadedAssembly, Identifier>();
            var scope = new JsNameScope();
            if (_requested.Contains(ImportPayload.ReflectionTypes))
            {
                foreach (var type in reached.ReflectionTypes) types.Include(type);
                // 字符串和 Object 的原生构造不要求 newobj，也可通过 GetType 暴露身份。
                foreach (var code in Enum.GetValues<System.Reflection.Metadata.PrimitiveTypeCode>())
                    types.Include(formatter.GetPrimitiveType(code));
            }

            var images = types.Entries.Values.Select(entry => entry.Assembly).Append(set.Main)
                .Distinct().OrderBy(image => image.Name, StringComparer.Ordinal);
            foreach (var image in images)
            {
                var root = image == set.Main && _requested.Contains(ImportPayload.EntryAssembly);
                var name = root ? nameof(ImportPayload.EntryAssembly) :
                    scope.AllocateNumbered("$assembly$" + JsNaming.EscapeIdentifier(image.Name));
                var id = new Identifier(name);
                assemblies.Add(image, id);
                EmitValue(id, Object(
                    Property(nameof(AssemblyIdentity.Name), Literal(image.Name)),
                    Property(nameof(AssemblyIdentity.FullName), Literal(image.FullName))), root);
            }

            // 以目录中的类型身份统计复用，避免同名的不同程序集或数组后缀合并。
            var arguments = new Dictionary<ReflectionCatalog.Entry, Identifier>(ReferenceEqualityComparer.Instance);
            var uses = new Dictionary<ReflectionCatalog.Entry, int>(ReferenceEqualityComparer.Instance);
            foreach (var argument in types.Entries.Values.SelectMany(entry => entry.Arguments))
                uses[argument] = uses.GetValueOrDefault(argument) + 1;
            if (_requested.Contains(ImportPayload.ReflectionTypes))
                EmitValue(new Identifier(nameof(ImportPayload.ReflectionTypes)), Dictionary(types.Entries.Select(row =>
                {
                    var entry = row.Value;
                    var properties = new List<Node>
                    {
                        Property(nameof(ReflectedType.Assembly), assemblies[entry.Assembly]),
                        Property(nameof(ReflectedType.FullName), FullName(entry))
                    };
                    if (entry.Namespace != null) properties.Add(Property(nameof(ReflectedType.Namespace), Literal(entry.Namespace)));
                    if (entry.Definition != null) properties.Add(Property(nameof(ReflectedType.Definition), Literal(entry.Definition)));
                    if (entry.ValueType) properties.Add(Property(nameof(ReflectedType.ValueType), ExprBoolean(true)));
                    return Key(row.Key, new ObjectExpression(NodeList.From(properties)));
                })), true);

            if (_requested.Contains(ImportPayload.ManifestResources))
                EmitValue(new Identifier(nameof(ImportPayload.ManifestResources)), Dictionary(Manifests()), true);
            return output.Build(Path);

            // 按声明顺序放入带程序集限定名的实参。只在泛型中使用一次的参数直接内联。
            // 反射表仍交付完整字符串，无需解析标签或在每次 Type.FullName 查询时重新拼接。
            Expression FullName(ReflectionCatalog.Entry type, bool qualified = false)
            {
                int arity = type.Arguments.Length;
                if (arity == 0 && !qualified) return Literal(type.DeclaredName + type.Suffix);
                var text = qualified ? "[" + type.DeclaredName : type.DeclaredName;
                var holes = new Expression[qualified ? arity + 1 : arity];
                var parts = new string[holes.Length + 1];
                for (int i = 0; i < arity; i++)
                {
                    parts[i] = i == 0 ? text + "[" : ",";
                    holes[i] = QualifiedArgument(type.Arguments[i]);
                }
                parts[arity] = (arity == 0 ? text : "]") + type.Suffix;
                if (qualified)
                {
                    parts[arity] += ", ";
                    holes[arity] = Member(assemblies[type.Assembly], nameof(AssemblyIdentity.FullName));
                    parts[^1] = "]";
                }
                return StringTemplate(parts, holes);
            }

            Expression QualifiedArgument(ReflectionCatalog.Entry argument)
            {
                if (arguments.TryGetValue(argument, out var id)) return id;
                var name = FullName(argument, qualified: true);
                if (uses[argument] == 1) return name;
                id = new Identifier(scope.AllocateNumbered("$argument", first: arguments.Count));
                arguments.Add(argument, id);
                EmitValue(id, name, false);
                return id;
            }

            IEnumerable<ObjectProperty> Manifests()
            {
                foreach (var image in assemblies.Keys)
                {
                    if (image.Metadata.ManifestResources.Count == 0) continue;
                    var requests = _resources.Where(r => r.Entry ? image == set.Main :
                        r.Tag == null || !types.Entries.TryGetValue(r.Tag, out var type) || type.Assembly == image).ToArray();
                    if (requests.Length == 0) continue;
                    bool NeedsData(string name) => requests.Any(r => !r.NamesOnly && (r.Key == null || r.Key == name));
                    var items = image.EmbeddedResources(NeedsData, requests.Any(r => r.NamesOnly)).Select(item =>
                    {
                        var name = Property(nameof(EmbeddedResource.Name), Literal(item.Name));
                        return item.Base64 == null ? Object(name) :
                            Object(name, Property(nameof(EmbeddedResource.Data), Literal(item.Base64)));
                    }).ToArray();
                    if (items.Length > 0) yield return Key(image.Name, new ArrayExpression(NodeList.From<Expression?>(items)));
                }
            }

            void EmitValue(Identifier name, Expression expression, bool export)
            {
                var variable = new VariableDeclaration(VariableDeclarationKind.Const,
                    NodeList.From(new VariableDeclarator(name, expression)));
                output.Add(export ? ExportDeclaration(variable) : variable);
            }
        }

        private static ObjectExpression Object(params Node[] properties) => new(NodeList.From(properties));

        // 程序集简单名和类型名都是外部键，含 __proto__ 和 constructor 时也不能进入原型。
        private static ObjectExpression Dictionary(IEnumerable<ObjectProperty> entries) =>
            Object([Property("__proto__", Null()), .. entries]);

        private static ObjectProperty Key(string key, Expression value) =>
            new(PropertyKind.Init, Literal(key), value, computed: true, shorthand: false, method: false);

        private static ObjectProperty Property(string name, Expression value) =>
            new(PropertyKind.Init, new Identifier(name), value, computed: false, shorthand: false, method: false);
    }
}
