using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.BCL.Contracts;
using RuntimeOp = SharpJs.Compiler.Ir.RuntimeOp;
using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Bindings.BindingDeclarations;

namespace SharpJs.Compiler.Bindings;

/// <summary>只在生成白名单时读取内部声明。编译应用时不会解释输入 DLL 中的 Jazor 特性。</summary>
internal static class BindingDeclarationReader
{
    internal static readonly string AttributeName = typeof(JazorAttribute).FullName!;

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
                // 类型投影只有框架全名和别名两个字段。丢弃作用域会使局部声明作用于整个框架。
                if (path != null || attr.Named.Keys.Any(static key =>
                    key is not (nameof(JazorAttribute.Note) or nameof(JazorAttribute.DifferentialCase))))
                    throw new InvalidDataException($"Member options are not supported on a type projection for {name}.");
                var alias = target as string;
                if (kind == Op.Alias ? string.IsNullOrWhiteSpace(alias) : alias != null)
                    throw new InvalidDataException($"Invalid runtime alias for {name}.");
                if (!result.Types.TryAdd(name, alias) && result.Types[name] != alias)
                    throw new InvalidDataException($"Conflicting type bindings for {name}.");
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
        private readonly string? declaredPath = ReadPath(assembly, handle, formatter);
        private readonly Dictionary<string, int> exports = new(StringComparer.Ordinal);
        private readonly Dictionary<int, ModuleExport> methods = [];
        private ModuleDeclaration? declaration;

