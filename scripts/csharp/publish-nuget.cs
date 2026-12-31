#!/usr/bin/env dotnet

using System.Diagnostics;

var options = PublishNuGetOptions.Parse(args);
var repoRoot = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(repoRoot, "SharpJs.slnx")))
{
    throw new InvalidOperationException("Run this script from the SharpJs repository root.");
}

var outputDirectory = Path.GetFullPath(options.OutputDirectory, repoRoot);
Directory.CreateDirectory(outputDirectory);

var packages = new[]
{
    (Id: "SharpJs.Web", Project: Path.Combine(repoRoot, "src", "SharpJs.Web", "SharpJs.Web.csproj")),
    (Id: "SharpJs.Sdk", Project: Path.Combine(repoRoot, "src", "SharpJs.Sdk", "SharpJs.Sdk.csproj"))
};

var packedFiles = new List<FileInfo>(packages.Length);
foreach (var package in packages)
{
    var packArgs = new List<string>
    {
        "pack",
        package.Project,
        "-c", options.Configuration,
        "-o", outputDirectory,
        "-v", "minimal",
        "/nr:false"
    };

    if (!string.IsNullOrWhiteSpace(options.PackageVersion))
    {
        packArgs.Add("-p:MinVerVersionOverride=" + options.PackageVersion);
    }

    if (options.NoBuild)
    {
        packArgs.Add("--no-build");
    }

    await RunDotNetAsync(packArgs, repoRoot);

    var nupkg = new DirectoryInfo(outputDirectory)
        .EnumerateFiles($"{package.Id}.*.nupkg", SearchOption.TopDirectoryOnly)
        .Where(static file => !file.Name.EndsWith(".snupkg", StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(static file => file.LastWriteTimeUtc)
        .FirstOrDefault()
        ?? throw new InvalidOperationException($"Packed package '{package.Id}' was not found under '{outputDirectory}'.");

    packedFiles.Add(nupkg);
    Console.WriteLine("Packed package: " + nupkg.FullName);
}

if (options.SkipPush)
{
    Console.WriteLine("SkipPush set. Packages were not pushed.");
    return;
}

if (string.IsNullOrWhiteSpace(options.ApiKey))
{
    throw new InvalidOperationException(
        "Package push requires an explicit --api-key. The repository release workflow uses NuGet trusted publishing.");
}

foreach (var file in packedFiles)
{
    await RunDotNetAsync(
        [
            "nuget", "push", file.FullName,
            "--source", options.Source,
            "--api-key", options.ApiKey,
            "--skip-duplicate"
        ],
        repoRoot);
    Console.WriteLine("Published package: " + file.FullName);
}

static async Task RunDotNetAsync(IEnumerable<string> arguments, string workingDirectory)
{
    var startInfo = new ProcessStartInfo("dotnet")
    {
        WorkingDirectory = workingDirectory,
        UseShellExecute = false
    };
    foreach (var argument in arguments)
    {
        startInfo.ArgumentList.Add(argument);
    }

    using var process = Process.Start(startInfo)
        ?? throw new InvalidOperationException("Failed to start dotnet.");
    await process.WaitForExitAsync();
    if (process.ExitCode != 0)
    {
        throw new InvalidOperationException($"dotnet {string.Join(" ", arguments)} exited with code {process.ExitCode}.");
    }
}

internal sealed class PublishNuGetOptions
{
    public string Configuration { get; init; } = "Release";
    public string OutputDirectory { get; init; } = "artifacts/packages";
    public string? PackageVersion { get; init; }
    public bool NoBuild { get; init; }
    public bool SkipPush { get; init; }
    public string Source { get; init; } = "https://api.nuget.org/v3/index.json";
    public string? ApiKey { get; init; }

    public static PublishNuGetOptions Parse(string[] arguments)
    {
        var configuration = "Release";
        var outputDirectory = "artifacts/packages";
        string? packageVersion = null;
        var noBuild = false;
        var skipPush = false;
        var source = "https://api.nuget.org/v3/index.json";
        string? apiKey = null;

        for (var index = 0; index < arguments.Length; index++)
        {
            switch (arguments[index])
            {
                case "--configuration":
                    configuration = ReadValue(arguments, ref index, "--configuration");
                    break;
                case "--output-directory":
                    outputDirectory = ReadValue(arguments, ref index, "--output-directory");
                    break;
                case "--package-version":
                    packageVersion = ReadValue(arguments, ref index, "--package-version");
                    break;
                case "--no-build":
                    noBuild = true;
                    break;
                case "--skip-push":
                    skipPush = true;
                    break;
                case "--source":
                    source = ReadValue(arguments, ref index, "--source");
                    break;
                case "--api-key":
                    apiKey = ReadValue(arguments, ref index, "--api-key");
                    break;
                default:
                    throw new ArgumentException($"Unknown argument: {arguments[index]}");
            }
        }

        return new PublishNuGetOptions
        {
            Configuration = configuration,
            OutputDirectory = outputDirectory,
            PackageVersion = packageVersion,
            NoBuild = noBuild,
            SkipPush = skipPush,
            Source = source,
            ApiKey = apiKey
        };
    }

    private static string ReadValue(string[] arguments, ref int index, string optionName)
    {
        if (index + 1 >= arguments.Length || string.IsNullOrWhiteSpace(arguments[index + 1]))
        {
            throw new ArgumentException($"Missing value for {optionName}.");
        }

        index++;
        return arguments[index];
    }
}
