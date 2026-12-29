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

    /// <summary>将恢复后的同步迭代器局部与其原方法的签名关联，使用普通方法的存储布局。</summary>
    /// <remarks>跨挂起点的变量可能只有状态机字段，没有局部索引。其余索引只在来源方法内有效，
    /// 特别是被移入 finally 的局部不能借用 MoveNext 的同号槽。求值栈临时量由表达式翻译管理。</remarks>
    private static IteratorBindings BindIteratorStorage(AssemblySet set, LoadedAssembly assembly,
        TypeNameFormatter formatter, Instantiation inst, LoweringScope scope, StructuredMethodPipeline frontend,
        IrMethod entry, StateMachineDeclaration machine, RecoveredIterator iterator)
    {
        var function = iterator.Body.Function!;
        var variables = function.Variables.Where(v => v.Kind is IL.VariableKind.Local or IL.VariableKind.UsingLocal
            or IL.VariableKind.PatternLocal).ToArray();
        var signatures = new Dictionary<MethodDefinitionHandle, ImmutableArray<TypeInfo>>();
        var locals = ReadLocals(set, assembly, [.. variables.Select(LocalType)], formatter, scope);
        var result = new IteratorBindings(iterator, frontend.Symbols, assembly, variables, locals);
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

        TypeInfo LocalType(IL.ILVariable variable)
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
                var source = use != null && RecoveredIterator.CleanupOf(use) is { } cleanup
                    ? iterator.Regions.FirstOrDefault(r => r.Cleanup == cleanup)?.Method ?? default : iterator.MoveNext;
                if (!source.IsNil && !signatures.TryGetValue(source, out _))
                {
                    var signature = frontend.Session.BorrowInput(assembly, source).Body.LocalSignature;
                    signatures.Add(source, frontend.Session.Members(assembly, machine.Type, inst, formatter).Locals(signature));
                }
                if (signatures.TryGetValue(source, out var types) && (uint)index < types.Length) return types[index];
            }
            throw new StructuredMethodPipeline.TranslationFailure(
                $"{entry.DisplayName} — 迭代器局部 {variable.Name} 缺少可核对的原始存储签名。");
        }
    }
}
