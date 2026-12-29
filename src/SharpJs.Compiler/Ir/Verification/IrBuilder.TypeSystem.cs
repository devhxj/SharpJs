using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>非泛型 Current 必须使用声明的元素表示。引用保持身份，可空值和枚举遵循普通装箱规则。</summary>
    private static object? ElementBox(ref LowerContext ctx, TypeInfo element) =>
        ElementBox(ctx.Set, ctx.Formatter, ctx.Scope, element);

    private static object? ElementBox(AssemblySet set, TypeNameFormatter formatter, LoweringScope scope, TypeInfo element)
    {
        if (NullableTypeInfo.TryGetUnderlying(set, element, out var payload)) element = payload;
        if (!TypeFacts.IsValueType(set, element, formatter)) return null;
        return formatter.EnumDefinition(element) is { } definition
            ? scope.EnumTable(formatter, definition, element) : TypeFacts.RuntimeTypeTag(element);
    }

    private static System.Collections.Immutable.ImmutableArray<string> CovariantArrayTags(ref LowerContext ctx, TypeInfo element) =>
        [.. CovariantElementTags(ref ctx, element).Select(static tag => tag + "[]")];

    private static List<string> CovariantElementTags(ref LowerContext ctx, TypeInfo element)
    {
        var tags = new List<string>();
        if (TypeShapeInfo.IsSZArray(element, out var nested))
        {
            tags.Add("System.Array");
            if (StackTypeOf(nested) == StackType.Object && !TypeFacts.NeedsValueCopy(ctx.Set, nested, ctx.Formatter))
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
        var handle = instruction.Entity;
        string tag;
        if (handle.Kind is HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification)
            tag = TypeFacts.RuntimeTypeTag(TokenResolver.TypeOf(ctx.OwnerAssembly, handle, ctx.Formatter, ctx.Inst));
        else
        {
            // Retain the defining image, token and closed context. Equal names
            // on distinct overloads must never alias the same runtime handle.
            var image = ctx.OwnerAssembly.Metadata;
            tag = $"{image.GetGuid(image.GetModuleDefinition().Mvid):N}:{instruction.Token:X8}:" +
                TokenResolver.Describe(ctx.OwnerAssembly, instruction.Token, ctx.Formatter, ctx.Inst);
            if (handle.Kind == HandleKind.FieldDefinition ||
                handle.Kind == HandleKind.MemberReference && image.GetMemberReference((MemberReferenceHandle)handle).GetKind() == MemberReferenceKind.Field)
            {
                var field = ctx.Members.Field(handle);
                if (TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, field.Parent, out var assembly, out var owner) &&
                    field.Resolve(assembly, owner, ctx.Formatter) is { } definition &&
                    assembly.Metadata.GetFieldDefinition(definition).GetRelativeVirtualAddress() is > 0 and var rva)
                {
                    if (!ReadRva(ref ctx, assembly, rva, field.Type, out var bytes)) return false;
                    tag += "\0" + bytes;
                }
            }
        }
        ctx.Ops.Add(new IrLoadConst(ctx.Push(StackType.ValueType), StackType.ValueType, tag));
        return true;
    }

    private static bool LowerTypeOperation(ref LowerContext ctx, IlInstruction insn)
    {
        var m = insn.OpCode;
        var typeInfo = OperandType(ref ctx, insn);
        if (!ctx.TryPop(insn, out var src, out var input)) return false;
        if (m == ILOpCode.Box)
        {
            BoxOperand(ref ctx, src, input.Type, typeInfo, temporary: false);
            return true;
        }
        // Nullable<T> 装箱后要么为 null，要么是底层值的箱。类型测试必须查询同一个运行时标签。
        var nullable = NullableTypeInfo.TryGetUnderlying(ctx.Set, typeInfo, out var payload);
        var tag = TypeFacts.RuntimeTypeTag(nullable ? payload : typeInfo);
        if (m is ILOpCode.Isinst or ILOpCode.Castclass)
        {
            var slot = ctx.Push(StackType.Object, exactType: typeInfo);
            ctx.Ops.Add(m == ILOpCode.Isinst ? new IrIsInst(slot, src, tag) : new IrCastClass(slot, src, tag));
            return true;
        }

        var isVt = nullable || TypeFacts.IsValueType(ctx.Set, typeInfo, ctx.Formatter);
        var isStruct = !nullable && isVt && !TypeFacts.IsPrimitiveValueType(typeInfo) &&
            ctx.Formatter.EnumStorage(typeInfo) == null;
        if (m == ILOpCode.Unbox)
        {
            if (!isVt || nullable)
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 无法取得 {typeInfo.Display} 的装箱地址。");
            ctx.Ops.Add(new IrUnboxAny(ctx.Push(StackType.ManagedRef, exactType: typeInfo),
                StackType.ManagedRef, src, TypeFacts.RuntimeTypeTag(typeInfo), true));
            return true;
        }
        var st = isStruct ? StackType.ValueType : StorageStack(ctx.Formatter, typeInfo);
        ctx.Ops.Add(new IrUnboxAny(ctx.Push(st, TypeShapeInfo.IsPrimitive(typeInfo, PrimitiveTypeCode.Single),
            isStruct, exactType: typeInfo), st, src, tag, isVt) { Nullable = nullable });
        return true;
    }

    /// <summary>显式 box 与 constrained. 调用继承实现共享装箱规则。隐式接收者不能改变 CIL 栈高。</summary>
    private static int BoxOperand(ref LowerContext ctx, int source, StackType input, TypeInfo type, bool temporary)
    {
        // 一旦写入 object 局部或传入 Enum 形参，调用点就无法再还原具体枚举。
        // 在仍有类型令牌的装箱站点携带同一份格式化元数据，空 Nullable 仍装为 null。
        var nullable = NullableTypeInfo.TryGetUnderlying(ctx.Set, type, out var payload);
        var concrete = nullable ? payload : type;
        if (ctx.Formatter.EnumDefinition(concrete) is { } definition)
        {
            var map = LiteralArgument(ref ctx, ctx.Scope.EnumTable(ctx.Formatter, definition, concrete));
            var box = temporary ? ctx.TemporarySlot : ctx.Push(StackType.Object, exactType: type);
            ctx.Ops.Add(new IrRuntimeCall(box, StackType.Object, RuntimeOp.BoxEnum, [source, map]));
            return box;
        }
        var isValue = nullable || TypeFacts.IsValueType(ctx.Set, type, ctx.Formatter);
        var result = temporary ? ctx.TemporarySlot : ctx.Push(StackType.Object, exactType: type);
        ctx.Ops.Add(new IrBox(result, source, TypeFacts.RuntimeTypeTag(concrete), isValue)
        {
            Nullable = nullable,
            ReferenceIdentity = input == StackType.Object && !isValue && !type.IsGenericParameter &&
                !TypeFacts.IsOpenGeneric(type.Args) &&
                (FrameworkTypeInfo.IsString(ctx.Set, ctx.OwnerAssembly, type) ||
                 FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, type) ||
                 type.IsNamed && TypeFacts.TryResolve(ctx.Set, ctx.OwnerAssembly, type, out _, out _))
        });
        return result;
    }

    // Array pseudo-methods have no MethodDef. ILSpy turns Get and Set into
    // ldobj/stobj with a multidimensional ldelema, preserving operand order.
    private static bool? RectangularCall(ref LowerContext ctx, IlInstruction instruction, RawCall call, bool create)
    {
        if (call.IsSpecification || call.Member?.Parent.Kind != HandleKind.TypeSpecification) return null;
        var name = call.Name;
        if (name is not (".ctor" or "Set" or "Get" or "Address")) return null;
        var array = call.Parent;
        if (!TypeShapeInfo.TryGetArray(array, out var element, out var rank) || rank < 2) return null;
        var sig = call.Signature;
        if (create != (name == ".ctor") || !sig.Header.IsInstance ||
            sig.ParameterTypes.Length != rank + (name == "Set" ? 1 : 0) ||
            sig.ParameterTypes.Take(rank).Any(t => !TypeShapeInfo.IsPrimitive(t, PrimitiveTypeCode.Int32)) ||
            (name == "Set" && !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, sig.ParameterTypes[^1], element)) ||
            !MatchesRectangularReturn(ref ctx, name, sig.ReturnType, element))
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported array signature {array.Display}::{name}.");
        if (!TryPopArgs(ref ctx, instruction, sig.ParameterTypes.Length + (create ? 0 : 1), out var slots)) return false;
        if (create) return AllocateArray(ref ctx, instruction, array, element, [.. slots]);
        var op = name switch
        {
            "Set" => RuntimeOp.RectangularSet,
            "Address" => RuntimeOp.RectangularAddress,
            _ => RuntimeOp.RectangularGet
        };
        var type = sig.ReturnType;
        bool isStruct = TypeFacts.NeedsValueCopy(ctx.Set, element, ctx.Formatter);
        StackType? result = name == "Set" ? null : name == "Address" ? StackType.ManagedRef :
            StorageStack(ctx.Formatter, type, isStruct);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ?
            ctx.Push(result.Value, TypeShapeInfo.IsPrimitive(type, PrimitiveTypeCode.Single),
                name == "Get" && isStruct, exactType: type) : null, result, op, [.. slots],
                CloneReturn: op == RuntimeOp.RectangularGet && isStruct)
            { ValueStorage = op == RuntimeOp.RectangularAddress ? ValueStorage(ref ctx, element, isStruct) : null });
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
