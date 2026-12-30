using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax.SourceCases;

public sealed class ThreadingLockTests : SyntaxTest
{
    [Fact]
    public Task Return() => Check(
        """
        public static int Run(int x)
        {
            var gate = new System.Threading.Lock();
            lock (gate)
            {
                return x + 1;
            }
        }
        """,
        """
        import { CreateLock, DisposeScope, EnterScope } from "./bcl/MonitorModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value = EnterScope(CreateLock());
          try {
            return x + 1 | 0;
          } finally {
            DisposeScope(CreateReference(() => value, $v => {
              value = $v;
            }));
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Reenter() => Check(
        """
        public static int Run(int x)
        {
            var gate = new System.Threading.Lock();
            lock (gate)
            {
                lock (gate)
                {
                    return gate.IsHeldByCurrentThread ? x : 0;
                }
            }
        }
        """,
        """
        import { CreateLock, DisposeScope, EnterScope, IsHeld } from "./bcl/MonitorModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value3;
          const value = CreateLock();
          let value2 = EnterScope(value);
          try {
            value3 = EnterScope(value);
            try {
              return IsHeld(value) ? x : 0;
            } finally {
              DisposeScope(CreateReference(() => value3, $v => {
                value3 = $v;
              }));
            }
          } finally {
            DisposeScope(CreateReference(() => value2, $v => {
              value2 = $v;
            }));
          }
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Throw() => Check(
        """
        public static int Run(int x)
        {
            var gate = new System.Threading.Lock();
            try
            {
                lock (gate)
                {
                    if (x < 0)
                        throw new Exception();
                    x++;
                }
            }
            catch
            {
                x--;
            }

            return gate.IsHeldByCurrentThread ? 9 : x;
        }
        """,
        """
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { CreateLock, DisposeScope, EnterScope, IsHeld } from "./bcl/MonitorModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value2;
          const value = CreateLock();
          try {
            value2 = EnterScope(value);
            try {
              if (x < 0) {
                throw CreateException(["System.Exception", "System.Object"], "Exception of type 'System.Exception' was thrown.", null, null);
              }
              x = x + 1 | 0;
            } finally {
              DisposeScope(CreateReference(() => value2, $v => {
                value2 = $v;
              }));
            }
          } catch ($caught) {
            x = x - 1 | 0;
          }
          return IsHeld(value) ? 9 : x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Scope() => Check(
        """
        public static int Run(int x)
        {
            var gate = new System.Threading.Lock();
            using (gate.EnterScope())
            {
                if (gate.IsHeldByCurrentThread)
                    x++;
            }

            return x;
        }
        """,
        """
        import { CreateLock, DisposeScope, EnterScope, IsHeld } from "./bcl/MonitorModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          const value = CreateLock();
          let value2 = EnterScope(value);
          try {
            if (IsHeld(value)) {
              x = x + 1 | 0;
            }
          } finally {
            DisposeScope(CreateReference(() => value2, $v => {
              value2 = $v;
            }));
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task Loop() => Check(
        """
        public static int Run(int x)
        {
            var gate = new System.Threading.Lock();
            for (int i = 0; i < x; i++)
                lock (gate)
                {
                    if (i == 1)
                        continue;
                    if (i == 2)
                        break;
                    x--;
                }

            return x;
        }
        """,
        """
        import { CreateLock, DisposeScope, EnterScope } from "./bcl/MonitorModule.js";
        import { CreateReference } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value2;
          const value = CreateLock();
          $exit0: for (let i = 0; i < x; i++) {
            value2 = EnterScope(value);
            try {
              switch (i) {
                case 1:
                  continue;
                case 2:
                  break $exit0;
                default:
                  break;
              }
              x = x - 1 | 0;
            } finally {
              DisposeScope(CreateReference(() => value2, $v => {
                value2 = $v;
              }));
            }
          }
          return x;
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
