using System;

namespace MathLibrary
{
    public class MathLib
    {
        private static ulong previous_;
        private static ulong current_;
        private static uint index_;


        public static ulong Factorial(int n)
        {
            if (n < 0) return 0;
            if (n == 0 || n == 1) return 1;

            ulong result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= (ulong)i;
            }
            return result;
        }

        public static bool IsFactorialOverflow(int n)
        {
            if (n < 0) return false;

            ulong result = 1;
            for (int i = 2; i <= n; i++)
            {
                if (result > ulong.MaxValue / (ulong)i)
                {
                    return true;
                }
                result *= (ulong)i;
            }
            return false;
        }


        public static void FibonacciInit(ulong a, ulong b)
        {
            index_ = 0;
            current_ = a;
            previous_ = b;
        }


        public static bool FibonacciNext()
        {
            if ((ulong.MaxValue - previous_ < current_) ||
                (uint.MaxValue == index_))
            {
                return false;
            }

            if (index_ > 0)
            {
                previous_ += current_;
            }

            ulong temp = current_;
            current_ = previous_;
            previous_ = temp;

            index_++;
            return true;
        }


        public static ulong FibonacciCurrent()
        {
            return current_;
        }

        public static uint FibonacciIndex()
        {
            return index_;
        }
    }
}