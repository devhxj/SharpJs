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

        if (FrameworkAssembly.IsFramework(fieldAsm) &&
            ctx.Scope.FrameworkBodies?.HasField(fieldAsm, fieldHandle, site.Context.Key) != true &&
            !(op == ILOpCode.Ldsflda && fieldAsm.Metadata.GetFieldDefinition(fieldHandle).GetRelativeVirtualAddress() != 0))
            return ctx.Error(DiagnosticIds.UnmappedApi,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 访问 {fieldAsm.TypeName(declaringType)}::{fieldName} 时缺少兼容的字段布局或存储适配。");
        if (op is ILOpCode.Ldfld or ILOpCode.Stfld or ILOpCode.Ldflda)
            return LowerInstanceField(ref ctx, insn, fieldName, fieldType);
        if (op == ILOpCode.Ldsflda)
            return LowerStaticFieldAddress(ref ctx, fieldAsm, fieldHandle, fieldName, fieldType, declaringType, declaringTypeArgs);

        int src = default;
        SlotState srcState = default;
        if (op == ILOpCode.Stsfld && !ctx.TryPop(insn, out src, out srcState)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var moduleField = ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var module);
        var cross = moduleField && (ctx.OwnerModule is null || module != ctx.OwnerModule);
        var path = cross ? module!.OutputPath : null;
        var typeJs = moduleField ? null : TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        if (moduleField) fieldName = module!.NameOf(fieldHandle, fieldName);
        var name = moduleField ? JsNaming.EscapeModuleMember(fieldName) : TypePlan.MangledStaticFieldName(fieldName);
        if (op == ILOpCode.Stsfld)
            ctx.Ops.Add(new IrStoreStaticField(name, fieldName, path, cross, !moduleField, typeJs, src,
                srcState.Type, MarshallingTable.For(fieldType), isStruct));
        else
        {
            var st = isStruct ? StackType.ValueType : StorageStack(ctx.Formatter, fieldType);
            var slot = ctx.Push(st, fieldType.Display == "float32", isStruct, exactType: fieldType);
            ctx.Ops.Add(new IrLoadStaticField(slot, st, name, path, cross, !moduleField, typeJs, isStruct));
        }
        return true;
    }

    private static bool LowerStaticFieldAddress(ref LowerContext ctx, LoadedAssembly fieldAsm, FieldDefinitionHandle fieldHandle,
        string fieldName, TypeInfo fieldType, TypeDefinitionHandle declaringType, ImmutableArray<TypeInfo> declaringTypeArgs)
    {
        int rva = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).GetRelativeVirtualAddress();
        if (rva != 0 && TypeFacts.TryResolve(ctx.Set, fieldAsm, fieldType, out var layout, out var definition) &&
            layout.Metadata.GetTypeDefinition(definition).GetLayout().Size is > 0 and var length)
        {
            var bytes = fieldAsm.PE.GetSectionData(rva).GetContent(0, length);
            ctx.Ops.Add(new IrRuntimeCall(ctx.Push(StackType.NativeInt), StackType.NativeInt, RuntimeOp.MemoryRvaPointer, [])
                { ElementTag = System.Text.Encoding.Latin1.GetString(bytes.AsSpan()) });
            return true;
        }
        var isStruct = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var fieldMarshal = MarshallingTable.For(fieldType);
        var slot = ctx.Push(StackType.ManagedRef, exactType: fieldType);
        if (ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var targetModule))
        {
            fieldName = targetModule.NameOf(fieldHandle, fieldName);
            var jsField = JsNaming.EscapeModuleMember(fieldName);
            if (targetModule != ctx.OwnerModule)
            {
                var attrs = fieldAsm.Metadata.GetFieldDefinition(fieldHandle).Attributes;
                var readOnly = (attrs & (System.Reflection.FieldAttributes.InitOnly | System.Reflection.FieldAttributes.Literal)) != 0;
                ctx.Ops.Add(new IrMakeModuleFieldRef(slot, targetModule.OutputPath, jsField, readOnly ? null : JsNaming.SetterName(fieldName)));
                return true;
            }
            ctx.Ops.Add(new IrMakeRef(slot, new IrNamedReferenceTarget(jsField), fieldMarshal) { NeedsClone = isStruct });
            return true;
        }
        var typeJs = TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        var sf = TypePlan.MangledStaticFieldName(fieldName);
        ctx.Ops.Add(new IrMakeRef(slot,
            new IrMemberReferenceTarget(typeJs, sf)
            {
                InitializeOnAddress = TypeFacts.HasPreciseInitializer(fieldAsm.Metadata, fieldAsm.Metadata.GetTypeDefinition(declaringType))
            },
            fieldMarshal, TypeJsName: typeJs) { NeedsClone = isStruct });
        return true;
    }

    private static bool LowerInstanceField(ref LowerContext ctx, IlInstruction insn, string fieldName, TypeInfo fieldType)
    {
        var op = insn.OpCode;
        int value = default;
        if (op == ILOpCode.Stfld && !ctx.TryPop(insn, out value, out _)) return false;
        if (!ctx.TryPop(insn, out var receiver, out var state)) return false;

        // 直接结构体接收者已指向原对象。仅对间接 byref 单元解引用，避免写入临时副本。
        var byRefCell = state.Type == StackType.ManagedRef && !state.IsDirectRef;
        var valueReceiver = state.IsStruct || state.IsDirectRef;
        var clone = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var name = TypePlan.MangledInstanceFieldName(fieldName);
        if (op == ILOpCode.Stfld)
            ctx.Ops.Add(new IrStoreField(receiver, name, value, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else if (op == ILOpCode.Ldflda)
            ctx.Ops.Add(new IrMakeFieldRef(ctx.Push(StackType.ManagedRef, exactType: fieldType),
                receiver, name, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else
        {
            var stack = clone ? StackType.ValueType : StorageStack(ctx.Formatter, fieldType);
            var slot = ctx.Push(stack, fieldType.Display == "float32", clone, exactType: fieldType);
            ctx.Ops.Add(new IrLoadField(slot, stack, receiver, name, byRefCell, valueReceiver, clone));
        }
        return true;
    }
}
