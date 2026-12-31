using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        private Dictionary<Metadata.TypeInfo, (string Name, BinaryStorage Layout)>? _binaryStorage;

        /// <summary>相同的闭合存储在当前模块只分配一次。工厂在实际读取时才创建托管值。</summary>
        public Identifier StorageDescriptor(BinaryStorage storage)
        {
            _binaryStorage ??= [];
            if (_binaryStorage.TryGetValue(storage.Type, out var existing)) return new Identifier(existing.Name);
            var name = ReserveDeclaration("$layout$" + JsNaming.EscapeIdentifier(storage.Type.Display));
            _binaryStorage.Add(storage.Type, (name, storage));
            return new Identifier(name);
        }

        public void WriteStorageDescriptors(ModuleDocument.Builder output)
        {
            if (_binaryStorage == null) return;
            output.InsertConstants(_binaryStorage.Values.Select(pair =>
                new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                    new VariableDeclarator(new Identifier(pair.Name), Descriptor(pair.Layout, true))))));

            ObjectExpression Descriptor(BinaryStorage layout, bool root)
            {
                var properties = new List<Node> { Property(nameof(BinaryLayout.Size), Integer(layout.Size)) };
                if (layout.Format != null)
                {
                    properties.Add(Property(nameof(BinaryLayout.Format), Literal(layout.Format)));
                    if (layout.Boolean) properties.Add(Property(nameof(BinaryLayout.Boolean), ExprBoolean(true)));
                }
                else
                {
                    if (layout.Tuple) properties.Add(Property(nameof(BinaryLayout.Tuple), ExprBoolean(true)));
                    if (root) properties.Add(Property(nameof(BinaryLayout.Create),
                        new ArrowFunctionExpression(NodeList.Empty<Node>(), Initializer(layout.Type), true, false)));
                    properties.Add(Property(nameof(BinaryLayout.Fields),
                        new ArrayExpression(NodeList.From<Expression?>(layout.Fields.Select(field =>
                            new ObjectExpression(NodeList.From<Node>(
                                Property(nameof(BinaryMember.Name), Literal(field.Name)),
                                Property(nameof(BinaryMember.Offset), Integer(field.Offset)),
                                Property(nameof(BinaryMember.Storage), Descriptor(field.Storage, false)))))))));
                }
                return new ObjectExpression(NodeList.From(properties));
            }

            static ObjectProperty Property(string name, Expression value) =>
                new(PropertyKind.Init, new Identifier(name), value, computed: false, shorthand: false, method: false);
        }
    }
}
