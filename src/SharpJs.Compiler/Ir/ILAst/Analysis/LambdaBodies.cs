using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在同一编译会话内记录已验证的简单回调。只有消费者保证只调用委托时才能代换。</summary>
/// <remarks>编译器生成名只用于配对。还要证明缓存类型的初始化没有外部效果，
/// 方法体只依赖实参和已经核对的词法捕获。每个使用点都获得独立的参数作用域和表达式树。</remarks>
internal sealed class LambdaBodies
{
    private sealed record Cache(string Key, string? Singleton, Dictionary<string, string> Slots);
    private sealed record Body(Cache Owner, string? Slot, (string Key, string Name)[] Parameters, ILInstruction Value);
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), Cache> caches = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), Body> bodies = [];
    private readonly Dictionary<string, HashSet<string>> frames = new(StringComparer.Ordinal);
    internal HashSet<string> InlinedOwners { get; } = new(StringComparer.Ordinal);

    private static bool IsGenerated(LoadedAssembly image, TypeDefinitionHandle type, CompilerGeneratedTypeKind kind)
    {
        if (!CompilerGeneratedName.TryDecodeType(image.TypeName(type), out var generated) || generated.Kind != kind)
            return false;
        var reader = image.Metadata;
        var definition = reader.GetTypeDefinition(type);
        return definition.GetGenericParameters().Count == 0 &&
            definition.GetCustomAttributes().Any(a => image.AttributeTypeName(reader.GetCustomAttribute(a).Constructor) ==
                typeof(CompilerGeneratedAttribute).FullName);
    }

    /// <summary>调用方已排除非空构造器、静态存储及动态成员。使用点仍需验证字段来源和所有帧读取。</summary>
    internal void RegisterFrame(LoadedAssembly image, TypeDefinitionHandle type, string key,
        IEnumerable<(FieldDefinitionHandle Handle, string JsName)> fields)
    {
        if (!IsGenerated(image, type, CompilerGeneratedTypeKind.ClosureFrame)) return;
        var slots = new Dictionary<string, string>(StringComparer.Ordinal);
        var captured = new HashSet<string>(StringComparer.Ordinal);
        var reader = image.Metadata;
        foreach (var (handle, name) in fields)
        {
            if (CompilerGeneratedName.TryDecodeField(reader.GetString(reader.GetFieldDefinition(handle).Name), out var field)
                && field.Kind == CompilerGeneratedFieldKind.Callback)
            {
                if (!slots.TryAdd(field.Name, name)) return;
            }
            else captured.Add(name);
        }
        frames[key] = captured;
        caches[(image, type)] = new(key, null, slots);
    }

    internal IReadOnlySet<string>? Fields(string key) => frames.GetValueOrDefault(key);

    /// <summary>调用方已证明静态块只写本类初值，构造器为空且无实例字段、基类或动态注册。</summary>
    internal void RegisterCache(LoadedAssembly image, TypeDefinitionHandle type, string key, IrMethod initializer,
        IEnumerable<(FieldDefinitionHandle Handle, string JsName)> fields)
    {
        var reader = image.Metadata;
        if (!IsGenerated(image, type, CompilerGeneratedTypeKind.LambdaCache) ||
            VerifiedMethodSemantics.Read(initializer).Blocks is not [{ Operations: [BoundNewObj, BoundStoreStaticField store] }])
            return;

        string? singleton = null;
        var slots = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (handle, name) in fields)
        {
            var field = reader.GetFieldDefinition(handle);
            if (!CompilerGeneratedName.TryDecodeField(reader.GetString(field.Name), out var source)) return;
            if (source.Kind == CompilerGeneratedFieldKind.Callback && slots.TryAdd(source.Name, name)) continue;
            if (source.Kind != CompilerGeneratedFieldKind.Singleton || singleton != null ||
                (field.Attributes & System.Reflection.FieldAttributes.InitOnly) == 0) return;
            singleton = name;
        }
        if (singleton == store.JsName && slots.Count != 0) caches[(image, type)] = new(key, singleton, slots);
    }

    internal void Observe(IrMethod method, StructuredMethodIr tree)
    {
        if (caches.Count == 0 || method.Assembly is not { } image || !method.IsInstance ||
            !method.Instantiation.IsEmpty || method.IsConstructor || method.GenericParameterCount != 0) return;
        var expression = tree.Body switch
        {
            MethodStructurer.Operations { Block: { Statements.Count: 0,
                Exit: { End: MethodReturn { HasValue: true }, Children: [var value] } } } => value,
            MethodStructurer.ReturnValue(var value) => value,
            _ => null
        };
        if (expression == null) return;
        var definition = image.Metadata.GetMethodDefinition(method.MethodHandle);
        if (!caches.TryGetValue((image, definition.GetDeclaringType()), out var owner) ||
            !CompilerGeneratedName.TryDecodeMethod(image.Metadata.GetString(definition.Name), out var generated) ||
            generated.Kind != CompilerGeneratedMethodKind.Lambda ||
            method.Parameters.Any(p => p.IsByRef)) return;
        var slot = owner.Slots.GetValueOrDefault(generated.Name);
        if (slot == null && owner.Singleton != null) return;
        var parameters = method.Parameters.Skip(1).Select(p => (Key: p.Name, Name: p.Name)).ToArray();
        bodies[(image, method.MethodHandle)] = new(owner, slot, parameters, expression);
    }

    internal ExpressionFactoryValue? Callback(ILInstruction value, LambdaFrame? frame = null)
    {
        var candidate = value is NullCoalescingStore ? value.Children[1] : value;
        if (candidate is not DelegateValue { Creation: var creation, Method: { IsVirtual: false, Invocation: {
                ForwardsInputs: true, Result: Instruction { Operation: BoundCall { DispatchSlot: null, CloneReturn: false,
                    Target: IrInstanceCallTarget { IsVirtual: false, IsConstructorCall: false, Web: null } target } } } } method,
                Children: [var instance] } ||
            !bodies.TryGetValue((target.Assembly, target.Handle), out var body) ||
            target.DeclaringTypeKey != body.Owner.Key || method.Arity != creation.InvokeArity + 1 ||
            body.Parameters.Length != creation.InvokeArity ||
            creation.Boundary is { } boundary && (boundary.Result.Kind != ValueKind.Boolean ||
                boundary.Parameters.Any(p => p.NeedsInbound))) return null;

        if (frame == null)
        {
            if (value is not NullCoalescingStore { Children: [Instruction { Operation: BoundLoadStaticField slot }, _] } ||
                instance is not Instruction { Operation: BoundLoadStaticField receiver } ||
                receiver.InternalTypeKey != body.Owner.Key || slot.InternalTypeKey != body.Owner.Key ||
                receiver.JsName != body.Owner.Singleton || slot.JsName != body.Slot) return null;
        }
        else
        {
            if (frame.Key != body.Owner.Key || !frame.IsReceiver(instance)) return null;
            if (value != candidate && (value.Children[0] is not Instruction { Operation: BoundLoadField field,
                    Children: [var owner] } || !frame.IsReceiver(owner) || field.FieldJsName != body.Slot)) return null;
        }

        var copy = Copy(body.Value, body.Parameters, frame);
        if (copy == null) return null;
        if (frame == null) InlinedOwners.Add(body.Owner.Key);
        return new(creation, body.Parameters, copy, value.Origin) { Kind = LambdaKind.Callback };
    }

    // 参数不使用外层方法的 ILVariable 索引。除余等可能抛异常的运算只能在证明
    // 不会调用额外运行时模块后移动，否则跨模块代换会丢失依赖。
    private static ILInstruction? Copy(ILInstruction node, (string Key, string Name)[] parameters, LambdaFrame? frame)
    {
        if (frame != null && node is Instruction { Operation: BoundLoadField { ReceiverIsByRef: false, NeedsClone: false } field,
                Children: [LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, Index: 0 } }] })
            return frame.Capture(field, node.Origin);
        if (node is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, StoreCount: 0,
                AddressCount: 0, Index: > 0 } parameter })
            return new CapturedValue(parameters[parameter.Index - 1].Key, node.Origin, parameter.StackType);

        var children = new ILInstruction[node.Children.Length];
        for (int i = 0; i < children.Length; i++)
        {
            if (Copy(node.Children[i], parameters, frame) is not { } child) return null;
            children[i] = child;
        }
        return node switch
        {
            Instruction { Operation: BoundLoadConst { Value: not IrBuilder.EnumDescriptor } or BoundUnary or BoundBinary { RequiredHelper: null }
                or BoundConv { RequiredHelper: null } } op => new Instruction(op.Operation, op.ResultType, children, op.Origin),
            Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Div or IrBinaryOp.DivUn or
                IrBinaryOp.Rem or IrBinaryOp.RemUn } binary } when Int32Range.CanDivide(binary.Op, children[0], children[1]) =>
                new Instruction(binary, node.ResultType, children, node.Origin),
            Transfer { End: Comparison or Predicate } test => new Transfer(test.End, children, test.Origin),
            ComparisonValue => new ComparisonValue((Transfer)children[0]),
            LogicalTest logic => new LogicalTest((Transfer)children[0], (Transfer)children[1], logic.And, logic.RightPositive),
            ShortCircuitValue logical => new ShortCircuitValue((Transfer)children[0], logical.Positive, logical.And, children[1]),
            ConditionalValue => new ConditionalValue((Transfer)children[0], children[1], children[2]),
            _ => null
        };
    }
}
