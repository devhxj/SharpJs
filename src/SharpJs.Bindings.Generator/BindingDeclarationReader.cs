using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Bindings;
using SharpJs.Compiler.Ir;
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
                // 全名只用于筛选。每个构造器首次出现时核实真实的 Runtime 定义和枚举参数，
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
            var module = AttributeDecoder.Decode(assembly, type.GetCustomAttributes(), formatter,
                ContractNames.ESModuleAttribute).FirstOrDefault();
            var path = module?.Arguments is [string declared] ? declared : null;
            var first = result.Members.Count;
            ReadTypes(type.GetCustomAttributes());
            foreach (var methodHandle in type.GetMethods())
            {
                var method = reader.GetMethodDefinition(methodHandle);
                foreach (var attr in Declarations(method.GetCustomAttributes()))
                    ReadMember(result, optimizations, attr, method, MetadataTokens.GetToken(methodHandle),
                        assembly, formatter, path, reader.GetString(method.Name));
            }
            // 生产映像的模块都按需加载。此处只验证自举实现和提取运行时路径。
            if (result.Members.FindIndex(first, static member => member.Kind == BindingKind.Import) >= 0)
            {
                // 成员可以独立提供路径。无论路径来自哪里，模块的静态状态和导出都只有一份，
                // 发射时没有可用于实例化声明类的类型实参。
                const TypeAttributes staticClass = TypeAttributes.Abstract | TypeAttributes.Sealed;
                if ((type.Attributes & staticClass) != staticClass || type.GetGenericParameters().Count != 0)
                    throw new InvalidDataException($"Import requires a non-generic static class for {assembly.Name}::{assembly.TypeName(handle)}.");
                if (module != null && (!module.ArgumentsComplete || !ModuleOutputPath.TryNormalize(path, out _, out _)))
                    throw new InvalidDataException($"Invalid ESModule path for {assembly.Name}::{assembly.TypeName(handle)}.");
            }
            if (module != null && assembly.Name == ContractNames.RuntimeAssembly) result.RuntimePath = path;
        }
        return (result, optimizations);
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
                [_, var operation, var member] => Matches(operation, typeof(SharpJs.Runtime.RuntimeOp)) && IsString(member),
                _ => false
            };

        static bool IsString(Metadata.TypeInfo type) => type is { Source: TypeSource.Other, Display: "string" };

        bool Matches(Metadata.TypeInfo type, Type expected) =>
            formatter.ResolveDefinition(type) is { Source: TypeSource.Definition, Owner: { } owner, Handle: { } handle } &&
            ModuleVersionId(owner) == expected.Module.ModuleVersionId && MetadataTokens.GetToken(handle) == expected.MetadataToken;
    }

    private static void ReadMember(BindingDeclarations result, OptimizationDeclarations optimizations,
        DecodedAttribute attr, MethodDefinition method, int token, LoadedAssembly assembly,
        TypeNameFormatter formatter, string? modulePath, string methodName)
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
            // 只有运行时模块能定义操作。其它内部生产者可以为已有操作补充签名，不能替换实现。
            if (assemblyName == ContractNames.RuntimeAssembly)
            {
                if (modulePath == null || (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public ||
                    method.GetGenericParameters().Count != 0)
                    throw new InvalidDataException($"Invalid runtime export for {operation}: {methodName}.");
                result.RegisterOperation(operation.Value, token);
            }
            if (signature == null)
            {
                if (op != Op.Import || assemblyName != ContractNames.RuntimeAssembly || attr.Named.Count != 0)
                    throw new InvalidDataException($"Only runtime operations declared as Import may omit the member signature: {operation}.");
                return;
            }
            if (op == Op.Import && assemblyName != ContractNames.RuntimeAssembly)
                throw new InvalidDataException($"Only the runtime module can import a runtime operation: {operation}.");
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

        if (op == Op.Discard)
        {
            optimizations.Exclusions.Add(new(key, scope, note));
            return;
        }
        if (operation is { } runtime && defaultType != null)
        {
            // 运行时默认值表只按框架类型检索，不能把带范围的规则降格为无条件命中。
            if (scope != null || generated)
                throw new InvalidDataException($"Runtime defaults require an unscoped Import for {key}.");
            var factory = method.DecodeSignature(formatter, Instantiation.Empty);
            var argumentIndex = factory.ParameterTypes.Length == 0 ? -1 : 0;
            if (argumentIndex >= 0 && (!int.TryParse(defaultType.AsSpan(defaultType.LastIndexOf('`') + 1), out var arity) || argumentIndex >= arity))
                throw new InvalidDataException($"Invalid default type argument for {defaultType}.");
            if (!IsDefaultFactory(defaultType, factory, argumentIndex) ||
                !result.Defaults.TryAdd(defaultType, new(runtime, argumentIndex)))
                throw new InvalidDataException($"Invalid or duplicate default factory for {defaultType}.");
            result.Types.TryAdd(Naming.StripArity(defaultType), null);
            if (string.Equals(key, defaultType, StringComparison.Ordinal)) return;
            defaultType = null;
        }
        var extra = ReadImportArguments(attr, op, key, defaultType, method, formatter);
        if (op == Op.Compile)
        {
            result.Members.Add(new(key, BindingKind.Compile, token, null, note, diffCase, null, operation,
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
        if (import && method.GetGenericParameters().Count != 0)
            throw new InvalidDataException($"{(defaultType == null ? "Import" : "DefaultValueFor")} requires a non-generic implementation for {key}.");
        var path = import ? declaredPath ?? modulePath : null;
        // Runtime 的调用闭包按真实导出查找。成员声明不得把该方法指向模块外或虚构另一个名称。
        if (import && assemblyName == ContractNames.RuntimeAssembly &&
            (modulePath == null || path != modulePath || target != null && target != methodName ||
             (method.Attributes & MethodAttributes.MemberAccessMask) != MethodAttributes.Public))
            throw new InvalidDataException($"Invalid runtime import for {key}.");
        if (import && !ModuleOutputPath.TryNormalize(path, out _, out var reason))
            throw new InvalidDataException($"Invalid Import module path for {assemblyName}::{methodName} ({key}): {reason}.");
        result.Members.Add(new(key, Enum.Parse<BindingKind>(op.ToString()), token, import ? null : target,
            note, diffCase, defaultType, operation, CompilerGenerated: generated, TargetAssembly: scope,
            ModulePath: path, ExportName: import ? target ?? methodName : null, ExtraArguments: extra));
    }

    /// <summary>校验普通实参与附加实参的边界。默认值工厂不能反过来请求自身的默认值。</summary>
    private static ImportArguments ReadImportArguments(DecodedAttribute attr, Op op, string key, string? defaultType,
        MethodDefinition method, TypeNameFormatter formatter)
    {
        bool sequence = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassSequenceType)) is true;
        bool resultDefault = attr.Named.GetValueOrDefault(nameof(JazorAttribute.PassResultDefault)) is true;
        bool extra = sequence || resultDefault;
        var field = FieldBindings.FromSignature(key);
        if (extra && (op != Op.Import || field != null))
            throw new InvalidDataException($"PassSequenceType and PassResultDefault require Import methods for {key}.");
        if (op != Op.Import) return ImportArguments.None;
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
        if (sequence && resultDefault || extra && (defaultType != null || target.MethodName == ".cctor"))
            throw new InvalidDataException($"PassSequenceType and PassResultDefault require separate Import methods for {key}.");

        bool constructor = target.IsInstance && target.MethodName == ".ctor";
        var result = constructor ? target.DeclaringType : target.ReturnType;
        int receiver = target.IsInstance && !constructor ? 1 : 0;
        // 生产者可以用 object 或宿主类型表示闭合值。例如 GetResult 的 void 和 TResult 重载
        // 可以共用实现，void 调用仅执行副作用。需要返回值的调用不能反向使用 void 实现。
        bool expectsVoid = result.Base == "void" && result.Suffix.Length == 0;
        if (implementation.ParameterTypes.Length != target.Parameters.Length + receiver + (extra ? 2 : 0) ||
            returnsVoid && !expectsVoid || extra && expectsVoid)
            throw new InvalidDataException(extra
                ? $"PassSequenceType or PassResultDefault requires a result and two trailing parameters for {key}."
                : $"Import parameter count or return value does not match {key}.");
        if (!extra) return ImportArguments.None;
        if (sequence && result is { Args.Length: 1, Suffix.Length: 0 } &&
            implementation.ParameterTypes is [.., { Source: TypeSource.Other, Display: "string" },
                { Source: TypeSource.Other, Display: "string" }])
            return ImportArguments.SequenceType;
        if (resultDefault && !constructor && result.Base != "void" && !result.Suffix.EndsWith('&') && !result.Suffix.EndsWith('*') &&
            implementation.ParameterTypes is [.., { Source: TypeSource.Other, Display: "object" },
                { Source: TypeSource.Other, Display: "int32" }])
            return ImportArguments.ResultDefault;
        throw new InvalidDataException(sequence
            ? $"PassSequenceType requires a sequence result and trailing (string, string) for {key}."
            : $"PassResultDefault requires a value result and trailing (object, int) for {key}.");
    }
}
