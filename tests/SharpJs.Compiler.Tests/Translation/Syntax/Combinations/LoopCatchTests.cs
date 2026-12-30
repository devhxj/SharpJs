using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Syntax;

public sealed class LoopCatchTests : SyntaxTest
{
    [Fact]
    public Task AscendingSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i & 1)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 2) {
                return total + i | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i) {
                if (i > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? Math.imul(total, 2) : total ^ i;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              $exit0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              $join0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
                const value = i;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + i | 0;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + NullableDefault(i !== 1 ? i : null, x) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i && (DivideInt32(12, i) | 0) > 4)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task AscendingLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i++)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          for (let i = 0; i < (value.x | 0); i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i & 1)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 2) {
                return total + i | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i) {
                if (i > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? Math.imul(total, 2) : total ^ i;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              $exit0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              $join0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
                const value = i;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + i | 0;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + NullableDefault(i !== 1 ? i : null, x) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = x; i >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i && (DivideInt32(12, i) | 0) > 4)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DescendingLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = x; i >= 0; i--)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          for (let i = value.x; (i | 0) >= 0; i = i - 1 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i & 1)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 2) {
                return total + i | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i) {
                if (i > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? Math.imul(total, 2) : total ^ i;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              $exit0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              $join0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
                const value = i;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + i | 0;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + NullableDefault(i !== 1 ? i : null, x) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i && (DivideInt32(12, i) | 0) > 4)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DoubleStepLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0; i < x; i += 2)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          for (let i = 0; i < (value.x | 0); i = i + 2 | 0) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 & 1)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            $step0: {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
                if (total2 === 1) {
                  break;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
                break $step0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  break $step0;
                } else
                  throw $caught;
              }
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (total2 === 2) {
                return total + total2 | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (total2) {
                if (total2 > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (total2 < 1) {
                total = total - 1 | 0;
              } else {
                total = total2 === 2 ? Math.imul(total, 2) : total ^ total2;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            $step0: {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
                if (total2 === 1) {
                  break;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
                break $step0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  break $step0;
                } else
                  throw $caught;
              }
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              $exit0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              $join0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total;
              if (total2 <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== total2; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== total2) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + NullableDefault(total2 !== 1 ? total2 : null, x) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = x; total2 < i; i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 && (DivideInt32(12, total2) | 0) > 4)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task TwoCountersLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0, j = x; i < j; i++, j--)
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          let total2 = 0;
          for (let i = value.x; total2 < (i | 0); i = i - 1 | 0) {
            total = total + i | 0;
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            total2 = total2 + 1 | 0;
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 & 1)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 2) {
                return total + total2 | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (total2) {
                if ((total2 | 0) > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (total2 | 0) === 2 ? Math.imul(total, 2) : total ^ total2;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              $exit0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value2 = total2 + 1 | 0;
            total2 = value2;
            if (value2 >= x) {
              break;
            }
            try {
              $join0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value2 = total2 + 1 | 0;
            total2 = value2;
            if (value2 >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value2 = total2 + 1 | 0;
            total2 = value2;
            if (value2 >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total;
              if ((total2 | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let i = 0; i < 3 && i !== (total2 | 0); i = i + 1 | 0) {
                total = total + i | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let i = 0; i < 3; i++) {
                if (i !== (total2 | 0)) {
                  total = Math.imul(total, 3) + i | 0;
                }
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + NullableDefault((total2 | 0) !== 1 ? total2 : null, x) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhilePattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value2 = total2 + 1 | 0;
            total2 = value2;
            if (value2 >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value = total2 + 1 | 0;
            total2 = value;
            if (value >= x) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 && (DivideInt32(12, total2) | 0) > 4)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task WhileLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = -1;
            while (++i < x)
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          let total2 = -1;
          while (true) {
            const value2 = total2 + 1 | 0;
            total2 = value2;
            if (value2 >= (value.x | 0)) {
              break;
            }
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 & 1)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
            continue;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 2) {
                return total + total2 | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (total2) {
                if ((total2 | 0) > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (total2 | 0) === 2 ? Math.imul(total, 2) : total ^ total2;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if ((total2 | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
            continue;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              $exit0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value2;
          let total = 0;
          let total2 = 0;
          do {
            try {
              $join0: {
                total = total + DivideInt32(6, total2 - 1 | 0) | 0;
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
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value2;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + total2 | 0;
                }
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let value2;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total;
              if ((total2 | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let i = 0; i < 3 && i !== (total2 | 0); i = i + 1 | 0) {
                total = total + i | 0;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              for (let i = 0; i < 3; i++) {
                if (i !== (total2 | 0)) {
                  total = Math.imul(total, 3) + i | 0;
                }
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + NullableDefault((total2 | 0) !== 1 ? total2 : null, x) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value2;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              const value = total2;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let value;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              if (!(total2 && (DivideInt32(12, total2) | 0) > 4)) {
                total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value = total2 + 1 | 0;
            total2 = value;
          } while ((value | 0) < x);
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task PostTestLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            int i = 0;
            do
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }
            while (++i < x);
            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          let value2;
          value.x = x | 0;
          let total = 0;
          let total2 = 0;
          do {
            try {
              total = total + DivideInt32(6, total2 - 1 | 0) | 0;
              total = total + Adjust(total2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + total2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
            value2 = total2 + 1 | 0;
            total2 = value2;
          } while ((value2 | 0) < (value.x | 0));
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i & 1)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 2) {
                return total + i | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i) {
                if (i > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i < 1) {
                total = total - 1 | 0;
              } else {
                total = i === 2 ? Math.imul(total, 2) : total ^ i;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (i === 1) {
                break;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              $exit0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              $join0: {
                total = total + DivideInt32(6, i - 1 | 0) | 0;
                const value = i;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + i | 0;
                }
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = total;
              if (i <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== i; j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== i) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + NullableDefault(i !== 1 ? i : null, x) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              const value = i;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < x; i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              if (!(i && (DivideInt32(12, i) | 0) > 4)) {
                total = (Math.imul(total, 7) + i | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task OpenEndedLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int i = 0;; i++)
            {
                if (i >= x)
                    break;
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          for (let i = 0; i < (value.x | 0); i++) {
            try {
              total = total + DivideInt32(6, i - 1 | 0) | 0;
              total = total + Adjust(i, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + i | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (!(value & 1)) {
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 2) {
                return total + value | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (value) {
                if ((value | 0) > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (value | 0) === 2 ? Math.imul(total, 2) : total ^ value;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              $exit0: {
                total = total + DivideInt32(6, value - 1 | 0) | 0;
                switch (value | 0) {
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
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArraySwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              $join0: {
                total = total + DivideInt32(6, value - 1 | 0) | 0;
                const value2 = value;
                if ((value2 | 0) !== 1) {
                  if ((value2 | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = value;
              if ((value2 | 0) <= x) {
                if ((value2 | 0) === 1) {
                  total = total + value | 0;
                }
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = total;
              if ((value | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value2 + merged | 0;
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== (value | 0); j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== (value | 0)) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              total = total + NullableDefault((value | 0) !== 1 ? value : null, x) | 0;
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = value;
              if (!((value2 | 0) <= 0) && !((value2 | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = x;
          array2[2] = 1;
          array2[3] = x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value = array[i];
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (!(value && (DivideInt32(12, value) | 0) > 4)) {
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ArrayLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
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
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array2 = new Int32Array(5);
          array2[1] = value.x;
          array2[2] = 1;
          array2[3] = value.x + 1 | 0;
          array2[4] = 2;
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = array[i];
            try {
              total = total + DivideInt32(6, value2 - 1 | 0) | 0;
              total = total + Adjust(value2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if (!(value2 & 1)) {
                  total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if ((value2 | 0) === 1) {
                  break;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                continue;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  continue;
                } else
                  throw $caught;
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if ((value2 | 0) === 2) {
                  return total + value2 | 0;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if (value2) {
                  if ((value2 | 0) > 2) {
                    break;
                  }
                  total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if ((value2 | 0) < 1) {
                  total = total - 1 | 0;
                } else {
                  total = (value2 | 0) === 2 ? Math.imul(total, 2) : total ^ value2;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if ((value2 | 0) === 1) {
                  break;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                continue;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  continue;
                } else
                  throw $caught;
              }
            }
          } finally {
            DisposeCollectionEnumerator(value);
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                $exit0: {
                  total = total + DivideInt32(6, value2 - 1 | 0) | 0;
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
                  total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                $join0: {
                  total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                  const value3 = value2;
                  if ((value3 | 0) !== 1) {
                    if ((value3 | 0) !== 2) {
                      break $join0;
                    }
                  } else {
                    total = total + 1 | 0;
                  }
                  total = total + 3 | 0;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                const value3 = value2;
                if ((value3 | 0) <= x) {
                  if ((value3 | 0) === 1) {
                    total = total + value2 | 0;
                  }
                  total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                const value3 = total;
                if ((value2 | 0) <= 1) {
                  merged = total - 1 | 0;
                  total = merged;
                } else {
                  merged = total;
                  total = merged + 1 | 0;
                }
                total = value3 + merged | 0;
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                for (let i = 0; i < 3 && i !== (value2 | 0); i = i + 1 | 0) {
                  total = total + i | 0;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                for (let i = 0; i < 3; i++) {
                  if (i !== (value2 | 0)) {
                    total = Math.imul(total, 3) + i | 0;
                  }
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                total = total + NullableDefault((value2 | 0) !== 1 ? value2 : null, x) | 0;
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                const value3 = value2;
                if (!((value3 | 0) <= 0) && !((value3 | 0) >= 3)) {
                  total ^= x;
                }
                total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const value3 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value3, x);
          Add(value3, 0);
          Add(value3, 2);
          Add(value3, 1);
          let value = Clone(GetCollectionEnumerator(value3));
          try {
            while (MoveNextCollectionEnumerator(value)) {
              const value2 = GetCollectionEnumeratorCurrent(value);
              try {
                total = total + DivideInt32(6, value2 - 1 | 0) | 0;
                if (!(value2 && (DivideInt32(12, value2) | 0) > 4)) {
                  total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task ListLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (int i in new List<int>
            {
                x,
                0,
                2,
                1
            }

            )
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DisposeCollectionEnumerator, GetCollectionEnumerator, GetCollectionEnumeratorCurrent, MoveNextCollectionEnumerator } from "./bcl/CollectionModule.js";
        import { Add, Create } from "./bcl/ListT1Module.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const value4 = Create("System.Collections.Generic.List<System.Int32>", "System.Int32");
          Add(value4, value.x);
          Add(value4, 0);
          Add(value4, 2);
          Add(value4, 1);
          let value2 = Clone(GetCollectionEnumerator(value4));
          try {
            while (MoveNextCollectionEnumerator(value2)) {
              const value3 = GetCollectionEnumeratorCurrent(value2);
              try {
                total = total + DivideInt32(6, value3 - 1 | 0) | 0;
                total = total + Adjust(value3, CreateReference(() => value, $v => {
                  value = Clone($v, value);
                })) | 0;
                total = (Math.imul(total, 7) + value3 | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
            return total;
          } finally {
            DisposeCollectionEnumerator(value2);
          }
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if ((i & 1) != 0)
                            continue;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if (!(j & 1)) {
                  total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i == 1)
                            break;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if ((j | 0) === 1) {
                  break;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                continue;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  continue;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i == 2)
                            return sum + i;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if ((j | 0) === 2) {
                  return total + j | 0;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i == 0)
                            continue;
                        if (i > 2)
                            break;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if (j) {
                  if ((j | 0) > 2) {
                    break;
                  }
                  total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i < 1)
                            sum--;
                        else if (i == 2)
                            sum *= 2;
                        else
                            sum ^= i;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if ((j | 0) < 1) {
                  total = total - 1 | 0;
                } else {
                  total = (j | 0) === 2 ? Math.imul(total, 2) : total ^ j;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i == 1)
                            goto Done;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          $exit0: for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if ((j | 0) === 1) {
                  break $exit0;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                continue;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                  continue;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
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
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                $exit0: {
                  total = total + DivideInt32(6, j - 1 | 0) | 0;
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
                  total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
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
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                $join0: {
                  total = total + DivideInt32(6, j - 1 | 0) | 0;
                  const value = j;
                  if ((value | 0) !== 1) {
                    if ((value | 0) !== 2) {
                      break $join0;
                    }
                  } else {
                    total = total + 1 | 0;
                  }
                  total = total + 3 | 0;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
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
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                const value = j;
                if ((value | 0) <= x) {
                  if ((value | 0) === 1) {
                    total = total + j | 0;
                  }
                  total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        sum += i > 1 ? sum++ : --sum;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                const value = total;
                if ((j | 0) <= 1) {
                  merged = total - 1 | 0;
                  total = merged;
                } else {
                  merged = total;
                  total = merged + 1 | 0;
                }
                total = value + merged | 0;
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == i)
                                break;
                            sum += k;
                        }

                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                for (let k = 0; k < 3 && k !== (j | 0); k = k + 1 | 0) {
                  total = total + k | 0;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        for (int k = 0; k < 3; k++)
                        {
                            if (k == i)
                                continue;
                            sum = sum * 3 + k;
                        }

                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                for (let k = 0; k < 3; k++) {
                  if (k !== (j | 0)) {
                    total = Math.imul(total, 3) + k | 0;
                  }
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        int? part = i == 1 ? null : (int)i;
                        sum += part ?? x;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                total = total + NullableDefault((j | 0) !== 1 ? j : null, x) | 0;
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if ((int)i is> 0 and < 3)
                            sum ^= x;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                const value = j;
                if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                  total ^= x;
                }
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        if (i != 0 && 12 / i > 4)
                            continue;
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < x; j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                if (!(j && (DivideInt32(12, j) | 0) > 4)) {
                  total = (Math.imul(total, 7) + j | 0) + 1 | 0;
                }
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task NestedLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            for (int j = 0; j < 3; j++)
                for (int i = j; i < x; i++)
                {
                    sum += j;
                    try
                    {
                        sum += 6 / (i - 1);
                        int Adjust(int v) => v + x;
                        sum += Adjust(i);
                        sum = sum * 7 + i + 1;
                    }
                    catch (DivideByZeroException)
                    {
                        sum -= 3;
                    }
                }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          for (let i = 0; i < 3; i++) {
            for (let j = i; (j | 0) < (value.x | 0); j = j + 1 | 0) {
              total = total + i | 0;
              try {
                total = total + DivideInt32(6, j - 1 | 0) | 0;
                total = total + Adjust(j, CreateReference(() => value, $v => {
                  value = Clone($v, value);
                })) | 0;
                total = (Math.imul(total, 7) + j | 0) + 1 | 0;
              } catch ($caught) {
                if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                  total = total - 3 | 0;
                } else
                  throw $caught;
              }
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (!(value & 1)) {
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 2) {
                return total + value | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (value) {
                if ((value | 0) > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (value | 0) === 2 ? Math.imul(total, 2) : total ^ value;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if ((value | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              $exit0: {
                total = total + DivideInt32(6, value - 1 | 0) | 0;
                switch (value | 0) {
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
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value3 = GetArrayElement(array, i, true);
            const value = TupleGet(value3, 1);
            total = total + TupleGet(value3, 2) | 0;
            try {
              $join0: {
                total = total + DivideInt32(6, value - 1 | 0) | 0;
                const value2 = value;
                if ((value2 | 0) !== 1) {
                  if ((value2 | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value3 = GetArrayElement(array, i, true);
            const value = TupleGet(value3, 1);
            total = total + TupleGet(value3, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = value;
              if ((value2 | 0) <= x) {
                if ((value2 | 0) === 1) {
                  total = total + value | 0;
                }
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value3 = GetArrayElement(array, i, true);
            const value = TupleGet(value3, 1);
            total = total + TupleGet(value3, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = total;
              if ((value | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value2 + merged | 0;
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== (value | 0); j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== (value | 0)) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              total = total + NullableDefault((value | 0) !== 1 ? value : null, x) | 0;
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value3 = GetArrayElement(array, i, true);
            const value = TupleGet(value3, 1);
            total = total + TupleGet(value3, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              const value2 = value;
              if (!((value2 | 0) <= 0) && !((value2 | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + value | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value2 = GetArrayElement(array, i, true);
            const value = TupleGet(value2, 1);
            total = total + TupleGet(value2, 2) | 0;
            try {
              total = total + DivideInt32(6, value - 1 | 0) | 0;
              if (!(value && (DivideInt32(12, value) | 0) > 4)) {
                total = (Math.imul(total, 7) + value | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task DeconstructLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (var(i, j)in new[]
            {
                (x, 2),
                (0, 3),
                (1, x)
            }

            )
            {
                sum += j;
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { CreateArray, GetArrayElement, SetArrayElement } from "./bcl/ArrayModule.js";
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { TupleCreate, TupleGet } from "./bcl/ValueTupleModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const array2 = CreateArray(null, 3, "System.ValueTuple<System.Int32, System.Int32>", () => TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 0]));
          SetArrayElement(array2, 0, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [value.x, 2]), true);
          SetArrayElement(array2, 1, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [0, 3]), true);
          SetArrayElement(array2, 2, TupleCreate("System.ValueTuple<System.Int32, System.Int32>", 0, [1, value.x]), true);
          const array = array2;
          for (let i = 0; i < (array.length | 0); i++) {
            const value3 = GetArrayElement(array, i, true);
            const value2 = TupleGet(value3, 1);
            total = total + TupleGet(value3, 2) | 0;
            try {
              total = total + DivideInt32(6, value2 - 1 | 0) | 0;
              total = total + Adjust(value2, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + value2 | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSkipOdd() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((i & 1) != 0)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if (!(ch & 1)) {
                total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringBreakOnOne() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if ((ch | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringReturnOnTwo() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 2)
                        return sum + i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if ((ch | 0) === 2) {
                return total + ch | 0;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSkipAndStop() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 0)
                        continue;
                    if (i > 2)
                        break;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if (ch) {
                if ((ch | 0) > 2) {
                  break;
                }
                total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringMultiBranch() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i < 1)
                        sum--;
                    else if (i == 2)
                        sum *= 2;
                    else
                        sum ^= i;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if ((ch | 0) < 1) {
                total = total - 1 | 0;
              } else {
                total = (ch | 0) === 2 ? Math.imul(total, 2) : total ^ ch;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringJumpOut() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i == 1)
                        goto Done;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            Done:
                return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if ((ch | 0) === 1) {
                break;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              continue;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
                continue;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSwitchTransfer() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              $exit0: {
                total = total + DivideInt32(6, ch - 1 | 0) | 0;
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
                total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringSwitchGoto() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              $join0: {
                total = total + DivideInt32(6, ch - 1 | 0) | 0;
                const value = ch;
                if ((value | 0) !== 1) {
                  if ((value | 0) !== 2) {
                    break $join0;
                  }
                } else {
                  total = total + 1 | 0;
                }
                total = total + 3 | 0;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringGuardedCase() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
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
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              const value = ch;
              if ((value | 0) <= x) {
                if ((value | 0) === 1) {
                  total = total + ch | 0;
                }
                total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringConditionalWrite() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    sum += i > 1 ? sum++ : --sum;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let merged;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              const value = total;
              if ((ch | 0) <= 1) {
                merged = total - 1 | 0;
                total = merged;
              } else {
                merged = total;
                total = merged + 1 | 0;
              }
              total = value + merged | 0;
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringNestedBreak() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            break;
                        sum += k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              for (let j = 0; j < 3 && j !== (ch | 0); j = j + 1 | 0) {
                total = total + j | 0;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringNestedContinue() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    for (int k = 0; k < 3; k++)
                    {
                        if (k == i)
                            continue;
                        sum = sum * 3 + k;
                    }

                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              for (let j = 0; j < 3; j++) {
                if (j !== (ch | 0)) {
                  total = Math.imul(total, 3) + j | 0;
                }
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringCoalescing() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    int? part = i == 1 ? null : (int)i;
                    sum += part ?? x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { NullableDefault } from "./bcl/NullableModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              total = total + NullableDefault((ch | 0) !== 1 ? ch : null, x) | 0;
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringPattern() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if ((int)i is> 0 and < 3)
                        sum ^= x;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              const value = ch;
              if (!((value | 0) <= 0) && !((value | 0) >= 3)) {
                total ^= x;
              }
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringShortCircuit() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    if (i != 0 && 12 / i > 4)
                        continue;
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        export function Run(x) {
          x = x | 0;
          let total = 0;
          const text = x <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              if (!(ch && (DivideInt32(12, ch) | 0) > 4)) {
                total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
              }
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);

    [Fact]
    public Task StringLocalFunction() => Check(
        """
        public static int Run(int x)
        {
            int sum = 0;
            foreach (char i in x > 0 ? "a\0b" : "\u0001Ω")
            {
                try
                {
                    sum += 6 / (i - 1);
                    int Adjust(int v) => v + x;
                    sum += Adjust(i);
                    sum = sum * 7 + i + 1;
                }
                catch (DivideByZeroException)
                {
                    sum -= 3;
                }
            }

            return sum;
        }
        """,
        """
        import { RegisterType } from "./bcl/MetadataModule.js";
        import { DivideInt32 } from "./bcl/NumericModule.js";
        import { Clone, CreateReference, IsInstance } from "./bcl/RuntimeModule.js";
        import { _108a0cebdc4430d6, _c1eba4adc0194ef4 } from "./bcl/StringModule.js";

        class Probe$Closure0_0 {
          constructor() {
            RegisterType(this, ["Probe/<>c__DisplayClass0_0", "System.ValueType", "System.Object"], Probe$Closure0_0.prototype, Probe$Closure0_0.$copy);
          }
          x = 0;
          static $copy($source, $c) {
            $c ??= new Probe$Closure0_0;
            $c.x = $source.x;
            return $c;
          }
        }

        export function Run(x) {
          x = x | 0;
          function Adjust(v, arg1) {
            return v + arg1.get().x | 0;
          }
          let value = new Probe$Closure0_0;
          value.x = x | 0;
          let total = 0;
          const text = (value.x | 0) <= 0 ? "\u0001Ω" : "a\u0000b";
          for (let i = 0; i < (_108a0cebdc4430d6(text) | 0); i++) {
            const ch = _c1eba4adc0194ef4(text, i);
            try {
              total = total + DivideInt32(6, ch - 1 | 0) | 0;
              total = total + Adjust(ch, CreateReference(() => value, $v => {
                value = Clone($v, value);
              })) | 0;
              total = (Math.imul(total, 7) + ch | 0) + 1 | 0;
            } catch ($caught) {
              if (IsInstance($caught, "System.DivideByZeroException") !== null) {
                total = total - 3 | 0;
              } else
                throw $caught;
            }
          }
          return total;
        }

        """u8,
        [-2, 0, 1, 2, 4, 7]);
}
