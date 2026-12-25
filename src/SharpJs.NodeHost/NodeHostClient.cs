using System.Text;
using System.Text.Encodings.Web;
using Microsoft.JavaScript.NodeApi;
using Microsoft.JavaScript.NodeApi.Interop;
using Microsoft.JavaScript.NodeApi.Runtime;

namespace SharpJs.NodeHost;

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

    /// <summary>同步执行模块文件，等待其专用线程释放运行时。</summary>
    public static NodeExecutionResult RunFile(string scriptPath, string? workingDirectory = null)
        => RunFileAsync(scriptPath, workingDirectory, CancellationToken.None).GetAwaiter().GetResult();

    /// <summary>以绝对文件 URI 导入模块，默认从脚本所在目录解析 require。</summary>
    /// <remarks>文件不存在时同步抛出 FileNotFoundException。取消会等待事件循环和线程退出。</remarks>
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

    /// <summary>将 UTF-8 源码编码为 data URI 执行，workingDirectory 仅为加载器提供基准目录。</summary>
    /// <remarks>不会改变宿主进程工作目录。取消时先等待运行时释放，再传播取消异常。</remarks>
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
        var output = new NodeOutputCapture();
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

                    var process = output.Install(context);

                    // 仅在 JS 线程更新退出码。先标记完成，再请求终止，便于区分强制退出和脚本异常。
                    JSValue FinishImport(int code)
                    {
                        exitCode = code;
                        Volatile.Write(ref done, true);
                        runtime.TerminateEventLoop();
                        return JSValue.Undefined;
                    }

                    var onFulfilled = JSValue.CreateFunction("onFulfilled", _ =>
                        FinishImport(ReadExitCode(process, exitCode)));
                    var onRejected = JSValue.CreateFunction("onRejected", callArgs =>
                    {
                        if (callArgs.Length > 0)
                        {
                            var err = callArgs[0];
                            var text = err.IsObject() && err.HasProperty("stack") && err["stack"].IsString()
                                ? (string)err["stack"]
                                : (string)err.CoerceToString();
                            output.WriteError(text);
                        }
                        else
                        {
                            output.WriteError("Unhandled JavaScript rejection.");
                        }
                        return FinishImport(1);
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

                    // 事件循环可能在 import 的 Promise 完成前自然退出，此时仍需读取脚本设置的退出码。
                    if (!Volatile.Read(ref done) && !Volatile.Read(ref stopping))
                        exitCode = ReadExitCode(process, exitCode);
                    finished.TrySetResult(output.Complete(exitCode));
                }
                catch (JSException jsEx)
                {
                    output.WriteError(jsEx.ToString());
                    finished.TrySetResult(output.Complete(1));
                }
            }
            catch (Exception ex)
            {
                output.WriteError(ex.ToString());
                finished.TrySetResult(output.Complete(1));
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
            // 取消可能先于运行时发布。锁内记录请求，由 JS 线程在发布时检查，
            // 或投递到仍然有效的同步上下文，避免与该上下文的释放竞争。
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

    private static int ReadExitCode(JSValue process, int fallback)
    {
        var value = process["exitCode"];
        return value.IsNumber() ? (int)(double)value : fallback;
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
}
