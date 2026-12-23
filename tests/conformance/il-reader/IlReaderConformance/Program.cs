using System.Globalization;
using System.ComponentModel;

namespace IlReaderConformance;

internal static class Program
{
    public static int Main(string[] args)
    {
        var files = args.Where(arg => !arg.StartsWith("--", StringComparison.Ordinal)).ToList();
        var verbose = args.Contains("--verbose", StringComparer.Ordinal);
        var show = args.FirstOrDefault(arg => arg.StartsWith("--show=", StringComparison.Ordinal)) is { } showArgument
            ? int.Parse(showArgument["--show=".Length..], CultureInfo.InvariantCulture)
            : 12;
        var ildasm = args.FirstOrDefault(arg => arg.StartsWith("--ildasm=", StringComparison.Ordinal))?["--ildasm=".Length..] ?? Ildasm.Locate();

        if (files.Count == 0 || ildasm is null)
        {
            Console.Error.WriteLine("usage: IlReaderConformance [--verbose] [--show=<n>] [--ildasm=<path>] <dll>...");
            if (ildasm is null) Console.Error.WriteLine("Microsoft ildasm was not found. Rebuild or supply --ildasm=<path> or ILDASM.");
            return 2;
        }

        var totals = new Totals();
        foreach (var file in files)
        {
            Outcome outcome;
            try
            {
                outcome = ConformanceRun.Run(Path.GetFullPath(file), ildasm);
            }
            catch (Exception e) when (e is IOException or InvalidOperationException or Win32Exception or BadImageFormatException)
            {
                Console.Error.WriteLine($"error: {file}: {e.Message}");
                return 2;
            }
            Console.WriteLine(outcome.Summary());
            totals.Add(outcome);
            if (!verbose) continue;
            foreach (var problem in outcome.Problems.Take(show)) Console.WriteLine("  problem: " + problem);
            if (outcome.Problems.Count > show) Console.WriteLine($"  ... {outcome.Problems.Count - show} more problems");
            foreach (var problem in outcome.IlSpyProblems.Take(show)) Console.WriteLine("  ilspy problem: " + problem);
            if (outcome.IlSpyProblems.Count > show) Console.WriteLine($"  ... {outcome.IlSpyProblems.Count - show} more ilspy problems");
            foreach (var pair in unverifiedPairs(outcome)) Console.WriteLine($"  unverified operand: {pair.Key} x{pair.Value}");
        }

        Console.WriteLine($"TOTAL files={files.Count} methods={totals.Methods} instructions={totals.Instructions} exceptionRegions={totals.Regions} problems={totals.Problems} unverified={totals.Unverified} ilspyProblems={totals.IlSpyProblems}");
        return totals.Problems == 0 && totals.Unverified == 0 && totals.IlSpyProblems == 0 ? 0 : 1;
    }

    private static IEnumerable<KeyValuePair<string, int>> unverifiedPairs(Outcome outcome) => outcome.Unverified.OrderBy(pair => pair.Key, StringComparer.Ordinal);
}
