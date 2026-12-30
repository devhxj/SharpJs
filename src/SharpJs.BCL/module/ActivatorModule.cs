using System.Reflection;
using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>C# 的 new T() 与显式泛型激活共用已闭合的工厂。JS 端只负责 CLR 的异常约定。</summary>
[SharpJs.Web.Chunk("bcl/ActivatorModule.js")]
internal static class ActivatorModule
{
    [Jazor(Op.Import, "generic<1> T System.Activator::CreateInstance()", DifferentialCase = "language:generics/Construction.cs")]
    public static object? CreateInstance(ResultFactory? factory)
    {
        // 找不到构造器发生在调用前。只有执行构造器时抛出的异常需要包装。
        if (factory == null) throw new MissingMethodException();
        try { return factory(); }
        catch (Exception error) { throw new TargetInvocationException(error); }
    }
}
