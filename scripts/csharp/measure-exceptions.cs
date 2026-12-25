#!/usr/bin/env dotnet
#:project ../../src/SharpJs.NodeHost/SharpJs.NodeHost.csproj
#:include ToolingContract.cs
#:property CETCompat=false
#:property PublishAot=false
using System.Text.Json;
using SharpJs.NodeHost;
using SharpJs.Tooling;

// Run one or more versions of the same exceptions corpus in the same Node environment.
// Timed rounds alternate their order to reduce bias from warm-up and scheduling.
var modules = args.Length == 0
    ? [Path.Combine(ToolingContract.DifferentialPaths.SharpJsCase("exceptions"), "exceptions.js")]
    : args;
var urls = modules.Select(path =>
{
    if (!File.Exists(path)) throw new FileNotFoundException("Run the differential corpus first.", path);
    return new Uri(Path.GetFullPath(path)).AbsoluteUri;
}).ToArray();
var run = await NodeHostClient.EvalModuleAsync(Environment.CurrentDirectory, $$"""
    const urls = {{JsonSerializer.Serialize(urls)}};
    const modules = await Promise.all(urls.map(url => import(url)));
    const rounds = 21;
    console.log(process.version, "rounds", rounds);
    function measure(name, iterations, apply, expected) {
      const samples = modules.map(() => []);
      for (let r = -5; r < rounds; r++) {
        for (let k = 0; k < modules.length; k++) {
          const index = (r & 1) ? modules.length - k - 1 : k;
          const module = modules[index];
          let matched = 0;
          const start = performance.now();
          for (let i = 0; i < iterations; i++)
            if (apply(module, i) === expected[i & 1]) matched++;
          const elapsed = performance.now() - start;
          if (matched !== iterations) throw Error(name + " result mismatch for " + urls[index]);
          if (r >= 0) samples[index].push(elapsed);
        }
      }
      samples.forEach((times, index) => {
        times.sort((a, b) => a - b);
        console.log(index, name, iterations, "min/median/max ms",
          [times[0], times[rounds >> 1], times[rounds - 1]].map(x => x.toFixed(3)).join("/"));
      });
    }
    measure("normal", 100000, m => m.CatchAll(false), ["ok", "ok"]);
    measure("typed throw", 5000, m => m.CatchTyped(2), ["inv:inv-op", "inv:inv-op"]);
    measure("finally", 50000, (m, i) => m.FinallyOnNormalAndReturn(!!(i & 1)), ["N:TMF", "R:TF"]);
    """);
if (run.ExitCode != 0) throw new InvalidOperationException(run.Stderr);
Console.Write(run.Stdout);
