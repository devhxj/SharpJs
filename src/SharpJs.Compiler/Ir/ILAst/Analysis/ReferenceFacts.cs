using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>汇总结构化表达式的非空证明，供白名单优化与接收者检查共用。</summary>
/// <remarks>分支事实只对原来的使用点有效。只有未取址、声明支配使用的单次定义可追溯到右值。</remarks>
internal static class ReferenceFacts
{
    /// <summary>可写地址不允许向上转换，即便当前值为 null 或所有写入恰好与实际类型兼容。</summary>
    internal static bool ExactAddress(StructuredMethodIr function, IrArrayLayout layout, BoundArrayElemRef address) =>
        address is { CloneStruct: false, ExpectedElementType: { } type } && function.Bindings?.Assemblies is { } set &&
        FrameworkTypeInfo.SameType(set, layout.Element.Owner ?? set.Main, layout.Element, type);

    /// <summary>只有实际分配的引用元素类型接受该写入时，才可把初始化器直接展开为宿主实参。</summary>
    internal static bool AcceptsDeclaredElement(StructuredMethodIr function, IrArrayLayout layout, BoundStoreElem write)
    {
        if (!layout.HasReferenceElements || write.CloneStruct || function.Bindings?.Assemblies is not { } set)
            return false;
        var owner = layout.Element.Owner ?? set.Main;
        return FrameworkTypeInfo.IsObject(set, owner, layout.Element) ||
            write.ValueType is { } type && FrameworkTypeInfo.SameType(set, owner, layout.Element, type);
    }

    /// <summary>依据实际 newarr 元素和写入值证明一次引用赋值无需协变检查。</summary>
    /// <remarks>object[] 视角也可以指向 string[]。静态类型只用来约束写入值，
    /// 目标始终取分配点的布局。缺少类型时仍可追溯原始构造或字面量。</remarks>
    internal static bool AcceptsElement(StructuredMethodIr function, IrArrayLayout layout,
        BoundStoreElem write, ILInstruction value, int depth = 0)
    {
        if (depth >= 12 || write.CloneStruct || value.ResultType != StackType.Object ||
            function.Bindings?.Assemblies is not { } set)
            return false;
        var owner = layout.Element.Owner ?? set.Main;
        var source = Source(value);
        if (layout.HasReferenceElements)
        {
            if (AcceptsDeclaredElement(function, layout, write) ||
                source is Instruction { Operation: BoundLoadConst { Value: null } }) return true;
            if (source is InterpolatedStringValue or Instruction { Operation: BoundLoadConst { Value: string } })
                return FrameworkTypeInfo.IsString(set, owner, layout.Element);
            // 条件表达式合流后的栈可能只记得 object。两臂都能安全写入才可省略协变检查。
            if (source is ConditionalValue choice)
                return AcceptsElement(function, layout, write, choice.WhenTrue, depth + 1) &&
                    AcceptsElement(function, layout, write, choice.WhenFalse, depth + 1);
        }
        if (TypeShapeInfo.IsSZArray(layout.Element, out var element))
            return source is Instruction { Operation: BoundNewArray { Rank: 1 } child } &&
                FrameworkTypeInfo.SameType(set, owner, element, child.Layout.Element);
        return ConstructedType(value) is { } key && TypePlan.ClosedTypeKey(set, owner, layout.Element) == key;
    }

    /// <summary>追溯受声明支配的单次赋值，证明引用的实际构造类型。仅有非空或向上转换的声明类型不够。</summary>
    internal static string? ConstructedType(ILInstruction value) => Source(value) switch
    {
        Instruction { Operation: BoundNewObj { IsValueType: false } allocation } => allocation.TypeKey,
        Instruction { Operation: BoundCapture { Access: CaptureAccess.Load } capture } => capture.ConstructedType,
        _ => null
    };

    /// <summary>只有每条路径都交付同一闭合类型或显式 null，isinst 与 castclass 才能直接保留原值。</summary>
    /// <remarks>这里证明的是测试不会改变值。含 null 的路径不能用来消除实例调用判空，
    /// 也不能把未验证的外部参数当作已构造实例，尤其是宿主可能传入的 undefined。</remarks>
    internal static bool PreservesTypeTest(ILInstruction value, string key, BindingFacts? facts, int depth = 0) =>
        depth < 12 && Source(value) switch
        {
            Instruction { Operation: BoundLoadConst { Value: null } } => true,
            Instruction { Operation: BoundLoadConst { Value: string } } or InterpolatedStringValue =>
                facts?.StringTypeKey == key,
            ConditionalValue choice => PreservesTypeTest(choice.WhenTrue, key, facts, depth + 1) &&
                PreservesTypeTest(choice.WhenFalse, key, facts, depth + 1),
            Instruction { Operation: BoundIsInst test } => test.TargetTypeKey == key,
            Instruction { Operation: BoundCastClass cast } => cast.TargetTypeKey == key,
            { } source => ConstructedType(source) == key,
            _ => false
        };

