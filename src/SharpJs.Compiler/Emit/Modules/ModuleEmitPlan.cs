using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>字段的公开性和可写性分别决定声明、setter 名称预留及跨模块值复制。</summary>
    private sealed record FieldPlan(string RawName, string JsName, TypeInfo Type, MarshalSpec Marshal,
        bool IsPublic, bool IsReadOnly, Expression? Literal, bool IsStruct)
    {
        public bool IsLiteral => Literal is not null;
        public bool Writable => !IsReadOnly && !IsLiteral;
        public string SetterName => JsNaming.SetterName(RawName);
    }

    /// <summary>规划阶段固定字段和方法顺序，JS 与声明共享这一顺序。初始化器读边交给模块图检查。</summary>
    private sealed record ModuleEmitPlan(
        string ModulePath,
        List<FieldPlan> Fields,
        List<(IrMethod Ir, bool IsExport)> Methods,
        IrMethod? Cctor,
        ModuleScope Imports,
        HashSet<string> CctorFieldReads,
        bool HasTopLevelAwait,
        bool IsEntry = false,
        bool ConstructsDefault = false)
    {
        public List<Statement> Classes { get; } = [];
        public List<Statement> StaticDefaults { get; } = [];
        public List<Statement> TypeInitializers { get; } = [];
        // 仅分配 null 或数值零的静态存储不会执行用户代码。需要工厂或布局的默认值则可能抛出或观察状态。
        public bool HasInitializer => Cctor != null || HasTopLevelAwait || ConstructsDefault;
    }
}
