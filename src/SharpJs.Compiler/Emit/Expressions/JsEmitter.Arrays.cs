using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        private List<(TypeInfo Element, FunctionDeclaration Function)>? _arrayFactories;

        /// <summary>同一模块内按闭合元数据身份复用数组工厂。函数声明可提升，工厂只在收到长度时分配。</summary>
        internal Identifier ArrayFactory(IrArrayLayout layout)
        {
            _arrayFactories ??= [];
            foreach (var (element, function) in _arrayFactories)
                if (FrameworkTypeInfo.SameType(set, set.Main, element, layout.Element))
                    return new Identifier(function.Id!.Name);
            var name = ReserveDeclaration("$array$" + JsNaming.EscapeIdentifier(layout.Element.Display));
            var allocation = RenderArray(this, layout, [new Identifier("$length")]);
            _arrayFactories.Add((layout.Element, FunctionOf(name, ["$length"], BodyOf([new ReturnStatement(allocation)]))));
            return new Identifier(name);
        }

        internal void WriteArrayFactories(ModuleDocument.Builder output)
        {
            if (_arrayFactories == null) return;
            foreach (var (_, function) in _arrayFactories)
            {
                output.BlankLine();
                output.Add(function);
            }
        }
    }

    /// <summary>直接分配和传给自举方法的长度工厂从同一布局构造数组。只在实际分配时初始化元素。</summary>
    private static Expression RenderArray(ModuleScope imports, IrArrayLayout layout, IReadOnlyList<Expression> dimensions)
    {
        Expression ctor = layout.TypedArrayCtor is { } name ? new Identifier(name) : Null();
        // 每个元素按声明独立构造。没有 JS 类的值也复用隐式字段和局部的默认值工厂。
        Expression factory = layout.ElementDefault is { } element
            ? new ArrowFunctionExpression(NodeList.Empty<Node>(), imports.Initializer(element), true, false) : Null();
        Expression[] allocation = dimensions.Count == 1 ? [ctor, dimensions[0], Literal(layout.ElemTypeTag), factory]
            : [Literal(layout.ElemTypeTag), new ArrayExpression(NodeList.From<Expression?>(dimensions)), ctor, factory];
        if (layout.NativeElement is { } native)
            allocation = native.IsValueType
                ? [.. allocation, Null(), ExprBoolean(true)]
                : [.. allocation, HostElementConstructor(native.Constructor)];
        var array = imports.RuntimeCall(IrArrayLayout.Allocation(dimensions.Count), allocation);
        if (!layout.NeedsTags) return array;
        if (layout.ElementBox != null)
            return imports.RuntimeCall(RuntimeOp.TagArray, array, Null(),
                layout.ElementBox is IrBuilder.EnumDescriptor table ? imports.EnumTable(table) : Literal((string)layout.ElementBox));
        return imports.RuntimeCall(RuntimeOp.TagArray, array,
            new ArrayExpression(NodeList.From<Expression?>(layout.CovariantTags.Select(t => (Expression?)Literal(t)).ToArray())));
    }
}
