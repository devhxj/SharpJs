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
            variable.Name = FromDefinition(variable) ?? local.Type.Display switch
            {
                var name when name.EndsWith("[]", StringComparison.Ordinal) => "array",
                var name when name.Contains(".Map<", StringComparison.Ordinal) => "map",
                _ when local.IsByRef => "reference",
                _ when local.IsValueType && local.StructInitJsType is not null => TypeName(local.Type.Display),
                _ => local.Marshal.Kind switch
                {
                    ValueKind.Boolean => "flag", ValueKind.String => "text", ValueKind.Char => "ch",
                    _ when variable.StoreCount > 1 && variable.LoadCount > 1 => "total",
                    _ when variable.StoreCount > 1 => "result",
                    _ => "value"
                }
            };
        }
        foreach (var variable in function.Merges)
            variable.Name = SourceName(function, variable) ?? FromDefinition(variable) ??
                (variable.IsSingleDefinition ? "result" : "merged");
        foreach (var variable in function.Temporaries)
            variable.Name = SourceName(function, variable) ??
                (variable.IsIterationVariable ? "item" :
                    FromDefinition(variable) ?? (variable.StackType == StackType.ManagedRef ? "reference" : "value"));
    }

    // A PDB local scope is the authority only when the slot and source offset
    // identify one visible name. Overlapping ranges choose the narrowest scope;
    // equal-width conflicts and missing/illegal names fall back to inference.
    // Source map position capture is deliberately independent of this match.
    private static string? SourceName(StructuredMethodIr function, ILVariable variable)
    {
        if (variable.Kind != VariableKind.Local || variable.Index < 0 || variable.SourceOffset is not int offset ||
            function.Method.Symbols is not { Locals.Count: > 0 } symbols) return null;
        return NameAt(symbols, variable.Index, offset);
    }

    internal static string? NameAt(SourceSymbols.MethodPoints symbols, int index, int offset)
    {
        // Split live ranges of one metadata slot must not inherit each other's
        // names. Require the first use to fall inside the PDB scope, and when
        // several scopes contain it select the narrowest; equal-width names
        // conflict rather than silently picking one.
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
        if (name is null || !JsIdentifier.CanBindImport(name) || JsIdentifier.IsEmitterName(name)) return null;
        return name;
    }

    private static string? FromDefinition(ILVariable variable)
    {
        if (variable.Definitions is { Count: > 1 } inputs && variable.Kind == VariableKind.Merge)
        {
            string? common = null;
            foreach (var input in inputs)
            {
                var value = input.Value;
                if (value is Instruction { Operation: BoundLoadConst { Value: null } }) continue;
                if (value is LdLoc { Variable: { IsSingleDefinition: true, Definitions: [var source] } })
                    value = source.Value;
                if (value is not Instruction { Operation: BoundNewObj obj } || common != null && common != obj.TypeJsName)
                    return null;
                common = obj.TypeJsName;
            }
            return common == null ? null : Clean(common.Split('_')[^1]);
        }
        if (variable.Definitions is not [var store]) return null;
        return store.Value switch
        {
            Instruction { Operation: BoundCall { Target: IrModuleCallTarget call } } => GetterName(call.JsName),
            Instruction { Operation: BoundCall { Target: IrInstanceCallTarget call } } => GetterName(call.MethodJsName),
            Instruction { Operation: BoundNewArray } => "array",
            Instruction { Operation: BoundNewObj obj } => Clean(obj.TypeJsName.Split('_')[^1]),
            DelegateValue or NullCoalescingStore { Children: [_, DelegateValue] } => "callback",
            Instruction { Operation: BoundLoadField field } => Clean(field.FieldJsName),
            Instruction { Operation: BoundLoadStaticField field } => Clean(field.JsName),
            Instruction { Operation: BoundIsInst test } => TypeName(test.TypeTag),
            Instruction { Operation: BoundUnboxAny unbox } => TypeName(unbox.TypeTag),
            Instruction { Operation: BoundCastClass cast } => TypeName(cast.TypeTag),
            Instruction { Operation: BoundRuntimeCall call } => call.Operation switch
            {
                RuntimeOp.TaskGetAwaiter => "awaiter",
                RuntimeOp.TaskFromResult or RuntimeOp.TaskDelay or RuntimeOp.TaskWhenAll => "task",
                RuntimeOp.NullableHasValue => "hasValue",
                RuntimeOp.NullableDefault or RuntimeOp.NullableValue => "value",
                RuntimeOp.ExceptionMessage => "message",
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
        if (method.StartsWith("get_", StringComparison.Ordinal)) return Clean(method[4..]);
        return method.Length > 3 && method.StartsWith("Get", StringComparison.Ordinal) && char.IsUpper(method[3])
            ? Clean(method[3..]) : null;
    }

    private static string TypeName(string display)
    {
        var type = display.Split('<', 2)[0];
        return Clean(type[(type.LastIndexOfAny(['.', '/', '+']) + 1)..]) ?? "value";
    }

    private static string? Clean(string text)
    {
        if (text.StartsWith("$backing$", StringComparison.Ordinal)) text = text[9..];
        if (text.StartsWith("$local$", StringComparison.Ordinal) && text.LastIndexOf('$') is > 7 and var end)
            text = text[7..end];
        var name = text.Split("__", 2, StringSplitOptions.None)[0].TrimStart('_');
        if (name.Length == 0 || !char.IsAsciiLetter(name[0]) || !name.All(char.IsAsciiLetterOrDigit)) return null;
        return char.ToLowerInvariant(name[0]) + name[1..];
    }
}
