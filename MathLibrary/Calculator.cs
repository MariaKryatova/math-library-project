using System;

namespace MathLibrary
{
    public static class Calculator
    {
        private const double Epsilon = 1e-10;

        public static double Power(double number, double power)
        {
            if (double.IsNaN(number) || double.IsNaN(power))
                throw new ArgumentException("Входные данные не могут быть NaN");

            if (double.IsInfinity(number) || double.IsInfinity(power))
                throw new ArgumentException("Входные данные не могут быть бесконечностью");

            return Math.Pow(number, power);
        }

        public static long Factorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Факториал отрицательного числа не определен");
            }
            if (n > 20)
                throw new ArgumentException("Факториал больше 20 вызывает переполнение типа long");
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                if (result > long.MaxValue / i)
                {
                    throw new OverflowException($"Переполнение при вычислении факториала {n}");
                }
                checked
                {
                    result *= i;
                }
            }
            return result;
        }

        public static QuadraticResult SolveQuadratic(double a, double b, double c)
        {
            if (Math.Abs(a) < Epsilon)
            {
                throw new ArgumentException("Коэффициент a не может быть равен нулю");
            }

            double discriminant = b * b - 4 * a * c;

            QuadraticResult result = new QuadraticResult();
            result.Discriminant = discriminant;

            if (Math.Abs(discriminant) < Epsilon)
            {
                result.Root1 = -b / (2 * a);
                result.Root2 = result.Root1;
                result.HasRoots = true;
            }
            else if (discriminant > 0)
            {
                double sqrtD = Math.Sqrt(discriminant);
                result.Root1 = (-b + sqrtD) / (2 * a);
                result.Root2 = (-b - sqrtD) / (2 * a);
                result.HasRoots = true;
            }
            else
            {
                result.HasRoots = false;
            }

            return result;
        }
    }

    public class QuadraticResult
    {
        public double Discriminant { get; set; }
        public double? Root1 { get; set; }
        public double? Root2 { get; set; }
        public bool HasRoots { get; set; }
    }
}