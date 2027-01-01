// Copyright (c) 2017 Siegfried Pammer
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the
// Software without restriction, including without limitation the rights to use, copy,
// modify, merge, publish, distribute, sublicense, and/or sell copies of the Software,
// and to permit persons to whom the Software is furnished to do so, subject to the
// following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A
// PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF
// CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE
// OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

// Adapted from ILSpy AssignVariableNames.GenerateNameForVariable,
// GetNameFromInstruction and GetNameByType. PDB names are matched by metadata
// index and the variable's first source offset; split live ranges never share a
// name merely because they reuse one metadata slot.
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在声明位置确定后按 PDB 生存范围、定义和类型依次选择 JS 变量名。</summary>
/// <remarks>推断只提供名称，后续变换不得据此判断变量身份或调用语义。</remarks>
internal static class AssignVariableNames
{
    public static void Run(StructuredMethodIr function)
    {
        const string counters = "ijkmn";
        var nextCounter = 0;
        foreach (var variable in function.Locals)
        {
            var local = function.Method.Locals[variable.Index];
            var sourceName = SourceName(function, variable);
            if (sourceName is not null)
            {
                variable.Name = sourceName;
                continue;
            }
            if (variable.IsCounter)
            {
                variable.Name = nextCounter < counters.Length ? counters[nextCounter++].ToString() : "index";
                continue;
            }
            variable.Name = FromDefinition(variable) ?? local.Type switch
            {
                var type when TypeShapeInfo.HasVectorShape(type) => "array",
                var type when type.DefinitionName == typeof(SharpJs.Web.Map<,>).FullName => "map",
                _ when local.IsByRef => "reference",
                _ when local.IsValueType && local.StructInitTypeKey is not null => TypeName(local.Type.Display),
                _ => local.Marshal.Kind switch
                {
                    ValueKind.Boolean => "flag", ValueKind.String => "text", ValueKind.Char => "ch",
                    _ when variable.StackType is StackType.Int32 or StackType.Int64 or StackType.Float64 &&
                        variable.StoreCount > 1 && variable.LoadCount > 1 => "total",
                    _ when variable.StoreCount > 1 => "result",
                    _ => "value"
                }
            };
        }
        NameMerges(function);
        foreach (var variable in function.Temporaries)
            variable.Name = SourceName(function, variable) ?? variable.Name ??
                (variable.IsIterationVariable ? "item" :
                    FromDefinition(variable) ?? (variable.StackType == StackType.ManagedRef ? "reference" : "value"));
    }

    /// <summary>按实际存活的定义命名合流槽。后置表达式合并可能将多个写点变成唯一初始化器。</summary>
    internal static void NameMerges(StructuredMethodIr function)
    {
        foreach (var variable in function.Merges)
            variable.Name = FromDefinition(variable) ?? (variable.IsSingleDefinition ? "result" : "merged");
    }

    private static string? SourceName(StructuredMethodIr function, ILVariable variable)
    {
        if (variable.Kind != VariableKind.Local || variable.Index < 0 || variable.SourceOffset is not int offset ||
            function.Method.Symbols is not { Locals.Count: > 0 } symbols) return null;
        return NameAt(symbols, variable.Index, offset);
    }

    /// <summary>按槽号和首次使用偏移选择最窄的可见范围，等宽冲突或非法名称返回空值。</summary>
    internal static string? NameAt(SourceSymbols.MethodPoints symbols, int index, int offset)
    {
        (int Length, string Name)? best = null;
        bool ambiguous = false;
        foreach (var local in symbols.Locals)
        {
            if (local.Index != index || offset < local.Start || offset >= local.End) continue;
            var length = local.End - local.Start;
            if (best is null || length < best.Value.Length)
            {
                best = (length, local.Name);
                ambiguous = false;
            }
            else if (length == best.Value.Length && best.Value.Name != local.Name)
                ambiguous = true;
        }
        if (ambiguous) return null;
        var name = best?.Name;
        if (name is null || !JsIdentifier.CanBind(name)) return null;
        return name;
    }

    private static string? FromDefinition(ILVariable variable)
    {
        if (variable.Definitions is { Count: > 1 } inputs && variable.Kind == VariableKind.Merge)
        {
            BoundNewObj? common = null;
            foreach (var input in inputs)
            {
                var value = input.Value;
                if (value is Instruction { Operation: BoundLoadConst { Value: null } }) continue;
                if (value is LdLoc { Variable: { IsSingleDefinition: true, Definitions: [var source] } })
                    value = source.Value;
                if (value is not Instruction { Operation: BoundNewObj obj } || common != null && common.TypeKey != obj.TypeKey)
                    return null;
                common = obj;
            }
            return common?.VariableName;
        }
        if (variable.Definitions is not [var store]) return null;
        return store.Value switch
        {
            Instruction { Operation: BoundCall { Target: IrModuleCallTarget call } } => GetterName(call.JsName),
            Instruction { Operation: BoundCall { Target: IrInstanceCallTarget call } } => GetterName(call.MethodJsName),
            ArrayValues or Instruction { Operation: BoundNewArray } => "array",
            Instruction { Operation: BoundNewObj obj } => obj.VariableName,
            ExpressionFactoryValue { LocalName: { } name } => name,
            DelegateValue or ExpressionFactoryValue { Kind: LambdaKind.Callback } or
                NullCoalescingStore { Children: [_, DelegateValue] } => "callback",
            Instruction { Operation: BoundLoadField field } => JsNaming.ReadableStem(field.FieldJsName),
            Instruction { Operation: BoundLoadStaticField field } => JsNaming.ReadableStem(field.JsName),
            Instruction { Operation: BoundIsInst test } => TypeName(test.TypeTag),
            Instruction { Operation: BoundUnboxAny unbox } => TypeName(unbox.TypeTag),
            Instruction { Operation: BoundCastClass cast } => TypeName(cast.TypeTag),
            Instruction { Operation.RuntimeOperation: { } operation } => operation switch
            {
                RuntimeOp.TaskGetAwaiter => "awaiter",
                RuntimeOp.TaskFromResult or RuntimeOp.TaskDelay or RuntimeOp.TaskWhenAll => "task",
                RuntimeOp.NullableHasValue => "hasValue",
                RuntimeOp.NullableDefault or RuntimeOp.NullableValue => "value",
                RuntimeOp.ExceptionMessage => "message",
                RuntimeOp.CheckArrayIndex => "index",
                RuntimeOp.CopyValue => "copy",
                _ => null
            },
            Instruction { Operation: BoundArrayLength } => "length",
            CopyValue { Children: [LdLoc { Variable.Kind: VariableKind.StackSlot }] } => "copy",
            _ => null
        };
    }

    private static string? GetterName(string method)
    {
        if (method.StartsWith("get_", StringComparison.Ordinal)) return JsNaming.ReadableStem(method[4..]);
        return method.Length > 3 && method.StartsWith("Get", StringComparison.Ordinal) && char.IsUpper(method[3])
            ? JsNaming.ReadableStem(method[3..]) : null;
    }

    private static string TypeName(string display)
    {
        var type = display.Split('<', 2)[0];
        return JsNaming.ReadableStem(type[(type.LastIndexOfAny(['.', '/', '+']) + 1)..]) ?? "value";
    }
}
