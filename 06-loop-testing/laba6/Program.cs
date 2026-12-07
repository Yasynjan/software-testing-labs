using System;
using System.Globalization;
using System.Linq;

namespace laba6
{
    /// <summary>
    /// Лабораторная работа №6: «Тестирование циклов». Программа реализует четыре
    /// циклических алгоритма (LoopAlgorithms) — они и являются предметом тестирования:
    /// 1.1 сумма положительных элементов (for), 1.2 бинарный поиск (while),
    /// 2.1 пузырьковая сортировка и 2.2 суммы элементов матрицы по столбцам (вложенные циклы).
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
                Console.WriteLine(" Лабораторная работа #6. Тестирование циклов");
                Console.WriteLine("========================================================");
                Console.WriteLine(" 1 - Сумма положительных элементов последовательности (for)");
                Console.WriteLine(" 2 - Бинарный поиск элемента в упорядоченном массиве (while)");
                Console.WriteLine(" 3 - Пузырьковая сортировка массива (вложенные циклы)");
                Console.WriteLine(" 4 - Суммы элементов матрицы по столбцам (вложенные циклы)");
                Console.WriteLine(" 5 - Показать таблицу результатов тестирования");
                Console.WriteLine(" 0 - Выход");
                Console.Write("Выберите пункт меню: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                try
                {
                    switch (choice)
                    {
                        case "1": RunSum(); break;
                        case "2": RunSearch(); break;
                        case "3": RunSort(); break;
                        case "4": RunColumnSums(); break;
                        case "5": TestTableRunner.PrintResultsTable(); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Неизвестный пункт меню, попробуйте снова."); break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(Format.Error(ex));
                }
            }
        }

        private static void RunSum()
        {
            Console.WriteLine($"Введите элементы последовательности через пробел (не более {LoopAlgorithms.SumMaxLength}):");
            double[] seq = ReadDoubles();
            Console.WriteLine($"Результат: {Format.Sum(LoopAlgorithms.SumPositive(seq))}");
        }

        private static void RunSearch()
        {
            Console.WriteLine($"Введите упорядоченный по возрастанию массив целых чисел через пробел (не более {LoopAlgorithms.SearchMaxLength}):");
            int[] arr = ReadInts();
            int key = ReadInt("Искомый элемент: ");
            Console.WriteLine($"Результат: {Format.Search(LoopAlgorithms.BinarySearch(arr, key))}");
        }

        private static void RunSort()
        {
            Console.WriteLine($"Введите элементы массива через пробел (не более {LoopAlgorithms.SortMaxLength}):");
            int[] arr = ReadInts();
            Console.WriteLine($"Результат: {Format.Sort(LoopAlgorithms.BubbleSort(arr))}");
        }

        private static void RunColumnSums()
        {
            int rows = ReadInt($"Число строк (0..{LoopAlgorithms.MatrixMaxSize}): ");
            int cols = ReadInt($"Число столбцов (0..{LoopAlgorithms.MatrixMaxSize}): ");
            if (rows < 0 || cols < 0)
            {
                Console.WriteLine("Размеры матрицы не могут быть отрицательными.");
                return;
            }
            if (rows > LoopAlgorithms.MatrixMaxSize || cols > LoopAlgorithms.MatrixMaxSize)
            {
                Console.WriteLine($"Ошибка: размер матрицы не должен превышать {LoopAlgorithms.MatrixMaxSize}x{LoopAlgorithms.MatrixMaxSize}.");
                return;
            }

            var m = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                while (true)
                {
                    Console.Write($"Строка {i + 1} ({cols} чисел через пробел): ");
                    int[] row = ReadInts();
                    if (row.Length == cols)
                    {
                        for (int j = 0; j < cols; j++) m[i, j] = row[j];
                        break;
                    }
                    Console.WriteLine($"Нужно ввести ровно {cols} чисел.");
                }
            }
            Console.WriteLine($"Результат: {Format.Columns(LoopAlgorithms.ColumnSums(m))}");
        }

        private static double[] ReadDoubles()
        {
            while (true)
            {
                string[] parts = ReadParts();
                var values = new double[parts.Length];
                bool ok = true;
                for (int i = 0; i < parts.Length && ok; i++)
                {
                    ok = double.TryParse(parts[i].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]);
                }
                if (ok) return values;
                Console.WriteLine("Не удалось распознать числа, повторите ввод.");
            }
        }

        private static int[] ReadInts()
        {
            while (true)
            {
                string[] parts = ReadParts();
                var values = new int[parts.Length];
                if (parts.Select((p, i) => int.TryParse(p, out values[i])).All(ok => ok)) return values;
                Console.WriteLine("Не удалось распознать целые числа, повторите ввод.");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out int value)) return value;
                Console.WriteLine("Не удалось распознать целое число, повторите ввод.");
            }
        }

        private static string[] ReadParts() =>
            (Console.ReadLine() ?? "").Split(new[] { ' ', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
    }
}
