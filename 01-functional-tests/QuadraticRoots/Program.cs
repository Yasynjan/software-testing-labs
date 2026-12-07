using System;
using System.Globalization;

namespace QuadraticRoots
{
    /// <summary>
    /// Лабораторная работа №1: «Тестирование программ методом чёрного ящика.
    /// Разработка тестов». Программа находит вещественные корни квадратного
    /// уравнения a*x^2 + b*x + c = 0 — это и есть предмет тестирования (SUT),
    /// реализованный в QuadraticSolver.Solve.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================================");
                Console.WriteLine(" Программа поиска вещественных корней квадратного уравнения");
                Console.WriteLine("========================================================");
                Console.WriteLine(" 1 - Решить уравнение (ввести a, b, c)");
                Console.WriteLine(" 2 - Показать таблицу результатов тестирования");
                Console.WriteLine(" 0 - Выход");
                Console.Write("Выберите пункт меню: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                switch (choice)
                {
                    case "1":
                        SolveOnce();
                        break;
                    case "2":
                        TestTableRunner.PrintResultsTable();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню, попробуйте снова.");
                        break;
                }
            }
        }

        private static void SolveOnce()
        {
            Console.WriteLine();
            Console.WriteLine("Уравнение вида a*x^2 + b*x + c = 0");
            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double c = ReadDouble("c = ");

            var result = QuadraticSolver.Solve(a, b, c);
            Console.WriteLine($"Результат: {QuadraticSolver.Describe(result)}");
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    return value;
                }
                Console.WriteLine("Не удалось распознать число, повторите ввод.");
            }
        }
    }
}
