using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Bindings.BindingDeclarations;

namespace SharpJs.Compiler.Bindings;

/// <summary>只在生成白名单时读取内部声明。编译应用时不会解释输入 DLL 中的 Jazor 特性。</summary>
internal static partial class BindingDeclarationReader
{
    internal static readonly string AttributeName = typeof(JazorAttribute).FullName!;

    private static readonly HashSet<string> MemberOptions = typeof(JazorAttribute).GetProperties()
        .Where(p => p.CanWrite && p.Name != nameof(JazorAttribute.Carrier))
        .Select(p => p.Name).ToHashSet(StringComparer.Ordinal);

    public static (BindingDeclarations Bindings, OptimizationDeclarations Optimizations) Read(
        LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        var result = new BindingDeclarations();
        var optimizations = new OptimizationDeclarations();
        var reader = assembly.Metadata;
        var constructors = new HashSet<EntityHandle>();
        IEnumerable<DecodedAttribute> Declarations(CustomAttributeHandleCollection attributes)
        {
            foreach (var attr in AttributeDecoder.Decode(assembly, attributes, formatter, AttributeName))
            {
                // 全名只用于筛选。每个构造器首次出现时核实真实的内部契约和枚举参数，
                // 避免生产者错误地引用了另一份同名契约，导致操作编号被误读。
                var handle = (CustomAttributeHandle)MetadataTokens.Handle(attr.Token);
                var constructor = reader.GetCustomAttribute(handle).Constructor;
                if (constructors.Add(constructor) && !IsContractConstructor(assembly, formatter, constructor))
                    throw new InvalidDataException($"Invalid Jazor constructor in {assembly.Name} at {attr.Token:X8}.");
                yield return attr;
            }
        }

        void ReadTypes(CustomAttributeHandleCollection attributes)
        {
            foreach (var attr in Declarations(attributes))
            {
                if (!attr.ArgumentsComplete || attr.Arguments is not [int opValue, string name, var target, var path] ||
                    string.IsNullOrWhiteSpace(name) || !Enum.IsDefined((Op)opValue))
                    throw new InvalidDataException($"Invalid type binding in {assembly.Name} at {attr.Token:X8}.");
                var kind = (Op)opValue;
                if (kind is not (Op.Allowed or Op.Alias))
                    throw new InvalidDataException($"{kind} requires a member declaration for {name}.");
                // 载体描述值的实际表示，别名描述静态成员所属的全局对象，二者相互独立。
                if (path != null || attr.Named.Keys.Any(static key =>
                    key is not (nameof(JazorAttribute.Note) or nameof(JazorAttribute.DifferentialCase) or nameof(JazorAttribute.Carrier))))
                    throw new InvalidDataException($"Member options are not supported on a type projection for {name}.");
                var alias = target as string;
                if (kind == Op.Alias ? string.IsNullOrWhiteSpace(alias) : alias != null)
                    throw new InvalidDataException($"Invalid runtime alias for {name}.");
                if (!SignatureTemplate.TypeNode.TryParse(name, out var node) || node.Suffix.Length != 0)
                    throw new InvalidDataException($"Invalid type projection for {name}.");
                var definition = node.DefinitionName;
                if (!result.Types.TryAdd(definition, alias) && result.Types[definition] != alias)
                    throw new InvalidDataException($"Conflicting type bindings for {name}.");
                if (attr.Named.TryGetValue(nameof(JazorAttribute.Carrier), out var declared))
                {
                    var carrier = declared is int value ? (ValueCarrier)value : ValueCarrier.Unspecified;
                    if (node.Args.Length != carrier.Arity())
                        throw new InvalidDataException($"Invalid {carrier} carrier for {name}.");
                    if (!result.Carriers.TryAdd(definition, carrier) && result.Carriers[definition] != carrier)
                        throw new InvalidDataException($"Conflicting carriers for {definition}.");
                }
            }
        }
        ReadTypes(reader.GetAssemblyDefinition().GetCustomAttributes());
        foreach (var handle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(handle);
            var module = new ProducerModule(assembly, handle, formatter);
            ReadTypes(type.GetCustomAttributes());
            foreach (var methodHandle in type.GetMethods())
            {
                var method = reader.GetMethodDefinition(methodHandle);
                foreach (var attr in Declarations(method.GetCustomAttributes()))
                    ReadMember(result, optimizations, attr, method, MetadataTokens.GetToken(methodHandle),
                        assembly, formatter, module);
            }
            if (module.Finish() is { } declaration) result.Modules.Add(declaration);
        }
        return (result, optimizations);
    }

