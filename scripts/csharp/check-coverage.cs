#!/usr/bin/env dotnet
#:include ToolingContract.cs
using System.Globalization;
using System.Xml.Linq;
using SharpJs.Tooling;

var reportPath = args.Length == 1
    ? args[0]
    : throw new InvalidOperationException("Usage: dotnet run --file scripts/csharp/check-coverage.cs -- <coverage.cobertura.xml>");
var root = XDocument.Load(reportPath).Root
    ?? throw new InvalidOperationException($"Coverage report has no root element: {reportPath}");
var packages = root.Element("packages")?.Elements("package").ToList() ?? [];
var target = packages.SingleOrDefault(static p => (string?)p.Attribute("name") == ToolingContract.CompilerAssemblyName)
    ?? throw new InvalidOperationException($"Coverage report does not contain package '{ToolingContract.CompilerAssemblyName}'.");
var lineRate = ReadRate(target, "line-rate");
var branchRate = ReadRate(target, "branch-rate");

Console.WriteLine(
    $"SharpJs.Compiler coverage: line {lineRate:P2}{Counts("lines")}, branch {branchRate:P2}{Counts("branches")}");
if (lineRate < ToolingContract.Gates.MinimumLineRate || branchRate < ToolingContract.Gates.MinimumBranchRate)
{
    Console.Error.WriteLine(
        $"Coverage gate failed: require line >= {ToolingContract.Gates.MinimumLineRate:P0} and branch >= {ToolingContract.Gates.MinimumBranchRate:P0}.");
    Environment.ExitCode = 1;
    return 1;
}
return 0;

// Cobertura 只在根节点提供命中数。合并报告的总数不能当作单个程序集的分母。
string Counts(string metric) =>
    packages.Count == 1 && root.Attribute($"{metric}-covered") is { } covered && root.Attribute($"{metric}-valid") is { } valid
        ? $" ({covered.Value}/{valid.Value})" : "";

static double ReadRate(XElement package, string attribute)
{
    var text = (string?)package.Attribute(attribute)
        ?? throw new InvalidOperationException($"Coverage package is missing '{attribute}'.");
    if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) ||
        !double.IsFinite(rate) || rate is < 0 or > 1)
        throw new InvalidOperationException($"Invalid coverage rate '{attribute}': {text}");
    return rate;
}
