using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class ResourceTests : SyntaxTest
{
    [Fact]
    public Task UsingStatement() => Check(
        """
        static int n;

        sealed class D : IDisposable
        {
            public void Dispose() => n++;
        }

        public static int Run(int x)
        {
            n = x;
            using (var d = new D())
            {
                n *= 2;
            }

            return n;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IDisposable", "System.Object"], D.prototype, null);
          }
          Dispose() {
            __set_n(n + 1 | 0);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          n = x | 0;
          const d = D.$new();
          try {
            n = Math.imul(n, 2) | 0;
          } finally {
            d.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UsingDeclarations() => Check(
        """
        static int n;

        sealed class D(int v) : IDisposable
        {
            public void Dispose() => n = n * 10 + v;
        }

        public static int Run(int x)
        {
            n = x;
            {
                using var first = new D(1);
                using var second = new D(2);
            }

            return n;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IDisposable", "System.Object"], D.prototype, null);
          }
          _3Cv_3EP = 0;
          static $new(v) {
            const $o = new D;
            $o.$ctor(v);
            return $o;
          }
          $ctor(v) {
            this._3Cv_3EP = v | 0;
          }
          Dispose() {
            __set_n(Math.imul(n, 10) + this._3Cv_3EP | 0);
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          n = x | 0;
          const d2 = D.$new(1);
          try {
            const d = D.$new(2);
            try { }
            finally {
              d.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } finally {
            d2.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task NullableResource() => Check(
        """
        static int n;

        sealed class D : IDisposable
        {
            public void Dispose() => n++;
        }

        public static int Run(int x)
        {
            n = 0;
            using (D d = x < 0 ? null : new D())
            {
                n += x;
            }

            return n;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IDisposable", "System.Object"], D.prototype, null);
          }
          Dispose() {
            __set_n(n + 1 | 0);
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          n = 0;
          const value = x >= 0 ? D.$new() : null;
          try {
            n = n + x | 0;
          } finally {
            if ((value ?? null) !== null) {
              value.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task UsingWithException() => Check(
        """
        static int n;

        sealed class D : IDisposable
        {
            public void Dispose() => n *= 2;
        }

        public static int Run(int x)
        {
            n = x;
            try
            {
                using var d = new D();
                if (x < 0)
                    throw new Exception();
            }
            catch
            {
                n++;
            }

            return n;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";

        class D {
          constructor() {
            RegisterType(this, ["Probe/D", "System.IDisposable", "System.Object"], D.prototype, null);
          }
          Dispose() {
            __set_n(Math.imul(n, 2));
          }
          static $new() {
            const $o = new D;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let n = 0;
        function __set_n($v) {
          n = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          n = x | 0;
          try {
            const d = D.$new();
            try {
              if (x < 0) {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              }
            } finally {
              d.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } catch ($caught) {
            n = n + 1 | 0;
          }
          return n;
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LockStatement() => Check(
        """
        static readonly object Gate = new();

        public static int Run(int x)
        {
            lock (Gate)
            {
                return x + 2;
            }
        }
        """,
        """
        import { CreateTypeInitializationError } from "./bcl/ExceptionModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        let Gate = null;
        (() => {
          try {
            Gate = CreateObject();
          } catch ($initCause) {
            throw CreateTypeInitializationError("Probe", $initCause);
          }
        })();

        export function Run(x) {
          x = x | 0;
          const gate = Gate;
          MonitorAcquire(gate);
          try {
            return x + 2 | 0;
          } finally {
            MonitorExit(gate);
          }
        }

        """u8,
        [-3, 0, 1, 4]);

    [Fact]
    public Task LockReleaseOnThrow() => Check(
        """
        static readonly object Gate = new();

        public static int Run(int x)
        {
            try
            {
                lock (Gate)
                {
                    if (x < 0)
                        throw new Exception();
                }
            }
            catch
            {
                x++;
            }

            lock (Gate)
            {
                return x + 1;
            }
        }
        """,
        """
        import { CreateException, CreateTypeInitializationError } from "./bcl/ExceptionModule.js";
        import { MonitorAcquire, MonitorExit } from "./bcl/MonitorModule.js";
        import { CreateObject } from "./bcl/RuntimeModule.js";

        let Gate = null;
        (() => {
          try {
            Gate = CreateObject();
          } catch ($initCause) {
            throw CreateTypeInitializationError("Probe", $initCause);
          }
        })();

        export function Run(x) {
          x = x | 0;
          try {
            const gate2 = Gate;
            MonitorAcquire(gate2);
            try {
              if (x < 0) {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              }
            } finally {
              MonitorExit(gate2);
            }
          } catch ($caught) {
            x = x + 1 | 0;
          }
          const gate = Gate;
          MonitorAcquire(gate);
          try {
            return x + 1 | 0;
          } finally {
            MonitorExit(gate);
          }
        }

        """u8,
        [-3, 0, 1, 4]);
}