    /// <summary>声明类型是静态状态的唯一拥有者。指令、成员和直接调用必须看到同一个路径与导出。</summary>
    private sealed class ProducerModule(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        private readonly string? declaredPath = ModuleDeclaration.ProducerPath(assembly, handle, formatter);
        private readonly Dictionary<int, ModuleExport> methods = [];
        private ModuleDeclaration? declaration;

        internal ModuleExport Export(MethodDefinition method, int token, string? path = null, string? name = null)
        {
            var raw = assembly.Metadata.GetString(method.Name);
            if (!ModuleOutputPath.TryNormalize(path ?? declaredPath, out var normalized, out var reason))
                throw new InvalidDataException($"Invalid Import module path for {assembly.Name}::{raw}: {reason}.");
            if (method.GetGenericParameters().Count != 0)
                throw new InvalidDataException($"Import requires a non-generic implementation for {assembly.Name}::{raw}.");
            declaration ??= ModuleDeclaration.Read(assembly, handle, declaredPath ?? normalized, formatter);
            var alias = declaration.Names.GetValueOrDefault(MetadataTokens.EntityHandle(token));
            var export = new ModuleExport(ProducerMethod.Read(assembly, method, formatter), normalized, name ?? alias ?? raw);
            // 同一实现的所有声明必须一致。不同实现可以选择同一首选名，链接后由模块作用域按签名分配。
            if (declaration.Path != normalized || alias != null && export.ExportName != alias ||
                methods.TryGetValue(token, out var prior) && prior != export)
                throw new InvalidDataException($"Conflicting Import path or export for {assembly.TypeName(handle)}::{raw}: {normalized} / {export.ExportName}.");
            return methods[token] = export;
        }

        internal ProducerType? Finish()
        {
            // 辅助模块可能只被普通 CIL 调用，没有任何 Jazor 声明。
            if (declaredPath != null) declaration ??= ModuleDeclaration.Read(assembly, handle, declaredPath, formatter);
            if (declaration == null) return null;
            var type = assembly.Metadata.GetTypeDefinition(handle);
            const TypeAttributes staticClass = TypeAttributes.Abstract | TypeAttributes.Sealed;
            if ((type.Attributes & staticClass) != staticClass || type.GetGenericParameters().Count != 0)
                throw new InvalidDataException($"Import requires a non-generic static class for {assembly.Name}::{assembly.TypeName(handle)}.");
            return new(assembly.TypeName(handle), declaration.Path);
        }
    }

