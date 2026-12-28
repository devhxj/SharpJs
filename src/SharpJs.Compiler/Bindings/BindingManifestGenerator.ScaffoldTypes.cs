using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using ICSharpCode.Decompiler.CSharp.OutputVisitor;
using SharpJs.Compiler.Metadata;
using TypeInfo = SharpJs.Compiler.Metadata.TypeInfo;

namespace SharpJs.Compiler.Bindings;

internal static partial class BindingManifestGenerator
{
    private static string Identifier(string name) => CSharpOutputVisitor.IsKeyword(name) ? "@" + name : name;

    private static string TypeParameters(ImmutableArray<TypeParameter> parameters) =>
        parameters.IsEmpty ? string.Empty : "<" + string.Join(", ", parameters.Select(p => Identifier(p.Name))) + ">";

    // 投影宿主（如 WeakRef<T>）自身可能有约束。保留可以独立表达的 class/struct，不引用输入 DLL。
    private static string Constraints(ImmutableArray<TypeParameter> parameters) =>
        string.Concat(parameters.Select(p => p.Attributes switch
        {
            var a when a.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint) => $" where {Identifier(p.Name)} : class",
            var a when a.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint) => $" where {Identifier(p.Name)} : struct",
            _ => string.Empty,
        }));

    /// <summary>把 CIL 形状投影为绑定项目可以声明的 C# 类型。未知类型只在骨架中擦除，绝不改写查表键。</summary>
    private sealed class ScaffoldTypes(AssemblySet set, TypeNameFormatter formatter, BindingTable bindings)
    {
        internal string Declaration(LoadedAssembly assembly, string hash, bool constructor,
            MethodSignature<TypeInfo> signature, ImmutableArray<TypeParameter> generics, ParameterHandleCollection? handles)
        {
            // Param 表可以省略无名称的参数，序号 0 则是返回值，不能按行号与签名直接 zip。
            var parameters = new Parameter?[signature.ParameterTypes.Length + 1];
            if (handles is { } rows)
            {
                foreach (var handle in rows)
                {
                    var parameter = assembly.Metadata.GetParameter(handle);
                    if (parameter.SequenceNumber < parameters.Length) parameters[parameter.SequenceNumber] = parameter;
                }
            }

            var used = new HashSet<string>(generics.Select(p => p.Name), StringComparer.Ordinal);
            var args = new List<string>();
            if (signature.Header.IsInstance && !constructor)
                args.Add("object " + UniqueName("instance"));
            for (int i = 0; i < signature.ParameterTypes.Length; i++)
            {
                var parameter = parameters[i + 1];
                var raw = parameter is { } p ? assembly.Metadata.GetString(p.Name) : null;
                var name = UniqueName(string.IsNullOrWhiteSpace(raw) ? "arg" + i.ToString(CultureInfo.InvariantCulture) : raw);
                args.Add(ParameterType(assembly, signature.ParameterTypes[i], parameter) + " " + name);
            }
            var result = constructor ? "object" : ParameterType(assembly, signature.ReturnType, parameters[0], isReturn: true);
            return $"public static extern {result} {hash}{TypeParameters(generics)}({string.Join(", ", args)}){Constraints(generics)};";

            string UniqueName(string name)
            {
                var candidate = name;
                var suffix = 2;
                while (!used.Add(candidate)) candidate = name + (suffix++).ToString(CultureInfo.InvariantCulture);
                return Identifier(candidate);
            }
        }

        private string ParameterType(LoadedAssembly assembly, TypeInfo type, Parameter? parameter, bool isReturn = false)
        {
            bool HasAttribute(Type attribute) => parameter is { } p &&
                AttributeDecoder.Decode(assembly, p.GetCustomAttributes(), formatter, attribute.FullName).Any();

            if (TypeShapeInfo.IsByReference(type, out var element))
            {
                // In/Out 也可用于按值传递的互操作参数；只有签名本身为托管引用才写修饰符。
                var direction = parameter?.Attributes & (ParameterAttributes.In | ParameterAttributes.Out);
                var modifier = isReturn
                    ? HasAttribute(typeof(IsReadOnlyAttribute)) ? "ref readonly " : "ref "
                    : direction switch
                    {
                        ParameterAttributes.Out => "out ",
                        ParameterAttributes.In => HasAttribute(typeof(RequiresLocationAttribute)) ? "ref readonly " : "in ",
                        _ => "ref ",
                    };
                return modifier + TypeName(element);
            }
            if (HasAttribute(typeof(ParamArrayAttribute))) return "params " + TypeName(type);
            if (HasAttribute(typeof(ParamCollectionAttribute)))
            {
                // C# 13 允许 params 集合。未投影的集合不能写成 params object，用数组保留可变参数调用形式。
                var collection = TypeName(type);
                return "params " + (collection == "object" ? "object[]" : collection);
            }
            return TypeName(type);
        }

        private string TypeName(TypeInfo type)
        {
            if (type.IsGenericParameter) return Identifier(type.Display);
            if (TypeShapeInfo.TryGetArray(type, out var element, out int rank))
            {
                // C# 从外到内书写秩，CIL 后缀的顺序相反，例如 int32[,][] 对应 int[][,]。
                var ranks = new System.Text.StringBuilder();
                do
                {
                    ranks.Append('[').Append(',', rank - 1).Append(']');
                    type = element;
                }
                while (TypeShapeInfo.TryGetArray(type, out element, out rank));
                return TypeName(type) + ranks;
            }

            if (type.Owner is { } owner && type.IsNamed)
            {
                if (FrameworkTypeInfo.IsCoreIdentity(set, owner, type, typeof(decimal).FullName!)) return "decimal";
                if (FrameworkTypeInfo.IsCoreIdentity(set, owner, type, typeof(Span<>).FullName!) ||
                    FrameworkTypeInfo.IsCoreIdentity(set, owner, type, typeof(ReadOnlySpan<>).FullName!) ||
                    TypeFacts.TryResolve(set, owner, type, out var assembly, out var handle) &&
                    assembly.Name == ContractNames.WebAssembly && bindings.Hosts.ContainsType(assembly, handle))
                {
                    var name = Naming.StripArity(type.DefinitionName).Replace('/', '.');
                    var args = type.Args.IsEmpty ? "" : "<" + string.Join(", ", type.Args.Select(TypeName)) + ">";
                    return "global::" + name + args;
                }
            }
            return TypeShapeInfo.PrimitiveCode(type) switch
            {
                PrimitiveTypeCode.Void => "void",
                PrimitiveTypeCode.Boolean => "bool",
                PrimitiveTypeCode.Char => "char",
                PrimitiveTypeCode.String => "string",
                PrimitiveTypeCode.SByte => "sbyte",
                PrimitiveTypeCode.Byte => "byte",
                PrimitiveTypeCode.Int16 => "short",
                PrimitiveTypeCode.UInt16 => "ushort",
                PrimitiveTypeCode.Int32 => "int",
                PrimitiveTypeCode.UInt32 => "uint",
                PrimitiveTypeCode.Int64 => "long",
                PrimitiveTypeCode.UInt64 => "ulong",
                PrimitiveTypeCode.Single => "float",
                PrimitiveTypeCode.Double => "double",
                PrimitiveTypeCode.IntPtr => "nint",
                PrimitiveTypeCode.UIntPtr => "nuint",
                _ => "object",
            };
        }
    }
}
