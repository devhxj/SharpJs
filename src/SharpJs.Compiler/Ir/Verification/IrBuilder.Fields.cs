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
        var op = insn.OpCode.Mnemonic;
        if (ctx.Bindings.TryResolve(ctx.Set, ctx.OwnerAssembly, MetadataTokens.EntityHandle(insn.Operand.Token),
            ctx.Inst, ctx.Formatter, op, out var binding, out var type, out var access))
        {
            var result = access.Write ? TypeInfo.Void : access.Address ? ctx.Formatter.GetByReferenceType(type) : type;
            return LowerBindingCall(ref ctx, insn, binding, binding.FullSignature, access.Write ? [type] : [], result,
                hasReceiver: !access.IsStatic);
        }
        if (LanguageFieldAccess(ref ctx, insn) is bool languageField) return languageField;
        if (!TryResolveField(ref ctx, insn.Operand.Token, insn.Offset, out var fieldAsm, out var fieldHandle,
            out var fieldName, out var fieldType, out var declaringType, out var declaringTypeArgs))
            return false;
        if (FrameworkAssembly.IsFramework(fieldAsm) &&
            ctx.Scope.FrameworkBodies?.HasField(fieldAsm, fieldHandle, new Instantiation(declaringTypeArgs, []).Key) != true &&
            !(op == "ldsflda" && fieldAsm.Metadata.GetFieldDefinition(fieldHandle).GetRelativeVirtualAddress() != 0))
            return ctx.Error(DiagnosticIds.UnmappedApi,
                $"{ctx.Display} 在 IL_{insn.Offset:X4} 访问 {fieldAsm.TypeName(declaringType)}::{fieldName} 时缺少兼容的字段布局或存储适配。");
        if (op is "ldfld" or "stfld" or "ldflda")
            return LowerInstanceField(ref ctx, insn, fieldName, fieldType);
        if (op == "ldsflda")
            return LowerStaticFieldAddress(ref ctx, fieldAsm, fieldHandle, fieldName, fieldType, declaringType, declaringTypeArgs);

        int src = default;
        SlotState srcState = default;
        if (op == "stsfld" && !ctx.TryPop(insn, out src, out srcState)) return false;
        var isStruct = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var moduleField = ctx.ModuleByType.TryGetValue((ctx.Set.IndexOf(fieldAsm), MetadataTokens.GetToken(declaringType)), out var module);
        var cross = moduleField && (ctx.OwnerModule is null || module != ctx.OwnerModule);
        var path = cross ? module!.OutputPath : null;
        var typeJs = moduleField ? null : TypePlan.InternalTypeJsName(fieldAsm, declaringType, declaringTypeArgs);
        if (moduleField) fieldName = module!.NameOf(fieldHandle, fieldName);
        var name = moduleField ? JsNaming.EscapeModuleMember(fieldName) : TypePlan.MangledStaticFieldName(fieldName);
        if (op == "stsfld")
            ctx.Ops.Add(new IrStoreStaticField(name, fieldName, path, cross, !moduleField, typeJs, src,
                srcState.Type, MarshallingTable.For(fieldType), isStruct));
        else
        {
            var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, fieldType);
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
        var op = insn.OpCode.Mnemonic;
        int value = default;
        if (op == "stfld" && !ctx.TryPop(insn, out value, out _)) return false;
        if (!ctx.TryPop(insn, out var receiver, out var state)) return false;

        // 直接结构体接收者已指向原对象。仅对间接 byref 单元解引用，避免写入临时副本。
        var byRefCell = state.Type == StackType.ManagedRef && !state.IsDirectRef;
        var valueReceiver = state.IsStruct || state.IsDirectRef;
        var clone = TypeFacts.IsStructType(ctx.Set, fieldType, ctx.Formatter);
        var name = TypePlan.MangledInstanceFieldName(fieldName);
        if (op == "stfld")
            ctx.Ops.Add(new IrStoreField(receiver, name, value, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else if (op == "ldflda")
            ctx.Ops.Add(new IrMakeFieldRef(ctx.Push(StackType.ManagedRef, exactType: fieldType),
                receiver, name, byRefCell, valueReceiver, clone, MarshallingTable.For(fieldType)));
        else
        {
            var stack = clone ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, fieldType);
            var slot = ctx.Push(stack, fieldType.Display == "float32", clone, exactType: fieldType);
            ctx.Ops.Add(new IrLoadField(slot, stack, receiver, name, byRefCell, valueReceiver, clone));
        }
        return true;
    }

    private static bool TryResolveField(
        ref LowerContext ctx,
        int token,
        int offset,
        out LoadedAssembly fieldAssembly,
        out FieldDefinitionHandle fieldHandle,
        out string fieldName,
        out TypeInfo fieldType,
        out TypeDefinitionHandle declaringType,
        out ImmutableArray<TypeInfo> declaringTypeArgs)
    {
        fieldAssembly = null!;
        fieldHandle = default;
        fieldName = string.Empty;
        fieldType = TypeInfo.Void;
        declaringType = default;
        declaringTypeArgs = ImmutableArray<TypeInfo>.Empty;

        var handle = MetadataTokens.EntityHandle(token);
        switch (handle.Kind)
        {
            case HandleKind.FieldDefinition:
            {
                fieldAssembly = ctx.OwnerAssembly;
                fieldHandle = (FieldDefinitionHandle)handle;
                var def = ctx.OwnerAssembly.Metadata.GetFieldDefinition(fieldHandle);
                fieldName = ctx.OwnerAssembly.Metadata.GetString(def.Name);
                fieldType = def.DecodeSignature(ctx.Formatter, ctx.Inst);
                declaringType = def.GetDeclaringType();
                var count = ctx.OwnerAssembly.Metadata.GetTypeDefinition(declaringType).GetGenericParameters().Count;
                if (count > 0 && !ctx.Inst.TypeArgs.IsDefaultOrEmpty && ctx.Inst.TypeArgs.Length >= count)
                    declaringTypeArgs = ctx.Inst.TypeArgs.Length == count ? ctx.Inst.TypeArgs : [.. ctx.Inst.TypeArgs.Take(count)];
                return true;
            }
            case HandleKind.MemberReference:
            {
                var reference = ctx.OwnerAssembly.Metadata.GetMemberReference((MemberReferenceHandle)handle);
                var name = ctx.OwnerAssembly.Metadata.GetString(reference.Name);
                var parent = TokenResolver.TypeOf(ctx.OwnerAssembly, reference.Parent, ctx.Formatter, ctx.Inst);
                var declInst = new Instantiation(parent.Args, ctx.Inst.MethodArgs);
                var typeInfo = reference.DecodeFieldSignature(ctx.Formatter, declInst);
                if (!TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, parent, out fieldAssembly, out declaringType))
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{offset:X4} 引用了未解析字段 {parent.Display}::{name}。");
                if (fieldAssembly.FindField(declaringType, name, typeInfo.Display, ctx.Formatter, declInst) is not { } match)
                    return ctx.Error(DiagnosticIds.UnmappedApi, $"{ctx.Display} 在 IL_{offset:X4} 未找到字段 {parent.Display}::{name} : {typeInfo.Display}。");
                fieldHandle = match;
                fieldName = name;
                fieldType = typeInfo;
                declaringTypeArgs = parent.Args;
                return true;
            }
            default:
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{offset:X4} 使用了不支持的字段 token 0x{token:X8}。");
        }
    }
}
