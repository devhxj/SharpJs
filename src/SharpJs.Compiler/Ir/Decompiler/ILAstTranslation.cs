using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>将一次 ILSpy 读取结果和验证阶段的绑定表合并为目标结构化 IR。</summary>
/// <remarks>语句和表达式访问器共享本次尝试的变量映射，输入树和验证结果保持只读。
/// 无法证明绑定或求值顺序时抛出 Rejected，调用方可丢弃整次尝试，不会留下导入或声明。</remarks>
internal sealed partial class ILAstTranslation
{
    internal sealed class Rejected(IL.ILInstruction node, string reason)
        : Exception($"{node.GetType().Name}: {reason}")
    {
        internal int? Offset { get; } = node.ILRangeIsEmpty ? null : node.StartILOffset;
    }

    private readonly ILAstMethodResult source;
    private readonly MethodStructurer.ExceptionPlan? plan;
    private readonly StructuredMethodIr target;
    private readonly BoundMethod projection;
    private readonly ILAstSession? session;
    private Dictionary<int, BoundOperation[]> Sites => projection.Sites;
    private readonly Dictionary<IL.ILVariable, ILVariable> variables = [];
    private readonly HashSet<int> locals = [];
    private readonly Expressions expressions;
    private readonly Statements statements;
    private readonly HashSet<string> visited = new(StringComparer.Ordinal);
    internal IEnumerable<string> Visited => visited.Order(StringComparer.Ordinal);
    private MethodSignature Method => target.Method;
    private ILSpySignature Types => projection.Types ??
        throw new StructuredMethodPipeline.TranslationFailure($"{Method.DisplayName} 没有闭合的元数据上下文。");

    internal ILAstTranslation(ILAstMethodResult source, BoundMethod projection, BindingFacts bindings,
        MethodStructurer.ExceptionPlan? plan, ILAstSession? session = null, bool? managedAsync = null)
    {
        this.session = session;
        this.plan = plan;
        this.source = source;
        this.projection = projection;
        target = new StructuredMethodIr(projection.Signature)
        {
            Bindings = bindings, CapturedLocal = projection.RemovedLocal,
            Suspension = managedAsync.HasValue ? StateMachineKind.Async : null,
            ManagedAsync = managedAsync == true
        };
        expressions = new Expressions(this);
        statements = new Statements(this);
    }

    internal StructuredMethodIr Translate()
    {
        var root = source.Function!;
        target.Body = statements.Visit(root);
        if (statements.Clauses.Count != Method.ExceptionRegions.Length) throw new Rejected(root, "missing handler");
        target.Complete("ILSpyStatements");
        MethodStructurer.FinishTranslation(target);
        target.TranslatedNodes = [.. Visited];
        return target;
    }

    private BoundMethod Projection(IL.ILInstruction node) =>
        recovery?.Sites.TryGetValue(node, out var site) == true
            ? site.Source : projection;

    private SourcePosition? Origin(IL.ILInstruction node)
    {
        if (recovery?.Sites.TryGetValue(node, out var site) == true)
            return site.Source.Signature.Symbols?.At(site.Offset);
        var points = recovery == null ? Method.Symbols : recovery.Symbols(node, Method.Symbols);
        return source.OriginalRanges.TryGetValue(node, out var range)
            ? points?.At(range.Start) : node.ILRangeIsEmpty ? null : points?.At(node.StartILOffset);
    }

