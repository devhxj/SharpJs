using System.Text;
using System.Text.Encodings.Web;
using Microsoft.JavaScript.NodeApi;
using Microsoft.JavaScript.NodeApi.Interop;
using Microsoft.JavaScript.NodeApi.Runtime;

namespace SharpJs.NodeHost;

public sealed record NodeExecutionResult(int ExitCode, string Stdout, string Stderr);

/// <summary>
/// Executes ES modules in-process using embedded Microsoft LibNode 26 (no system <c>node</c> binary required).
/// Windows executables hosting this library in-process must set <c>&lt;CETCompat&gt;false&lt;/CETCompat&gt;</c>.
/// </summary>
public static class NodeHostClient
{
    private static readonly Lazy<NodeEmbeddingPlatform> Platform = new(() =>
    {
        var platform = new NodeEmbeddingPlatform(OperatingSystem.IsLinux()
            ? new NodeEmbeddingPlatformSettings
            {
                LibNodePath = LinuxLibNodeLoader.Load(),
                // Preserve the host's descriptors and CoreCLR's signal handling,
                // including SIGSEGV for managed implicit null checks.
                PlatformFlags = NodejsRuntime.NodeEmbeddingPlatformFlags.EnableStdioInheritance |
                    NodejsRuntime.NodeEmbeddingPlatformFlags.NoDefaultSignalHandling,
            }
            : null);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => platform.Dispose();
        return platform;
    });

    private static string _linuxProcessTitle = AppDomain.CurrentDomain.FriendlyName;

    public static NodeExecutionResult RunFile(string scriptPath, string? workingDirectory = null)
        => RunFileAsync(scriptPath, workingDirectory, CancellationToken.None).GetAwaiter().GetResult();

    public static Task<NodeExecutionResult> RunFileAsync(
        string scriptPath,
        string? workingDirectory = null,
        CancellationToken cancellationToken = default)
    {
        var fullScript = Path.GetFullPath(scriptPath);
        if (!File.Exists(fullScript))
            throw new FileNotFoundException($"Script not found: {fullScript}", fullScript);

        var cwd = workingDirectory is null ? Path.GetDirectoryName(fullScript)! : Path.GetFullPath(workingDirectory);
        var specifier = new Uri(fullScript).AbsoluteUri;
        return ExecuteAsync(specifier, cwd, cancellationToken);
    }

