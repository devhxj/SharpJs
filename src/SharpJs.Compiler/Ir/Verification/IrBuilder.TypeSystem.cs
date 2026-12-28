using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>首项供不变接口和非泛型枚举使用，只有引用元素可以额外匹配协变接口。</summary>
    private static string SequenceElementTags(ref LowerContext ctx, TypeInfo element)
    {
        var tag = TypeFacts.RuntimeTypeTag(element);
        if (TypeFacts.IsValueType(ctx.Set, element, ctx.Formatter) || NullableTypeInfo.IsNullable(element)) return tag;
        return string.Join("|", CovariantElementTags(ref ctx, element).Prepend("System.Object").Prepend(tag)
            .Distinct(StringComparer.Ordinal));
    }

    private static System.Collections.Immutable.ImmutableArray<string> CovariantArrayTags(ref LowerContext ctx, TypeInfo element) =>
        [.. CovariantElementTags(ref ctx, element).Select(static tag => tag + "[]")];

    private static List<string> CovariantElementTags(ref LowerContext ctx, TypeInfo element)
    {
        var tags = new List<string>();
        if (TypeShapeInfo.IsSZArray(element, out var nested))
        {
            tags.Add("System.Array");
            if (StackTypeOf(nested) == StackType.Object && !TypeFacts.IsStructType(ctx.Set, nested, ctx.Formatter))
            {
                tags.Add("System.Object[]");
                tags.AddRange(CovariantArrayTags(ref ctx, nested));
            }
        }
        else if (element.IsNamed && TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, element, out var assembly, out var type) &&
            !FrameworkAssembly.IsFramework(assembly) && !TypeFacts.IsValueTypeDefinition(ctx.Set, assembly, type, ctx.Formatter))
        {
            foreach (var tag in TypeFacts.CollectAssignableTypeTags(ctx.Set, assembly, type, ctx.Formatter, element.Args).Skip(1))
                if (tag != "System.Object") tags.Add(tag);
        }
        return tags;
    }

    private static bool LoadToken(ref LowerContext ctx, IlInstruction instruction)
    {
        int token = instruction.Operand.Token;
        var handle = ctx.OwnerAssembly.Metadata.EntityHandleOrNull(token);
        if (handle == null || handle.Value.IsNil)
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"Invalid ldtoken at IL_{instruction.Offset:X4}.");
        string tag;
        if (handle.Value.Kind is HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification)
            tag = TypeFacts.RuntimeTypeTag(TokenResolver.TypeOf(ctx.OwnerAssembly, handle.Value, ctx.Formatter, ctx.Inst));
        else if (handle.Value.Kind is HandleKind.FieldDefinition or HandleKind.MethodDefinition or
                 HandleKind.MemberReference or HandleKind.MethodSpecification)
        {
            // Retain the defining image, token and closed context. Equal names
            // on distinct overloads must never alias the same runtime handle.
            var image = ctx.OwnerAssembly.Metadata;
            tag = $"{image.GetGuid(image.GetModuleDefinition().Mvid):N}:{token:X8}:" +
                TokenResolver.Describe(ctx.OwnerAssembly, token, ctx.Formatter, ctx.Inst);
            if (handle.Value.Kind == HandleKind.FieldDefinition)
            {
                var field = image.GetFieldDefinition((FieldDefinitionHandle)handle.Value);
                int rva = field.GetRelativeVirtualAddress();
                if (rva != 0 && MemoryLayout.Resolve(ctx.Set, ctx.OwnerAssembly,
                    field.DecodeSignature(ctx.Formatter, ctx.Inst), ctx.Formatter) is { Size: var size })
                {
                    var data = ctx.OwnerAssembly.PE.GetSectionData(rva);
                    if (size > data.Length) return ctx.Error(DiagnosticIds.UnsupportedIL, "Invalid RVA field extent.");
                    tag += "\0" + System.Text.Encoding.Latin1.GetString(data.GetContent(0, size).AsSpan());
                }
            }
        }
        else return ctx.Error(DiagnosticIds.UnsupportedIL, $"Invalid ldtoken kind {handle.Value.Kind}.");
        ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.ValueType), StackType.ValueType, tag));
        return true;
    }

    private static bool LowerTypeOperation(ref LowerContext ctx, IlInstruction insn)
    {
        var m = insn.OpCode.Mnemonic;
        var typeInfo = OperandType(ref ctx, insn);
        if (!ctx.TryPop(insn, out var src, out var input)) return false;
        // Nullable<T> 装箱后要么为 null，要么是底层值的箱。类型测试必须查询同一个运行时标签。
        var nullable = NullableTypeInfo.TryGetUnderlying(ctx.Set, typeInfo, out var payload);
        var tag = TypeFacts.RuntimeTypeTag(nullable ? payload : typeInfo);
        if (m is "isinst" or "castclass")
        {
            var slot = ctx.Push(StackType.Object, exactType: typeInfo);
            ctx.Ops.Add(m == "isinst" ? new IrIsInst(slot, src, tag) : new IrCastClass(slot, src, tag));
            return true;
        }

        var isVt = nullable || TypeFacts.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
        if (m == "box")
        {
            ctx.Ops.Add(new IrBox(ctx.Push(StackType.Object, exactType: typeInfo), src, tag, isVt)
            {
                Nullable = nullable,
                ReferenceIdentity = input.Type == StackType.Object && !isVt && !typeInfo.IsGenericParameter &&
                    !TypeFacts.IsOpenGeneric(typeInfo.Args) &&
                    (FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, typeInfo) ||
                     FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, typeInfo) ||
                     typeInfo.IsNamed && TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, typeInfo, out _, out _))
            });
            return true;
        }

        var isStruct = !nullable && isVt && !TypeFacts.IsPrimitiveValueType(typeInfo) &&
            TypeFacts.EnumStorage(ctx.Set, typeInfo, ctx.Formatter) == null;
        if (m == "unbox")
        {
            if (!isVt || nullable)
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法取得 {typeInfo.Display} 的装箱地址。");
            ctx.Ops.Add(new IrUnboxAny(ctx.Push(StackType.ManagedRef, exactType: typeInfo),
                StackType.ManagedRef, src, TypeFacts.RuntimeTypeTag(typeInfo), true));
            return true;
        }
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, typeInfo);
        ctx.Ops.Add(new IrUnboxAny(ctx.Push(st, TypeShapeInfo.IsPrimitive(typeInfo, PrimitiveTypeCode.Single),
            isStruct, exactType: typeInfo), st, src, tag, isVt) { Nullable = nullable });
        return true;
    }

    // Array pseudo-methods have no MethodDef. ILSpy turns Get and Set into
    // ldobj/stobj with a multidimensional ldelema, preserving operand order.
    private static bool? RectangularCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create)
    {
        if (call.IsSpecification || call.Member.Parent.Kind != HandleKind.TypeSpecification) return null;
        var name = call.Name;
        if (name is not (".ctor" or "Set" or "Get" or "Address")) return null;
        var array = call.Parent;
        if (!TypeShapeInfo.TryGetArray(array, out var element, out var rank) || rank < 2) return null;
        // 数组的 Args 描述元素，并非声明类型的泛型形参。伪方法中的 !n / !!n 由调用方闭合。
        var sig = call.Member.DecodeMethodSignature(ctx.Formatter, ctx.Inst);
        if (create != (name == ".ctor") || !sig.Header.IsInstance ||
            sig.ParameterTypes.Length != rank + (name == "Set" ? 1 : 0) ||
            sig.ParameterTypes.Take(rank).Any(t => !TypeShapeInfo.IsPrimitive(t, PrimitiveTypeCode.Int32)) ||
            (name == "Set" && !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, sig.ParameterTypes[^1], element)) ||
            !MatchesRectangularReturn(ref ctx, name, sig.ReturnType, element))
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported array signature {array.Display}::{name}.");
        if (!TryPopArgs(ref ctx, instruction, sig.ParameterTypes.Length + (create ? 0 : 1), out var slots)) return false;
        var op = name switch
        {
            ".ctor" => RuntimeOp.RectangularArray,
            "Set" => RuntimeOp.RectangularSet,
            "Address" => RuntimeOp.RectangularAddress,
            _ => RuntimeOp.RectangularGet
        };
        var type = create ? array : sig.ReturnType;
        bool isStruct = TypeFacts.IsStructType(ctx.Set, element, ctx.Formatter);
        StackType? result = name == "Set" ? null : name == "Address" ? StackType.ManagedRef :
            name == "Get" && isStruct ? StackType.ValueType : StackTypeOf(type);
        string? factory = null;
        var tag = TypeFacts.RuntimeTypeTag(element);
        if (create && PrimitiveStorage.FromTag(tag).TypedArray == null && isStruct &&
            TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, element, out var assembly, out var definition))
            factory = TypePlan.InternalTypeJsName(assembly, definition, element.Args);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ?
            ctx.Push(result.Value, TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Single),
                name == "Get" && isStruct, exactType: type) : null, result, op, [.. slots])
            { ElementTag = tag, StructFactory = factory });
        return true;
    }

    private static bool MatchesRectangularReturn(ref LowerContext ctx, string name, TypeInfo returnType, TypeInfo element) =>
        name switch
        {
            "Get" => FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, returnType, element),
            "Address" => TypeShapeInfo.IsByReference(returnType, out var referenced) &&
                FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, referenced, element),
            _ => FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, returnType, TypeInfo.Void)
        };
}
