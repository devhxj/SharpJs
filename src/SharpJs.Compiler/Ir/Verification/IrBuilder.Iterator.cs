using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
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
            if (variable.Kind != IL.VariableKind.Parameter || variable.Index is not int index ||
                (uint)index >= entry.Parameters.Length) continue;
            var slot = entry.Parameters[index];
            result.BindStorage(variable,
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
