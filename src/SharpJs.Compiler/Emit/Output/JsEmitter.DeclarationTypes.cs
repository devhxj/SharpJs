using System.Reflection.Metadata;
using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>按实际边界表示生成当前模块的 TypeScript 类型。值对象的键、可选性和展开均来自构造时的布局。</summary>
    /// <remarks>先登记类型名再访问属性，支持自引用和相互引用。未声明 JS 形状的托管类保持 unknown。</remarks>
    private sealed partial class DeclarationTypes(AssemblySet set, TypeNameFormatter formatter, ILAstSession session)
    {
        private readonly record struct Alias(LoadedAssembly Assembly, TypeDefinitionHandle Definition, string Arguments = "");
        private readonly Dictionary<Alias, string> names = [];
        private readonly JsNameScope used = new();
        private readonly HashSet<Alias> emitted = [];
        private readonly StringBuilder definitions = new();
        private readonly HashSet<(LoadedAssembly, TypeDefinitionHandle)> delegates = [];

        public string Definitions => definitions.ToString();

        internal string Field(FieldPlan field)
        {
            var owner = field.Assembly.Metadata.GetFieldDefinition(field.Handle).GetDeclaringType();
            return Describe(field.Type, field.Marshal,
                TypeNullability.Read(set, formatter, field.Type, field.Assembly, owner, field.Handle), output: true);
        }

        /// <summary>返回值对应序号 0。即使没有对应的 Param 行，也要沿方法和声明类型查找可空上下文。</summary>
        internal TypeNullability?[] Signature(IrMethod method)
        {
            if (method.Assembly is not { } image) return new TypeNullability?[method.Parameters.Length + 1];
            return Signature(image, method.MethodHandle, method.ReturnType, method.Parameters.Select(p => p.Type));
        }

        private TypeNullability[] Signature(LoadedAssembly image, MethodDefinitionHandle handle, TypeInfo result,
            IEnumerable<TypeInfo> parameters, TypeNullability? declaringType = null)
        {
            var reader = image.Metadata;
            var method = reader.GetMethodDefinition(handle);
            var handles = method.GetParameters().ToDictionary(h => reader.GetParameter(h).SequenceNumber);
            return [.. parameters.Prepend(result).Select((type, index) =>
                TypeNullability.Read(set, formatter, type, image, method.GetDeclaringType(),
                    handles.GetValueOrDefault(index), handle, declaringType))];
        }

        internal string Describe(TypeInfo type, MarshalSpec? marshal = null, TypeNullability? nullability = null,
            string[]? parameters = null, bool output = false)
        {
            var name = DescribeCore(type, marshal, nullability, parameters, output);
            return nullability?.Nullable == true && name is not ("unknown" or "never" or "void") &&
                   !name.EndsWith(" | null", StringComparison.Ordinal) && !TypeFacts.IsValueType(set, type, formatter)
                ? name + " | null" : name;
        }

        private string DescribeCore(TypeInfo type, MarshalSpec? marshal, TypeNullability? nullability, string[]? parameters, bool output)
        {
            if (type.IsGenericParameter && parameters != null && (uint)type.GenericParameterIndex < parameters.Length)
                return parameters[type.GenericParameterIndex];
            marshal ??= MarshallingTable.Boundary(type, formatter, session.Structs);
            if (NullableTypeInfo.TryGetUnderlying(type, out var payload))
                return Describe(payload, marshal.NullableValue, nullability?.Element(0), parameters, output) + " | null";
            if (marshal.Kind == ValueKind.Decimal) return output ? MarshallingTable.DecimalValue : MarshallingTable.DecimalTuple;
            if (marshal.Structure is { } layout)
            {
                if (layout.Members.IsEmpty) return "object";
                string? alias = null;
                if (layout.Recursive)
                {
                    var key = new Alias(layout.Assembly, layout.Definition, Instantiation.ArgumentsKey(layout.Type.Args));
                    alias = AliasName(key);
                    if (!emitted.Add(key)) return alias;
                }
                var properties = layout.Members.Select(member =>
                {
                    var key = JsIdentifier.IsIdentifierName(member.Key) ? member.Key : JsQuote(member.Key);
                    var open = layout.Assembly.Metadata.GetFieldDefinition(member.Field).DecodeSignature(formatter, Instantiation.Empty);
                    var annotation = TypeNullability.Read(set, formatter, open, layout.Assembly, layout.Definition,
                        member.Field, declaringType: nullability);
                    var projected = Describe(member.Type, member.Marshal, annotation, parameters, output);
                    return $"{(member.Writable ? "" : "readonly ")}{key}: {projected}";
                });
                var body = "{ " + string.Join("; ", properties) + " }";
                if (alias == null) return body;
                definitions.Append("type ").Append(alias).Append(" = ").Append(body).Append(";\n");
                return alias;
            }
            if (marshal.TextEnum is { } text)
                return text.Values.Count == 0 ? "never" :
                    string.Join(" | ", text.Values.Select(v => JsQuote(v.Text)).Distinct(StringComparer.Ordinal));
            if (TypeShapeInfo.IsSZArray(type, out var element))
            {
                if (marshal.ArrayElement == null &&
                    PrimitiveStorage.FromType(formatter.EnumStorage(element) ?? element).TypedArray != null)
                    return GlobalType(marshal.DtsType);
                var item = marshal.ArrayElement is { } projection
                    ? Describe(element, projection, nullability?.Element(0), parameters, output)
                    : DescribeStorage(element, nullability?.Element(0), parameters);
                return $"{GlobalType("Array")}<{item}>";
            }
            if (SuspensionShape.Classify(type).Kind == StateMachineKind.Async)
            {
                var payloadType = type.Args is [var result]
                    ? Describe(result, marshal.PromiseResult, nullability?.Element(0), parameters, output) : "void";
                return $"{GlobalType("Promise")}<{payloadType}>";
            }
            if (marshal.DtsType != "unknown" || !type.IsNamed) return marshal.DtsType;
            if (BindingTable.Carrier(set, type) is { } carrier)
                return DescribeCarrier(carrier, type, nullability, parameters);
            var definition = formatter.ResolveDefinition(type);
            if (definition is not { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } token })
                return marshal.DtsType;
            var handle = (TypeDefinitionHandle)token;
            if (ShapeProjection.IsShapeInterface(definition)) return "object";
            if (session.Shapes.Resolve(image, handle, formatter) is { Error: null } shape)
                return Apply(ShapeName(image, handle, shape), type, nullability, parameters);
            if (WebProjection.Host(image, handle)?.Path(formatter) is { } path)
            {
                // 使用已解析的全局路径。匿名对象和未命名的宿主接口没有可引用的 TS 全局类型。
                if (path == HostDeclaration.GlobalObject) return "typeof " + GlobalType("globalThis");
                if (path == "Promise" && type.Args.IsEmpty) return GlobalType(path) + "<unknown>";
                // 这些宿主声明表示 JS 原始值。TypeScript 的同名大写接口表示装箱对象。
                if (path is "Number" or "BigInt" or "Symbol") return path.ToLowerInvariant();
                var segments = path.Split('.');
                if (segments.All(JsIdentifier.IsIdentifierName))
                {
                    used.Reserve(segments[0]);
                    return Apply(path, type, nullability, parameters);
                }
            }
            if (TypeFacts.IsDelegateDefinition(set, image, handle, formatter) &&
                TypeShape.DelegateInvoke(image, handle, formatter, out var invokeHandle) is { } invoke && delegates.Add((image, handle)))
            {
                try
                {
                    var signature = invoke.DecodeSignature(formatter, new Instantiation(type.Args, []));
                    var open = invoke.DecodeSignature(formatter, Instantiation.Empty);
                    var annotations = Signature(image, invokeHandle, open.ReturnType, open.ParameterTypes, nullability);
                    var argumentNames = invoke.GetParameters().Select(image.Metadata.GetParameter)
                        .Where(p => p.SequenceNumber != 0).ToDictionary(p => p.SequenceNumber, p => image.Metadata.GetString(p.Name));
                    var allocated = JsNaming.AllocateParameters([.. Enumerable.Range(0, signature.ParameterTypes.Length)
                        .Select(i => argumentNames.GetValueOrDefault(i + 1) is { Length: > 0 } raw ? raw : "arg" + i)], new());
                    var args = signature.ParameterTypes.Select((p, index) =>
                        allocated[index] + ": " + Describe(p, nullability: annotations[index + 1], parameters: parameters, output: !output));
                    return $"(({string.Join(", ", args)}) => {Describe(signature.ReturnType, nullability: annotations[0], parameters: parameters, output: output)})";
                }
                finally { delegates.Remove((image, handle)); }
            }
            return marshal.DtsType;
        }

        /// <summary>可变数组字段和自举集合直接公开存储。可空元素只增加 null 分支，
        /// 不会把内部的 char 或文本枚举转换成函数边界的字符串。</summary>
        private string DescribeStorage(TypeInfo item, TypeNullability? nullability, string[]? parameters)
        {
            if (NullableTypeInfo.TryGetUnderlying(item, out var payload))
                return DescribeStorage(payload, nullability?.Element(0), parameters) + " | null";
            var storage = MarshallingTable.Storage(item, formatter);
            return storage.Kind == ValueKind.Char ? "number" : Describe(item, storage, nullability, parameters, output: true);
        }

        private string DescribeCarrier(ValueCarrier carrier, TypeInfo type, TypeNullability? nullability, string[]? parameters)
        {
            if (type.Args.Length != carrier.Arity())
                throw new StructuredMethodPipeline.TranslationFailure(
                    $"{type.DefinitionName} 需要 {carrier.Arity()} 个类型实参，实际为 {type.Args.Length}。");

            string Item(int index) => DescribeStorage(type.Args[index], nullability?.Element(index), parameters);

            string Entry() => $"{{ readonly {CarrierKeys.Key}: {Item(0)}; readonly {CarrierKeys.Value}: {Item(1)} }}";
            return carrier switch
            {
                ValueCarrier.String => "string",
                ValueCarrier.Number => "number",
                ValueCarrier.BigInt => "bigint",
                ValueCarrier.Decimal => MarshallingTable.DecimalValue,
                ValueCarrier.Array => $"{GlobalType("ReadonlyArray")}<{Item(0)}>",
                ValueCarrier.Iterable => $"{GlobalType("Iterable")}<{Item(0)}>",
                ValueCarrier.Entry => Entry(),
                ValueCarrier.Entries => $"{GlobalType("Iterable")}<{Entry()}>",
                _ => throw new InvalidOperationException($"Unknown value carrier {carrier}.")
            };
        }

        private string Apply(string name, TypeInfo type, TypeNullability? nullability, string[]? parameters) => type.Args.IsEmpty ? name :
            $"{name}<{string.Join(", ", type.Args.Select((a, i) => Describe(a, nullability: nullability?.Element(i), parameters: parameters)))}>";

        private string AliasName(Alias key)
        {
            if (names.TryGetValue(key, out var name)) return name;
            var reader = key.Assembly.Metadata;
            return names[key] = TypeIdentifier(reader.GetString(reader.GetTypeDefinition(key.Definition).Name).Split('`')[0]);
        }

        private string ShapeName(LoadedAssembly image, TypeDefinitionHandle type, ShapeProjection.Layout shape)
        {
            var definition = image.Metadata.GetTypeDefinition(type);
            var key = new Alias(image, type);
            var name = AliasName(key);
            if (!emitted.Add(key)) return name;
            var generic = Parameters(image, definition.GetGenericParameters());

            // 展开按实参顺序覆盖旧键，未传入的默认值随后写入。构造器可以有不同的参数顺序。
            // 普通属性没有覆盖关系，保留声明顺序，以免无关的重载使声明文件抖动。
            var shapesByConstructor = shape.Properties.Values.Any(p => p.Entry.Spread)
                ? shape.Constructors.Values.Select(Layout).Distinct(StringComparer.Ordinal).ToArray()
                : [Layout([.. shape.Properties.Keys])];
            definitions.Append("type ").Append(name).Append(generic.Header);
            definitions.Append(" = ").AppendJoin(" | ", shapesByConstructor).Append(";\n");
            return name;

            string Layout(string[] order)
            {
                var fields = new List<string>();
                var alternatives = new HashSet<string>(StringComparer.Ordinal) { "" };
                foreach (var member in order) AddMember(shape.Properties[member]);
                // 构造器未覆盖的普通键先按默认值写入。未作为参数传入的可写展开
                // 仍可由对象初始化器赋值，未赋值时必须保留原来的键和类型。
                var rest = shape.Properties.Keys.Except(order).Select(k => shape.Properties[k]).ToArray();
                foreach (var property in rest)
                    if (!property.Entry.Spread) AddMember(property);
                foreach (var property in rest)
                    if (property.Entry.Spread && property.Writable) AddMember(property, optionalSpread: true);
                Flush();
                return string.Join(" | ", alternatives.Select(v => v.Length == 0 ? "object" : v));

                void AddMember(ShapeProjection.Property property, bool optionalSpread = false)
                {
                    var entry = property.Entry;
                    var reader = property.Image.Metadata;
                    var source = reader.GetPropertyDefinition(property.Definition);
                    var getter = source.GetAccessors().Getter;
                    var open = source.DecodeSignature(formatter, Instantiation.Empty).ReturnType;
                    var annotation = TypeNullability.Read(set, formatter, open, property.Image,
                        reader.GetMethodDefinition(getter).GetDeclaringType(), property.Definition, getter, property.DeclaringType);
                    var value = Describe(property.Type, nullability: annotation, parameters: generic.Names);
                    if (entry.Spread)
                    {
                        Flush();
                        // 对 null 展开不产生键，原有的同名属性在这一种情况下保留。
                        bool nullable = value.EndsWith(" | null", StringComparison.Ordinal);
                        Merge(value == "unknown" ? "object" : nullable ? value[..^7] : value, nullable || optionalSpread);
                        return;
                    }
                    var key = JsIdentifier.IsIdentifierName(entry.Key) ? entry.Key : JsQuote(entry.Key);
                    var writable = property.Writable ? "" : "readonly ";
                    if (entry.Optional && value.EndsWith(" | null", StringComparison.Ordinal)) value = value[..^7];
                    fields.Add($"{writable}{key}{(entry.Optional ? "?" : "")}: {value}");
                }

                void Flush()
                {
                    if (fields.Count == 0) return;
                    Merge("{ " + string.Join("; ", fields) + " }", false);
                    fields.Clear();
                }
                void Merge(string next, bool optional)
                {
                    var merged = alternatives.Select(previous => previous.Length == 0 ? next :
                        $"{GlobalType("Omit")}<{previous}, keyof {next}> & {next}").ToHashSet(StringComparer.Ordinal);
                    if (optional) merged.UnionWith(alternatives);
                    alternatives = merged;
                }
            }
        }
    }
}
