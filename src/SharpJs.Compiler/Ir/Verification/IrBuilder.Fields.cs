using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using FieldAttributes = System.Reflection.FieldAttributes;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static bool LowerFieldAccess(ref LowerContext ctx, IlInstruction insn)
    {
        var op = insn.OpCode;
        var site = ctx.Members.Field(insn.Entity);
        var fieldType = site.Type;
        if (ctx.Bindings.TryResolve(ctx.Set, site, op, out var binding, out var access))
        {
            var result = access.Write ? TypeInfo.Void : access.Address ? ctx.Formatter.GetByReferenceType(fieldType) : fieldType;
            return LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, access.Write ? [fieldType] : [], result,
                hasReceiver: !access.IsStatic);
        }
        if (site.Definition.IsNil && LanguageFieldAccess(ref ctx, insn, site) is bool languageField) return languageField;
        var fieldName = site.Name;
        var declaringTypeArgs = site.Parent.Args;
        if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, site.Parent, out var fieldAsm, out var declaringType))
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 引用了未解析字段 {site.Parent.Display}::{fieldName}。");
        if (site.Resolve(fieldAsm, declaringType, ctx.Formatter) is not { } fieldHandle)
            return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{insn.Offset:X4} 未找到字段 {site.Parent.Display}::{fieldName} : {fieldType.Display}。");

        if (op == ILOpCode.Ldsflda && fieldAsm.Metadata.GetFieldDefinition(fieldHandle).GetRelativeVirtualAddress() is > 0 and var rva)
        {
            if (!ReadRva(ref ctx, fieldAsm, rva, fieldType, out var bytes)) return false;
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.NativeInt), StackType.NativeInt, RuntimeOp.MemoryRvaPointer, [])
                { ElementTag = bytes });
            return true;
        }
        if (FrameworkAssembly.IsFramework(fieldAsm) &&
            (ctx.Scope.FrameworkBodies?.HasField(fieldAsm, fieldHandle, site.Context.Key) != true ||
             op is ILOpCode.Ldfld or ILOpCode.Stfld or ILOpCode.Ldflda && VectorStorage.IsWordPair(fieldAsm, declaringType, fieldType)))
            return ctx.Error(DiagnosticIds.UnmappedApi,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 访问 {fieldAsm.TypeName(declaringType)}::{fieldName} 时缺少兼容的字段布局或存储适配。");
        if (op is ILOpCode.Ldfld or ILOpCode.Stfld or ILOpCode.Ldflda)
        {
            // 原生指针不携带 JS 实例。用字段定义句柄选择闭合布局中的字节位置，
            // 包括显式 Pack、重叠字段和位于非零偏移的嵌套结构体。
            if (ctx.Stack[^(op == ILOpCode.Stfld ? 2 : 1)].Type == StackType.NativeInt)
            {
                int? offset = null;
                if (MemoryLayout.Resolve(ctx.Set, ctx.OwnerAssembly, site.Parent, ctx.Formatter,
                        fieldAt: (image, handle, _, start) =>
                        {
                            if (image == fieldAsm && handle == fieldHandle) offset = start;
                        }) == null || offset == null)
                    return ctx.Error(DiagnosticIds.UnsupportedIL, $"无法确定字段 {site.Parent.Display}::{fieldName} 的原生偏移。");
                return NativeFieldAccess(ref ctx, op, fieldType, offset.Value);
            }
            return LowerInstanceField(ref ctx, insn,
                ctx.Session.MemberNames.Field(fieldAsm, fieldHandle, declaringTypeArgs), fieldType);
        }
        if (op == ILOpCode.Ldsflda)
            return LowerStaticFieldAddress(ref ctx, fieldAsm, fieldHandle, fieldType, declaringType, declaringTypeArgs);

        int src = default;
        SlotState srcState = default;
        if (op == ILOpCode.Stsfld) src = ctx.Pop(out srcState);
        var isStruct = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        var moduleField = ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var module);
        var cross = moduleField && !module!.SameFile(ctx.OwnerModule);
        var path = cross ? module!.OutputPath : null;
        var typeKey = moduleField ? null : TypePlan.InternalTypeKey(fieldAsm, declaringType, declaringTypeArgs);
        var name = moduleField ? module!.Symbols.Local(fieldHandle) : ctx.Session.MemberNames.Field(fieldAsm, fieldHandle, declaringTypeArgs);
        var marshal = MarshallingTable.Field(fieldType, ctx.Formatter, moduleField && !ctx.Bindings.IsProducer(fieldAsm) &&
            (fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes & FieldAttributes.FieldAccessMask) == FieldAttributes.Public);
        if (op == ILOpCode.Stsfld)
        {
            var setter = cross ? module!.Symbols.Setter(fieldHandle) : null;
            if (cross && setter == null)
                return ctx.Error(DiagnosticIds.InvalidIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 跨模块写入只读字段 {fieldName}。");
            ctx.Ops.Add(new IrStoreStaticField(name, setter, path, cross, !moduleField, typeKey, src,
                srcState.Type, marshal, isStruct));
        }
        else
        {
            var st = StorageStack(ctx.Formatter, fieldType, isStruct);
            var slot = ctx.Push(st, isStruct: isStruct, exactType: fieldType);
            ctx.Ops.Add(new IrLoadStaticField(slot, st, name, path, cross, !moduleField, typeKey, isStruct,
                marshal.StoresBoundaryValue ? marshal : null));
        }
        return true;
    }

    /// <summary>字段地址和令牌使用相同的字节范围。Roslyn 也会用原语字段存放短的常量数据。</summary>
    private static bool ReadRva(ref LowerContext ctx, LoadedAssembly assembly, int rva, TypeInfo type, out string bytes)
    {
        bytes = "";
        if (MemoryLayout.Resolve(ctx.Set, assembly, type, ctx.Formatter) is not { Size: var size })
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"无法确定 RVA 字段类型 {type.Display} 的布局。");
        var data = assembly.PE.GetSectionData(rva);
        if (size > data.Length) return ctx.Error(DiagnosticIds.UnsupportedIL, "Invalid RVA field extent.");
        bytes = System.Text.Encoding.Latin1.GetString(data.GetContent(0, size).AsSpan());
        return true;
    }

    private static bool LowerStaticFieldAddress(ref LowerContext ctx, LoadedAssembly fieldAsm, FieldDefinitionHandle fieldHandle,
        TypeInfo fieldType, TypeDefinitionHandle declaringType, ImmutableArray<TypeInfo> declaringTypeArgs)
    {
        var isStruct = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        var fieldMarshal = MarshallingTable.For(fieldType);
        var slot = ctx.Push(StackType.ManagedRef, exactType: fieldType);
        var storage = ValueStorage(ref ctx, fieldType, isStruct);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            var jsField = targetModule.Symbols.Local(fieldHandle);
            var attrs = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes;
            fieldMarshal = MarshallingTable.Field(fieldType, ctx.Formatter, !ctx.Bindings.IsProducer(fieldAsm) &&
                (attrs & FieldAttributes.FieldAccessMask) == FieldAttributes.Public);
            if (!targetModule.SameFile(ctx.OwnerModule))
            {
                ctx.Ops.Add(new IrMakeModuleFieldRef(slot, targetModule.OutputPath, jsField, targetModule.Symbols.Setter(fieldHandle),
                    fieldMarshal.StoresBoundaryValue ? fieldMarshal : null) { ValueStorage = storage });
                return true;
            }
            ctx.Ops.Add(new IrMakeRef(slot, new IrNamedReferenceTarget(jsField), fieldMarshal)
                { NeedsClone = isStruct, ValueStorage = storage });
            return true;
        }
        var typeKey = TypePlan.InternalTypeKey(fieldAsm, declaringType, declaringTypeArgs);
        var sf = ctx.Session.MemberNames.Field(fieldAsm, fieldHandle, declaringTypeArgs);
        ctx.Ops.Add(new IrMakeRef(slot,
            new IrMemberReferenceTarget(typeKey, sf)
            {
                InitializeOnAddress = TypeFacts.HasStaticInitializer(fieldAsm.Metadata, fieldAsm.Metadata.GetTypeDefinition(declaringType))
            },
            fieldMarshal, TypeKey: typeKey) { NeedsClone = isStruct, ValueStorage = storage });
        return true;
    }

    private static bool LowerInstanceField(ref LowerContext ctx, IlInstruction insn, string name, TypeInfo fieldType)
    {
        var op = insn.OpCode;
        int value = default;
        if (op == ILOpCode.Stfld) value = ctx.Pop();
        var receiver = ctx.Pop(out var state);

        // 保留托管地址。是否能直接访问存储，要在 ILAst 上看到实际使用点才能决定。
        var byRefCell = state.Type == StackType.ManagedRef;
        var valueReceiver = state.IsStruct;
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        if (op == ILOpCode.Stfld)
            ctx.Ops.Add(new IrStoreField(receiver, name, value, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else if (op == ILOpCode.Ldflda)
            ctx.Ops.Add(new IrMakeFieldRef(ctx.Push(StackType.ManagedRef, exactType: fieldType),
                receiver, name, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType))
                { ValueStorage = ValueStorage(ref ctx, fieldType, clone) });
        else
        {
            var stack = StorageStack(ctx.Formatter, fieldType, clone);
            var slot = ctx.Push(stack, isStruct: clone, exactType: fieldType);
            ctx.Ops.Add(new IrLoadField(slot, stack, receiver, name, byRefCell, valueReceiver, clone));
        }
        return true;
    }
}
