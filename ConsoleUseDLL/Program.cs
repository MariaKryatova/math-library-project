using System;
using MathLibrary;

namespace ConsoleUseDLL
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;


            while (true)
            {
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Возведение в степень");
                Console.WriteLine("2. Вычисление факториала");
                Console.WriteLine("3. Решение квадратного уравнения");
                Console.WriteLine("4. Демонстрация всех операций");
                Console.WriteLine("5. Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DemoPower();
                        break;
                    case "2":
                        DemoFactorial();
                        break;
                    case "3":
                        DemoQuadratic();
                        break;
                    case "4":
                        DemoAll();
                        break;
                    case "5":
                        Console.WriteLine("Программа завершена.");
                        return;
                    default:
                        Console.WriteLine("Ошибка: Неверный выбор");
                        break;
                }

            }
        }

        static void DemoPower()
        {
            Console.WriteLine("ВОЗВЕДЕНИЕ В СТЕПЕНЬ ");

            try
            {
                Console.Write("Введите число: ");
                double number = double.Parse(Console.ReadLine());

                Console.Write("Введите степень: ");
                double power = double.Parse(Console.ReadLine());

                double result = Calculator.Power(number, power);
                Console.WriteLine($"Результат: {number} ^ {power} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите корректное число");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// Вычисляет факториал числа
        /// </summary>
        static void DemoFactorial()
        {
            Console.WriteLine("ВЫЧИСЛЕНИЕ ФАКТОРИАЛА ");

            try
            {
                Console.Write("Введите число: ");
                int n = int.Parse(Console.ReadLine());

                long result = Calculator.Factorial(n);
                Console.WriteLine($"{n}! = {result}");

                Console.WriteLine("\nТаблица факториалов:");
                for (int i = 0; i <= 10; i++)
                {
                    try
                    {
                        Console.WriteLine($"{i}! = {Calculator.Factorial(i)}");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine($"{i}! = переполнение");
                        break;
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите целое число");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void DemoQuadratic()
        {
            Console.WriteLine("РЕШЕНИЕ КВАДРАТНОГО УРАВНЕНИЯ ");
            Console.WriteLine("ax^2 + bx + c = 0");

            try
            {
                Console.Write("Введите a: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Введите b: ");
                double b = double.Parse(Console.ReadLine());

                Console.Write("Введите c: ");
                double c = double.Parse(Console.ReadLine());

                QuadraticResult result = Calculator.SolveQuadratic(a, b, c);

                Console.WriteLine($"Дискриминант D = {result.Discriminant:F2}");

                if (result.HasRoots)
                {
                    if (Math.Abs(result.Root1.Value - result.Root2.Value) < 0.0001)
                    {
                        Console.WriteLine($"Корень: x = {result.Root1:F2}");
                    }
                    else
                    {
                        Console.WriteLine($"Корни: x1 = {result.Root1:F2}, x2 = {result.Root2:F2}");
                    }
                }
                else
                {
                    Console.WriteLine("Действительных корней нет");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите корректные числа");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void DemoAll()
        {
            Console.WriteLine(" ПОЛНАЯ ДЕМОНСТРАЦИЯ \n");

            Console.WriteLine("1. Возведение в степень:");
            Console.WriteLine($"   2^10 = {Calculator.Power(2, 10)}");
            Console.WriteLine($"   5^3 = {Calculator.Power(5, 3)}");
            Console.WriteLine($"   16^0.5 = {Calculator.Power(16, 0.5)}");
            Console.WriteLine();
            Console.WriteLine("\nДополнительные тесты:");
            Console.WriteLine($"10! = {Calculator.Factorial(10)}");
            Console.WriteLine($"3^4 = {Calculator.Power(3, 4)}");

            Console.WriteLine("2. Факториал:");
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine($"   {i}! = {Calculator.Factorial(i)}");
            }
            Console.WriteLine();

            Console.WriteLine("3. Квадратные уравнения:");

            QuadraticResult r1 = Calculator.SolveQuadratic(1, -5, 6);
            Console.WriteLine($"   x^2 - 5x + 6 = 0: x1 = {r1.Root1:F1}, x2 = {r1.Root2:F1}");

            QuadraticResult r2 = Calculator.SolveQuadratic(1, -6, 9);
            Console.WriteLine($"   x^2 - 6x + 9 = 0: x = {r2.Root1:F1}");

            QuadraticResult r3 = Calculator.SolveQuadratic(1, 1, 1);
            Console.WriteLine($"   x^2 + x + 1 = 0: {r3.Discriminant:F1} < 0, корней нет");
        }
    }
}