    // Match the original member, range and operation kind. A constrained
    // prefix may start the range before the call instruction itself.
    private BoundOperation[] Site(IL.ILInstruction node)
    {
        if (source.Dependencies.TreeIndex(node) is { } index)
            return projection.TreeOperations[index];
        if (recovery != null) return RecoveredSite(node);
        var originalRange = source.OriginalRanges.TryGetValue(node, out var range);
        if (!originalRange && node.ILRangeIsEmpty) return [];
        // An inlined ldflda is a separate instruction for initobj/ldind/stind.
        // Only combined field reads and writes share a member at this offset.
        var member = ILAstMethodResult.ReferencedMember(node);
        if (node is IL.LdObj or IL.StObj && originalRange &&
            !source.OriginalMembers.ContainsKey(range.Start)) member = null;
        BoundOperation[]? found = null;
        var (start, end) = originalRange && node is not IL.LdLen
            ? range : (node.StartILOffset, node.EndILOffset);
        // ILSpy 内联后，一个范围可能包含多个成员。按原始偏移累计证据，
        // 只有已经经过正确成员的候选操作才可参与判重，不能预先搜索整个区间。
        bool matchedMember = member == null;
        for (var offset = start; offset < end; offset++)
        {
            if (!matchedMember && source.OriginalMembers.TryGetValue(offset, out var original) &&
                original.Equals(member)) matchedMember = true;
            if (!matchedMember) continue;
            if (!Sites.TryGetValue(offset, out var site)) continue;
            var operation = site.LastOrDefault();
            if (node is IL.CallIndirect && operation is not BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect }) continue;
            if (node is IL.BinaryNumericInstruction && operation is not (BoundBinary or BoundUnary)) continue;
            if (node is IL.CallInstruction call && operation is not BoundCopy && !IsCallTarget(call, operation)) continue;
            if (found != null)
            {
                if (node is IL.LdLen && site is [BoundConv conversion]) return [.. found, conversion];
                throw new Rejected(node, "ambiguous instruction range");
            }
            found = site;
        }
        return found ?? [];
    }

    // BoundCopy 只能作为单参数 newobj 的展开结果，不能作为普通调用目标。
    // 已验证的闭合静态属性可以直接生成常量。带实参的调用不能靠常量消费参数或替代其副作用。
    private static bool IsCallTarget(IL.CallInstruction call, BoundOperation? op) =>
        op is BoundCall or BoundRuntimeCall or BoundInvokeDelegate
            or BoundNewObj or BoundNewDelegate or BoundNewException or BoundStoreIndirect or BoundBinary or BoundUnary or BoundConv ||
        op is BoundLoadConst && call is IL.Call { Arguments.Count: 0 };

    private bool NeedsStoreCopy(IL.StLoc store) =>
        Site(store).LastOrDefault() is BoundStoreLocal { NeedsClone: true } or BoundStoreArg { NeedsClone: true };

    // 表达式树和恢复正文都缺少原始算术站点。仅共享无需符号或溢出信息的部分，
    // 除法、余数和检查溢出的运算由掌握这些信息的访问器单独处理。
    private static IrBinaryOp? UncheckedArithmetic(IL.BinaryNumericOperator op) => op switch
    {
        IL.BinaryNumericOperator.Add => IrBinaryOp.Add,
        IL.BinaryNumericOperator.Sub => IrBinaryOp.Sub,
        IL.BinaryNumericOperator.Mul => IrBinaryOp.Mul,
        IL.BinaryNumericOperator.BitAnd => IrBinaryOp.And,
        IL.BinaryNumericOperator.BitOr => IrBinaryOp.Or,
        IL.BinaryNumericOperator.BitXor => IrBinaryOp.Xor,
        _ => null
    };

    internal static StackType Representation(IL.StackType type) => type switch
    {
        IL.StackType.I => StackType.NativeInt,
        IL.StackType.Ref => StackType.ManagedRef,
        _ => ScalarRepresentation(type)
    };

    /// <summary>把 ILSpy 插入的数值转换映射到现有目标操作。依赖收集与实际翻译共用此判定。</summary>
    internal static BoundConv? ImplicitConversion(IL.Conv conversion)
    {
        var source = Representation(conversion.InputType);
        var target = Representation(conversion.ResultType);
        if (source is StackType.ManagedRef or StackType.Object) return null;
        // ILSpy 的 PrimitiveType 与元数据 PrimitiveTypeCode 一一对应，只有 R 是 CIL 的中间浮点栈型。
        // conv.u1 等会保持 I4 栈宽，仍必须截断到目标存储宽度。
        var code = conversion.TargetType == IL.PrimitiveType.R
            ? System.Reflection.Metadata.PrimitiveTypeCode.Double
            : (System.Reflection.Metadata.PrimitiveTypeCode)conversion.TargetType;
        if (source == target && !conversion.CheckForOverflow && conversion.ResultType != IL.StackType.F4 &&
            PrimitiveStorage.FromCode(code).Width is not (1 or 2)) return null;
        return NumericConversion.Select(code, source, conversion.CheckForOverflow,
            conversion.InputSign == ICSharpCode.Decompiler.TypeSystem.Sign.Unsigned) is { } kind
            ? new BoundConv(target, kind, source) { RoundToSingle = code == System.Reflection.Metadata.PrimitiveTypeCode.Single }
            : null;
    }

    // 恢复正文和表达式树只保留已验证的数值种类，不能凭栈宽推断指针或托管引用。
    private static StackType ScalarRepresentation(IL.StackType type) => type switch
    {
        IL.StackType.I4 => StackType.Int32,
        IL.StackType.I8 => StackType.Int64,
        IL.StackType.F4 or IL.StackType.F8 => StackType.Float64,
        _ => StackType.Object
    };

    private ILVariable Variable(IL.ILVariable original)
    {
        if (variables.TryGetValue(original, out var variable)) return variable;
        // 初始化器的无地址临时量只在当前表达式内存活，与求值栈槽一样没有 MoveNext 局部签名。
        if (recovery != null && original.Kind != IL.VariableKind.StackSlot &&
            original is not { Kind: IL.VariableKind.InitializerTarget, AddressCount: 0, StoreCount: 1 } &&
            (original.Kind != IL.VariableKind.Parameter ||
            original.Index is not int position || (uint)(position + (Method.IsInstance ? 1 : 0)) >= target.Parameters.Length ||
            position == -1 && original.StateMachineField == null))
            throw new Rejected(source.Function!, "unverified recovered variable");
        if (original.Kind == IL.VariableKind.Parameter)
            variable = target.Parameters[original.Index!.Value + (Method.IsInstance ? 1 : 0)];
        else if (original.Kind == IL.VariableKind.InitializerTarget && original.AddressCount > 0 &&
            original.AddressInstructions.First() is IL.LdLoca firstAddress &&
            Site(firstAddress).LastOrDefault() is BoundMakeRef { Target: IrLocalReferenceTarget storage })
        {
            // ILSpy replaces the local in a struct initializer with a fresh
            // target. Its setters still consume references to the CIL local.
            foreach (var use in original.AddressInstructions)
                if (use is IL.LdLoca other && Site(other).LastOrDefault() is BoundMakeRef { Target: IrLocalReferenceTarget actual }
                    && actual.Index != storage.Index)
                    throw new Rejected(other, "initializer spans distinct storage locations");
            variable = target.Locals[storage.Index];
            locals.Add(storage.Index);
        }
        else if ((original.Kind is IL.VariableKind.Local or IL.VariableKind.PatternLocal ||
            original.Kind == IL.VariableKind.UsingLocal && original.AddressCount != 0) && original.Index is int index &&
            (uint)index < target.Locals.Count)
        {
            variable = target.Locals[index];
            // Reference cells close over the metadata storage, even when
            // ILSpy proves the reads belong to separate definition ranges.
            if (!locals.Add(index) && !projection.Addressed.ContainsKey(index) && original.AddressCount == 0 && variable.AddressCount == 0)
            {
                variable = new ILVariable(VariableKind.Local, variable.StackType, index);
                target.Locals.Add(variable);
            }
            if (Method.Symbols is { Locals.Count: > 0 })
            {
                int? first = null;
                void Observe(IL.ILInstruction use)
                {
                    if (use.ILRangeIsEmpty) return;
                    var offset = source.OriginalRanges.TryGetValue(use, out var range) ? range.Start : use.StartILOffset;
                    if (first == null || offset < first) first = offset;
                }
                foreach (var store in original.StoreInstructions)
                    if (store is IL.ILInstruction instruction) Observe(instruction);
                foreach (var read in original.LoadInstructions) Observe(read);
                foreach (var address in original.AddressInstructions) Observe(address);
                variable.SourceOffset = first;
            }
        }
        else
        {
            var type = Representation(original.StackType);
            if (original.StoreCount > 1)
            {
                variable = new ILVariable(VariableKind.Merge, type);
                target.Merges.Add(variable);
            }
            else
            {
                variable = new ILVariable(VariableKind.StackSlot, type) { SnapshotReason = "ILSpy evaluation order" };
                target.Temporaries.Add(variable);
            }
        }
        variable.AddressCount = original.AddressCount;
        variable.StoreCount = original.StoreCount;
        if (variable.Kind == VariableKind.Local)
            variable.UsesInitialValue = variable.UsesInitialValue == true || original.UsesInitialValue;
        variables.Add(original, variable);
        return variable;
    }

    private LdLoc Snapshot(ILInstruction value, List<StLoc> prefix, string reason)
    {
        var temp = new ILVariable(VariableKind.StackSlot, value.ResultType!.Value) { SnapshotReason = reason };
        target.Temporaries.Add(temp);
        prefix.Add(new StLoc(temp, value, value.Origin));
        return new LdLoc(temp, value.Origin);
    }

    private static Instruction Operation(BoundOperation op, SourcePosition? origin, params ILInstruction[] arguments)
    {
        // 复合赋值先固定接收者再分别构造读取和写入。偏移仅展开一次，不重复计算指针表达式。
        if (op is BoundRuntimeCall { NativeFieldOffset: int offset } field)
        {
            if (offset != 0)
            {
                // 读取和写入可以共用同一组实参。不能把已加偏移的地址写回调用方。
                arguments = [.. arguments];
                arguments[0] = Operation(new BoundBinary(StackType.NativeInt, IrBinaryOp.Add, false), origin,
                    arguments[0], Constant(offset, StackType.NativeInt, origin));
            }
            op = field with { NativeFieldOffset = null };
        }
        return new(op, op.Representation, arguments, origin);
    }

    private static ILInstruction Constant(object? value, StackType type, SourcePosition? origin) =>
        Operation(new BoundLoadConst(type, value), origin);
}
