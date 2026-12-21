namespace Disguiser.Cil.Diagnostics;

public enum DiagnosticSeverity
{
    Warning,
    Error,
}

public sealed record Diagnostic(string Id, DiagnosticSeverity Severity, string Message)
{
    public override string ToString() => $"{Id}: {(Severity == DiagnosticSeverity.Error ? "error" : "warning")} {Message}";
}

public static class DiagnosticIds
{
    public const string ModuleWithoutPath = "DSG0001";
    public const string ModuleNotStaticClass = "DSG0002";
    public const string DuplicateModulePath = "DSG0003";
    public const string InvalidIL = "DSG0004";
    public const string NoModules = "DSG0005";
    public const string UndecodableAttribute = "DSG0006";
    public const string ExportedGenericMethod = "DSG0007";
    public const string ExportedMethodOverload = "DSG0008";
    public const string UnmappedApi = "DSG0009";
    public const string UnsupportedIL = "DSG0010";
    public const string UnsupportedGenericExport = "DSG0011";
    public const string SyncCycleCctorTdz = "DSG0012";
    public const string TlaInCycle = "DSG0013";
}