    internal static ILInstruction? Source(ILInstruction value)
    {
        // 极长的别名链也要追溯到源头，否则逃逸分析会漏掉链末端的读取。
        // 仅在长链上分配集合，以便遇到循环定义时安全退出。
        int depth = 0;
        HashSet<ILInstruction>? visited = null;
        while (value is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
            Definitions: [var definition] } })
        {
            if (++depth > 12 && !(visited ??= []).Add(value)) return null;
            value = definition.Value;
        }
        return value;
    }

    /// <summary>证明正常求值后引用存在。跨方法事实仅用于同步直接调用，不能据此删除求值或改变异常顺序。</summary>
    internal static bool NonNull(ILInstruction value, bool nonNullThis = false,
        Func<BoundCall, bool>? returnsNonNull = null, Func<ILVariable, bool>? requiresNonNull = null,
        int depth = 0) => depth < 12 && value switch
    {
        ComparisonValue or ShortCircuitValue or Instruction { Operation: BoundLoadConst { Value: not null }
            or BoundBinary or BoundUnary } => true,
        Instruction { Operation: BoundConv } when LengthFacts.Vector(value) != null => true,
        // 自举方法按验证后的 CIL 返回基元，失败时传播异常。宿主表达式和可空载体无此保证。
        Instruction { Operation: BoundCall { DispatchSlot: null, Target: IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true },
            ResultType: StackType.Int32 or StackType.Int64 or StackType.Float64 } } => true,
        LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0, StackType: StackType.Int32
            or StackType.Int64 or StackType.Float64 } } => true,
        LdLoc { Variable: { Kind: VariableKind.Parameter, Index: 0, StoreCount: 0, AddressCount: 0 } }
            when nonNullThis => true,
        LdLoc { IsAddress: false, Variable.NonNullInput: true } => true,
        Instruction { Operation: BoundCall { Target: IrInlineCallTarget { Template.ProducesPrimitive: true } } } => true,
        // 仅读长度和元素时，正常返回的值来自初始化器。未知下标仍由读取指令检查越界。
        Instruction { Operation: BoundLoadElem { Type: StackType.Object, CloneStruct: false },
            Children: [var receiver, _] } when ReadOnlyLiteral(receiver) is { } vector =>
            vector.Children.All(item => NonNull(item, nonNullThis, returnsNonNull, requiresNonNull, depth + 1)),
        Instruction { Operation: BoundNewObj or BoundNewArray or BoundNewException or BoundLoadCallback or
            BoundCapture { Access: CaptureAccess.Load, ConstructedType: not null }
            or BoundBox { AlwaysAllocates: true } } or Instruction { NonNullResult: true } or
            Instruction { Operation: BoundCall { Target: IrHostCallTarget
                { Member.Operation: Metadata.HostOperation.Literal } } } or
            DelegateValue or ExpressionFactoryValue or InterpolatedStringValue or LdLoc { NonNull: true } => true,
        Instruction { Operation: BoundCall call } => returnsNonNull?.Invoke(call) == true,
        LdLoc { IsAddress: false, Variable: { StableObject: true, Kind: VariableKind.Parameter, WrittenByCapture: false } input }
            => requiresNonNull?.Invoke(input) == true,
        OrderedValue ordered => NonNull(ordered.Children[^1], nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        AssignmentResult assignment => NonNull(assignment.Store.Value, nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        NullCoalescingStore or NullCoalescingValue => NonNull(value.Children[1], nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        // castclass 成功时保留原引用。非空输入至多引发类型异常，不能在成功路径变成 null。
        Instruction { Operation: BoundCastClass, Children: [var source] } => NonNull(source, nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        ConditionalValue c => NonNull(c.WhenTrue, nonNullThis, returnsNonNull, requiresNonNull, depth + 1) &&
            NonNull(c.WhenFalse, nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var definition] } } =>
            NonNull(definition.Value, nonNullThis, returnsNonNull, requiresNonNull, depth + 1),
        _ => false
    };

    private static Instruction? ReadOnlyLiteral(ILInstruction receiver)
    {
        // 只接受直接定义。沿别名追到源头会漏掉另一个别名对数组的改写。
        if (receiver is LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [var definition] } slot } && slot.ArrayReadCount == slot.LoadCount)
            receiver = definition.Value;
        return receiver is Instruction { Operation: BoundNewArray { Access: ArrayAccess.Direct,
            Layout.HasReferenceElements: true, InitializerCount: > 0 } } array ? array : null;
    }

    /// <summary>内部构造值或显式 null 不会是 undefined。宿主属性和未知参数仍需空值归一化。</summary>
    internal static bool Defined(ILInstruction value, int depth = 0) => depth < 12 && value switch
    {
        Instruction { Operation: BoundIsInst or BoundLoadConst { Value: null } or
            BoundCapture { Access: CaptureAccess.Load, ReadOnly: true, Defined: true } } => true,
        // 只有直接使用模板结果时才能沿单次赋值传递证明。派发替换或入站映射可能产生其他值。
        Instruction { Operation: BoundCall { DispatchSlot: null, Target: IrInlineCallTarget
            { Template.CoalescesUndefined: true, Web: not { Result.NeedsInbound: true } } } } => true,
        ConditionalValue c => Defined(c.WhenTrue, depth + 1) && Defined(c.WhenFalse, depth + 1),
        // 合流点仍可能接收宿主返回的 undefined。仅在所有写入都已知有定义时省略归一化。
        LdLoc { IsAddress: false, AfterJoin: true, Variable: { AddressCount: 0, Definitions: { Count: > 0 } writes } } =>
            writes.All(store => Defined(store.Value, depth + 1)),
        LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var definition] } } =>
            Defined(definition.Value, depth + 1),
        _ => NonNull(value)
    };
}
