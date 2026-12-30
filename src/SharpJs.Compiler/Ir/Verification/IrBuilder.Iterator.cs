using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

/// <summary>同步游标的托管可观察信息。类型测试取自实际状态机，非泛型 Current 按闭合元素装箱。</summary>
internal sealed record IteratorLayout(string? Interfaces, TypeInfo? Element, object? ElementBox);

public static partial class IrBuilder
{
    private static IteratorLayout? IteratorResult(AssemblySet set, LoadedAssembly assembly, TypeNameFormatter formatter,
        LoweringScope scope, StateMachineDeclaration? declaration, TypeInfo result)
    {
        if (declaration is not { Kind: StateMachineKind.Iterator, Instance: { } state } machine) return null;
        string? interfaces = null;
        if (scope.TypeTests is { Count: > 0 })
        {
            var types = TypeFacts.AssignableTypes(set, assembly, machine.Type, formatter, state.TypeArgs);
            var tags = TypeFacts.ProjectTypeTags(set, formatter, types, scope.TypeTests, includeDeclarations: false, out _);
            // 首项是编译器生成的私有实现类。原生游标只公开实际可观察的接口。
            if (tags.Count > 1) interfaces = string.Join("|", tags.Skip(1));
        }
        var element = result.Args is [var item] ? item : null;
        return new(interfaces, element, element == null ? null : ElementBox(set, formatter, scope, element));
    }

    /// <summary>核对恢复正文的局部存储和合成调用，统一使用普通方法的绑定规则。</summary>
    /// <remarks>跨挂起点的变量可能只有状态机字段，没有局部索引。其余索引只在来源方法内有效，
    /// 特别是被移入 finally 的局部不能借用 MoveNext 的同号槽。求值栈临时量由表达式翻译管理。</remarks>
    internal static StateMachineBindings? BindStateMachineBody(AssemblySet set, LoadedAssembly assembly,
        TypeNameFormatter formatter, Instantiation inst, LoweringScope scope, StructuredMethodPipeline frontend,
        IrMethod entry, StateMachineDeclaration machine, RecoveredStateMachine iterator)
    {
        var function = iterator.Body.Function!;
        var variables = function.Variables.Where(v => v.Kind is IL.VariableKind.Local or IL.VariableKind.UsingLocal
            or IL.VariableKind.PatternLocal or IL.VariableKind.DisplayClassLocal).ToArray();
        var signatures = new Dictionary<MethodDefinitionHandle, ImmutableArray<TypeInfo>>();
        var types = ImmutableArray.CreateBuilder<TypeInfo>(variables.Length);
        foreach (var variable in variables)
        {
            // 只有可追溯到来源签名的槽才能参加原生恢复。Task 仍可编译完整的 MoveNext。
            if (LocalType(variable) is not { } type)
            {
                if (machine.Kind == StateMachineKind.Async) return null;
                throw new StructuredMethodPipeline.TranslationFailure(
                    $"{entry.DisplayName} — 迭代器局部缺少可核对的原始存储签名。");
            }
            types.Add(type);
        }
        var locals = ReadLocals(set, assembly, types.MoveToImmutable(), formatter, scope);
        // ILSpy 已把状态机类型参数替换回入口方法的类型参数。合成调用必须在这一份
        // 恢复树上按入口签名绑定，不能把 MoveNext 另一棵树的节点序号拿来索引。
        var members = frontend.Session.Members(assembly, assembly.Metadata.GetMethodDefinition(entry.MethodHandle)
            .GetDeclaringType(), entry.Instantiation, formatter);
        var points = frontend.Symbols?.Read(assembly, iterator.MoveNext);
        var tree = BindTreeSites(iterator.Body.Dependencies, set, entry.OwnerModule, members, scope, frontend.Session,
            entry.DisplayName, points);
        if (tree == null) return null;
        var result = new StateMachineBindings(iterator, frontend.Symbols, assembly, variables, locals, entry, points, tree);
        foreach (var slot in locals)
            result.BindStorage(variables[slot.Index],
                new BoundLoadLocal(slot.StackType, slot.Index, slot.IsValueType),
                new BoundStoreLocal(slot.Index, slot.StackType, slot.IsValueType),
                new BoundMakeRef(new IrLocalReferenceTarget(slot.Index), slot.Marshal, null, slot.IsValueType)
                { ValueStorage = ValueStorage(set, formatter, slot.Type, slot.IsValueType) });
        foreach (var variable in function.Variables)
        {
            if (variable.Kind != IL.VariableKind.Parameter || variable.Index is not int position) continue;
            // ILSpy 保留入口 this 和原 MoveNext 的 this。只有前者来自状态机捕获字段。
            var index = position + (entry.IsInstance ? 1 : 0);
            if ((uint)index >= entry.Parameters.Length || position == -1 && variable.StateMachineField == null) continue;
            var slot = entry.Parameters[index];
            result.BindStorage(variable,
                position == -1 && slot.IsValueType ? new BoundMakeRef(new IrThisReferenceTarget(), slot.Marshal, null, true) :
                    new BoundLoadArg(slot.StackType, index, slot.Name, slot.IsValueType),
                new BoundStoreArg(index, slot.Name, slot.StackType, slot.IsValueType),
                new BoundMakeRef(new IrParameterReferenceTarget(index), slot.Marshal, null, slot.IsValueType)
                { ValueStorage = ValueStorage(set, formatter, slot.Type, slot.IsValueType) });
        }
        return result;

        TypeInfo? LocalType(IL.ILVariable variable)
        {
            if (variable.StateMachineField is { MetadataToken: { Kind: HandleKind.FieldDefinition } token } field &&
                ILSpyImageResolver.Matches(field.ParentModule?.MetadataFile, assembly))
            {
                var definition = assembly.Metadata.GetFieldDefinition((FieldDefinitionHandle)token);
                if (definition.GetDeclaringType() == machine.Type)
                    return definition.DecodeSignature(formatter, inst);
            }
            else if (variable.StateMachineField == null && variable.Index is int index)
            {
                var use = variable.LoadInstructions.FirstOrDefault() as IL.ILInstruction ??
                    variable.StoreInstructions.OfType<IL.ILInstruction>().FirstOrDefault() ??
                    variable.AddressInstructions.FirstOrDefault();
                var source = use != null && RecoveredStateMachine.CleanupOf(use) is { } cleanup
                    ? iterator.Regions.FirstOrDefault(r => r.Cleanup == cleanup)?.Method ?? default : iterator.MoveNext;
                if (!source.IsNil && !signatures.TryGetValue(source, out _))
                {
                    var signature = frontend.Session.BorrowInput(assembly, source).Body.LocalSignature;
                    signatures.Add(source, frontend.Session.Members(assembly, machine.Type, inst, formatter).Locals(signature));
                }
                if (signatures.TryGetValue(source, out var types) && (uint)index < types.Length) return types[index];
            }
            return null;
        }
    }
}