    public static Task<NodeExecutionResult> EvalModuleAsync(
        string workingDirectory,
        string esmSource,
        CancellationToken cancellationToken = default)
    {
        var cwd = Path.GetFullPath(workingDirectory);
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(esmSource));
        var specifier = "data:text/javascript;base64," + base64;
        return ExecuteAsync(specifier, cwd, cancellationToken);
    }

    private static async Task<NodeExecutionResult> ExecuteAsync(
        string specifier,
        string workingDirectory,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var platform = Platform.Value;
        var requireBase = JavaScriptEncoder.Default.Encode(Path.Combine(workingDirectory, "package.json"));
        var stdout = new StringBuilder();
        var stderr = new StringBuilder();
        var exitCode = 0;
        var done = false;
        var stopping = false;
        var cancelGate = new object();
        NodeEmbeddingRuntime? activeRuntime = null;
        JSSynchronizationContext? activeSyncContext = null;
        var syncContextDisposed = false;
        var finished = new TaskCompletionSource<NodeExecutionResult>(TaskCreationOptions.RunContinuationsAsynchronously);

        var jsThread = new Thread(() =>
        {
            try
            {
                using var runtime = NodeEmbeddingRuntime.Create(platform, new NodeEmbeddingRuntimeSettings
                {
                    // The inspector owns process-global state. Independent
                    // environments must not each initialize its async handles.
                    RuntimeFlags = NodejsRuntime.NodeEmbeddingRuntimeFlags.DefaultFlags |
                        NodejsRuntime.NodeEmbeddingRuntimeFlags.NoCreateInspector |
                        NodejsRuntime.NodeEmbeddingRuntimeFlags.NoStartDebugSignalHandler,
                    MainScript = "globalThis.require = require('node:module').createRequire(\"" + requireBase + "\");",
                });
                using var scope = new NodeEmbeddingNodeApiScope(runtime);
                try
                {
                    ConfigureLinuxProcessTitle();
                    var context = JSValueScope.Current.RuntimeContext;
                    context.RequireFunction = (JSFunction)JSValue.Global["require"];

                    lock (cancelGate)
                    {
                        activeRuntime = runtime;
                        activeSyncContext = context.SynchronizationContext;
                        if (stopping)
                            runtime.TerminateEventLoop();
                    }

                    // Capture per-execution streams so concurrent in-process runtimes
                    // never interleave output or mutate Console.Out/Error or process cwd.
                    var stdoutWrite = JSValue.CreateFunction("write", callArgs =>
                    {
                        WriteStream(stdout, callArgs);
                        InvokeOptionalCallback(callArgs);
                        return true;
                    });
                    var stderrWrite = JSValue.CreateFunction("write", callArgs =>
                    {
                        WriteStream(stderr, callArgs);
                        InvokeOptionalCallback(callArgs);
                        return true;
                    });

                    var process = JSValue.Global["process"];
                    var stdoutStream = process["stdout"];
                    stdoutStream["write"] = stdoutWrite;
                    var stderrStream = process["stderr"];
                    stderrStream["write"] = stderrWrite;

                    var util = context.Import("node:util");
                    var consoleObj = JSValue.Global["console"];
                    var formatFn = (JSFunction)util["format"];
                    var logFn = JSValue.CreateFunction("log", callArgs =>
                    {
                        stdout.AppendLine(FormatArgs(formatFn, callArgs));
                        return JSValue.Undefined;
                    });
                    var errFn = JSValue.CreateFunction("error", callArgs =>
                    {
                        stderr.AppendLine(FormatArgs(formatFn, callArgs));
                        return JSValue.Undefined;
                    });
                    consoleObj["log"] = logFn;
                    consoleObj["info"] = logFn;
                    consoleObj["debug"] = logFn;
                    consoleObj["warn"] = errFn;
                    consoleObj["error"] = errFn;

                    // Attach .then()/.catch() on the JS thread so exitCode and TerminateEventLoop stay race-free.
                    var onFulfilled = JSValue.CreateFunction("onFulfilled", _ =>
                    {
                        var procExit = process["exitCode"];
                        if (procExit.IsNumber())
                            exitCode = (int)(double)procExit;
                        Volatile.Write(ref done, true);
                        runtime.TerminateEventLoop();
                        return JSValue.Undefined;
                    });
                    var onRejected = JSValue.CreateFunction("onRejected", callArgs =>
                    {
                        if (callArgs.Length > 0)
                        {
                            var err = callArgs[0];
                            var text = err.IsObject() && err.HasProperty("stack") && err["stack"].IsString()
                                ? (string)err["stack"]
                                : (string)err.CoerceToString();
                            stderr.AppendLine(text);
                        }
                        else
                        {
                            stderr.AppendLine("Unhandled JavaScript rejection.");
                        }
                        exitCode = 1;
                        Volatile.Write(ref done, true);
                        runtime.TerminateEventLoop();
                        return JSValue.Undefined;
                    });

                    // Compile a virtual CommonJS module via node:module._compile so dynamic import()
                    // uses Node's full ESM loader (file:// .mjs, top-level await, strip-only .ts,
                    // and data:text/javascript;base64,...) instead of the embedder builtin-only loader.
                    var moduleCtor = context.Import("node:module");
                    var virtualLoaderPath = Path.Combine(workingDirectory, "__sharpjs_import.cjs");
                    var loaderMod = moduleCtor.CallAsConstructor(virtualLoaderPath);
                    loaderMod.CallMethod("_compile", "module.exports = (u) => import(u);", virtualLoaderPath);
                    var sharpjsImport = loaderMod["exports"];
                    var importPromise = sharpjsImport.Call(JSValue.Undefined, specifier);
                    importPromise.CallMethod("then", onFulfilled, onRejected);

                    try
                    {
                        if (!Volatile.Read(ref stopping))
                            runtime.RunEventLoop();
                    }
                    catch (JSException) when (Volatile.Read(ref done) || Volatile.Read(ref stopping))
                    {
                        // LibNode reports forced TerminateEventLoop as a JSException.
                    }
                    finally
                    {
                        lock (cancelGate)
                        {
                            syncContextDisposed = true;
                            activeRuntime = null;
                            activeSyncContext = null;
                        }
                        context.SynchronizationContext.Dispose();
                    }

                    if (!Volatile.Read(ref done) && !Volatile.Read(ref stopping))
                    {
                        var procExit = process["exitCode"];
                        if (procExit.IsNumber())
                            exitCode = (int)(double)procExit;
                    }
                    finished.TrySetResult(new NodeExecutionResult(exitCode, stdout.ToString(), stderr.ToString()));
                }
                catch (JSException jsEx)
                {
                    stderr.AppendLine(jsEx.ToString());
                    finished.TrySetResult(new NodeExecutionResult(1, stdout.ToString(), stderr.ToString()));
                }
            }
            catch (Exception ex)
            {
                stderr.AppendLine(ex.ToString());
                finished.TrySetResult(new NodeExecutionResult(1, stdout.ToString(), stderr.ToString()));
            }
        }) { Name = "SharpJs LibNode" };

        jsThread.Start();

        try
        {
            var result = await finished.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            jsThread.Join();
            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            lock (cancelGate)
            {
                Volatile.Write(ref stopping, true);
                if (!syncContextDisposed && activeSyncContext is not null && activeRuntime is not null)
                {
                    var rt = activeRuntime;
                    activeSyncContext.Post(() => rt.TerminateEventLoop());
                }
            }
            await finished.Task.ConfigureAwait(false);
            jsThread.Join();
            throw;
        }
    }

    private static void ConfigureLinuxProcessTitle()
    {
        if (!OperatingSystem.IsLinux()) return;
        // libuv's title accessor retains the original argv storage after NodeApi
        // releases it. Keep a process-wide JS title backed by the managed host.
        var descriptor = new JSObject();
        descriptor["configurable"] = true;
        descriptor["enumerable"] = true;
        descriptor["get"] = JSValue.CreateFunction("get title", static _ => Volatile.Read(ref _linuxProcessTitle));
        descriptor["set"] = JSValue.CreateFunction("set title", static args =>
        {
            Volatile.Write(ref _linuxProcessTitle, (string)args[0].CoerceToString());
            return JSValue.Undefined;
        });
        var process = JSValue.Global["process"];
        JSValue.Global["Reflect"].CallMethod("deleteProperty", process, "title");
        JSValue.Global["Object"].CallMethod("defineProperty", process, "title", descriptor);
    }

    private static void WriteStream(StringBuilder target, JSCallbackArgs args)
    {
        if (args.Length == 0) return;
        var chunk = args[0];
        if (chunk.IsString())
        {
            target.Append((string)chunk);
            return;
        }
        if ((bool)JSValue.Global["ArrayBuffer"].CallMethod("isView", chunk))
        {
            // Use Node's UTF-8 decoder via Buffer.from(...).toString('utf8') for Buffer/TypedArray chunks.
            target.Append((string)JSValue.Global["Buffer"].CallMethod("from", chunk).CallMethod("toString", "utf8"));
            return;
        }
        target.Append((string)chunk.CoerceToString());
    }

    private static void InvokeOptionalCallback(JSCallbackArgs args)
    {
        if (args.Length >= 2 && args[1].IsFunction())
            args[1].Call(JSValue.Undefined);
        else if (args.Length >= 3 && args[2].IsFunction())
            args[2].Call(JSValue.Undefined);
    }

    private static string FormatArgs(JSFunction formatFn, JSCallbackArgs args)
    {
        var values = new JSValue[args.Length];
        for (var i = 0; i < values.Length; i++) values[i] = args[i];
        return (string)formatFn.Call(JSValue.Undefined, values);
    }
}
