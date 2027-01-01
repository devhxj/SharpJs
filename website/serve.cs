#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:include Preview.cs

if (args is not ([] or ["--port", _])) throw new ArgumentException("Expected optional --port <number>.");
int port = args.Length == 0 ? 8126 : int.Parse(args[1]);
if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));
await using var app = Preview.Create(port);
Console.WriteLine($"SharpJs  http://127.0.0.1:{port}/SharpJs/");
await app.RunAsync();
