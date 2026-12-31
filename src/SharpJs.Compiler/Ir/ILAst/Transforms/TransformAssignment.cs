// Copyright (c) 2011-2016 Siegfried Pammer
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.


// Adapted from ILSpy CachedDelegateInitialization and TransformAssignment.
// Keep the cache itself: reference equality and delegate removal can observe it.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal static partial class NullExpressionTransform
{
    private static Flow? TryCoalescingAssignment(StructuredMethodIr function, ILBlock head, Flow next)
    {
        if (TryNullableAssignment(function, head, next) is { } local) return local;
        if (TryInstanceCache(function, head, next) is { } cache) return cache;
        var stores = head.Statements;
        // ILSpy joins the two definitions of dup into a single variable.
        // The second store must publish exactly the new value to the same
        // static cell. Later calls may reassign that cell, so retain the local.
        if (next is Choice { Test.End: Predicate { ConditionType: StackType.Object, BranchWhenTrue: false } check,
                Yes: Operations { Block: { Exit.End: FallThrough, Statements: [
                    { Variable: { Kind: VariableKind.Merge, StoreCount: 2, AddressCount: 0 } joined } make,
                    { Variable: null, Value: Instruction { Operation: BoundStoreStaticField { NeedsClone: false,
                        FromModulePath: null, IsCrossModule: false } put, Children: [LdLoc copy] } }] } }, No: null } &&
            ReferenceEquals(head.Exit.End, check) && head.Exit.Children is [LdLoc condition] &&
            stores.LastOrDefault() is { Value: Instruction { Operation: BoundLoadStaticField
                { Type: StackType.Object, NeedsClone: false, FromModulePath: null, IsCrossModule: false } get } cell } readCell &&
            readCell.Variable == joined && condition.Variable == joined && copy.Variable == joined &&
            SameCell(get, put) && !make.Reads(joined))
        {
            stores.RemoveAt(stores.Count - 1);
            joined.StoreCount--;
            joined.LoadCount -= 2;
            return new AssignValue(new StLoc(joined, new NullCoalescingStore(cell, make.Value, cell.Origin), make.Origin));
        }
        if (next is not Choice { Test.End: Predicate { ConditionType: StackType.Object } test } choice ||
            !ReferenceEquals(head.Exit.End, test) ||
            head.Exit.Children is not [var source] ||
            (test.BranchWhenTrue ? choice.Yes : choice.No) != null ||
            (test.BranchWhenTrue ? choice.No : choice.Yes) is not Operations { Block: { Exit.End: FallThrough, Statements: var arm } })
            return null;

        // 单次判空可以内联字段读取。保留结果的形式还会把原值送入合流点，
        // 必须证明 dup 的所有使用都属于这一次写回。
        var tested = (source as LdLoc)?.Variable;
        if (tested != null && tested is not { Kind: VariableKind.StackSlot, IsSingleDefinition: true }) return null;
        StLoc? seed = null;
        ILVariable? duplicate = null;
        Instruction write;
        ILInstruction value;
        if (arm is [{ Variable: null, Value: Instruction { Children: [var rhs] } effect }] &&
            tested is null or { LoadCount: 1 })
        {
            write = effect;
            value = rhs;
        }
        else if (arm is [
            { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true, LoadCount: 2 } created } factory,
            { Variable: null, Value: Instruction { Children: [LdLoc stored] } assignment },
            { Variable: { Kind: VariableKind.Merge, StoreCount: 2, StackType: StackType.Object } result, Value: LdLoc returned }] &&
            stored.Variable == created && returned.Variable == created && tested is { LoadCount: 2 } &&
            stores.LastOrDefault() is { Value: LdLoc read } initial && initial.Variable == result && read.Variable == tested &&
            !factory.Value.Reads(result))
        {
            write = assignment;
            value = factory.Value;
            duplicate = created;
            seed = initial;
        }
        else return null;

        var index = stores.Count;
        if (tested != null)
        {
            index -= seed == null ? 1 : 2;
            if (index < 0 || stores[index].Variable != tested) return null;
            source = stores[index].Value;
        }
        if (source is not Instruction { Operation: BoundLoadStaticField { Type: StackType.Object,
                NeedsClone: false, FromModulePath: null, IsCrossModule: false } field } target ||
            write.Operation is not BoundStoreStaticField { Type: StackType.Object, NeedsClone: false,
                FromModulePath: null, IsCrossModule: false } store ||
            !SameCell(field, store) || value.ResultType != StackType.Object) return null;

        if (tested != null)
        {
            stores.RemoveRange(index, stores.Count - index);
            function.Temporaries.Remove(tested);
            tested.LoadCount = tested.StoreCount = 0;
        }
        if (duplicate != null)
        {
            duplicate.LoadCount = duplicate.StoreCount = 0;
            function.Temporaries.Remove(duplicate);
        }
        if (seed?.Variable is { } merge) merge.StoreCount--;
        var replacement = new NullCoalescingStore(target, value, head.Exit.Origin ?? target.Origin);
        return new AssignValue(new StLoc(seed?.Variable, replacement, write.Origin));
    }

    /// <summary>闭包帧上的缓存可带一个独立的 dup 快照。先恢复同一位置的 ??=，
    /// 是否可以忽略委托身份交给后续使用点判断。</summary>
    private static Flow? TryInstanceCache(StructuredMethodIr function, ILBlock head, Flow next)
    {
        if (next is not Choice { Test: { End: Predicate(false, StackType.Object), Children: [LdLoc test] } check,
            Yes: Operations { Block: { Exit.End: FallThrough, Statements: [
                { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true, LoadCount: 2 } snapshot,
                    Value: DelegateValue create },
                ..,
                { Variable: null, Value: Instruction { Operation: BoundStoreField { NeedsClone: false, ReceiverIsByRef: false,
                    FieldMarshal.ProjectsValue: false } write, Children: [LdLoc target, LdLoc { IsAddress: false } stored] } },
                { Variable: { Kind: VariableKind.Merge, StoreCount: 2, AddressCount: 0 } result, Value: LdLoc { IsAddress: false } copy }
            ] writes } }, No: null } || check != head.Exit || test.Variable != result ||
            stored.Variable != snapshot || !ReturnsSnapshot(writes, snapshot, copy.Variable) ||
            head.Statements.LastOrDefault() is not { Variable: var initial, Value: Instruction
                { Operation: BoundLoadField { Type: StackType.Object, NeedsClone: false, ReceiverIsByRef: false } read,
                    Children: [LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Local or VariableKind.StackSlot,
                        IsSingleDefinition: true, Definitions: [{ Value: Instruction { Operation: BoundNewObj { IsValueType: false } } }]
                    } frame }] } field } ||
            initial != result || read.FieldJsName != write.FieldJsName || frame != target.Variable || target.IsAddress ||
            create.Reads(result) || create.Reads(snapshot)) return null;

        head.Statements.RemoveAt(head.Statements.Count - 1);
        function.Temporaries.Remove(snapshot);
        frame.LoadCount--;
        result.StoreCount--;
        result.LoadCount--;
        return new AssignValue(new StLoc(result, new NullCoalescingStore(field, create, field.Origin), create.Origin));

        static bool ReturnsSnapshot(List<StLoc> stores, ILVariable value, ILVariable returned) => stores switch
        {
            [_, _, _] => returned == value,
            [_, { Variable: { Kind: VariableKind.Local or VariableKind.StackSlot, IsSingleDefinition: true, LoadCount: 1 } local,
                Value: LdLoc { IsAddress: false } alias }, _, _] => local == returned && alias.Variable == value,
            _ => false
        };
    }

    /// <summary>恢复按值存储的局部可空基元。只在缺值分支求右值，且不把原来两次独立的读取合并。</summary>
    private static Flow? TryNullableAssignment(StructuredMethodIr function, ILBlock head, Flow next)
    {
        if (next is not Choice { Test: { End: Predicate branch, Children: [var condition] } test } choice ||
            test != head.Exit || NullableFacts.Tested(condition) is not { Variable.AddressCount: 0 } read ||
            (branch.BranchWhenTrue ? choice.No : choice.Yes) is not Operations
                { Block: { Exit.End: FallThrough, Statements: var stores } }) return null;
        var present = branch.BranchWhenTrue ? choice.Yes : choice.No;
        var target = read.Variable;
        ILVariable? merge = null;
        ILInstruction fallback;
        if (present is null && stores is [.., { Variable: { } destination } assignment] && target == destination)
        {
            fallback = assignment.Value;
            if (stores.Count == 2 && stores[0] is { Variable: { Kind: VariableKind.Parameter, AddressCount: 0 } argument } update &&
                fallback is LdLoc copy && copy.Variable == argument &&
                function.Method.Parameters[argument.Index] is { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 })
                fallback = new AssignmentResult(update);
            else if (stores.Count != 1) return null;
        }
        else if (present is Operations { Block: { Exit.End: FallThrough, Statements:
                    [{ Variable: { Kind: VariableKind.Merge, AddressCount: 0, StoreCount: 2 } joined, Value: LdLoc existing }] } } &&
            existing.Variable == target && target is { IsSingleDefinition: true, LoadCount: 2 } &&
            head.Statements.LastOrDefault() is { Variable: var saved, Value: LdLoc { IsAddress: false } source } &&
            saved == target && stores is [{ Variable: var result, Value: var value }, { Variable: var local, Value: LdLoc assigned }] &&
            result == joined && assigned.Variable == joined && source.Variable == local && !value.Reads(joined))
        {
            target = source.Variable;
            merge = joined;
            fallback = value;
        }
        else return null;

        if (target is not { Kind: VariableKind.Local, AddressCount: 0, StackType: StackType.Object } ||
            target.Index == function.CapturedLocal || !Metadata.NullableTypeInfo.TryGetUnderlying(
                function.Method.Locals[target.Index].Type, out var item) || !PrimitiveStorage.FromType(item).IsPrimitive) return null;
        if (merge != null) head.Statements.RemoveAt(head.Statements.Count - 1);
        var store = new StLoc(target, new NullCoalescingValue(new LdLoc(target, read.Origin), fallback, test.Origin), test.Origin);
        function.Rewrites++;
        return new AssignValue(merge == null ? store : new StLoc(merge, new AssignmentResult(store), test.Origin));
    }

    // 所有缓存模式都已排除跨模块访问。内部类型不同，即使字段同名也不能合并读写。
    private static bool SameCell(BoundLoadStaticField read, BoundStoreStaticField write) =>
        read.Projection == null && read.JsName == write.JsName && read.InternalTypeKey == write.InternalTypeKey &&
        read.IsInternalTypeField == write.IsInternalTypeField;
}
