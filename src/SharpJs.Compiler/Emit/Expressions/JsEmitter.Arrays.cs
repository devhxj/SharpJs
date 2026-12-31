using System.Collections.Immutable;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class ModuleScope
    {
        private List<(TypeInfo Element, FunctionDeclaration Function)>? _arrayFactories;

        /// <summary>依赖收集和数组工厂共享本轮闭包的协变关系，避免已缓存的方法冻结过早的类型测试集。</summary>
        internal ImmutableArray<string> ArrayTags(IrArrayLayout layout, int rank)
        {
            if (rank != 1 || layout.NativeElement != null) return [];
            if (requirements.VectorTags.TryGetValue(layout.Element, out var tags)) return tags;
            return requirements.VectorTags[layout.Element] = IrBuilder.CovariantArrayTags(set, formatter,
                frontend.Session.Shapes, requirements.TypeTests, layout.Element);
        }

        /// <summary>同一模块内按闭合元数据身份复用数组工厂。函数声明可提升，工厂只在收到长度时分配。</summary>
        internal Identifier ArrayFactory(IrArrayLayout layout)
        {
            _arrayFactories ??= [];
            foreach (var (element, function) in _arrayFactories)
                if (FrameworkTypeInfo.SameType(set, set.Main, element, layout.Element))
                    return new Identifier(function.Id!.Name);
            var name = ReserveDeclaration("$array$" + JsNaming.EscapeIdentifier(layout.Element.Display));
            var length = new JsNameScope(Reserved).AllocateNumbered("$length");
            var allocation = RenderArray(this, layout, [new Identifier(length)]);
            _arrayFactories.Add((layout.Element, FunctionOf(name, [length], BodyOf([new ReturnStatement(allocation)]))));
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
    private static Expression RenderArray(ModuleScope imports, IrArrayLayout layout, IReadOnlyList<Expression> dimensions,
        ArrayExpression? elements = null)
    {
        Expression ctor = layout.TypedArrayCtor is { } name ? Global(name) : Null();
        if (imports.UsesWorkers && layout.TypedArrayCtor != null)
            ctor = imports.RuntimeCall(RuntimeOp.WorkerVectorConstructor, ctor);
        // 每个元素按声明独立构造。没有 JS 类的值也复用隐式字段和局部的默认值工厂。
        Expression initializer = layout.ElementDefault is { } element
            ? new ArrowFunctionExpression(NodeList.Empty<Node>(), imports.Initializer(element), true, false) : (Expression?)elements ?? Null();
        Expression[] allocation = dimensions.Count == 1 ? [ctor, dimensions[0], Literal(layout.ElemTypeTag), initializer]
            : [Literal(layout.ElemTypeTag), new ArrayExpression(NodeList.From<Expression?>(dimensions)), ctor, initializer];
        if (layout.Storage.RequiresByteConversion)
            allocation = [.. allocation, Literal(layout.Storage.MemoryFormat)];
        else if (layout.NativeElement is { } native)
            allocation = native.IsValueType
                ? [.. allocation, Null(), Null(), ExprBoolean(true)]
                : [.. allocation, Null(), HostElementConstructor(native.Constructor)];
        else if (imports.PrimitiveSources(layout.ElemTypeTag) is { } sources)
            allocation = [.. allocation, Null(), Null(), ExprBoolean(false), sources];
        var array = imports.RuntimeCall(IrArrayLayout.Allocation(dimensions.Count), allocation);
        var conversions = imports.ArrayTags(layout, dimensions.Count);
        if (conversions.IsEmpty && layout.ElementBox == null) return array;
        Expression tags = conversions.IsEmpty ? Null() :
            new ArrayExpression(NodeList.From<Expression?>(conversions.Select(t => (Expression?)Literal(t)).ToArray()));
        return layout.ElementBox == null
            ? imports.RuntimeCall(RuntimeOp.TagArray, array, tags)
            : imports.RuntimeCall(RuntimeOp.TagArray, array, tags,
                layout.ElementBox is IrBuilder.EnumDescriptor table ? imports.EnumTable(table) : Literal((string)layout.ElementBox));
    }
}
