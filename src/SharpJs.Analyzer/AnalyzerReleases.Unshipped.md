; Unshipped analyzer releases
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
SJS0001 | SharpJs | Error | ESModule missing or empty output path
SJS0002 | SharpJs | Error | ESModule applied to non-static class
SJS0003 | SharpJs | Error | Duplicate ESModule output path
SJS0007 | SharpJs | Warning | Exported generic method on ESModule class
SJS0008 | SharpJs | Error | Exported method overload or name collision on ESModule class
SJS0009 | SharpJs | Error | Call to JSImport or blocking-over-async API inside ESModule class
SJS0014 | SharpJs | Error | Missing contract argument or invalid module alias
SJS0015 | SharpJs | Error | Invalid ES2022 inline expression or argument placeholder
