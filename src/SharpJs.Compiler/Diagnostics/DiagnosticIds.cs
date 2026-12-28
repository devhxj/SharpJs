namespace SharpJs.Compiler.Diagnostics;

/// <summary>编译器和 IDE 共享的诊断编号。分析器仅引用源码，避免把编译器依赖加载到 IDE。</summary>
#if NETSTANDARD2_0
internal
#else
public
#endif
static class DiagnosticIds
{
    public const string ModuleWithoutPath = "SJS0001";
    public const string ModuleNotStaticClass = "SJS0002";
    public const string DuplicateModulePath = "SJS0003";
    public const string InvalidIL = "SJS0004";
    public const string NoModules = "SJS0005";
    public const string UndecodableAttribute = "SJS0006";
    public const string ExportedGenericMethod = "SJS0007";
    public const string ExportedMethodOverload = "SJS0008";
    public const string UnmappedApi = "SJS0009";
    public const string UnsupportedIL = "SJS0010";
    public const string UnsupportedGenericExport = "SJS0011";
    public const string SyncCycleCctorTdz = "SJS0012";
    public const string TlaInCycle = "SJS0013";
    public const string InvalidContractArgument = "SJS0014";
    public const string InvalidInlineTemplate = "SJS0015";
    public const string InvalidDebugSymbols = "SJS0016";
    public const string MissingRejectNote = "SJS0017";
}
