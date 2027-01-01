#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:include interop/PreviewServer.cs

if (args is not ([] or ["--port", _])) throw new ArgumentException("Expected optional --port <number>.");
int port = args.Length == 0 ? 8128 : int.Parse(args[1]);
if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
string directory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
await using var app = PreviewServer.Create(directory, port, requireBoth: false);
await app.RunAsync();
