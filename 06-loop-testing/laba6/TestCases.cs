using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace laba6
{
    /// <summary>
    /// Один тест из набора тестов лабораторной работы №6 «Тестирование циклов».
    /// Набор построен по методике «белого ящика» для циклов: для простого цикла —
    /// 0, 1, 2, m (m &lt; n), n-1, n, n+1 проходов; для вложенных циклов — сначала
    /// тестируется внутренний цикл при минимальном числе проходов внешнего, затем
    /// внешний цикл при типовом числе проходов внутреннего.
    /// </summary>
    public class LoopTestCase
    {
        public string Task { get; init; } = "";
        public int Number { get; init; }
        public string Input { get; init; } = "";
        public string WhatIsChecked { get; init; } = "";
        public string ExpectedResult { get; init; } = "";
        public Func<string> Run { get; init; } = () => "";

        /// <summary>Выполняет тест: возвращает фактический результат программы и признак прохождения.</summary>
        public (string Actual, bool Passed) Execute()
        {
            string actual;
            try
            {
                actual = Run();
            }
            catch (Exception ex)
            {
                actual = Format.Error(ex);
            }
            return (actual, actual == ExpectedResult);
        }
    }

    /// <summary>Описания заданий лабораторной работы и соответствующие им наборы тестов.</summary>
    public static class TestCases
    {
        public static IReadOnlyList<(string Task, string Title)> Tasks { get; } = new[]
        {
            ("1.1", "Сумма положительных элементов последовательности (простой цикл for, n = 10)"),
            ("1.2", "Бинарный поиск элемента (простой цикл while, n = 3 для массива из 7 элементов)"),
            ("2.1", "Пузырьковая сортировка массива (вложенные циклы, длина массива до 10)"),
            ("2.2", "Суммирование элементов матрицы по столбцам (вложенные циклы, матрица до 10x10)"),
        };

        public static IReadOnlyList<LoopTestCase> ForTask(string task) => All.Where(t => t.Task == task).ToList();

        // Упорядоченный массив для бинарного поиска: {2, 4, 6, ..., 200} (a[i] = 2·(i+1)).
        // Упорядоченный массив для бинарного поиска: {2, 4, 6, 8, 10, 12, 14}.
        private static readonly int[] Evens7 = { 2, 4, 6, 8, 10, 12, 14 };

        public static IReadOnlyList<LoopTestCase> All { get; } = BuildAll();

        private static List<LoopTestCase> BuildAll()
        {
            var list = new List<LoopTestCase>();

            // ---------------- Задание 1.1: сумма положительных элементов (for) ----------------
            void Sum(int no, double[]? seq, string what, string expected, string? input = null) => list.Add(new LoopTestCase
            {
                Task = "1.1", Number = no, WhatIsChecked = what, ExpectedResult = expected,
                Input = input ?? Format.Seq(seq),
                Run = () => Format.Sum(LoopAlgorithms.SumPositive(seq!))
            });

            Sum(1, new double[0], "Пропуск цикла (0 проходов)", "сумма = 0; проходов цикла: 0");
            Sum(2, new double[] { 5 }, "Один проход цикла", "сумма = 5; проходов цикла: 1");
            Sum(3, new double[] { 3, -2 }, "Два прохода цикла", "сумма = 3; проходов цикла: 2");
            Sum(4, new double[] { 1, -2, 3, 0, 4 }, "m проходов (m = 5 < n)", "сумма = 8; проходов цикла: 5");
            Sum(5, new double[] { 1, 2, 3, 4, 5, -6, 7, -8, 9 }, "n - 1 проходов (9)", "сумма = 31; проходов цикла: 9");
            Sum(6, new double[] { -1, 2, -3, 4, -5, 6, -7, 8, -9, 10 }, "n проходов (10) — весь цикл", "сумма = 30; проходов цикла: 10");
            Sum(7, Enumerable.Range(1, 11).Select(i => (double)i).ToArray(), "n + 1 проходов (11) — выход за предел",
                "Ошибка: длина последовательности не должна превышать 10.");
            Sum(8, new double[] { -1, 0, -3.5 }, "Нет положительных элементов (условие в теле цикла всегда ложно)",
                "сумма = 0; проходов цикла: 3");
            Sum(9, new double[] { 0.5, -0.5, 2.25 }, "Дробные значения", "сумма = 2.75; проходов цикла: 3");
            Sum(10, null, "Исключённое значение: последовательность не задана", "Ошибка: данные не заданы.", "null");

            // ---------------- Задание 1.2: бинарный поиск (while) ----------------
            void Search(int no, int[]? arr, int key, string what, string expected, string? input = null) => list.Add(new LoopTestCase
            {
                Task = "1.2", Number = no, WhatIsChecked = what, ExpectedResult = expected,
                Input = (input ?? Format.Seq(arr)) + $"; key = {key}",
                Run = () => Format.Search(LoopAlgorithms.BinarySearch(arr!, key))
            });

            Search(1, new int[0], 5, "Пропуск цикла (0 проходов): пустой массив", "не найден; проходов цикла: 0");
            Search(2, Evens7, 8, "Один проход: ключ в середине массива", "индекс = 3; проходов цикла: 1");
            Search(3, Evens7, 4, "Два прохода (m = n − 1 = 2)", "индекс = 1; проходов цикла: 2");
            Search(4, Evens7, 2, "n проходов (3): первый элемент", "индекс = 0; проходов цикла: 3");
            Search(5, Evens7, 14, "n проходов (3): последний элемент", "индекс = 6; проходов цикла: 3");
            Search(6, Evens7, 15, "n проходов (3): ключ отсутствует (больше всех)", "не найден; проходов цикла: 3");
            Search(7, new[] { 2, 4, 6, 8, 10, 12, 14, 16 }, 16,
                "n + 1 проходов (4) требует массива длиной > 7 — выход за предел", "Ошибка: длина массива не должна превышать 7.");
            Search(8, new[] { 5, 1, 3 }, 3, "Исключённое значение: массив не упорядочен", "Ошибка: массив должен быть упорядочен по возрастанию.");

            // ---------------- Задание 2.1: пузырьковая сортировка (вложенные циклы) ----------------
            void Sort(int no, int[]? arr, string what, string expected, string? input = null) => list.Add(new LoopTestCase
            {
                Task = "2.1", Number = no, WhatIsChecked = what, ExpectedResult = expected,
                Input = input ?? Format.Seq(arr),
                Run = () => Format.Sort(LoopAlgorithms.BubbleSort(arr!))
            });

            // Шаг 1-2: внутренний цикл, внешний — минимальное число проходов (упорядоченный массив -> 1 проход).
            Sort(1, new[] { 7 }, "Внутр.: 0 проходов (массив из 1 элемента, оба цикла пропускаются)",
                "{7}; внешн.: 0; внутр.: 0 (в 1-м проходе: 0)");
            Sort(2, new[] { 1, 2 }, "Внутр.: 1 проход; внешн.: 1 (минимум)", "{1, 2}; внешн.: 1; внутр.: 1 (в 1-м проходе: 1)");
            Sort(3, new[] { 1, 2, 3 }, "Внутр.: 2 прохода; внешн.: 1", "{1, 2, 3}; внешн.: 1; внутр.: 2 (в 1-м проходе: 2)");
            Sort(4, new[] { -3, 0, 0, 2, 5, 8 }, "Внутр.: m = 5 проходов; внешн.: 1",
                "{-3, 0, 0, 2, 5, 8}; внешн.: 1; внутр.: 5 (в 1-м проходе: 5)");
            Sort(5, new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, "Внутр.: n - 1 = 8 проходов; внешн.: 1",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9}; внешн.: 1; внутр.: 8 (в 1-м проходе: 8)");
            Sort(6, new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, "Внутр.: n = 9 проходов; внешн.: 1",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 1; внутр.: 9 (в 1-м проходе: 9)");
            Sort(7, Enumerable.Range(1, 11).ToArray(), "Внутр.: n + 1 = 10 проходов (массив из 11 элементов) — выход за предел",
                "Ошибка: длина массива не должна превышать 10.");
            // Шаг 3: внешний цикл, внутренний — типовое число проходов (массив из 10 элементов).
            Sort(8, new[] { 1, 2, 3, 4, 5, 6, 7, 8, 10, 9 }, "Внешн.: 2 прохода",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 2; внутр.: 17 (в 1-м проходе: 9)");
            Sort(9, new[] { 2, 3, 4, 5, 1, 6, 7, 8, 9, 10 }, "Внешн.: m = 5 проходов",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 5; внутр.: 35 (в 1-м проходе: 9)");
            Sort(10, new[] { 2, 3, 4, 5, 6, 7, 8, 1, 9, 10 }, "Внешн.: n - 1 = 8 проходов",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 8; внутр.: 44 (в 1-м проходе: 9)");
            Sort(11, new[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }, "Внешн.: n = 9 проходов (обратный порядок)",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 9; внутр.: 45 (в 1-м проходе: 9)");
            Sort(12, new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 1 }, "Внешн.: попытка n + 1 = 10 проходов — цикл ограничен n = 9",
                "{1, 2, 3, 4, 5, 6, 7, 8, 9, 10}; внешн.: 9; внутр.: 45 (в 1-м проходе: 9)");
            Sort(13, new[] { 3, -1, 3, -1 }, "Повторяющиеся и отрицательные элементы (типовой случай)",
                "{-1, -1, 3, 3}; внешн.: 3; внутр.: 6 (в 1-м проходе: 3)");
            Sort(14, null, "Исключённое значение: массив не задан", "Ошибка: данные не заданы.", "null");

            // ---------------- Задание 2.2: суммы по столбцам (вложенные циклы) ----------------
            void Cols(int no, int[,]? m, string what, string expected, string? input = null) => list.Add(new LoopTestCase
            {
                Task = "2.2", Number = no, WhatIsChecked = what, ExpectedResult = expected,
                Input = input ?? Format.Matrix(m!),
                Run = () => Format.Columns(LoopAlgorithms.ColumnSums(m!))
            });

            // Шаг 1-2: внутренний цикл (по строкам), внешний — минимум (1 столбец). Элементы: 1, 2, ..., rows.
            Cols(1, Column(0), "Внутр.: 0 проходов (0 строк); внешн.: 1", "суммы = {0}; внешн.: 1; внутр.: 0", "0x1 (нет строк)");
            Cols(2, Column(1), "Внутр.: 1 проход; внешн.: 1", "суммы = {1}; внешн.: 1; внутр.: 1");
            Cols(3, Column(2), "Внутр.: 2 прохода; внешн.: 1", "суммы = {3}; внешн.: 1; внутр.: 2");
            Cols(4, Column(5), "Внутр.: m = 5 проходов; внешн.: 1", "суммы = {15}; внешн.: 1; внутр.: 5");
            Cols(5, Column(9), "Внутр.: n - 1 = 9 проходов; внешн.: 1", "суммы = {45}; внешн.: 1; внутр.: 9");
            Cols(6, Column(10), "Внутр.: n = 10 проходов; внешн.: 1", "суммы = {55}; внешн.: 1; внутр.: 10");
            Cols(7, Column(11), "Внутр.: n + 1 = 11 проходов — выход за предел", "Ошибка: размер матрицы не должен превышать 10x10.");
            // Шаг 3: внешний цикл (по столбцам), внутренний — типовое значение (3 строки). a[i,j] = (i+1)·(j+1).
            Cols(8, Grid(3, 0), "Внешн.: 0 проходов (0 столбцов)", "суммы = {}; внешн.: 0; внутр.: 0", "3x0 (нет столбцов)");
            Cols(9, Grid(3, 2), "Внешн.: 2 прохода; внутр.: 3 (типовое)", "суммы = {6, 12}; внешн.: 2; внутр.: 6");
            Cols(10, Grid(3, 5), "Внешн.: m = 5 проходов", "суммы = {6, 12, 18, 24, 30}; внешн.: 5; внутр.: 15");
            Cols(11, Grid(3, 9), "Внешн.: n - 1 = 9 проходов",
                "суммы = {6, 12, 18, 24, 30, 36, 42, 48, 54}; внешн.: 9; внутр.: 27");
            Cols(12, Grid(3, 10), "Внешн.: n = 10 проходов",
                "суммы = {6, 12, 18, 24, 30, 36, 42, 48, 54, 60}; внешн.: 10; внутр.: 30");
            Cols(13, Grid(3, 11), "Внешн.: n + 1 = 11 проходов — выход за предел", "Ошибка: размер матрицы не должен превышать 10x10.");
            Cols(14, new[,] { { 1, -2, 3 }, { -4, 5, -6 } }, "Отрицательные элементы (типовой случай 2x3)",
                "суммы = {-3, 3, -3}; внешн.: 3; внутр.: 6");
            Cols(15, null, "Исключённое значение: матрица не задана", "Ошибка: данные не заданы.", "null");

            return list;
        }

        /// <summary>Матрица rows x 1 с элементами 1, 2, ..., rows.</summary>
        private static int[,] Column(int rows)
        {
            var m = new int[rows, 1];
            for (int i = 0; i < rows; i++) m[i, 0] = i + 1;
            return m;
        }

        /// <summary>Матрица rows x cols с элементами a[i,j] = (i+1)·(j+1).</summary>
        private static int[,] Grid(int rows, int cols)
        {
            var m = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    m[i, j] = (i + 1) * (j + 1);
            return m;
        }
    }

    /// <summary>Человекочитаемое описание входных данных и результатов — используется в меню программы, в таблице тестов и в отчёте.</summary>
    public static class Format
    {
        /// <summary>
        /// Понятное пользователю сообщение об ошибке — одно и то же в меню программы и в таблице тестов
        /// (вместо имени исключения): «Ошибка: длина массива не должна превышать 10.»
        /// </summary>
        public static string Error(Exception ex)
        {
            if (ex is ArgumentNullException) return "Ошибка: данные не заданы.";
            string text = System.Text.RegularExpressions.Regex.Replace(ex.Message, @"\s*\(Parameter '[^']*'\)\s*$", "");
            return "Ошибка: " + char.ToLower(text[0]) + text[1..];
        }

        private static string Num(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);

        public static string Seq(double[]? s) => s == null ? "null" : "{" + string.Join(", ", s.Select(Num)) + "}";

        public static string Seq(int[]? s) => s == null ? "null" : "{" + string.Join(", ", s) + "}";

        /// <summary>Матрица выводится полностью, по строкам: 3x2: {1, 2}, {2, 4}, {3, 6}.</summary>
        public static string Matrix(int[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            var r = Enumerable.Range(0, rows)
                .Select(i => "{" + string.Join(", ", Enumerable.Range(0, cols).Select(j => m[i, j])) + "}");
            return $"{rows}x{cols}: " + string.Join(", ", r);
        }
        public static string Sum(SumResult r) => $"сумма = {Num(r.Sum)}; проходов цикла: {r.Iterations}";

        public static string Search(SearchResult r) =>
            (r.Index >= 0 ? $"индекс = {r.Index}" : "не найден") + $"; проходов цикла: {r.Iterations}";

        public static string Sort(SortResult r) =>
            $"{Seq(r.Sorted)}; внешн.: {r.OuterPasses}; внутр.: {r.InnerIterations} (в 1-м проходе: {r.FirstPassComparisons})";

        public static string Columns(ColumnSumsResult r) =>
            $"суммы = {{{string.Join(", ", r.Sums)}}}; внешн.: {r.OuterPasses}; внутр.: {r.InnerIterations}";
    }
}
