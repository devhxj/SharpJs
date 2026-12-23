using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace IlReaderConformance;

internal sealed record Outcome(
    string File,
    int ReaderBodies,
    int IldasmBodies,
    int ComparedMethods,
    int Instructions,
    int Regions,
    List<string> Problems,
    Dictionary<string, int> Unverified,
    List<string> IlSpyProblems)
{
    public string Summary() =>
        $"{Path.GetFileName(File)}: methods reader={ReaderBodies} ildasm={IldasmBodies} compared={ComparedMethods} instructions={Instructions} exceptionRegions={Regions} | ildasm problems={Problems.Count} unverified={Unverified.Values.Sum()} | ilspy problems={IlSpyProblems.Count}";
}

internal sealed class Totals
{
    public int Methods, Instructions, Regions, Problems, Unverified, IlSpyProblems;

    public void Add(Outcome outcome)
    {
        Methods += outcome.ComparedMethods;
        Instructions += outcome.Instructions;
        Regions += outcome.Regions;
        Problems += outcome.Problems.Count;
        Unverified += outcome.Unverified.Values.Sum();
        IlSpyProblems += outcome.IlSpyProblems.Count;
    }
}

/// <summary>
/// GOAL §10.2: every method body of the input is decoded by the compiler's reader and checked against both oracles,
/// ildasm (parsed text) and ILSpy's disassembler (structural).
/// </summary>
internal static class ConformanceRun
{
    public static Outcome Run(string path, string ildasmPath)
    {
        var ildasm = IldasmParser.Parse(Ildasm.Disassemble(ildasmPath, path));
        var ilspy = IlSpyOracle.Decode(path);
        using var set = AssemblySet.Open(path);
        var assembly = set.Main;
        var formatter = new TypeNameFormatter(set);
        var problems = new List<string>();
        var ilspyProblems = new List<string>();
        var unverified = new Dictionary<string, int>(StringComparer.Ordinal);
        var compared = 0;
        var instructions = 0;
        var regions = 0;
        var decoded = new HashSet<int>();

        foreach (var handle in assembly.Metadata.MethodDefinitions)
        {
            var method = assembly.Metadata.GetMethodDefinition(handle);
            if (method.RelativeVirtualAddress == 0) continue;
            var token = MetadataTokens.GetToken(handle);
            decoded.Add(token);
            var label = $"{token:X8} {assembly.MethodDisplayName(handle, formatter, Instantiation.Empty)}";
            IlMethodBody ours;
            try
            {
                ours = IlReader.Read(assembly.PE.GetMethodBody(method.RelativeVirtualAddress));
            }
            catch (Exception exception) when (exception is BadImageFormatException or IlFormatException)
            {
                problems.Add($"{label}: reader failed: {exception.Message}");
                continue;
            }

            // A missing ildasm token must not suppress independent ILSpy checks.
            if (ilspy.TryGetValue(token, out var body)) IlSpyOracle.Compare(label, ours, body, assembly.Metadata, ilspyProblems);
            else ilspyProblems.Add($"{label}: ilspy decodes no body");

            if (!ildasm.TryGetValue(token, out var theirs))
            {
                problems.Add($"{label}: ildasm lists no body");
                continue;
            }

            compared++;
            instructions += ours.Instructions.Length;
            regions += ours.ExceptionRegions.Length;
            MethodComparer.Compare(label, ours, theirs, problems, unverified);
        }

        foreach (var token in ildasm.Keys.Where(token => !decoded.Contains(token)))
            problems.Add($"{token:X8}: ildasm lists a body the reader did not decode");
        foreach (var token in ilspy.Keys.Where(token => !decoded.Contains(token)))
            ilspyProblems.Add($"{token:X8}: ilspy decodes a body the reader did not decode");

        return new Outcome(path, decoded.Count, ildasm.Count, compared, instructions, regions, problems, unverified, ilspyProblems);
    }
}
