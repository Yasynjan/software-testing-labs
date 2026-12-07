using System;
using System.Linq;

namespace Laba4
{
    /// <summary>
    /// Лабораторная работа #4: «Тестирование программ методами чёрного ящика».
    /// Программа выполняет бинарный поиск и прогоняет тестовые варианты,
    /// построенные разбиением по эквивалентности и анализом граничных значений.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================================");
                Console.WriteLine(" Лабораторная работа #4. Тестирование методами «чёрного ящика»");
                Console.WriteLine("========================================================");
                Console.WriteLine(" 1 - Выполнить бинарный поиск");
                Console.WriteLine(" 2 - Показать таблицу тестовых вариантов и результаты");
                Console.WriteLine(" 0 - Выход");
                Console.Write("Выберите пункт меню: ");

                switch ((Console.ReadLine() ?? "").Trim())
                {
                    case "1": RunSearch(); break;
                    case "2": PrintTests(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неизвестный пункт меню, попробуйте снова."); break;
                }
            }
        }

        private static void RunSearch()
        {
            int[] array;
            while (true)
            {
                Console.WriteLine("Введите упорядоченный по возрастанию массив целых чисел через пробел (можно пустой):");
                string[] parts = (Console.ReadLine() ?? "").Split(new[] { ' ', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
                var values = new int[parts.Length];
                bool parsed = true;
                for (int i = 0; i < parts.Length && parsed; i++) parsed = int.TryParse(parts[i], out values[i]);
                if (!parsed) { Console.WriteLine("Не удалось распознать целые числа, повторите ввод."); continue; }
                if (values.Zip(values.Skip(1)).Any(p => p.First > p.Second)) { Console.WriteLine(Format.Error(new ArgumentException("Массив должен быть упорядочен по возрастанию."))); continue; }
                array = values;
                break;
            }

            int key;
            while (true)
            {
                Console.Write("Искомый элемент: ");
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out key)) break;
                Console.WriteLine("Не удалось распознать целое число, повторите ввод.");
            }

            Console.WriteLine();
            Console.WriteLine($"Ищем Key = {key}. Обозначения: L — low (левая граница), M — mid (середина), H — high (правая граница);");
            Console.WriteLine("серым — отброшенная часть массива, жёлтым — середина, зелёным — найденный элемент.");
            if (array.Length == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Массив пуст: low = 0 > high = −1, искать негде, цикл не выполняется ни разу.");
            }

            int steps = 0;
            int index = BinarySearcher.Search(array, key, s =>
            {
                steps = s.Number;
                PrintStep(array, key, s);
            });

            Console.WriteLine();
            if (index >= 0)
            {
                Console.WriteLine($"Элемент найден: I = {index}. Шагов: {steps}.");
            }
            else
            {
                if (array.Length > 0) Console.WriteLine("Границы сошлись (low > high) — диапазон поиска пуст, элемента в массиве нет.");
                Console.WriteLine($"Элемент не найден: I = −1. Шагов: {steps}.");
            }
        }

        /// <summary>Рисует массив на одном шаге поиска: индексы, значения, метки L/M/H и вывод сравнения.</summary>
        private static void PrintStep(int[] a, int key, SearchStep s)
        {
            int w = Math.Max(5, a.Max(v => v.ToString().Length) + 3);
            Console.WriteLine();
            Console.WriteLine($"Шаг {s.Number}: ищем среди индексов {s.Low}…{s.High}, mid = {s.Low} + ({s.High} − {s.Low}) / 2 = {s.Mid}");

            Console.Write("  индекс: ");
            for (int i = 0; i < a.Length; i++) Console.Write(i.ToString().PadLeft(w - 1) + " ");
            Console.WriteLine();

            Console.Write("  массив: ");
            for (int i = 0; i < a.Length; i++)
            {
                bool inRange = i >= s.Low && i <= s.High;
                Console.ForegroundColor = i == s.Mid ? (a[i] == key ? ConsoleColor.Green : ConsoleColor.Yellow)
                                        : inRange ? ConsoleColor.Gray : ConsoleColor.DarkGray;
                string cell = i == s.Mid ? ("[" + a[i]).PadLeft(w - 1) + "]" : a[i].ToString().PadLeft(w - 1) + " ";
                Console.Write(cell);
            }
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("          ");
            for (int i = 0; i < a.Length; i++)
            {
                string mark = (i == s.Low ? "L" : "") + (i == s.Mid ? "M" : "") + (i == s.High ? "H" : "");
                Console.Write(mark.PadLeft(w - 1) + " ");
            }
            Console.WriteLine();

            if (s.Value == key)
                Console.WriteLine($"  a[{s.Mid}] = {s.Value} = {key} → нашли!");
            else if (s.Value < key)
                Console.WriteLine($"  a[{s.Mid}] = {s.Value} < {key} → искомое правее: отбрасываем левую часть, low = {s.Mid + 1}");
            else
                Console.WriteLine($"  a[{s.Mid}] = {s.Value} > {key} → искомое левее: отбрасываем правую часть, high = {s.Mid - 1}");
        }

        private static void PrintTests()
        {
            Console.WriteLine();
            Console.WriteLine("--- Тестовые варианты (разбиение по эквивалентности и граничные значения) ---");
            int passed = 0;
            foreach (var t in TestCases.All)
            {
                var (actual, ok) = t.Execute();
                if (ok) passed++;
                Console.WriteLine($"Тест {t.Number}: {t.WhatIsChecked}");
                Console.WriteLine($"   Исходные данные:      {t.Input}");
                Console.WriteLine($"   Предусловия:          {t.Preconditions}");
                Console.WriteLine($"   Ожидаемый результат:  {t.Expected}");
                Console.WriteLine($"   Результат программы:  {actual}");
                Console.WriteLine($"   Пройден:              {(ok ? "ДА" : "НЕТ")}");
            }
            Console.WriteLine($"Итого: пройдено {passed} из {TestCases.All.Count} тестов.");
        }
    }
}
