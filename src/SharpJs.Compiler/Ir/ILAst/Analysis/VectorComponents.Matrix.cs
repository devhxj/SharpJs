using System.Numerics;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class VectorComponents
{
    /// <summary>一个矩阵分量来自浮点参数、向量字段或已验证的常数。</summary>
    internal readonly record struct Component(int Argument, BinaryField? Field = null, float Constant = 0);
    internal Component[]? Elements { get; private set; }

    // 只承认 CoreLib 内从 this 到同一存储的引用转换。取址或转回标量布局时都不允许调用用户代码。
    private BinaryStorage? MatrixAlias(BoundOperation instruction, bool read)
    {
        if (instruction is not BoundCall { Target: IrInstanceCallTarget
                { IsVirtual: false, ReceiverIsValueType: true } alias, DispatchSlot: null } ||
            alias.Assembly != image || !image.TryFindType(typeof(Matrix3x2).FullName!, out var matrix) ||
            facts.CoreBody(image, alias.Handle) is not { } body ||
            body is not [BoundMakeRef { Target: IrThisReferenceTarget }, .., BoundCall { Target: IrBoundCallTarget
                { Binding.SelfHosted.IsBuiltIn: true, Binding.ExtraArguments.Payload: ImportPayload.ReferenceStorage,
                    Storage: [var input, var output] } }] ||
            (read ? body is not [_, BoundCall { Target: IrInlineCallTarget { Template.IsIdentity: true } }, _]
                  : body.Length != 2)) return null;
        var (values, rows) = read ? (input, output) : (output, input);
        if (values.Type.Owner != image || values.Type.Handle != matrix || !PackedSingles(values, 6) ||
            rows.Type.Owner != image || rows.Type.Handle is not { Kind: HandleKind.TypeDefinition } impl ||
            image.Metadata.GetTypeDefinition((TypeDefinitionHandle)impl).GetDeclaringType() != matrix ||
            rows.Size != values.Size || rows.Fields.Length != 3 || layout.Fields.Length != 2 ||
            image.Metadata.GetMethodDefinition(alias.Handle).GetDeclaringType() != input.Type.Handle) return null;
        for (int i = 0; i < rows.Fields.Length; i++)
            if (rows.Fields[i].Offset != i * layout.Size || rows.Fields[i].Storage.Type.Handle != owner ||
                rows.Fields[i].Storage.Type.Owner != image) return null;
        Matrix = values;
        return rows;
    }

    internal Operation IdentifyMatrix(VerifiedOperationList body)
    {
        if (body is not [.., BoundMakeRef { Target: IrLocalReferenceTarget { Index: var slot } }, var convert,
            BoundLoadIndirect { Type: StackType.ValueType }] || MatrixAlias(convert, read: false) is not { } rows)
            return Operation.None;
        if (body is [BoundMakeRef { Target: IrParameterReferenceTarget { Index: 0 } }, var left, BoundStoreLocal { Index: 0 },
                     BoundMakeRef { Target: IrParameterReferenceTarget { Index: 1 } }, var right, BoundStoreLocal { Index: 1 }, ..])
            return slot == 2 && MatrixAlias(left, true)?.Type == rows.Type && MatrixAlias(right, true)?.Type == rows.Type &&
                Product(body, rows) ? Operation.MatrixMultiply : Operation.None;

        // 只接受三次完整的行写入，保留传入向量、参数广播及单位向量实际使用的分量。
        var fields = new List<Component>();
        int index = 0;
        foreach (var row in rows.Fields)
        {
            if (index >= body.Length - 3 || body[index++] is not BoundMakeRef
                { Target: IrLocalReferenceTarget { Index: var target } } || target != slot) return Operation.None;
            int first = index;
            while (index < body.Length - 3 && body[index] is not BoundStoreField) index++;
            if (body[index] is not BoundStoreField store || store.FieldJsName != row.Name ||
                !ReadComponents(body, first, index, fields)) return Operation.None;
            index++;
        }
        if (index != body.Length - 3 || fields.Count != Matrix!.Fields.Length) return Operation.None;
        Elements = [.. fields];
        return Operation.MatrixCreate;
    }

    private bool ReadComponents(VerifiedOperationList body, int start, int end, List<Component> fields)
    {
        if (end - start == 1 && body[start] is BoundLoadArg { Type: StackType.ValueType } row)
        {
            foreach (var field in layout.Fields) fields.Add(new(row.Index, field));
            return true;
        }
        if (end <= start || Target(body[end - 1], owner) is not { Instance.IsEmpty: true } call ||
            facts.CoreBody(image, call.Handle) is not { } method) return false;
        if (end == start + 1 && method is [BoundMakeRef { Target: IrLocalReferenceTarget { Index: 0 } },
            BoundInitObj { IsRefCell: true } init, BoundLoadLocal { Index: 0 }] && init.TypeKey == call.TypeKey)
        {
            fields.Add(new(-1));
            fields.Add(new(-1));
            return true;
        }
        // 仅检查工厂的实际分量来源，不展开任意嵌套调用。
        var operation = Identify(method);
        switch (operation)
        {
            case Operation.UnitX or Operation.UnitY when end == start + 1:
                bool unitX = operation == Operation.UnitX;
                fields.Add(new(-1, Constant: unitX ? 1 : 0));
                fields.Add(new(-1, Constant: unitX ? 0 : 1));
                return true;
            case Operation.Scalar when end == start + 2 && body[start] is BoundLoadArg { Type: StackType.Float64 } scalar:
                fields.Add(new(scalar.Index));
                fields.Add(new(-1));
                return true;
            case Operation.Create when end == start + 3:
                for (int i = start; i < end - 1; i++)
                    if (body[i] is BoundLoadArg { Type: StackType.Float64 } arg) fields.Add(new(arg.Index));
                    else if (body[i] is BoundLoadConst { Value: float constant }) fields.Add(new(-1, Constant: constant));
                    else return false;
                return true;
            default:
                return false;
        }
    }

    private bool Product(VerifiedOperationList body, BinaryStorage rows)
    {
        if (body.Length != 33 || !image.TryFindType(typeof(Matrix3x2).FullName!, out var matrix)) return false;
        for (int row = 0; row < 3; row++)
        {
            int start = 6 + row * 8;
            string name = rows.Fields[row].Name;
            if (body[start] is not BoundMakeRef { Target: IrLocalReferenceTarget { Index: 2 } } ||
                body[start + 1] is not BoundLoadLocal { Index: 0 } ||
                body[start + 2] is not BoundLoadField from || from.FieldJsName != name ||
                !Widen(body[start + 3]) || body[start + 4] is not BoundLoadLocal { Index: 1 } ||
                Target(body[start + 5], row == 2 ? owner : matrix) is not { Instance.IsEmpty: true } call ||
                facts.CoreBody(image, call.Handle) is not { } transform || !TransformRow(transform, rows, row == 2) ||
                !Narrow(body[start + 6]) || body[start + 7] is not BoundStoreField to || to.FieldJsName != name)
                return false;
        }
        return true;
    }
}
