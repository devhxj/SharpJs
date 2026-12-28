using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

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
            ctx.Scope.FrameworkBodies?.HasField(fieldAsm, fieldHandle, site.Context.Key) != true)
            return ctx.Error(DiagnosticIds.UnmappedApi,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 访问 {fieldAsm.TypeName(declaringType)}::{fieldName} 时缺少兼容的字段布局或存储适配。");
        if (op is ILOpCode.Ldfld or ILOpCode.Stfld or ILOpCode.Ldflda)
            return LowerInstanceField(ref ctx, insn, fieldName, fieldType);
        if (op == ILOpCode.Ldsflda)
            return LowerStaticFieldAddress(ref ctx, fieldAsm, fieldHandle, fieldName, fieldType, declaringType, declaringTypeArgs);

        int src = default;
        SlotState srcState = default;
        if (op == ILOpCode.Stsfld && !ctx.TryPop(insn, out src, out srcState)) return false;
        var isStruct = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        var moduleField = ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var module);
        var cross = moduleField && (ctx.OwnerModule is null || module != ctx.OwnerModule);
        var path = cross ? module!.OutputPath : null;
        var typeJs = moduleField ? null : TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        if (moduleField) fieldName = module!.NameOf(fieldHandle, fieldName);
        var name = moduleField ? JsNaming.EscapeModuleMember(fieldName) : TypePlan.MangledStaticFieldName(fieldName);
        var marshal = MarshallingTable.Field(fieldType, ctx.Formatter, moduleField &&
            fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes.HasFlag(System.Reflection.FieldAttributes.Public));
        if (op == ILOpCode.Stsfld)
            ctx.Ops.Add(new IrStoreStaticField(name, fieldName, path, cross, !moduleField, typeJs, src,
                srcState.Type, marshal, isStruct));
        else
        {
            var st = isStruct ? StackType.ValueType : StorageStack(ctx.Formatter, fieldType);
            var slot = ctx.Push(st, fieldType.Display == "float32", isStruct, exactType: fieldType);
            ctx.Ops.Add(new IrLoadStaticField(slot, st, name, path, cross, !moduleField, typeJs, isStruct,
                marshal.TextEnum == null ? null : marshal));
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
        string fieldName, TypeInfo fieldType, TypeDefinitionHandle declaringType, ImmutableArray<TypeInfo> declaringTypeArgs)
    {
        var isStruct = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        var fieldMarshal = MarshallingTable.For(fieldType);
        var slot = ctx.Push(StackType.ManagedRef, exactType: fieldType);
        var storage = ValueStorage(ref ctx, fieldType, isStruct);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            fieldName = targetModule.NameOf(fieldHandle, fieldName);
            var jsField = JsNaming.EscapeModuleMember(fieldName);
            var attrs = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes;
            fieldMarshal = MarshallingTable.Field(fieldType, ctx.Formatter, attrs.HasFlag(System.Reflection.FieldAttributes.Public));
            if (targetModule != ctx.OwnerModule)
            {
                var readOnly = (attrs & (System.Reflection.FieldAttributes.InitOnly | System.Reflection.FieldAttributes.Literal)) != 0;
                ctx.Ops.Add(new IrMakeModuleFieldRef(slot, targetModule.OutputPath, jsField, readOnly ? null : JsNaming.SetterName(fieldName),
                    fieldMarshal.TextEnum == null ? null : fieldMarshal) { ValueStorage = storage });
                return true;
            }
            ctx.Ops.Add(new IrMakeRef(slot, new IrNamedReferenceTarget(jsField), fieldMarshal)
                { NeedsClone = isStruct, ValueStorage = storage });
            return true;
        }
        var typeJs = TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        var sf = TypePlan.MangledStaticFieldName(fieldName);
        ctx.Ops.Add(new IrMakeRef(slot,
            new IrMemberReferenceTarget(typeJs, sf)
            {
                InitializeOnAddress = TypeFacts.HasStaticInitializer(fieldAsm.Metadata, fieldAsm.Metadata.GetTypeDefinition(declaringType))
            },
            fieldMarshal, TypeJsName: typeJs) { NeedsClone = isStruct, ValueStorage = storage });
        return true;
    }

    private static bool LowerInstanceField(ref LowerContext ctx, IlInstruction insn, string fieldName, TypeInfo fieldType)
    {
        var op = insn.OpCode;
        int value = default;
        if (op == ILOpCode.Stfld && !ctx.TryPop(insn, out value, out _)) return false;
        if (!ctx.TryPop(insn, out var receiver, out var state)) return false;

        // 保留托管地址。是否能直接访问存储，要在 ILAst 上看到实际使用点才能决定。
        var byRefCell = state.Type == StackType.ManagedRef;
        var valueReceiver = state.IsStruct;
        var clone = TypeFacts.NeedsValueCopy(ctx.Set, fieldType, ctx.Formatter);
        var name = TypePlan.MangledInstanceFieldName(fieldName);
        if (op == ILOpCode.Stfld)
            ctx.Ops.Add(new IrStoreField(receiver, name, value, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else if (op == ILOpCode.Ldflda)
            ctx.Ops.Add(new IrMakeFieldRef(ctx.Push(StackType.ManagedRef, exactType: fieldType),
                receiver, name, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType))
                { ValueStorage = ValueStorage(ref ctx, fieldType, clone) });
        else
        {
            var stack = clone ? StackType.ValueType : StorageStack(ctx.Formatter, fieldType);
            var slot = ctx.Push(stack, fieldType.Display == "float32", clone, exactType: fieldType);
            ctx.Ops.Add(new IrLoadField(slot, stack, receiver, name, byRefCell, valueReceiver, clone));
        }
        return true;
    }
}
