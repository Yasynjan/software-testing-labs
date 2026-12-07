using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba7;

namespace Laba7.Tests
{
    /// <summary>
    /// Тестовые варианты способа тестирования базового пути для бинарного поиска.
    /// Каждый тест проверяет и результат (индекс), и фактически пройденный путь по потоковому графу.
    /// </summary>
    [TestClass]
    public class BasisPathTests
    {
        private static readonly int[] A = { 1, 3, 5 };

        private static void AssertPath(int[] array, int key, int expectedIndex, string expectedPath)
        {
            var r = BinarySearcher.SearchWithPath(array, key);
            Assert.AreEqual(expectedIndex, r.Index);
            Assert.AreEqual(expectedPath, string.Join("-", r.Path));
        }

        [TestMethod] // ТВ1, путь 1: пустой массив — цикл не выполняется
        public void TV1_Path1_EmptyArray() => AssertPath(Array.Empty<int>(), 5, -1, "1-2-9-10");

        [TestMethod] // ТВ2, путь 2: ключ найден на первом проходе
        public void TV2_Path2_FoundAtFirstMid() => AssertPath(A, 3, 1, "1-2-3-4-10");

        [TestMethod] // ТВ3, путь 3: array[mid] < key
        public void TV3_Path3_SearchRight() => AssertPath(A, 5, 2, "1-2-3-5-6-8-2-3-4-10");

        [TestMethod] // ТВ4, путь 4: array[mid] > key
        public void TV4_Path4_SearchLeft() => AssertPath(A, 1, 0, "1-2-3-5-7-8-2-3-4-10");

        [TestMethod] // ТВ5: ключ отсутствует (между элементами)
        public void TV5_KeyBetweenElements() => AssertPath(A, 4, -1, "1-2-3-5-6-8-2-3-5-7-8-2-9-10");

        [TestMethod] // ФТ-3: неупорядоченный массив (и отсутствующий массив) отвергаются до начала поиска
        public void InvalidInput_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => BinarySearcher.SearchWithPath(new[] { 3, 1, 2 }, 1));
            Assert.ThrowsExactly<ArgumentNullException>(() => BinarySearcher.Search(null!, 1));
        }

        [TestMethod] // НФТ-1: для массива из 100 элементов поиск любого ключа выполняет не более ⌊log2 100⌋ + 1 = 7 проходов цикла
        public void Performance_AtMost7PassesFor100Elements()
        {
            int[] a = Enumerable.Range(1, 100).Select(i => 2 * i).ToArray();
            for (int key = 0; key <= 201; key++)
            {
                int passes = BinarySearcher.SearchWithPath(a, key).Path.Count(n => n == 3); // узел 3 выполняется один раз за проход
                Assert.IsTrue(passes <= 7, $"Ключ {key}: {passes} проходов, ожидалось не более 7");
            }
        }

        [TestMethod] // Набор ТВ1–ТВ4 проходит по всем дугам графа (каждый оператор и каждая ветвь выполнены)
        public void BasisTests_CoverAllEdges()
        {
            var covered = TestCases.All.Where(t => t.BasisPath > 0)
                .SelectMany(t => BinarySearcher.SearchWithPath(t.Array, t.Key).Path.Zip(BinarySearcher.SearchWithPath(t.Array, t.Key).Path.Skip(1)))
                .ToHashSet();
            foreach (var e in FlowGraph.Edges)
                Assert.IsTrue(covered.Contains((e.From, e.To)), $"Дуга {e.From}-{e.To} не покрыта");
        }

        [TestMethod] // Цикломатическая сложность одинакова всеми тремя способами
        public void CyclomaticComplexity_AllThreeMethodsEqual4()
        {
            Assert.AreEqual(4, FlowGraph.ComplexityByRegions);
            Assert.AreEqual(4, FlowGraph.ComplexityByEdges);
            Assert.AreEqual(4, FlowGraph.ComplexityByPredicates);
            Assert.AreEqual(FlowGraph.ComplexityByEdges, FlowGraph.BasisPaths.Count);
        }

        [TestMethod] // Все тестовые варианты из отчёта совпадают с фактической работой программы
        public void AllReportTestCasesPass()
        {
            var failed = TestCases.All.Where(t => !t.Execute().Passed).Select(t => t.Name).ToList();
            Assert.AreEqual(0, failed.Count, string.Join(", ", failed));
        }
    }
}
