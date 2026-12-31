using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LoopResourceTests : SyntaxTest
{
    [Fact]
    public Task AscendingSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (!(i & 1)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 2) {
                return total + i | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i) {
                if (i > 2) {
                  break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? total * 2 | 0 : total ^ i;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              $exit0: {
                switch (i) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              $join0: {
                if (i !== 1) {
                  if (i !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i <= x) {
                if (i === 1) {
                  total = total + i | 0;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              total = total + ((i !== 1 ? i : null) ?? x) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i > 0 && i < 3) {
                total ^= x;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (!(i && DivideInt32(12, i) > 4)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i++)
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (let i = 0; i < (value.x | 0); i++) {
            const lease = new Lease;
            try {
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (!(i & 1)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i === 2) {
                return total + i | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i) {
                if (i > 2) {
                  break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? total * 2 | 0 : total ^ i;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              $exit0: {
                switch (i) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              $join0: {
                if (i !== 1) {
                  if (i !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i <= x) {
                if (i === 1) {
                  total = total + i | 0;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              total = total + ((i !== 1 ? i : null) ?? x) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (i > 0 && i < 3) {
                total ^= x;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              if (!(i && DivideInt32(12, i) > 4)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = x; i >= 0; i--)
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (let i = value.x; (i | 0) >= 0; i = i - 1 | 0) {
            const lease = new Lease;
            try {
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (!(i & 1)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i === 2) {
                return total + i | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i) {
                if (i > 2) {
                  break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? total * 2 | 0 : total ^ i;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              $exit0: {
                switch (i) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              $join0: {
                if (i !== 1) {
                  if (i !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i <= x) {
                if (i === 1) {
                  total = total + i | 0;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              total = total + ((i !== 1 ? i : null) ?? x) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (i > 0 && i < 3) {
                total ^= x;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            const lease = new Lease;
            try {
              if (!(i && DivideInt32(12, i) > 4)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0; i < x; i += 2)
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (let i = 0; i < (value.x | 0); i = i + 2 | 0) {
            const lease = new Lease;
            try {
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              if (!(total2 & 1)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            $step0: {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if (total2 === 1) {
                  break;
                }
                total = total * 7 + total2 + 1 | 0;
                break $step0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              if (total2 === 2) {
                return total + total2 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              if (total2) {
                if (total2 > 2) {
                  break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              if (total2 < 1) {
                total = total - 1 | 0;
              } else {
                total = total2 === 2 ? total * 2 | 0 : total ^ total2;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            $step0: {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if (total2 === 1) {
                  break;
                }
                total = total * 7 + total2 + 1 | 0;
                break $step0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              $exit0: {
                switch (total2) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              $join0: {
                const value = total2;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              const value = total;
              if (total2 <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== total2; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== total2) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              total = total + ((total2 !== 1 ? total2 : null) ?? x) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) > 0 && (value | 0) < 3) {
                total ^= x;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              if (!(total2 && DivideInt32(12, total2) > 4)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          let total2 = 0;
          for (let i = value.x; total2 < (i | 0); i = i - 1 | 0) {
            total = total + i | 0;
            const lease = new Lease;
            try {
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            total2 = total2 + 1 | 0;
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (!(total2 & 1)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (total2 === 1) {
                break;
              }
              total = total * 7 + total2 + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (total2 === 2) {
                return total + total2 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (total2) {
                if (total2 > 2) {
                  break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (total2 < 1) {
                total = total - 1 | 0;
              } else {
                total = total2 === 2 ? total * 2 | 0 : total ^ total2;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (total2 === 1) {
                break;
              }
              total = total * 7 + total2 + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              $exit0: {
                switch (total2) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              $join0: {
                const value = total2;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              const value = total;
              if (total2 <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              for (let i = 0; i < 3 && i !== total2; i = i + 1 | 0) {
                total = total + i | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              for (let i = 0; i < 3; i++) {
                if (i !== total2) {
                  total = total * 3 + i | 0;
                }
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              total = total + ((total2 !== 1 ? total2 : null) ?? x) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhilePattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) > 0 && (value | 0) < 3) {
                total ^= x;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= x) {
              break;
            }
            const lease = new Lease;
            try {
              if (!(total2 && DivideInt32(12, total2) > 4)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = -1;
            while (++i < x)
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          let total2 = -1;
          while (true) {
            total2 = total2 + 1 | 0;
            if (total2 >= (value.x | 0)) {
              break;
            }
            const lease = new Lease;
            try {
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if (!(total2 & 1)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if ((total2 | 0) === 1) {
                break;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
            continue;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if ((total2 | 0) === 2) {
                return total + total2 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if (total2) {
                if ((total2 | 0) > 2) {
                  break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if ((total2 | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (total2 | 0) === 2 ? total * 2 | 0 : total ^ total2;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if ((total2 | 0) === 1) {
                break;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
            continue;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              $exit0: {
                switch (total2 | 0) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value2;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              $join0: {
                const value = total2;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value2;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let value2;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              const value = total;
              if ((total2 | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              for (let i = 0; i < 3 && i !== (total2 | 0); i = i + 1 | 0) {
                total = total + i | 0;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              for (let i = 0; i < 3; i++) {
                if (i !== (total2 | 0)) {
                  total = total * 3 + i | 0;
                }
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              total = total + (((total2 | 0) !== 1 ? total2 : null) ?? x) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value2;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              const value = total2;
              if ((value | 0) > 0 && (value | 0) < 3) {
                total ^= x;
              }
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let value;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              if (!(total2 && DivideInt32(12, total2) > 4)) {
                total = total * 7 + total2 + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            int i = 0;
            do
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }
            while (++i < x);
            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          let value2;
          value.x = x;
          let total = 0;
          releases = 0;
          let total2 = 0;
          do {
            const lease = new Lease;
            try {
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + total2 + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < (value.x | 0));
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (!(i & 1)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 2) {
                return total + i | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i) {
                if (i > 2) {
                  break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? total * 2 | 0 : total ^ i;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i === 1) {
                break;
              }
              total = total * 7 + i + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              $exit0: {
                switch (i) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              $join0: {
                if (i !== 1) {
                  if (i !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i <= x) {
                if (i === 1) {
                  total = total + i | 0;
                }
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              total = total + ((i !== 1 ? i : null) ?? x) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (i > 0 && i < 3) {
                total ^= x;
              }
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < x; i++) {
            const lease = new Lease;
            try {
              if (!(i && DivideInt32(12, i) > 4)) {
                total = total * 7 + i + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (let i = 0; i < (value.x | 0); i++) {
            const lease = new Lease;
            try {
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + i + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if (!(item & 1)) {
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) === 1) {
                break;
              }
              total = total * 7 + item + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) === 2) {
                return total + item | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if (item) {
                if ((item | 0) > 2) {
                  break;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (item | 0) === 2 ? total * 2 | 0 : total ^ item;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) === 1) {
                break;
              }
              total = total * 7 + item + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              $exit0: {
                switch (item | 0) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              $join0: {
                if ((item | 0) !== 1) {
                  if ((item | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) <= x) {
                if ((item | 0) === 1) {
                  total = total + item | 0;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              const value = total;
              if ((item | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== (item | 0); j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== (item | 0)) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              total = total + (((item | 0) !== 1 ? item : null) ?? x) | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if ((item | 0) > 0 && (item | 0) < 3) {
                total ^= x;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const array = Int32Array.of(0, x, 1, x + 1, 2);
          for (const item of array) {
            const lease = new Lease;
            try {
              if (!(item && DivideInt32(12, item) > 4)) {
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new[]
            {
                0,
                x,
                1,
                x + 1,
                2
            }

            )
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          const array = new Int32Array(5);
          array[1] = value.x;
          array[2] = 1;
          array[3] = value.x + 1;
          array[4] = 2;
          for (const item of array) {
            const lease = new Lease;
            try {
              total = total + Adjust(item, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if (!(value2 & 1)) {
                  total = total * 7 + value2 + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) === 1) {
                  break;
                }
                total = total * 7 + value2 + 1 | 0;
                continue;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) === 2) {
                  return total + value2 | 0;
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if (value2) {
                  if ((value2 | 0) > 2) {
                    break;
                  }
                  total = total * 7 + value2 + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) < 1) {
                  total = total - 1 | 0;
                } else {
                  total = (value2 | 0) === 2 ? total * 2 | 0 : total ^ value2;
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) === 1) {
                  break;
                }
                total = total * 7 + value2 + 1 | 0;
                continue;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                $exit0: {
                  switch (value2 | 0) {
                    case 0:
                      break $exit0;
                    case 1:
                      total = total + 4 | 0;
                      break;
                    case 2:
                      return total;
                    default:
                      total = total - 1 | 0;
                      break;
                  }
                  total = total * 7 + value2 + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                $join0: {
                  if ((value2 | 0) !== 1) {
                    if ((value2 | 0) !== 2) {
                      break $join0;
                    }
                  } else {
                    total = total + 1 | 0;
                  }
                  total = total + 3 | 0;
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) <= x) {
                  if ((value2 | 0) === 1) {
                    total = total + value2 | 0;
                  }
                  total = total * 7 + value2 + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                const value3 = total;
                if ((value2 | 0) <= 1) {
                  merged = total - 1 | 0;
                  total = merged;
                } else {
                  merged = total;
                  total = merged + 1 | 0;
                }
                total = value3 + merged | 0;
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                for (let i = 0; i < 3 && i !== (value2 | 0); i = i + 1 | 0) {
                  total = total + i | 0;
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                for (let i = 0; i < 3; i++) {
                  if (i !== (value2 | 0)) {
                    total = total * 3 + i | 0;
                  }
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                total = total + (((value2 | 0) !== 1 ? value2 : null) ?? x) | 0;
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if ((value2 | 0) > 0 && (value2 | 0) < 3) {
                  total ^= x;
                }
                total = total * 7 + value2 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone } from "./bcl/RuntimeModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              const lease = new Lease;
              try {
                if (!(value2 && DivideInt32(12, value2) > 4)) {
                  total = total * 7 + value2 + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, value.x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value2 = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              const value3 = GetCollectionEnumeratorCurrent(value2);
              const lease = new Lease;
              try {
                total = total + Adjust(value3, CreateReference(() => value, $v => {
                  value = Clone($v, value);
                })) | 0;
                total = total * 7 + value3 + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          } finally {
            DisposeCollectionEnumerator(value2);
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if ((i & 1) != 0)
                            continue;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if (!(j & 1)) {
                  total = total * 7 + j + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i == 1)
                            break;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) === 1) {
                  break;
                }
                total = total * 7 + j + 1 | 0;
                continue;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i == 2)
                            return sum + i;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) === 2) {
                  return total + j | 0;
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i == 0)
                            continue;
                        if (i > 2)
                            break;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if (j) {
                  if ((j | 0) > 2) {
                    break;
                  }
                  total = total * 7 + j + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i < 1)
                            sum--;
                        else if (i == 2)
                            sum *= 2;
                        else
                            sum ^= i;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) < 1) {
                  total = total - 1 | 0;
                } else {
                  total = (j | 0) === 2 ? total * 2 | 0 : total ^ j;
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i == 1)
                            goto Done;
                        sum = sum * 7 + i + 1;
                    }
                }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          $exit0: for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) === 1) {
                  break $exit0;
                }
                total = total * 7 + j + 1 | 0;
                continue;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        switch ((int)i)
                        {
                            case 0:
                                continue;
                            case 1:
                                sum += 4;
                                break;
                            case 2:
                                return sum;
                            default:
                                sum--;
                                break;
                        }

                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                $exit0: {
                  switch (j | 0) {
                    case 0:
                      break $exit0;
                    case 1:
                      total = total + 4 | 0;
                      break;
                    case 2:
                      return total;
                    default:
                      total = total - 1 | 0;
                      break;
                  }
                  total = total * 7 + j + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        switch ((int)i)
                        {
                            case 1:
                                sum++;
                                goto case 2;
                            case 2:
                                sum += 3;
                                break;
                        }

                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                $join0: {
                  if ((j | 0) !== 1) {
                    if ((j | 0) !== 2) {
                      break $join0;
                    }
                  } else {
                    total = total + 1 | 0;
                  }
                  total = total + 3 | 0;
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        switch ((int)i)
                        {
                            case var v when v > x:
                                continue;
                            case 1:
                                sum += i;
                                break;
                        }

                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) <= x) {
                  if ((j | 0) === 1) {
                    total = total + j | 0;
                  }
                  total = total * 7 + j + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        sum += i > 1 ? sum++ : --sum;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                const value = total;
                if ((j | 0) <= 1) {
                  merged = total - 1 | 0;
                  total = merged;
                } else {
                  merged = total;
                  total = merged + 1 | 0;
                }
                total = value + merged | 0;
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == i)
                                break;
                            sum += k;
                        }

                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                for (let k = 0; k < 3 && k !== (j | 0); k = k + 1 | 0) {
                  total = total + k | 0;
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == i)
                                continue;
                            sum = sum * 3 + k;
                        }

                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                for (let k = 0; k < 3; k++) {
                  if (k !== (j | 0)) {
                    total = total * 3 + k | 0;
                  }
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        int? part = i == 1 ? null : (int)i;
                        sum += part ?? x;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                total = total + (((j | 0) !== 1 ? j : null) ?? x) | 0;
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if ((int)i is> 0 and < 3)
                            sum ^= x;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if ((j | 0) > 0 && (j | 0) < 3) {
                  total ^= x;
                }
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        if (i != 0 && 12 / i > 4)
                            continue;
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                if (!(j && DivideInt32(12, j) > 4)) {
                  total = total * 7 + j + 1 | 0;
                }
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    using (var d = new Lease())
                    {
                        int Adjust(int v) => v + x;
                        sum += Adjust(i);
                        sum = sum * 7 + i + 1;
                    }
                }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < (value.x | 0); j = j + 1 | 0) {
              total = total + i | 0;
              const lease = new Lease;
              try {
                total = total + Adjust(j, CreateReference(() => value, $v => {
                  value = Clone($v, value);
                })) | 0;
                total = total * 7 + j + 1 | 0;
              } finally {
                lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
              }
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (!(item & 1)) {
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item === 1) {
                break;
              }
              total = total * 7 + item + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item === 2) {
                return total + item | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item) {
                if (item > 2) {
                  break;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item < 1) {
                total = total - 1 | 0;
              } else {
                total = item === 2 ? total * 2 | 0 : total ^ item;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item === 1) {
                break;
              }
              total = total * 7 + item + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              $exit0: {
                switch (item) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              $join0: {
                if (item !== 1) {
                  if (item !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item <= x) {
                if (item === 1) {
                  total = total + item | 0;
                }
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              const value = total;
              if (item <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== item; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== item) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              total = total + ((item !== 1 ? item : null) ?? x) | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (item > 0 && item < 3) {
                total ^= x;
              }
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[x, 2], [0, 3], [1, x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              if (!(item && DivideInt32(12, item) > 4)) {
                total = total * 7 + item + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          for (const [item, item2] of [[value.x, 2], [0, 3], [1, value.x]]) {
            total = total + item2 | 0;
            const lease = new Lease;
            try {
              total = total + Adjust(item, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + item + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSkipOdd() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if (!(ch & 1)) {
                total = total * 7 + ch + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringBreakOnOne() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) === 1) {
                break;
              }
              total = total * 7 + ch + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringReturnOnTwo() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) === 2) {
                return total + ch | 0;
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSkipAndStop() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if (ch) {
                if ((ch | 0) > 2) {
                  break;
                }
                total = total * 7 + ch + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringMultiBranch() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (ch | 0) === 2 ? total * 2 | 0 : total ^ ch;
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringJumpOut() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
            }

            Done:
                return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) === 1) {
                break;
              }
              total = total * 7 + ch + 1 | 0;
              continue;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSwitchTransfer() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 0:
                            continue;
                        case 1:
                            sum += 4;
                            break;
                        case 2:
                            return sum;
                        default:
                            sum--;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              $exit0: {
                switch (ch | 0) {
                  case 0:
                    break $exit0;
                  case 1:
                    total = total + 4 | 0;
                    break;
                  case 2:
                    return total;
                  default:
                    total = total - 1 | 0;
                    break;
                }
                total = total * 7 + ch + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSwitchGoto() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case 1:
                            sum++;
                            goto case 2;
                        case 2:
                            sum += 3;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              $join0: {
                if ((ch | 0) !== 1) {
                  if ((ch | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringGuardedCase() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    switch ((int)i)
                    {
                        case var v when v > x:
                            continue;
                        case 1:
                            sum += i;
                            break;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) <= x) {
                if ((ch | 0) === 1) {
                  total = total + ch | 0;
                }
                total = total * 7 + ch + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringConditionalWrite() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let merged;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              const value = total;
              if ((ch | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringNestedBreak() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              for (let j = 0; j < 3 && j !== (ch | 0); j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringNestedContinue() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              for (let j = 0; j < 3; j++) {
                if (j !== (ch | 0)) {
                  total = total * 3 + j | 0;
                }
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringCoalescing() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              total = total + (((ch | 0) !== 1 ? ch : null) ?? x) | 0;
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringPattern() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if ((ch | 0) > 0 && (ch | 0) < 3) {
                total ^= x;
              }
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringShortCircuit() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          let total = 0;
          releases = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              if (!(ch && DivideInt32(12, ch) > 4)) {
                total = total * 7 + ch + 1 | 0;
              }
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringLocalFunction() => Check(
        """
        static int releases;

        sealed class Lease : IDisposable
        {
            public void Dispose() => releases++;
        }

        public static int Run(int x)
        {
            int sum = 0;
            releases = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                using (var d = new Lease())
                {
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
            }

            return sum + releases * 31;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { Clone, CreateReference } from "./bcl/RuntimeModule.js";
        import { _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Probe$Closure2_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass2_0", "System.ValueType", "System.Object"], Probe$Closure2_0.prototype, Probe$Closure2_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure2_0;
            $c.x = $source.x;
            return $c;
          }
        }

        class Lease {
          constructor() {
            RegisterType(this, ["Probe/Lease", "System.IDisposable", "System.Object"], Lease.prototype, null);
          }
          Dispose() {
            releases = releases + 1 | 0;
          }
          $i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose() {
            return this.Dispose();
          }
        }

        let releases = 0;

        export function Run(x) {
          x |= 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure2_0;
          value.x = x;
          let total = 0;
          releases = 0;
          const text = (value.x | 0) <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (text.length | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            const lease = new Lease;
            try {
              total = total + Adjust(ch, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = total * 7 + ch + 1 | 0;
            } finally {
              lease.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose();
            }
          }
          return total + releases * 31 | 0;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);
}
