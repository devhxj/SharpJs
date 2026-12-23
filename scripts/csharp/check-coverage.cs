using System.Globalization;
using System.Xml.Linq;

const double MinimumLineRate = 0.95;
const double MinimumBranchRate = 0.95;
const string TargetPackage = "SharpJs.Compiler";

var reportPath = args.Length == 1
    ? args[0]
    : throw new InvalidOperationException("Usage: dotnet run --file scripts/csharp/check-coverage.cs -- <coverage.cobertura.xml>");
var root = XDocument.Load(reportPath).Root
    ?? throw new InvalidOperationException($"Coverage report has no root element: {reportPath}");
var packages = root.Element("packages")?.Elements("package").ToList() ?? [];
var target = packages.SingleOrDefault(static p => (string?)p.Attribute("name") == TargetPackage)
    ?? throw new InvalidOperationException($"Coverage report does not contain package '{TargetPackage}'.");
var lineRate = ReadRate(target, "line-rate");
var branchRate = ReadRate(target, "branch-rate");

Console.WriteLine(
    $"SharpJs.Compiler coverage: line {lineRate:P2}, branch {branchRate:P2}");
if (lineRate < MinimumLineRate || branchRate < MinimumBranchRate)
{
    Console.Error.WriteLine(
        $"Coverage gate failed: require line >= {MinimumLineRate:P0} and branch >= {MinimumBranchRate:P0}.");
    Environment.ExitCode = 1;
    return 1;
}
return 0;

static double ReadRate(XElement package, string attribute)
{
    var text = (string?)package.Attribute(attribute)
        ?? throw new InvalidOperationException($"Coverage package is missing '{attribute}'.");
    if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) ||
        !double.IsFinite(rate) || rate is < 0 or > 1)
        throw new InvalidOperationException($"Invalid coverage rate '{attribute}': {text}");
    return rate;
}