        private static string? ReadPath(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
        {
            var attribute = AttributeDecoder.Decode(assembly, assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(),
                formatter, ContractNames.ESModuleAttribute).FirstOrDefault();
            if (attribute == null) return null;
            if (!attribute.ArgumentsComplete || attribute.Arguments is not [string raw] ||
                !ModuleOutputPath.TryNormalize(raw, out var path, out _))
                throw new InvalidDataException($"Invalid ESModule path for {assembly.Name}::{assembly.TypeName(handle)}.");
            return path;
        }

        internal ModuleExport Export(MethodDefinition method, int token, string? path = null, string? name = null)
        {
            var raw = assembly.Metadata.GetString(method.Name);
            if (!ModuleOutputPath.TryNormalize(path ?? declaredPath, out var normalized, out var reason))
                throw new InvalidDataException($"Invalid Import module path for {assembly.Name}::{raw}: {reason}.");
            if (method.GetGenericParameters().Count != 0)
                throw new InvalidDataException($"Import requires a non-generic implementation for {assembly.Name}::{raw}.");
            declaration ??= ModuleDeclaration.Read(assembly, handle, declaredPath ?? normalized, formatter);
            var alias = declaration.Names.GetValueOrDefault(MetadataTokens.EntityHandle(token));
            var export = new ModuleExport(token, normalized, name ?? alias ?? raw);
            if (declaration.Path != normalized || alias != null && export.ExportName != alias ||
                exports.TryGetValue(export.ExportName, out var owner) && owner != token ||
                methods.TryGetValue(token, out var prior) && prior != export)
                throw new InvalidDataException($"Conflicting Import path or export for {assembly.TypeName(handle)}::{raw}: {normalized} / {export.ExportName}.");
            exports[export.ExportName] = token;
            return methods[token] = export;
        }

        internal ModuleDeclaration? Finish()
        {
            // 辅助模块可能只被普通 CIL 调用，没有任何 Jazor 声明。
            if (declaredPath != null) declaration ??= ModuleDeclaration.Read(assembly, handle, declaredPath, formatter);
            if (declaration == null) return null;
            var type = assembly.Metadata.GetTypeDefinition(handle);
            const TypeAttributes staticClass = TypeAttributes.Abstract | TypeAttributes.Sealed;
            if ((type.Attributes & staticClass) != staticClass || type.GetGenericParameters().Count != 0)
                throw new InvalidDataException($"Import requires a non-generic static class for {assembly.Name}::{assembly.TypeName(handle)}.");
            foreach (var export in methods.Values)
            {
                // 公开方法的默认名称已由普通模块规则保证。私有方法可能需要阻止重载改名。
                var member = (MethodDefinitionHandle)MetadataTokens.EntityHandle(export.Token);
                var method = assembly.Metadata.GetMethodDefinition(member);
                if ((method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public || !assembly.Metadata.StringComparer.Equals(method.Name, export.ExportName))
                    declaration.Names[member] = export.ExportName;
            }
            return declaration;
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
                GenericParameterCount: 0, ReturnType: { Source: TypeSource.Other, Display: "void" },
                ParameterTypes: [var op, ..] and var parameters
            } && Matches(op, typeof(Op)) && parameters switch
            {
                [_, var member, var value, var path] => IsString(member) && IsString(value) && IsString(path),
                [_, var operation, var member] => Matches(operation, typeof(SharpJs.BCL.Contracts.RuntimeOp)) && IsString(member),
                _ => false
            };

        static bool IsString(Metadata.TypeInfo type) => type is { Source: TypeSource.Other, Display: "string" };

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
        var op = (Op)opValue;
        string key;
        string? target = null, declaredPath = null;
        RuntimeOp? operation = null;
        if (op == Op.Compile || attr.Arguments is [_, int, _])
        {
            if (op is not (Op.Import or Op.Compile) || attr.Arguments is not [_, int id, var signature] || !Enum.IsDefined((RuntimeOp)id) ||
                !method.Attributes.HasFlag(MethodAttributes.Static) || !assembly.HasManagedBody(method))
                throw new InvalidDataException($"Invalid {op} binding in {assemblyName} at {token:X8}.");
            operation = (RuntimeOp)id;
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
        var expression = attr.Named.GetValueOrDefault(nameof(JazorAttribute.Optimize)) as string;
        if (expression != null && (op is not (Op.Inline or Op.Import) || op == Op.Inline && target != null ||
            string.IsNullOrWhiteSpace(expression) || string.IsNullOrWhiteSpace(diffCase)))
            throw new InvalidDataException($"Optimize requires a single expression and differential evidence for {key}.");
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
        if (operation is { } idKey)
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
            if (!IsRuntimeFactory(defaultType, factory, argumentIndex) ||
                !result.Defaults.TryAdd(defaultType, new(runtime, argumentIndex)))
                throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
            result.Types.TryAdd(Naming.StripArity(defaultType), null);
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

        // 托管调用的可选模板只进优化索引。不得在可达性阶段把目标换成内联表达式。
        if (expression != null)
        {
            optimizations.Candidates.Add(new(key, scope, expression, diffCase!, ModuleVersionId(assembly), token));
            if (op == Op.Inline) return;
        }
        if (op == Op.Import && !assembly.HasManagedBody(method) ||
            op is Op.Alias or Op.Inline && string.IsNullOrWhiteSpace(target))
            throw new InvalidDataException($"Missing implementation for {key}.");
        // 导出身份与可选替换相互独立。模板失效时仍须能定位原来的实现和模块。
        var import = op == Op.Import;
        var implementation = !import ? null : operation is { } keyOp
            ? result.Operations[keyOp] : module.Export(method, token, declaredPath, target);
        result.Members.Add(new(key, Enum.Parse<BindingKind>(op.ToString()), implementation, import ? null : target,
            note, diffCase, defaultType, operation, CompilerGenerated: generated, TargetAssembly: scope,
            ExtraArguments: extra,
            Comparison: comparison, OutDefault: outDefault, ResultDefinition: resultDefinition));
    }

    /// <summary>校验普通实参与附加实参的边界。默认值工厂不能反过来请求自身的默认值。</summary>
    private static ImportArguments ReadImportArguments(DecodedAttribute attr, Op op, string key, string? defaultType,
        MethodDefinition method, MetadataReader reader, TypeNameFormatter formatter, bool standaloneFactory,
        out ComparisonArgument? comparison, out int? outDefault, out string? resultDefinition)
    {
        comparison = null;
        outDefault = null;
        resultDefinition = null;
        bool sequence = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassSequenceType)) is true;
        bool arrayElement = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassArrayElementType)) is true;
        bool resultType = attr.Named.TryGetValue(nameof(JazorAttribute.PassResultType), out var resultFactory);
        bool resultDefault = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassResultDefault)) is true;
        string? output = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassOutDefault)) as string;
        string? element = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassEqualityType)) as string;
        string? hash = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassHashType)) as string;
        string? hashKey = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassKeyType)) as string;
        string? comparer = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassComparerSlots)) as string;
        bool comparerDefault = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassComparerDefault)) is true;
        if (comparerDefault && (comparer == null || hashKey == null))
            throw new InvalidDataException($"PassComparerDefault requires PassComparerSlots and PassKeyType for {key}.");
        string? variable = element ?? hash ?? hashKey;
        bool referenceArray = attr.Named.GetValueOrDefault(nameof(JazorAttribute.ReferenceArrayEquality)) is true;
        if (referenceArray && element == null && hashKey == null)
            throw new InvalidDataException($"ReferenceArrayEquality requires PassEqualityType or PassKeyType for {key}.");
        int resultOptions = (sequence ? 1 : 0) + (resultType ? 1 : 0) + (resultDefault ? 1 : 0);
        int comparisonOptions = (element == null ? 0 : 1) + (hash == null ? 0 : 1) + (hashKey == null ? 0 : 1);
        bool extra = resultOptions > 0 || comparisonOptions > 0 || comparer != null || output != null;
        const string options = "PassSequenceType, PassArrayElementType, PassResultType, PassResultDefault, PassOutDefault, PassComparerSlots, PassEqualityType, PassHashType and PassKeyType";
        if (arrayElement && extra)
            throw new InvalidDataException($"{options} require separate Import methods for {key}.");
        extra |= arrayElement;
        var field = FieldBindings.FromSignature(key);
        if (extra && (op != Op.Import || field != null))
            throw new InvalidDataException($"{options} require Import methods for {key}.");
        // 输出默认值、序列身份、用户比较器相互独立。需要即时比较时从同一形参解析类型与槽。
        if (resultOptions > 1 || comparisonOptions > 1 ||
            (resultType || resultDefault) && (comparisonOptions > 0 || comparer != null) ||
            comparer != null && (hash != null || variable != null && variable != comparer) ||
            output != null && (resultOptions > 0 || comparer != null) || extra && defaultType != null)
            throw new InvalidDataException($"{options} require separate Import methods for {key}.");
        // 仅注册默认值的运行时声明使用类型名，其工厂签名由 IsRuntimeFactory 核对。
        if (op != Op.Import || standaloneFactory) return ImportArguments.None;
        var implementation = method.DecodeSignature(formatter, Instantiation.Empty);
        bool returnsVoid = implementation.ReturnType == Metadata.TypeInfo.Void;
        if (field is { } access)
        {
            if (!FieldBindings.IsValidSignature(key, access))
                throw new InvalidDataException($"Invalid Import field signature for {key}.");
            if (implementation.ParameterTypes.Length != access.ArgumentCount || returnsVoid != access.Write)
                throw new InvalidDataException($"{(defaultType == null ? "Import" : "DefaultValueFor")} parameter count or return value does not match {key}.");
            return ImportArguments.None;
        }
        if (!SignatureTemplate.TryParse(key, true, out var target))
            throw new InvalidDataException($"Invalid Import method signature for {key}.");
        if (extra && target.MethodName == ".cctor")
            throw new InvalidDataException($"{options} require separate Import methods for {key}.");

        bool constructor = target.IsInstance && target.MethodName == ".ctor";
        var result = constructor ? target.DeclaringType : target.ReturnType;
        int receiver = target.IsInstance && !constructor ? 1 : 0;
        // 生产者可以用 object 或宿主类型表示闭合值。例如 GetResult 的 void 和 TResult 重载
        // 可以共用实现，void 调用仅执行副作用。需要返回值的调用不能反向使用 void 实现。
        bool expectsVoid = result.Base == "void" && result.Suffix.Length == 0;
        var count = target.Parameters.Length + receiver;
        var arguments = ImportArguments.None;
        if (arrayElement)
        {
            if (target.Parameters.Length == 0 || !target.Parameters[0].Suffix.EndsWith("[]", StringComparison.Ordinal) ||
                returnsVoid != expectsVoid || implementation.ParameterTypes.Length != count + 1 ||
                implementation.ParameterTypes[count] is not { Source: TypeSource.Other, Display: "string" })
                throw new InvalidDataException($"PassArrayElementType requires a vector input and trailing string for {key}.");
            return ImportArguments.ArrayElement;
        }
        if (sequence)
        {
            bool vector = result.Suffix.EndsWith("[]", StringComparison.Ordinal);
            if (!vector && (result.Args.Length == 0 || result.Suffix.Length != 0) || expectsVoid || returnsVoid ||
                implementation.ParameterTypes.Length < count + 2 ||
                implementation.ParameterTypes[count] is not { Source: TypeSource.Other, Display: "string" } ||
                implementation.ParameterTypes[count + 1] is not { Source: TypeSource.Other, Display: "object" })
                throw new InvalidDataException($"PassSequenceType requires a generic sequence and trailing (string, object) for {key}.");
            count += 2;
            if (vector)
            {
                if (comparisonOptions != 0 || comparer != null || implementation.ParameterTypes.Length != count)
                    throw new InvalidDataException($"PassSequenceType requires a separate array factory for {key}.");
                return ImportArguments.ArrayFactory;
            }
            arguments |= ImportArguments.SequenceType;
        }
        if (output != null)
        {
            // 目标签名中的 & 也可能来自 ref。实现必须保证只写，不能根据槽内旧值猜测闭合类型。
            if (FindOutput(target, output) is not { } index ||
                implementation.ParameterTypes.Length != count + (variable == null ? 1 : 2) ||
                implementation.ParameterTypes[count] is not { Source: TypeSource.Other, Display: "object" } ||
                implementation.ParameterTypes[index + receiver] is not { Source: TypeSource.Other, Display: "object&" } ||
                !method.GetParameters().Select(reader.GetParameter).Any(p => p.SequenceNumber == index + receiver + 1 &&
                    (p.Attributes & (ParameterAttributes.In | ParameterAttributes.Out)) == ParameterAttributes.Out) ||
                returnsVoid && !expectsVoid)
                throw new InvalidDataException($"PassOutDefault requires one out type variable, matching out object and trailing object for {key}.");
            outDefault = index;
            count++;
            if (variable == null) return ImportArguments.None;
        }
        if (variable != null)
            arguments |= hashKey != null ? ImportArguments.Key : hash != null ? ImportArguments.Hash : ImportArguments.Equality;
        if (comparer != null)
        {
            arguments |= ImportArguments.ComparerSlots;
            if (comparerDefault) arguments |= ImportArguments.ComparerDefault;
            int trailing = arguments.ComparerArgumentCount();
            if (FindComparer(target, comparer) is not { } position || returnsVoid && !expectsVoid ||
                implementation.ParameterTypes.Length != count + (variable == null ? 0 : 1) + trailing ||
                implementation.ParameterTypes.TakeLast(trailing).Any(p => p is not { Source: TypeSource.Other, Display: "string" }))
                throw new InvalidDataException($"PassComparerSlots requires one IEqualityComparer<T> input and {trailing} trailing string argument(s) for {key}.");
            comparison = position;
        }
        if (variable != null)
        {
            if (implementation.ParameterTypes.Length != count + 1 + arguments.ComparerArgumentCount() ||
                implementation.ParameterTypes[count] is not { Source: TypeSource.Other, Display: "string" } ||
                returnsVoid && !expectsVoid || !target.TypeVariables.Contains(variable) ||
                (comparison ?? FindComparison(target, variable)) is not { } position)
                throw new InvalidDataException($"PassEqualityType, PassHashType or PassKeyType requires an input type variable and trailing string for {key}.");
            comparison = position with { ReferenceArray = referenceArray };
        }
        if (comparison != null) return arguments;
        if (resultType)
        {
            // 只在已加载的核心库中验证开放定义，绝不按特性字符串加载外部程序集。
            if (resultFactory is not Metadata.TypeInfo { Source: TypeSource.Other } named ||
                !TypeName.TryParse(named.Display, out var type) || !type.IsSimple ||
                !FrameworkAssembly.IsFramework(type.AssemblyName?.Name) ||
                typeof(object).Assembly.GetType(type.FullName) is not { IsClass: true } factory ||
                factory.GetGenericArguments().Length != result.Args.Length ||
                result.Suffix.Length != 0 || result.Args.Length > 1 || target.TypeVariables.Contains(result.Base) ||
                PrimitiveSignature.Code(result.Base) != default || expectsVoid || returnsVoid ||
                implementation.ParameterTypes.Length != count + 1 + result.Args.Length ||
                implementation.ParameterTypes.Skip(count).Any(p => p is not { Source: TypeSource.Other, Display: "string" }))
                throw new InvalidDataException($"PassResultType requires a core class with matching arity, a named result and trailing type tags for {key}.");
            resultDefinition = factory.FullName;
            return ImportArguments.ResultType;
        }
        if (resultDefault && !constructor && result.Base != "void" && !result.Suffix.EndsWith('&') && !result.Suffix.EndsWith('*') &&
            !expectsVoid && !returnsVoid && implementation.ParameterTypes.Length == count + 2 &&
            implementation.ParameterTypes is [.., { Source: TypeSource.Other, Display: "object" },
                { Source: TypeSource.Other, Display: "int32" }])
            return ImportArguments.ResultDefault;
        if (resultDefault)
            throw new InvalidDataException($"PassResultDefault requires a value result and trailing (object, int) for {key}.");
        if (implementation.ParameterTypes.Length != count || returnsVoid && !expectsVoid)
            throw new InvalidDataException($"{(sequence ? "PassSequenceType" : "Import")} parameter count or return value does not match {key}.");
        return arguments;
    }

    /// <summary>开放模板只检查接口形状。调用点须再以实际核心库的定义核实接口和两个槽。</summary>
    private static ComparisonArgument? FindComparer(SignatureTemplate target, string variable)
    {
        if (!target.TypeVariables.Contains(variable)) return null;
        var contract = Naming.StripArity(typeof(IEqualityComparer<>).FullName!);
        ComparisonArgument? position = null;
        for (int i = 0; i < target.Parameters.Length; i++)
        {
            var type = target.Parameters[i];
            if (type.Base != contract || type.Suffix.Length != 0 ||
                type.Args is not [{ Args.Length: 0, Suffix.Length: 0 } key] || key.Base != variable) continue;
            if (position != null) return null;
            position = new(i, 0);
        }
        return position;
    }

    /// <summary>唯一一个以引用传递该变量的形参。多个同型输出不能由变量名区分。</summary>
    private static int? FindOutput(SignatureTemplate target, string variable)
    {
        if (!target.TypeVariables.Contains(variable)) return null;
        int? index = null;
        for (var i = 0; i < target.Parameters.Length; i++)
        {
            var type = target.Parameters[i];
            if (type is not { Args.Length: 0, Suffix: "&" } || type.Base != variable) continue;
            if (index != null) return null;
            index = i;
        }
        return index;
    }

    /// <summary>从直接形参或其类型实参取得已参与模板匹配的变量，例如 Contains 的 T 和键选择器的 TKey。</summary>
    private static ComparisonArgument? FindComparison(SignatureTemplate target, string variable)
    {
        for (int i = 0; i < target.Parameters.Length; i++)
            if (Matches(target.Parameters[i])) return new(i, -1);
        for (int i = 0; i < target.Parameters.Length; i++)
        {
            var input = target.Parameters[i];
            if (input.Suffix.Length != 0) continue;
            for (int j = 0; j < input.Args.Length; j++)
                if (Matches(input.Args[j])) return new(i, j);
        }
        return null;

        bool Matches(SignatureTemplate.TypeNode type) => type is { Args.Length: 0, Suffix.Length: 0 } && type.Base == variable;
    }
}
