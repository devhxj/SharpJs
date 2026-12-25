using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    private static string IndirectType(string mnemonic) => mnemonic[6..] switch
    {
        "i1" => "System.SByte", "u1" => "System.Byte", "i2" => "System.Int16", "u2" => "System.UInt16",
        "i4" => "System.Int32", "u4" => "System.UInt32", "i8" => "System.Int64", "i" => "System.IntPtr",
        "r4" => "System.Single", "r8" => "System.Double", _ => throw new ArgumentOutOfRangeException(nameof(mnemonic))
    };

    private static System.Collections.Immutable.ImmutableArray<string> CovariantArrayTags(ref LowerContext ctx, TypeInfo element)
    {
        var tags = new List<string>();
        if (element.Source == TypeSource.Other && element.Args is [var nested] &&
            element.Display.EndsWith("[]", StringComparison.Ordinal))
        {
            tags.Add("System.Array[]");
            if (StackTypeOf(nested) == StackType.Object && !TypePlan.IsStructType(ctx.Set, nested, ctx.Formatter))
            {
                tags.Add("System.Object[][]");
                foreach (var tag in CovariantArrayTags(ref ctx, nested)) tags.Add(tag + "[]");
            }
        }
        else if (element.IsNamed && TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, element, out var assembly, out var type) &&
            !TypePlan.IsFrameworkAssembly(assembly.Name) && !TypePlan.IsValueTypeDefinition(ctx.Set, assembly, type, ctx.Formatter))
        {
            foreach (var tag in TypePlan.CollectAssignableTypeTags(ctx.Set, assembly, type, ctx.Formatter, element.Args).Skip(1))
                if (tag != "System.Object") tags.Add(tag + "[]");
        }
        return [.. tags];
    }

    private static bool LoadToken(ref LowerContext ctx, IlInstruction instruction)
    {
        int token = instruction.Operand.Token;
        var handle = ctx.OwnerAssembly.Metadata.EntityHandleOrNull(token);
        if (handle == null || handle.Value.IsNil)
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"Invalid ldtoken at IL_{instruction.Offset:X4}.");
        string tag;
        if (handle.Value.Kind is HandleKind.TypeDefinition or HandleKind.TypeReference or HandleKind.TypeSpecification)
            tag = TypePlan.RuntimeTypeTag(TokenResolver.TypeOf(ctx.OwnerAssembly, handle.Value, ctx.Formatter, ctx.Inst));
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

    private static bool? CoreOperation(ref LowerContext ctx, IlInstruction instruction, string signature,
        MethodSignature<TypeInfo> method, bool virtualCall)
    {
        RuntimeOp? op = signature switch
        {
            "System.Type System.Type::GetTypeFromHandle(System.RuntimeTypeHandle)" => RuntimeOp.TypeHandle,
            "instance System.RuntimeTypeHandle System.Type::get_TypeHandle()" => RuntimeOp.RuntimeTypeToken,
            "instance System.Type System.Object::GetType()" => RuntimeOp.ObjectType,
            "instance string System.Reflection.MemberInfo::get_Name()" or "instance string System.Type::get_Name()" => RuntimeOp.RuntimeTypeName,
            "instance string System.Char::ToString()" => RuntimeOp.CharacterString,
            "bool System.Delegate::op_Equality(System.Delegate, System.Delegate)" => RuntimeOp.DelegateEqual,
            "bool System.Delegate::op_Inequality(System.Delegate, System.Delegate)" => RuntimeOp.DelegateNotEqual,
            "instance string System.Object::ToString()" when virtualCall && ctx.ConstrainedType == null => RuntimeOp.ObjectString,
            "bool System.RuntimeTypeHandle::op_Equality(System.RuntimeTypeHandle, object)" or
            "bool System.RuntimeTypeHandle::op_Equality(object, System.RuntimeTypeHandle)" => RuntimeOp.HandleEquals,
            "bool System.RuntimeTypeHandle::op_Inequality(System.RuntimeTypeHandle, object)" or
            "bool System.RuntimeTypeHandle::op_Inequality(object, System.RuntimeTypeHandle)" => RuntimeOp.HandleNotEquals,
            "bool System.RuntimeMethodHandle::op_Equality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)" or
            "bool System.RuntimeFieldHandle::op_Equality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)" or
            "bool System.Type::op_Equality(System.Type, System.Type)" => RuntimeOp.TypeEquals,
            "bool System.RuntimeMethodHandle::op_Inequality(System.RuntimeMethodHandle, System.RuntimeMethodHandle)" or
            "bool System.RuntimeFieldHandle::op_Inequality(System.RuntimeFieldHandle, System.RuntimeFieldHandle)" or
            "bool System.Type::op_Inequality(System.Type, System.Type)" => RuntimeOp.TypeNotEquals,
            "void System.Threading.Monitor::Enter(object, bool&)" => RuntimeOp.MonitorEnter,
            "void System.Threading.Monitor::Enter(object)" => RuntimeOp.MonitorAcquire,
            "void System.Threading.Monitor::Exit(object)" => RuntimeOp.MonitorExit,
            "instance int32 System.Array::GetLength(int32)" => RuntimeOp.ArrayDimension,
            "void System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(System.Array, System.RuntimeFieldHandle)" => RuntimeOp.InitializeArray,
            _ => null
        };
        if (op == null) return null;
        var slots = new int[method.ParameterTypes.Length + (method.Header.IsInstance ? 1 : 0)];
        for (var i = slots.Length - 1; i >= 0; i--)
            if (!ctx.TryPop(instruction, out slots[i], out _)) return false;
        StackType? result = method.ReturnType.Display == "void" ? null :
            op == RuntimeOp.RuntimeTypeToken ? StackType.ValueType : StackTypeOf(method.ReturnType);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ? ctx.Push(result.Value, exactType: method.ReturnType) : null,
            result, op.Value, [.. slots]));
        return true;
    }

    // Array pseudo-methods have no MethodDef. ILSpy turns Get and Set into
    // ldobj/stobj with a multidimensional ldelema, preserving operand order.
    private static bool? RectangularCall(ref LowerContext ctx, IlInstruction instruction, bool create)
    {
        var metadata = ctx.OwnerAssembly.Metadata;
        if (metadata.EntityHandleOrNull(instruction.Operand.Token) is not { Kind: HandleKind.MemberReference } handle) return null;
        var member = metadata.GetMemberReference((MemberReferenceHandle)handle);
        if (member.Parent.Kind != HandleKind.TypeSpecification) return null;
        var name = metadata.GetString(member.Name);
        if (name is not (".ctor" or "Set" or "Get" or "Address")) return null;
        var array = TokenResolver.TypeOf(ctx.OwnerAssembly, member.Parent, ctx.Formatter, ctx.Inst);
        if (array.Source != TypeSource.Other || array.Args is not [var element] || !array.Display.EndsWith(",]", StringComparison.Ordinal))
            return null;
        int rank = array.Display.Length - array.Display.LastIndexOf('[') - 1;
        var sig = member.DecodeMethodSignature(ctx.Formatter, ctx.Inst);
        if (create != (name == ".ctor") || !sig.Header.IsInstance ||
            sig.ParameterTypes.Length != rank + (name == "Set" ? 1 : 0) ||
            sig.ParameterTypes.Take(rank).Any(t => t.Display != "int32") ||
            (name == "Set" && sig.ParameterTypes[^1].Display != element.Display) ||
            sig.ReturnType.Display != (name == "Get" ? element.Display : name == "Address" ? element.Display + "&" : "void"))
            return ctx.Error(DiagnosticIds.UnsupportedIL, $"Unsupported array signature {array.Display}::{name}.");
        var slots = new int[sig.ParameterTypes.Length + (create ? 0 : 1)];
        for (int i = slots.Length - 1; i >= 0; i--)
            if (!ctx.TryPop(instruction, out slots[i], out _)) return false;
        var op = name switch
        {
            ".ctor" => RuntimeOp.RectangularArray,
            "Set" => RuntimeOp.RectangularSet,
            "Address" => RuntimeOp.RectangularAddress,
            _ => RuntimeOp.RectangularGet
        };
        var type = create ? array : sig.ReturnType;
        bool isStruct = TypePlan.IsStructType(ctx.Set, element, ctx.Formatter);
        StackType? result = name == "Set" ? null : name == "Address" ? StackType.ManagedRef :
            name == "Get" && isStruct ? StackType.ValueType : StackTypeOf(type);
        string? factory = null;
        var tag = TypePlan.RuntimeTypeTag(element);
        if (create && TypedArrayConstructor(tag) == null && isStruct &&
            TypePlan.TryResolve(ctx.Set, ctx.OwnerAssembly, element, out var assembly, out var definition))
            factory = TypePlan.InternalTypeJsName(assembly, definition, element.Args);
        ctx.Ops.Add(new IrRuntimeCall(result.HasValue ?
            ctx.Push(result.Value, type.Display == "float32", name == "Get" && isStruct, exactType: type) : null, result, op, [.. slots])
            { ElementTag = tag, StructFactory = factory });
        return true;
    }
}
