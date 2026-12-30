using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class IteratorDisposalTests : SyntaxTest
{
    [Fact]
    public Task LoopAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task LoopState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              yield i;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task BreakState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                yield break;
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) >= 0) {
              yield x + 1 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallySkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task FinallyState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                yield return x;
                yield return x + 1;
            }
            finally
            {
                trace += 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              yield x;
              yield x + 1 | 0;
            } finally {
              trace = trace + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NestedState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            try
            {
                try
                {
                    yield return x;
                }
                finally
                {
                    trace += 2;
                }

                yield return x + 1;
            }
            finally
            {
                trace = trace * 10 + 3;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            try {
              try {
                yield x;
              } finally {
                trace = trace + 2 | 0;
              }
              yield x + 1 | 0;
            } finally {
              trace = Math.imul(trace, 10) + 3 | 0;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ThrowState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return x;
            if (x < 0)
                throw new InvalidOperationException();
            yield return x + 1;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            yield x;
            if ((x | 0) < 0) {
              throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
            }
            yield x + 1 | 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task SwitchState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            switch (x)
            {
                case 0:
                    yield break;
                case 1:
                    yield return 3;
                    goto default;
                default:
                    yield return x;
                    yield break;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            switch (x | 0) {
              case 0:
                return;
              case 1:
                yield 3;
                break;
              default:
                break;
            }
            yield x;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingAll() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                typeof EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value2.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingFirst() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                typeof EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value2.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingSkip() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                typeof EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value3.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingAbort() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                typeof EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value2.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingTwice() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                typeof EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value3.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                typeof EnsureNotNull(value2).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value2.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingNested() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    typeof EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value3.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                typeof EnsureNotNull(value4).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value4.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingOuterFinally() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  typeof EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value3.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task UsingState() => Check(
        """
        static int trace;

        sealed class Lease : IDisposable
        {
            public void Dispose() => trace++;
        }

        static IEnumerable<int> Values(int x)
        {
            using (var item = new Lease())
            {
                yield return x;
                yield return x + 2;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { EnsureNotNull, IsInstance } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            __set_trace(trace + 1 | 0);
          }
          static $new() {
            const $o = new Lease;
            $o.$ctor();
            return $o;
          }
          $ctor() { }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let trace = 0;
        function __set_trace($v) {
          trace = $v | 0;
        }

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                typeof EnsureNotNull(value3).$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose === "function" ? value3.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() : DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const item = Lease.$new();
            try {
              yield x;
              yield x + 2 | 0;
            } finally {
              item.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task CaptureState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int Next() => ++x;
            yield return Next();
            yield return Next();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure1_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass1_0", "System.ValueType", "System.Object"], Probe$Closure1_0.prototype, Probe$Closure1_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure1_0;
            $c.x = $source.x;
            return $c;
          }
        }

        let trace = 0;

        function $local$Values$Next$1_0(arg0) {
          const value = arg0.get().x + 1 | 0;
          arg0.get().x = value | 0;
          return value;
        }
        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let I_0 = new Probe$Closure1_0;
            I_0.x = x | 0;
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
            yield $local$Values$Next$1_0(CreateReference(() => I_0, $v => {
              I_0 = Clone($v, I_0);
            }));
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArraySkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ArrayState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (var item in new[]
            {
                x,
                x + 1,
                3
            }

            )
            {
                yield return item;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(3);
            I_0[0] = x;
            I_0[1] = x + 1 | 0;
            I_0[2] = 3;
            for (let I_1 = 0; I_1 < (I_0.length | 0); I_1++) {
              yield I_0[I_1];
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task MutationState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            yield return ++trace;
            yield return trace += x;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const value2 = trace + 1 | 0;
            trace = value2 | 0;
            yield value2;
            const value = trace + x | 0;
            trace = value | 0;
            yield value;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ConditionalState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            if (x > 0)
                yield return x;
            else
                yield return -x;
            yield return 2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            if ((x | 0) > 0) {
              yield x;
            } else {
              yield -x | 0;
            }
            yield 2;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task TupleState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            var pair = (x, x + 1);
            yield return pair.x;
            yield return pair.Item2;
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let pair = TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, x + 1 | 0]);
            yield TupleGet(pair, 1);
            yield TupleGet(pair, 2);
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task NullableState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            int? value = x < 0 ? null : x;
            yield return value ?? 7;
            yield return value.GetValueOrDefault();
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            let value = (x | 0) >= 0 ? x : null;
            yield value ?? 7;
            yield value ?? 0;
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task ContinueState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            for (int i = 0; i < x; i++)
            {
                if (i % 2 == 0)
                    continue;
                yield return i;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { RemainderInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            for (let i = 0; i < (x | 0); i++) {
              if (RemainderInt32(i, 2)) {
                yield i;
              }
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedAll() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = sum * 11 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 11) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedFirst() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedSkip() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    if (item <= 0)
                        continue;
                    sum += item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                if (!((value2 | 0) <= 0)) {
                  total = total + value2 | 0;
                }
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedAbort() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    throw new InvalidOperationException();
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { CreateException } from "./bcl/ExceptionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value2 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value2)) {
                total = GetCollectionEnumeratorCurrent(value2);
                throw CreateException(["System.InvalidOperationException", "System.SystemException", "System.Exception", "System.Object"], "Operation is not valid due to the current state of the object.", null, null);
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedTwice() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    sum = item;
                    break;
                }

                foreach (var item in values)
                {
                    sum = sum * 3 + item;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              if (MoveNextCollectionEnumerator(value3)) {
                total = GetCollectionEnumeratorCurrent(value3);
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
            const value2 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value2)) {
                total = Math.imul(total, 3) + GetCollectionEnumeratorCurrent(value2) | 0;
              }
            } finally {
              if ((value2 ?? null) !== null) {
                DisposeCollectionEnumerator(value2);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedNested() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    var first = item;
                    foreach (var v in values)
                    {
                        sum += first * v;
                        break;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value4 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value4)) {
                const value2 = GetCollectionEnumeratorCurrent(value4);
                const value3 = GetCollectionEnumerator(value);
                try {
                  if (MoveNextCollectionEnumerator(value3)) {
                    total = total + Math.imul(value2, GetCollectionEnumeratorCurrent(value3)) | 0;
                  }
                } finally {
                  if ((value3 ?? null) !== null) {
                    DisposeCollectionEnumerator(value3);
                  }
                }
              }
            } finally {
              if ((value4 ?? null) !== null) {
                DisposeCollectionEnumerator(value4);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedOuterFinally() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                try
                {
                    foreach (var item in values)
                    {
                        if (item == 1)
                            break;
                        sum += item;
                    }
                }
                finally
                {
                    trace *= 5;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            try {
              const value3 = GetCollectionEnumerator(value);
              try {
                while (MoveNextCollectionEnumerator(value3)) {
                  const value2 = GetCollectionEnumeratorCurrent(value3);
                  if ((value2 | 0) !== 1) {
                    total = total + value2 | 0;
                    continue;
                  }
                  break;
                }
              } finally {
                if ((value3 ?? null) !== null) {
                  DisposeCollectionEnumerator(value3);
                }
              }
            } finally {
              trace = Math.imul(trace, 5) | 0;
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);

    [Fact]
    public Task DelegatedState() => Check(
        """
        static int trace;

        static IEnumerable<int> Values(int x)
        {
            foreach (int v in new[]
            {
                x,
                0
            }

            )
            {
                if (v < 0)
                    yield break;
                yield return v;
            }
        }

        public static int Run(int x)
        {
            trace = 0;
            int sum = 0;
            var values = Values(x);
            try
            {
                foreach (var item in values)
                {
                    trace += item;
                    sum += trace;
                }
            }
            catch (InvalidOperationException)
            {
                sum -= 7;
            }

            return sum * 31 + trace;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, IteratorCursor, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        let trace = 0;

        export function Run(x) {
          x = x | 0;
          trace = 0;
          let total = 0;
          const value = Values(x);
          try {
            const value3 = GetCollectionEnumerator(value);
            try {
              while (MoveNextCollectionEnumerator(value3)) {
                const value2 = GetCollectionEnumeratorCurrent(value3);
                trace = trace + value2 | 0;
                total = total + trace | 0;
              }
            } finally {
              if ((value3 ?? null) !== null) {
                DisposeCollectionEnumerator(value3);
              }
            }
          } catch ($caught) {
            if (IsInstance($caught, "System.InvalidOperationException") !== null) {
              total = total - 7 | 0;
            } else
              throw $caught;
          }
          return Math.imul(total, 31) + trace | 0;
        }
        function Values(x) {
          return IteratorCursor({ *[Symbol.iterator]() {
            const I_0 = new Int32Array(2);
            I_0[0] = x;
            for (const item of I_0) {
              const V_1 = item;
              if ((V_1 | 0) < 0) {
                return;
              }
              yield V_1;
            }
          } }, true, null, "System.Int32", 0);
        }

        """u8,
        [-3, -1, 0, 1, 2, 4]);
}
