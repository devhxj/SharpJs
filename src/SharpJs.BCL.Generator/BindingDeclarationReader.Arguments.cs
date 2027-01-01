using System.Reflection;
using System.Reflection.Metadata;
using System.Threading.Tasks.Sources;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Bindings;

internal static partial class BindingDeclarationReader
{
    /// <summary>先验证声明，再按目标签名和实现签名确定实参布局。比较器和比较操作只能引用同一个类型变量。</summary>
    private static ImportArguments ReadImportArguments(DecodedAttribute attr, Op op, string key, string? defaultType,
        MethodDefinition method, MetadataReader reader, TypeNameFormatter formatter, bool standaloneFactory,
        out ComparisonArgument? comparison, out int? outDefault, out string? resultDefinition)
    {
        comparison = null;
        outDefault = null;
        resultDefinition = null;
        var context = Option<ImportContext>(nameof(JazorAttribute.Context));
        var arguments = new ImportArguments(Comparison: Option<ComparisonUse>(nameof(JazorAttribute.Compare)),
            Comparer: Option<ComparerUse>(nameof(JazorAttribute.Comparer)));
        var hasFactory = attr.Named.TryGetValue(nameof(JazorAttribute.FactoryType), out var factoryType);
        var output = Variable(nameof(JazorAttribute.OutDefault));
        var variable = Variable(nameof(JazorAttribute.ComparisonType));
        var hasComparer = arguments.Comparer != ComparerUse.None;
        var field = FieldBindings.FromSignature(key);
        var extra = hasFactory || context != ImportContext.None || variable != null || output != null;
        if (arguments.Comparer == ComparerUse.WithDefault && !arguments.RequiresKey)
            throw new InvalidDataException($"WithDefault requires a key comparison for {key}.");
        if ((arguments.RequiresComparison || hasComparer) != (variable != null))
            throw new InvalidDataException($"ComparisonType requires a comparison operation or comparer and vice versa for {key}.");
        if (extra && (op != Op.Import || field != null))
            throw new InvalidDataException($"{context} and other argument options require Import methods for {key}.");
        // 序列和返回槽的默认值可携带比较上下文。TryGet 一类入口可以同时传输出默认值和键类型，
        // 但不能再请求结果上下文或比较器槽。默认值工厂自身也不能递归请求这些实参。
        if (hasFactory && (context is not (ImportContext.None or ImportContext.Sequence) || variable != null || output != null) ||
            context is not (ImportContext.None or ImportContext.Sequence or ImportContext.ResultDefault) && variable != null ||
            context == ImportContext.ResultDefault && hasComparer ||
            output != null && (context is not (ImportContext.None or ImportContext.GenericEnum) || hasComparer) ||
            hasComparer && arguments.Comparison == ComparisonUse.Hash || extra && defaultType != null)
            throw new InvalidDataException($"{context}, factory, output and comparison options require separate Import methods for {key}.");
        if (op != Op.Import || standaloneFactory) return default;

        var implementation = method.DecodeSignature(formatter, Instantiation.Empty);
        var parameters = implementation.ParameterTypes;
        bool returnsVoid = implementation.ReturnType == Metadata.TypeInfo.Void;
        var label = defaultType == null ? "Import" : "DefaultValueFor";
        if (field is { } access)
        {
            if (!FieldBindings.IsValidSignature(key, access))
                throw new InvalidDataException($"Invalid Import field signature for {key}.");
            if (parameters.Length != access.ArgumentCount || returnsVoid != access.Write)
                throw new InvalidDataException($"{label} parameter count or return value does not match {key}.");
            return default;
        }
        if (!SignatureTemplate.TryParse(key, true, out var target))
            throw new InvalidDataException($"Invalid Import method signature for {key}.");
        if (extra && target.MethodName == ".cctor")
            throw new InvalidDataException($"{context} and initializer bindings require separate Import methods for {key}.");

        bool constructor = target.IsInstance && target.MethodName == ".ctor";
        var result = constructor ? target.DeclaringType : target.ReturnType;
        int receiver = target.IsInstance && !constructor ? 1 : 0;
        bool expectsVoid = result.Base == "void" && result.Suffix.Length == 0;
        int count = target.Parameters.Length + receiver;
        // 只有声明中的委托形参才允许擦除调用列表。T 即使在某一调用点恰好
        // 闭合为委托，也可能是要加入集合或按引用相等性比较的数据。
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].DefinitionName != typeof(IInvocationCallback).FullName) continue;
            if (!Marker(parameters[i], typeof(IInvocationCallback)) || i < receiver || i >= count ||
                target.Parameters[i - receiver].Suffix.Length != 0 ||
                typeof(object).Assembly.GetType(target.Parameters[i - receiver].DefinitionName)?.BaseType != typeof(MulticastDelegate))
                throw new InvalidDataException($"IInvocationCallback requires a declared delegate parameter in {key}.");
        }
        // 非 void 实现可以为 void 调用提供副作用，反向不能丢失返回值。
        bool missingValue = returnsVoid && !expectsVoid;
        if (parameters is [.., var factoryParameter] && factoryParameter.DefinitionName == typeof(ResultFactory).FullName)
        {
            if (extra || constructor || returnsVoid || parameters.Length != count + 1 ||
                !Marker(factoryParameter, typeof(ResultFactory)) || result.Suffix.Length != 0 ||
                !target.TypeVariables.Contains(result.Base))
                throw new InvalidDataException($"ResultFactory requires a generic result and one trailing factory for {key}.");
            return new(ImportPayload.ResultFactory);
        }
        if (parameters.Any(p => p.DefinitionName == typeof(IFormattedValue).FullName))
        {
            if (extra || target.Parameters.Length == 0 || parameters.Length != count || missingValue ||
                !Marker(parameters[receiver], typeof(IFormattedValue)) ||
                parameters.Count(p => p.DefinitionName == typeof(IFormattedValue).FullName) != 1)
                throw new InvalidDataException($"IFormattedValue must occupy the first input of {key}.");
            return new(ImportPayload.FormatValue);
        }
        if (context is not (ImportContext.Sequence or ImportContext.ValueTaskSource or ImportContext.TaskContinuation or ImportContext.TaskResult) && parameters is [.., var projection] &&
            projection.DefinitionName == typeof(BoundaryProjection).FullName)
        {
            if (extra || target.Parameters.Length == 0 || parameters.Length != count + 1 ||
                missingValue || !Marker(projection, typeof(BoundaryProjection)))
                throw new InvalidDataException($"BoundaryProjection requires an input and one trailing projection for {key}.");
            return new(ImportPayload.ProjectValue);
        }

        // 依调用约定从左到右消费实现的尾部形参。每种载体只负责自己的部分。
        if (hasFactory)
        {
            // 只在已加载的核心库中验证开放定义，绝不按特性字符串加载外部程序集。
            if (factoryType is not Metadata.TypeInfo { Source: TypeSource.Other } named ||
                !TypeName.TryParse(named.Display, out var type) || !(type.IsSimple || type.IsNested && !type.IsConstructedGenericType) ||
                !FrameworkAssembly.IsFramework(type.AssemblyName?.Name) ||
                typeof(object).Assembly.GetType(type.FullName) is not { IsClass: true } factory ||
                result.Suffix.Length != 0 || result.Args.Length > 1 || target.TypeVariables.Contains(result.Base) ||
                PrimitiveSignature.Code(result.Base) != default || expectsVoid || returnsVoid)
                throw new InvalidDataException($"FactoryType requires a core class and a named result for {key}.");
            resultDefinition = factory.FullName!.Replace('+', '/');
            if (context == ImportContext.None)
            {
                if (factory.GetGenericArguments().Length != result.Args.Length || !Strings(1 + result.Args.Length))
                    throw new InvalidDataException($"FactoryType requires matching arity and trailing type tags for {key}.");
                return new(ImportPayload.ResultType);
            }
            if (receiver != 1 || factory.GetGenericArguments().Length != target.DeclaringType.Args.Length)
                throw new InvalidDataException($"Sequence factory requires the complete declaring type arguments for {key}.");
        }
        switch (context)
        {
            case ImportContext.Metadata:
                if (parameters.Length == count + 1 && !missingValue && !constructor)
                {
                    var metadata = parameters[count];
                    if (Marker(metadata, typeof(AssemblyIdentity)) && receiver == 0 &&
                        target.Parameters.Length == 0 && target.ReturnType.DefinitionName == typeof(Assembly).FullName)
                        return new(ImportPayload.EntryAssembly);
                    if (Marker(metadata, typeof(ReflectionTypes)) && receiver == 1 &&
                        (target.DeclaringType.DefinitionName == typeof(Type).FullName ||
                         target.DeclaringType.DefinitionName == typeof(MemberInfo).FullName))
                        return new(ImportPayload.ReflectionTypes);
                    if (Marker(metadata, typeof(ManifestResources)) && receiver == 1 &&
                        target.DeclaringType.DefinitionName == typeof(Assembly).FullName &&
                        target.Parameters is [] or [{ Base: "string", Suffix.Length: 0 }])
                        return new(ImportPayload.ManifestResources);
                }
                throw new InvalidDataException($"Metadata requires one trailing assembly identity, type table or resource manifest for {key}.");
            case ImportContext.ResultType:
                // 直接使用调用点解析的声明。与 FactoryType 不同，这里不另选实现，也无需加载特性指定的程序集。
                if (result.Suffix.Length != 0 || result.Args.Length > 1 || target.TypeVariables.Contains(result.Base) ||
                    PrimitiveSignature.Code(result.Base) != default || expectsVoid || returnsVoid || !Strings(1 + result.Args.Length))
                    throw new InvalidDataException($"ResultType requires a named result and trailing type tags for {key}.");
                return new(ImportPayload.ResultType);
            case ImportContext.TaskResult:
                if (missingValue || constructor || result.Base != typeof(Task).FullName || result.Args.Length != 1 ||
                    parameters.Length != count + 1 || !Marker(parameters[count], typeof(BoundaryProjection)))
                    throw new InvalidDataException($"TaskResult requires a Task<T> result and a trailing projection for {key}.");
                return new(ImportPayload.TaskResult);
            case ImportContext.TaskContinuation:
                // 只有声明的首个委托接收者可获得完成事实。带 state 的第二个参数即使也是 Task 也没有此保证。
                if (receiver != 1 || missingValue || target.DeclaringType.Base != typeof(Task).FullName ||
                    target.Parameters is not [var callback, ..] || callback.Args is not [var antecedent, ..] ||
                    !antecedent.Equals(target.DeclaringType) ||
                    callback.Base != Naming.StripArity(result.Args.Length == 0 ? typeof(Action<>).FullName! : typeof(Func<,>).FullName!) ||
                    result.Args.Length == 1 && !result.Args[0].Equals(callback.Args[^1]) ||
                    result.Base != typeof(Task).FullName || result.Args.Length > 1 ||
                    parameters.Length != count + result.Args.Length || !Marker(parameters[1], typeof(IInvocationCallback)) ||
                    result.Args.Length == 1 && !Marker(parameters[count], typeof(BoundaryProjection)))
                    throw new InvalidDataException($"TaskContinuation requires an antecedent callback and a matching Task result for {key}.");
                return new(ImportPayload.TaskContinuation);
            case ImportContext.ValueTaskSource:
                if (!constructor || missingValue || target.GenericArity != 0 || target.Parameters is not
                    [{ Suffix.Length: 0 } source, { Base: "int16", Suffix.Length: 0, Args.Length: 0 }] ||
                    source.Base != typeof(IValueTaskSource).FullName || result.Base != typeof(ValueTask).FullName ||
                    !(source.Args.Length == 0 && result.Args.Length == 0 ||
                      source.Args is [{ Args.Length: 0, Suffix.Length: 0 } t] &&
                      result.Args is [{ Args.Length: 0, Suffix.Length: 0 } r] &&
                      t.Base == r.Base && target.TypeVariables.Contains(t.Base)) ||
                    parameters.Length != count + 4 || !Take(PrimitiveTypeCode.String) || !Take(PrimitiveTypeCode.String) ||
                    !Take(PrimitiveTypeCode.String) || !Marker(parameters[count], typeof(BoundaryProjection)))
                    throw new InvalidDataException($"ValueTaskSource requires a matching source, token, three callback slots and a result projection for {key}.");
                return new(ImportPayload.ValueTaskSource);
            case ImportContext.ReferenceStorage:
                if (receiver != 0 || target.GenericArity != 2 || missingValue ||
                    target.Parameters is not [{ Suffix: "&", Args.Length: 0 } operand] ||
                    result is not { Suffix: "&", Args.Length: 0 } || operand.Base == result.Base ||
                    !target.TypeVariables.Contains(operand.Base) || !target.TypeVariables.Contains(result.Base) ||
                    parameters.Length != count + 2 || !Marker(parameters[count], typeof(BinaryLayout)) ||
                    !Marker(parameters[count + 1], typeof(BinaryLayout)))
                    throw new InvalidDataException($"ReferenceStorage requires two distinct byref type variables and two BinaryLayout parameters for {key}.");
                return new(ImportPayload.ReferenceStorage);
            case ImportContext.BinaryStorage:
                if (receiver != 0 || target.GenericArity == 0 || missingValue || parameters.Length != count + target.GenericArity ||
                    !parameters.Skip(count).All(parameter => Marker(parameter, typeof(BinaryLayout))))
                    throw new InvalidDataException($"BinaryStorage requires a BinaryLayout for each method type argument for {key}.");
                return new(ImportPayload.BinaryStorage);
            case ImportContext.DeclaringStorage:
                if (constructor || target.GenericArity != 0 || target.DeclaringType.Args.Length != 1 || missingValue ||
                    parameters.Length != count + 3 || !Take(PrimitiveTypeCode.String) ||
                    !Marker(parameters[count], typeof(BinaryLayout)) || !Marker(parameters[count + 1], typeof(BinaryLayout)))
                    throw new InvalidDataException($"DeclaringStorage requires one declaring type argument and trailing (string, BinaryLayout, BinaryLayout) for {key}.");
                return new(ImportPayload.DeclaringStorage);
            case ImportContext.PrimitiveReceiver:
                if (receiver != 1 || !PrimitiveSignature.IsValue(PrimitiveSignature.Code(target.DeclaringType.Base)) ||
                    target.DeclaringType is not { Args.Length: 0, Suffix.Length: 0 } || missingValue || !Strings(1))
                    throw new InvalidDataException($"PrimitiveReceiver requires a primitive instance and trailing string for {key}.");
                return new(ImportPayload.PrimitiveReceiver);
            case ImportContext.GenericVector:
                if (target.GenericArity != 1 || missingValue || parameters.Length != count + 2 ||
                    !Take(PrimitiveTypeCode.String) || !Take(PrimitiveTypeCode.Object))
                    throw new InvalidDataException($"GenericVector requires one method type argument and trailing (string, object) for {key}.");
                return new(ImportPayload.GenericVector);
            case ImportContext.ElementDefault:
                var input = target.IsInstance ? target.DeclaringType : target.Parameters.FirstOrDefault();
                if (constructor || input is not { Suffix.Length: 0, Args.Length: 1 } || missingValue ||
                    parameters.Length != count + 1 || !Take(PrimitiveTypeCode.Object))
                    throw new InvalidDataException($"ElementDefault requires a single-element generic input and trailing object for {key}.");
                return new(ImportPayload.ElementDefault);
            case ImportContext.ArrayElement:
                if (target.Parameters.Length == 0 || !target.Parameters[0].Suffix.EndsWith("[]", StringComparison.Ordinal) ||
                    returnsVoid != expectsVoid || !Strings(1))
                    throw new InvalidDataException($"ArrayElement requires a vector input and trailing string for {key}.");
                return new(ImportPayload.ArrayElement);
            case ImportContext.ResultDefault:
                if (constructor || result.Base == "void" || result.Suffix.TrimEnd('&').EndsWith('*') ||
                    returnsVoid || !Take(PrimitiveTypeCode.Object) || !Take(PrimitiveTypeCode.Int32))
                    throw new InvalidDataException($"ResultDefault requires a value or managed reference result and (object, int) for {key}.");
                arguments = arguments with { Payload = ImportPayload.ResultDefault };
                label = nameof(ImportContext.ResultDefault);
                break;
            case ImportContext.SequenceConstructor:
            case ImportContext.Sequence:
                // 异步序列工厂分配的是任务内的向量，开放的外层 Task 不接受元素布局。
                bool asyncVector = result is { Suffix.Length: 0, Args: [var payload] } &&
                    result.Base == typeof(Task).FullName && payload.Suffix.EndsWith("[]", StringComparison.Ordinal);
                bool vector = asyncVector || result.Suffix.EndsWith("[]", StringComparison.Ordinal);
                if (!vector && (result.Args.Length == 0 || result.Suffix.Length != 0) || expectsVoid || returnsVoid ||
                    !Take(PrimitiveTypeCode.String) || !Take(PrimitiveTypeCode.Object))
                    throw new InvalidDataException($"Sequence requires a generic sequence and trailing (string, object) for {key}.");
                if (context == ImportContext.SequenceConstructor)
                {
                    if (!constructor || vector || target.ReturnType.Base != "void" || target.ReturnType.Suffix.Length != 0 ||
                        !Take(PrimitiveTypeCode.Object))
                        throw new InvalidDataException($"SequenceConstructor requires an instance constructor and trailing (string, object, object) for {key}.");
                    arguments = arguments with { Payload = ImportPayload.SequenceConstructor };
                    label = nameof(ImportContext.SequenceConstructor);
                    break;
                }
                if (vector)
                {
                    if (variable != null || parameters.Length != count + (asyncVector ? 1 : 0) ||
                        asyncVector && !Marker(parameters[count], typeof(BoundaryProjection)))
                        throw new InvalidDataException($"Sequence requires a separate array factory for {key}.");
                    return new(asyncVector ? ImportPayload.AsyncArrayFactory : ImportPayload.ArrayFactory);
                }
                arguments = arguments with { Payload = ImportPayload.Sequence };
                label = nameof(ImportContext.Sequence);
                break;
        }
        if (output != null)
        {
            // 目标签名中的 & 也可能来自 ref。实现必须保证只写，不能根据槽内旧值猜测闭合类型。
            if (FindOutput(target, output) is not { } index || missingValue || !Take(PrimitiveTypeCode.Object) ||
                parameters[index + receiver] != formatter.GetByReferenceType(formatter.GetPrimitiveType(PrimitiveTypeCode.Object)) ||
                !method.GetParameters().Select(reader.GetParameter).Any(p => p.SequenceNumber == index + receiver + 1 &&
                    (p.Attributes & (ParameterAttributes.In | ParameterAttributes.Out)) == ParameterAttributes.Out))
                throw new InvalidDataException($"OutDefault requires one out type variable, matching out object and trailing object for {key}.");
            outDefault = index;
            label = nameof(JazorAttribute.OutDefault);
        }
        // 闭合枚举类型由元数据决定。非枚举实参遇到空字符串引用时仍需要先写 default(T)，
        // 因此声明表放在可选的输出默认值之后，保持与调用方的入栈顺序一致。
        if (context == ImportContext.GenericEnum)
        {
            if (target.GenericArity != 1 || missingValue || !Take(PrimitiveTypeCode.Object))
                throw new InvalidDataException($"GenericEnum requires one method type argument and a trailing object for {key}.");
            arguments = arguments with { Payload = ImportPayload.GenericEnum };
            label = nameof(ImportContext.GenericEnum);
        }
        if (variable != null)
        {
            comparison = hasComparer && !arguments.RequiresOrdering ? FindComparer(target, variable) : FindComparison(target, variable);
            if (hasComparer && comparison == null)
                throw new InvalidDataException($"Comparer requires one IEqualityComparer<{variable}> input for {key}.");
            if (arguments.RequiresComparison && (missingValue || !target.TypeVariables.Contains(variable) ||
                comparison == null || !Take(PrimitiveTypeCode.String)))
                throw new InvalidDataException($"ComparisonType requires an input type variable and trailing string for {key}.");
            if (arguments.RequiresOrdering)
            {
                // 排序需要元素自己的 CompareTo 槽。显式比较器可能由受约束的 TComparer 传入，
                // 因此仍从序列提取 T，调用时以已闭合的 IComparer<T> 声明解析 Compare。
                if (!Take(PrimitiveTypeCode.String) || hasComparer && !HasOrderingComparer(target, variable))
                    throw new InvalidDataException($"Ordering requires a CompareTo slot and an IComparer<{variable}> or comparer type variable when using Slots for {key}.");
            }
            if (hasComparer && (missingValue || !Strings(arguments.ComparerArgumentCount)))
                throw new InvalidDataException($"Comparer requires {arguments.ComparerArgumentCount} trailing string argument(s) for {key}.");
            label = nameof(JazorAttribute.ComparisonType);
        }
        if (parameters.Length != count || missingValue)
            throw new InvalidDataException($"{label} parameter count or return value does not match {key}.");
        return arguments;

        T Option<T>(string name) where T : struct, Enum
        {
            if (!attr.Named.TryGetValue(name, out var value)) return default;
            if (value is int code && Enum.IsDefined(typeof(T), code)) return (T)Enum.ToObject(typeof(T), code);
            throw new InvalidDataException($"Invalid {name} ({typeof(T).Name}) for {key}.");
        }

        string? Variable(string name)
        {
            if (!attr.Named.TryGetValue(name, out var value)) return null;
            if (value is string text && !string.IsNullOrWhiteSpace(text)) return text;
            throw new InvalidDataException($"{name} requires a type variable for {key}.");
        }

        static bool Marker(Metadata.TypeInfo parameter, Type type) =>
            parameter.Handle?.Kind == HandleKind.TypeDefinition && parameter.DefinitionName == type.FullName;

        bool Take(PrimitiveTypeCode code) => count < parameters.Length && parameters[count++] == formatter.GetPrimitiveType(code);

        bool Strings(int length)
        {
            if (parameters.Length != count + length) return false;
            while (count < parameters.Length)
                if (!Take(PrimitiveTypeCode.String)) return false;
            return true;
        }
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

    private static bool HasOrderingComparer(SignatureTemplate target, string variable)
    {
        if (target.Parameters is not [.., { Suffix.Length: 0 } last]) return false;
        if (last.Args.Length == 0) return last.Base != variable && target.TypeVariables.Contains(last.Base);
        return last.Base == Naming.StripArity(typeof(IComparer<>).FullName!) &&
            last.Args is [{ Args.Length: 0, Suffix.Length: 0 } key] && key.Base == variable;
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
            if (Matches(target.Parameters[i])) return new(i, ComparisonArgument.Direct);
        for (int i = 0; i < target.Parameters.Length; i++)
        {
            var input = target.Parameters[i];
            // 解码器将向量元素也保存在 Args[0]，和 Span<T> 的元素取值路径相同。
            if (input is { Suffix: "[]", Args.Length: 0 } && input.Base == variable) return new(i, 0);
            if (input.Suffix.Length != 0) continue;
            for (int j = 0; j < input.Args.Length; j++)
                if (Matches(input.Args[j])) return new(i, j);
        }
        if (target.IsInstance)
            for (int i = 0; i < target.DeclaringType.Args.Length; i++)
                if (Matches(target.DeclaringType.Args[i])) return new(-1, i);
        return null;

        bool Matches(SignatureTemplate.TypeNode type) => type is { Args.Length: 0, Suffix.Length: 0 } && type.Base == variable;
    }
}