    private static bool IsContractConstructor(LoadedAssembly assembly, TypeNameFormatter formatter, EntityHandle constructor)
    {
        var metadata = assembly.Metadata;
        if (constructor.Kind == HandleKind.MethodDefinition)
            return ModuleVersionId(assembly) == typeof(JazorAttribute).Module.ModuleVersionId &&
                typeof(JazorAttribute).GetConstructors().Any(c => c.MetadataToken == MetadataTokens.GetToken(constructor));

        var reference = metadata.GetMemberReference((MemberReferenceHandle)constructor);
        return metadata.StringComparer.Equals(reference.Name, ".ctor") &&
            Matches(TokenResolver.TypeOf(assembly, reference.Parent, formatter, null), typeof(JazorAttribute)) &&
            reference.DecodeMethodSignature(formatter, null) is
            {
                Header.IsInstance: true, Header.CallingConvention: SignatureCallingConvention.Default,
                GenericParameterCount: 0, ReturnType: var result,
                ParameterTypes: [var op, ..] and var parameters
            } && result == Metadata.TypeInfo.Void && Matches(op, typeof(Op)) && parameters switch
            {
                [_, var member, var value, var path] => IsString(member) && IsString(value) && IsString(path),
                [_, var operation, var member] => Matches(operation, typeof(RuntimeOp)) && IsString(member),
                _ => false
            };

        static bool IsString(Metadata.TypeInfo type) => type == PrimitiveSignature.Decode(PrimitiveTypeCode.String);

        bool Matches(Metadata.TypeInfo type, Type expected) =>
            formatter.ResolveDefinition(type) is { Source: TypeSource.Definition, Owner: { } owner, Handle: { } handle } &&
            ModuleVersionId(owner) == expected.Module.ModuleVersionId && MetadataTokens.GetToken(handle) == expected.MetadataToken;
    }

