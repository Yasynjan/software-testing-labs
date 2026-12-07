using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using laba6;

namespace laba6.Tests
{
    /// <summary>
    /// Задание 1.1: сумма положительных элементов (простой цикл for, n = 10).
    /// Тесты: 0, 1, 2, m, n-1, n, n+1 проходов цикла.
    /// </summary>
    [TestClass]
    public class SumPositiveTests
    {
        [TestMethod] // Тест 1: пропуск цикла
        public void Test01_SkipLoop()
        {
            var r = LoopAlgorithms.SumPositive(new double[0]);
            Assert.AreEqual(0.0, r.Sum);
            Assert.AreEqual(0, r.Iterations);
        }

        [TestMethod] // Тест 2: один проход
        public void Test02_OnePass()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { 5 });
            Assert.AreEqual(5.0, r.Sum);
            Assert.AreEqual(1, r.Iterations);
        }

        [TestMethod] // Тест 3: два прохода
        public void Test03_TwoPasses()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { 3, -2 });
            Assert.AreEqual(3.0, r.Sum);
            Assert.AreEqual(2, r.Iterations);
        }

        [TestMethod] // Тест 4: m = 5 проходов
        public void Test04_MPasses()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { 1, -2, 3, 0, 4 });
            Assert.AreEqual(8.0, r.Sum);
            Assert.AreEqual(5, r.Iterations);
        }

        [TestMethod] // Тест 5: n - 1 = 9 проходов
        public void Test05_NMinus1Passes()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { 1, 2, 3, 4, 5, -6, 7, -8, 9 });
            Assert.AreEqual(31.0, r.Sum);
            Assert.AreEqual(9, r.Iterations);
        }

        [TestMethod] // Тест 6: n = 10 проходов (весь цикл)
        public void Test06_NPasses()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { -1, 2, -3, 4, -5, 6, -7, 8, -9, 10 });
            Assert.AreEqual(30.0, r.Sum);
            Assert.AreEqual(LoopAlgorithms.SumMaxLength, r.Iterations);
        }

        [TestMethod] // Тест 7: n + 1 = 11 проходов — выход за предел
        public void Test07_NPlus1Passes_Throws()
        {
            double[] seq = Enumerable.Range(1, 11).Select(i => (double)i).ToArray();
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.SumPositive(seq));
        }

        [TestMethod] // Тест 8: нет положительных элементов
        public void Test08_NoPositiveElements()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { -1, 0, -3.5 });
            Assert.AreEqual(0.0, r.Sum);
            Assert.AreEqual(3, r.Iterations);
        }

        [TestMethod] // Тест 9: дробные значения
        public void Test09_FractionalValues()
        {
            var r = LoopAlgorithms.SumPositive(new double[] { 0.5, -0.5, 2.25 });
            Assert.AreEqual(2.75, r.Sum);
        }

        [TestMethod] // Тест 10: последовательность не задана
        public void Test10_Null_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => LoopAlgorithms.SumPositive(null!));
        }
    }

    /// <summary>
    /// Задание 1.2: бинарный поиск (простой цикл while). Массив {2, 4, 6, 8, 10, 12, 14},
    /// максимальное число проходов n = 3.
    /// </summary>
    [TestClass]
    public class BinarySearchTests
    {
        private static readonly int[] Evens7 = { 2, 4, 6, 8, 10, 12, 14 };

        [TestMethod] // Тест 1: пропуск цикла (пустой массив)
        public void Test01_SkipLoop()
        {
            var r = LoopAlgorithms.BinarySearch(new int[0], 5);
            Assert.AreEqual(-1, r.Index);
            Assert.AreEqual(0, r.Iterations);
        }

        [TestMethod] // Тесты 2–6: 1, 2 (m = n − 1), n = 3 прохода
        [DataRow(8, 3, 1, DisplayName = "Тест 2: один проход")]
        [DataRow(4, 1, 2, DisplayName = "Тест 3: два прохода (m = n − 1)")]
        [DataRow(2, 0, 3, DisplayName = "Тест 4: n = 3 прохода, первый элемент")]
        [DataRow(14, 6, 3, DisplayName = "Тест 5: n = 3 прохода, последний элемент")]
        [DataRow(15, -1, 3, DisplayName = "Тест 6: n = 3 прохода, ключ отсутствует")]
        public void Test02to06_Passes(int key, int expectedIndex, int expectedIterations)
        {
            var r = LoopAlgorithms.BinarySearch(Evens7, key);
            Assert.AreEqual(expectedIndex, r.Index);
            Assert.AreEqual(expectedIterations, r.Iterations);
        }

        [TestMethod] // Тест 7: n + 1 = 4 прохода недостижимо — массив длиной 8 отвергается
        public void Test07_NPlus1Passes_Throws()
        {
            int[] arr = { 2, 4, 6, 8, 10, 12, 14, 16 };
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.BinarySearch(arr, 16));
        }

        [TestMethod] // Дополнительно: ни один ключ (найденный или нет) не даёт больше n = 3 проходов
        public void Test07b_NeverMoreThanNPasses()
        {
            int max = Enumerable.Range(0, 16).Max(k => LoopAlgorithms.BinarySearch(Evens7, k).Iterations);
            Assert.AreEqual(LoopAlgorithms.SearchMaxIterations, max);
        }

        [TestMethod] // Тест 8: массив не упорядочен
        public void Test08_Unsorted_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.BinarySearch(new[] { 5, 1, 3 }, 3));
        }
    }
    /// <summary>
    /// Задание 2.1: пузырьковая сортировка (вложенные циклы).
    /// Шаги 1–2: внутренний цикл при минимальном числе проходов внешнего (упорядоченный массив).
    /// Шаг 3: внешний цикл при типовом числе проходов внутреннего (массив из 10 элементов).
    /// </summary>
    [TestClass]
    public class BubbleSortTests
    {
        [TestMethod]
        [DataRow(1, 0, 0, DisplayName = "Тест 1: внутр. 0 проходов")]
        [DataRow(2, 1, 1, DisplayName = "Тест 2: внутр. 1 проход")]
        [DataRow(3, 1, 2, DisplayName = "Тест 3: внутр. 2 прохода")]
        [DataRow(6, 1, 5, DisplayName = "Тест 4: внутр. m = 5 проходов")]
        [DataRow(9, 1, 8, DisplayName = "Тест 5: внутр. n - 1 = 8 проходов")]
        [DataRow(10, 1, 9, DisplayName = "Тест 6: внутр. n = 9 проходов")]
        public void Test01to06_InnerLoop(int length, int expectedOuter, int expectedInner)
        {
            int[] sorted = Enumerable.Range(1, length).ToArray();
            var r = LoopAlgorithms.BubbleSort(sorted);
            CollectionAssert.AreEqual(sorted, r.Sorted);
            Assert.AreEqual(expectedOuter, r.OuterPasses);
            Assert.AreEqual(expectedInner, r.InnerIterations);
        }

        [TestMethod] // Тест 7: внутр. n + 1 = 10 проходов — массив из 11 элементов
        public void Test07_InnerNPlus1_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.BubbleSort(Enumerable.Range(1, 11).ToArray()));
        }

        [TestMethod]
        [DataRow(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 10, 9 }, 2, 17, DisplayName = "Тест 8: внешн. 2 прохода")]
        [DataRow(new[] { 2, 3, 4, 5, 1, 6, 7, 8, 9, 10 }, 5, 35, DisplayName = "Тест 9: внешн. m = 5 проходов")]
        [DataRow(new[] { 2, 3, 4, 5, 6, 7, 8, 1, 9, 10 }, 8, 44, DisplayName = "Тест 10: внешн. n - 1 = 8 проходов")]
        [DataRow(new[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }, 9, 45, DisplayName = "Тест 11: внешн. n = 9 проходов")]
        [DataRow(new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 1 }, 9, 45, DisplayName = "Тест 12: внешн. не более n = 9 проходов")]
        public void Test08to12_OuterLoop(int[] input, int expectedOuter, int expectedInner)
        {
            var r = LoopAlgorithms.BubbleSort(input);
            CollectionAssert.AreEqual(Enumerable.Range(1, 10).ToArray(), r.Sorted);
            Assert.AreEqual(expectedOuter, r.OuterPasses);
            Assert.AreEqual(expectedInner, r.InnerIterations);
            Assert.AreEqual(9, r.FirstPassComparisons);
        }

        [TestMethod] // Тест 13: повторяющиеся и отрицательные элементы
        public void Test13_DuplicatesAndNegatives()
        {
            int[] input = { 3, -1, 3, -1 };
            var r = LoopAlgorithms.BubbleSort(input);
            CollectionAssert.AreEqual(new[] { -1, -1, 3, 3 }, r.Sorted);
            CollectionAssert.AreEqual(new[] { 3, -1, 3, -1 }, input, "Исходный массив не должен изменяться");
            Assert.AreEqual(3, r.OuterPasses);
        }

        [TestMethod] // Тест 14: массив не задан
        public void Test14_Null_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => LoopAlgorithms.BubbleSort(null!));
        }
    }

    /// <summary>
    /// Задание 2.2: суммы элементов матрицы по столбцам (вложенные циклы).
    /// Шаги 1–2: внутренний цикл (по строкам) при 1 столбце; шаг 3: внешний цикл (по столбцам) при 3 строках.
    /// </summary>
    [TestClass]
    public class ColumnSumsTests
    {
        private static int[,] Column(int rows)
        {
            var m = new int[rows, 1];
            for (int i = 0; i < rows; i++) m[i, 0] = i + 1;
            return m;
        }

        private static int[,] Grid(int rows, int cols)
        {
            var m = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    m[i, j] = (i + 1) * (j + 1);
            return m;
        }

        [TestMethod]
        [DataRow(0, DisplayName = "Тест 1: внутр. 0 проходов")]
        [DataRow(1, DisplayName = "Тест 2: внутр. 1 проход")]
        [DataRow(2, DisplayName = "Тест 3: внутр. 2 прохода")]
        [DataRow(5, DisplayName = "Тест 4: внутр. m = 5 проходов")]
        [DataRow(9, DisplayName = "Тест 5: внутр. n - 1 = 9 проходов")]
        [DataRow(10, DisplayName = "Тест 6: внутр. n = 10 проходов")]
        public void Test01to06_InnerLoop(int rows)
        {
            var r = LoopAlgorithms.ColumnSums(Column(rows));
            CollectionAssert.AreEqual(new[] { rows * (rows + 1) / 2 }, r.Sums);
            Assert.AreEqual(1, r.OuterPasses);
            Assert.AreEqual(rows, r.InnerIterations);
        }

        [TestMethod] // Тест 7: внутр. n + 1 = 11 проходов
        public void Test07_InnerNPlus1_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.ColumnSums(Column(11)));
        }

        [TestMethod]
        [DataRow(0, DisplayName = "Тест 8: внешн. 0 проходов")]
        [DataRow(2, DisplayName = "Тест 9: внешн. 2 прохода")]
        [DataRow(5, DisplayName = "Тест 10: внешн. m = 5 проходов")]
        [DataRow(9, DisplayName = "Тест 11: внешн. n - 1 = 9 проходов")]
        [DataRow(10, DisplayName = "Тест 12: внешн. n = 10 проходов")]
        public void Test08to12_OuterLoop(int cols)
        {
            var r = LoopAlgorithms.ColumnSums(Grid(3, cols));
            CollectionAssert.AreEqual(Enumerable.Range(1, cols).Select(j => 6 * j).ToArray(), r.Sums);
            Assert.AreEqual(cols, r.OuterPasses);
            Assert.AreEqual(3 * cols, r.InnerIterations);
        }

        [TestMethod] // Тест 13: внешн. n + 1 = 11 проходов
        public void Test13_OuterNPlus1_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => LoopAlgorithms.ColumnSums(Grid(3, 11)));
        }

        [TestMethod] // Тест 14: отрицательные элементы
        public void Test14_NegativeElements()
        {
            var r = LoopAlgorithms.ColumnSums(new[,] { { 1, -2, 3 }, { -4, 5, -6 } });
            CollectionAssert.AreEqual(new[] { -3, 3, -3 }, r.Sums);
        }

        [TestMethod] // Тест 15: матрица не задана
        public void Test15_Null_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => LoopAlgorithms.ColumnSums(null!));
        }
    }

    /// <summary>Сверка таблицы тестов из отчёта (TestCases.All) с фактической работой программы.</summary>
    [TestClass]
    public class ReportTableTests
    {
        [TestMethod]
        public void AllReportTableCasesPass()
        {
            var failed = TestCases.All
                .Select(t => (t, r: t.Execute()))
                .Where(x => !x.r.Passed)
                .Select(x => $"{x.t.Task}.{x.t.Number}: ожидалось «{x.t.ExpectedResult}», получено «{x.r.Actual}»")
                .ToList();
            Assert.AreEqual(0, failed.Count, string.Join(Environment.NewLine, failed));
        }
    }
}
