using System;
using System.Linq;

namespace Laba7
{
    /// <summary>
    /// Лабораторная работа #7: «Способ тестирования базового пути».
    /// Программа выполняет бинарный поиск с выводом пройденного пути по потоковому графу,
    /// показывает потоковый граф и цикломатическую сложность, а также прогоняет тестовые варианты.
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
                Console.WriteLine(" Лабораторная работа #7. Тестирование базового пути");
                Console.WriteLine("========================================================");
                Console.WriteLine(" 1 - Выполнить бинарный поиск (с выводом пути по графу)");
                Console.WriteLine(" 2 - Показать потоковый граф и цикломатическую сложность");
                Console.WriteLine(" 3 - Показать независимые пути и результаты тестовых вариантов");
                Console.WriteLine(" 0 - Выход");
                Console.Write("Выберите пункт меню: ");

                switch ((Console.ReadLine() ?? "").Trim())
                {
                    case "1": RunSearch(); break;
                    case "2": PrintGraph(); break;
                    case "3": PrintTests(); break;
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
                if (values.Zip(values.Skip(1)).Any(p => p.First > p.Second)) { Console.WriteLine("Массив должен быть упорядочен по возрастанию."); continue; }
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

            var r = BinarySearcher.SearchWithPath(array, key);
            Console.WriteLine($"Результат: {Format.Index(r.Index)}");
            Console.WriteLine($"Пройденный путь по графу: {Format.Path(r.Path)}");
        }

        private static void PrintGraph()
        {
            Console.WriteLine();
            Console.WriteLine("--- Узлы потокового графа ---");
            foreach (var n in FlowGraph.Nodes)
                Console.WriteLine($"  {n.Number,2}{(n.IsPredicate ? " (П)" : "    ")}  {n.Statements}");
            Console.WriteLine("  (П) — предикатный узел");
            Console.WriteLine();
            Console.WriteLine("--- Дуги ---");
            Console.WriteLine("  " + string.Join(", ", FlowGraph.Edges.Select(e => $"{e.From}-{e.To}")));
            Console.WriteLine();
            Console.WriteLine("--- Регионы ---");
            foreach (var r in FlowGraph.Regions) Console.WriteLine("  " + r);
            Console.WriteLine();
            Console.WriteLine("--- Цикломатическая сложность ---");
            Console.WriteLine($"  1) по числу регионов:       V(G) = {FlowGraph.ComplexityByRegions}");
            Console.WriteLine($"  2) V(G) = E - N + 2 = {FlowGraph.EdgeCount} - {FlowGraph.NodeCount} + 2 = {FlowGraph.ComplexityByEdges}");
            Console.WriteLine($"  3) V(G) = p + 1 = {FlowGraph.PredicateCount} + 1 = {FlowGraph.ComplexityByPredicates}");
        }

        private static void PrintTests()
        {
            Console.WriteLine();
            Console.WriteLine("--- Базовое множество независимых путей ---");
            foreach (var p in FlowGraph.BasisPaths)
                Console.WriteLine($"  Путь {p.Number}: {p.Route,-18} / {p.Condition}");
            Console.WriteLine();
            Console.WriteLine("--- Тестовые варианты ---");
            int passed = 0;
            foreach (var t in TestCases.All)
            {
                var (actual, ok) = t.Execute();
                if (ok) passed++;
                Console.WriteLine($"{t.Name} ({(t.BasisPath > 0 ? $"путь {t.BasisPath}" : "дополнительный")}): {t.WhatIsChecked}");
                Console.WriteLine($"   ИД:                  {t.Input}");
                Console.WriteLine($"   ОЖ.РЕЗ.:             {t.Expected}");
                Console.WriteLine($"   Результат программы: {actual}");
                Console.WriteLine($"   Пройден:             {(ok ? "ДА" : "НЕТ")}");
            }
            Console.WriteLine($"Итого: пройдено {passed} из {TestCases.All.Count} тестовых вариантов.");
        }
    }
}