    private static void ReadMember(BindingDeclarations result, OptimizationDeclarations optimizations,
        DecodedAttribute attr, MethodDefinition method, int token, LoadedAssembly assembly,
        TypeNameFormatter formatter, ProducerModule module)
    {
        var assemblyName = assembly.Name;
        if (!attr.ArgumentsComplete || attr.Arguments is not [int opValue, ..] || !Enum.IsDefined((Op)opValue))
            throw new InvalidDataException($"Invalid binding in {assemblyName} at {token:X8}.");
        foreach (var name in attr.Named.Keys)
            if (!MemberOptions.Contains(name))
                throw new InvalidDataException($"Unknown binding option '{name}' in {assemblyName} at {token:X8}.");
        var op = (Op)opValue;
        string key;
        string? target = null, declaredPath = null;
        RuntimeOp? operation = null;
        bool metadataQuery = false;
        // 同一 extern 既可在 BCL 中直接调用，也可由 CIL 操作索引。模板无须额外的 JS 导出。
        if (op == Op.Inline && attr.Arguments is [_, int inlineCode, _])
        {
            if (!Enum.IsDefined((RuntimeOp)inlineCode) || attr.Arguments[2] != null || attr.Named.Count != 0 ||
                !method.Attributes.HasFlag(MethodAttributes.Static) || method.RelativeVirtualAddress != 0 ||
                method.GetGenericParameters().Count != 0 ||
                !AttributeDecoder.TryReadSnippet(assembly, method, formatter, out var expression) ||
                string.IsNullOrWhiteSpace(expression))
                throw new InvalidDataException($"Invalid inline operation in {assembly.Name} at {token:X8}.");
            result.RegisterInline((RuntimeOp)inlineCode, expression, method.DecodeSignature(formatter, Instantiation.Empty).ParameterTypes.Length);
            return;
        }
        if (op == Op.Compile || attr.Arguments is [_, int, _])
        {
            if (op is not (Op.Import or Op.Compile) || attr.Arguments is not [_, int id, var signature] || !Enum.IsDefined((RuntimeOp)id) ||
                !method.Attributes.HasFlag(MethodAttributes.Static))
                throw new InvalidDataException($"Invalid {op} binding in {assemblyName} at {token:X8}.");
            operation = (RuntimeOp)id;
            // 纯元数据查询在验证阶段已得到结果。它没有可供发射器调用的自举方法体。
            metadataQuery = operation == RuntimeOp.ContainsManagedReferences;
            if (metadataQuery)
            {
                var query = method.DecodeSignature(formatter, Instantiation.Empty);
                if (op != Op.Compile || method.RelativeVirtualAddress != 0 || query.GenericParameterCount != 0 ||
                    query.ParameterTypes.Length != 0 ||
                    query.ReturnType != PrimitiveSignature.Decode(PrimitiveTypeCode.Boolean) ||
                    signature is not string memberKey || !SignatureTemplate.TryParse(memberKey, true, out var declared) ||
                    declared.IsInstance || declared.GenericArity != 1 || declared.Parameters.Length != 0 ||
                    declared.ReturnType is not { Base: "bool", Suffix.Length: 0 })
                    throw new InvalidDataException($"Invalid closed type query at {token:X8}.");
            }
            else if (!assembly.HasManagedBody(method))
                throw new InvalidDataException($"Invalid {op} binding in {assemblyName} at {token:X8}.");
            if (signature == null)
            {
                if (op != Op.Import || attr.Named.Count != 0)
                    throw new InvalidDataException($"Only an Import operation without member options may omit its signature: {operation}.");
                result.RegisterOperation(operation.Value, module.Export(method, token));
                return;
            }
            key = (string)signature;
        }
        else if (attr.Arguments is [_, string member, var value, var pathValue])
        {
            key = member;
            target = value as string;
            declaredPath = pathValue as string;
        }
        else throw new InvalidDataException($"Invalid {op} binding in {assemblyName} at {token:X8}.");
        var note = attr.Named.GetValueOrDefault(nameof(JazorAttribute.Note)) as string;
        var moduleDiagnostic = false;
        if (attr.Named.TryGetValue(nameof(JazorAttribute.RejectScope), out var scopeCode))
        {
            if (op != Op.Reject || scopeCode is not int valueCode || !Enum.IsDefined((RejectScope)valueCode) ||
                FieldBindings.FromSignature(key) != null)
                throw new InvalidDataException($"RejectScope requires a rejected method and a known scope for {key}.");
            moduleDiagnostic = (RejectScope)valueCode == RejectScope.Module;
        }
        if (op == Op.Reject && (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(note)))
            throw new InvalidDataException($"{Diagnostics.DiagnosticIds.MissingRejectNote}: Reject requires a member signature and a non-empty Note in {assemblyName} at {token:X8} ({key}).");
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidDataException($"Missing binding signature in {assemblyName} at {token:X8}.");
        if (!method.Attributes.HasFlag(MethodAttributes.Static))
            throw new InvalidDataException($"{op} requires a static method for {key}.");
        if (op == Op.Allowed)
            throw new InvalidDataException($"Allowed requires a type declaration for {key}.");
        var diffCase = attr.Named.GetValueOrDefault(nameof(JazorAttribute.DifferentialCase)) as string;
        var defaultType = attr.Named.GetValueOrDefault(nameof(JazorAttribute.DefaultValueFor)) as string;
        if (defaultType != null && op != Op.Import)
            throw new InvalidDataException($"DefaultValueFor requires an Import implementation for {key}.");
        var scope = attr.Named.GetValueOrDefault(nameof(JazorAttribute.TargetAssembly)) as string;
        var generated = attr.Named.GetValueOrDefault(nameof(JazorAttribute.CompilerGenerated)) is true;
        var raw = attr.Named.GetValueOrDefault(nameof(JazorAttribute.RawStack)) is true;
        var optimize = attr.Named.TryGetValue(nameof(JazorAttribute.Optimize), out var requested);
        if (optimize && (requested is not int code || code == 0 || !Enum.IsDefined((ScalarRewrite)code) ||
            op is not (Op.Inline or Op.Import) || op == Op.Inline && target != null || string.IsNullOrWhiteSpace(diffCase)))
            throw new InvalidDataException($"Optimize requires a known operation and differential evidence for {key}.");
        if (generated && op is not (Op.Import or Op.Compile))
            throw new InvalidDataException($"CompilerGenerated requires an Import or Compile operation for {key}.");
        if (declaredPath != null && op != Op.Import)
            throw new InvalidDataException($"ModulePath requires an Import implementation for {key}.");
        if (op is Op.Reject or Op.Discard && target != null)
            throw new InvalidDataException($"{op} cannot specify an implementation for {key}.");
        if (raw && op != Op.Compile)
            throw new InvalidDataException($"RawStack requires a Compile operation for {key}.");
        if (raw && (!SignatureTemplate.TryParse(key, true, out var template) ||
            template.MethodName is ".ctor" or ".cctor"))
            throw new InvalidDataException($"RawStack requires an ordinary method for {key}.");
        if (scope != null && (string.IsNullOrWhiteSpace(scope) || scope != scope.Trim() || scope.Contains(',')))
            throw new InvalidDataException($"TargetAssembly requires a simple assembly name for {key}.");

        var extra = ReadImportArguments(attr, op, key, defaultType, method, assembly.Metadata, formatter,
            standaloneFactory: operation != null && defaultType == key,
            out var comparison, out var outDefault, out var resultDefinition);
        if (op == Op.Discard)
        {
            optimizations.Exclusions.Add(new(key, scope, note));
            return;
        }
        if (operation is { } idKey && !metadataQuery)
            result.RegisterOperation(idKey, module.Export(method, token));
        if (operation is { } runtime && defaultType != null)
        {
            // 运行时默认值表只按框架类型检索，不能把带范围的规则降格为无条件命中。
            if (scope != null || generated)
                throw new InvalidDataException($"Runtime defaults require an unscoped Import for {key}.");
            var factory = method.DecodeSignature(formatter, Instantiation.Empty);
            var argumentIndex = factory.ParameterTypes.Length == 0 ? -1 : 0;
            if (argumentIndex >= 0 && (!int.TryParse(defaultType.AsSpan(defaultType.LastIndexOf('`') + 1), out var arity) || argumentIndex >= arity))
                throw new InvalidDataException($"Invalid default type argument for {defaultType}.");
            if (!IsRuntimeFactory(defaultType, factory, argumentIndex, extra) ||
                !result.Defaults.TryAdd(defaultType, new(runtime, argumentIndex)))
                throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
            result.Types.TryAdd(defaultType, null);
            if (string.Equals(key, defaultType, StringComparison.Ordinal)) return;
            defaultType = null;
        }
        else if (defaultType != null && !IsDefaultFactory(defaultType, key, method.DecodeSignature(formatter, Instantiation.Empty)))
            throw new InvalidDataException($"DefaultValueFor requires a parameterless factory for a concrete type or an ordered component constructor for {key}.");
        if (op == Op.Compile)
        {
            result.Members.Add(new(key, BindingKind.Compile, null, null, note, diffCase, null, operation,
                CompilerGenerated: generated, TargetAssembly: scope, RawStack: raw));
            return;
        }

        // 托管调用的等价变换只进优化索引。不得在可达性阶段把目标换成内联表达式。
        if (optimize)
        {
            optimizations.Candidates.Add(new(key, scope, (ScalarRewrite)(int)requested!, diffCase!, ProducerMethod.Read(assembly, method, formatter)));
            if (op == Op.Inline) return;
        }
        if (op == Op.Import && !assembly.HasManagedBody(method) ||
            op is Op.Alias or Op.Inline && string.IsNullOrWhiteSpace(target))
            throw new InvalidDataException($"Missing implementation for {key}.");
        // 导出身份与等价改写相互独立。证明不成立时仍须能定位原来的实现和模块。
        var import = op == Op.Import;
        var implementation = !import ? null : operation is { } keyOp
            ? result.Operations[keyOp] : module.Export(method, token, declaredPath, target);
        result.Members.Add(new(key, Enum.Parse<BindingKind>(op.ToString()), implementation, import ? null : target,
            note, diffCase, defaultType, operation, CompilerGenerated: generated, TargetAssembly: scope,
            ExtraArguments: extra,
            Comparison: comparison, OutDefault: outDefault, ResultDefinition: resultDefinition,
            ModuleDiagnostic: moduleDiagnostic));
    }
}
