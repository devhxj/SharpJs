using System.Text;
using Microsoft.JavaScript.NodeApi;
using Microsoft.JavaScript.NodeApi.Interop;

namespace SharpJs.NodeHost;

/// <summary>在当前 Node 环境中接管流和 console，保留宿主的标准流与工作目录。</summary>
/// <remarks>每次执行独占一对缓冲区。JS 回调仅在所属 NodeApi 作用域和线程内使用。</remarks>
internal sealed class NodeOutputCapture
{
    private readonly StringBuilder _stdout = new();
    private readonly StringBuilder _stderr = new();

    public NodeExecutionResult Complete(int exitCode) => new(exitCode, _stdout.ToString(), _stderr.ToString());

    public void WriteError(string text) => _stderr.AppendLine(text);

    /// <summary>安装回调并返回同一环境的 process，供模块完成时读取 exitCode。</summary>
    public JSValue Install(JSRuntimeContext context)
    {
        var stdoutWrite = CreateWriter(_stdout);
        var stderrWrite = CreateWriter(_stderr);
        var process = JSValue.Global["process"];
        var stdoutStream = process["stdout"];
        stdoutStream["write"] = stdoutWrite;
        var stderrStream = process["stderr"];
        stderrStream["write"] = stderrWrite;

        var util = context.Import("node:util");
        var consoleObj = JSValue.Global["console"];
        var formatFn = (JSFunction)util["format"];
        var logFn = CreateLogger("log", _stdout, formatFn);
        var errFn = CreateLogger("error", _stderr, formatFn);
        consoleObj["log"] = logFn;
        consoleObj["info"] = logFn;
        consoleObj["debug"] = logFn;
        consoleObj["warn"] = errFn;
        consoleObj["error"] = errFn;
        return process;
    }

    private static JSValue CreateWriter(StringBuilder target) =>
        JSValue.CreateFunction("write", args =>
        {
            WriteStream(target, args);
            // Node 支持 write(chunk, callback) 和 write(chunk, encoding, callback)。
            // 写入完成后仅调用一次回调，返回 true 表示无需等待 drain。
            InvokeOptionalCallback(args);
            return true;
        });

    private static JSValue CreateLogger(string name, StringBuilder target, JSFunction format) =>
        JSValue.CreateFunction(name, args =>
        {
            target.AppendLine(FormatArgs(format, args));
            return JSValue.Undefined;
        });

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
