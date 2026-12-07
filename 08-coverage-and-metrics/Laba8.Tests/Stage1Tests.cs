using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba8;

namespace Laba8.Tests
{
    /// <summary>
    /// Этап 1 — базовый набор, написанный до анализа покрытия: только случаи,
    /// когда искомый элемент есть в массиве (ТВ1–ТВ4), и один сценарий меню.
    /// </summary>
    [TestClass]
    public class Stage1Tests
    {
        private static readonly int[] Odd5 = { 1, 3, 5, 7, 9 };

        [TestMethod] // ТВ1
        public void KeyInMiddle_FoundOnFirstStep() =>
            Assert.AreEqual(2, BinarySearcher.Search(Odd5, 5), "Ключ 5 — средний элемент: ожидается I = 2");

        [TestMethod] // ТВ2
        public void KeyIsLast_SearchGoesRight() =>
            Assert.AreEqual(4, BinarySearcher.Search(Odd5, 9), "Ключ 9 — последний элемент: ожидается I = 4");

        [TestMethod] // ТВ3
        public void KeyIsFirst_SearchGoesLeft() =>
            Assert.AreEqual(0, BinarySearcher.Search(Odd5, 1), "Ключ 1 — первый элемент: ожидается I = 0");

        [TestMethod] // ТВ4
        public void SingleElement_Found() =>
            Assert.AreEqual(0, BinarySearcher.Search(new[] { 17 }, 17), "Один элемент, ключ есть: ожидается I = 0");

        [TestMethod] // Меню: поиск существующего элемента с выводом шагов
        public void Console_SearchExistingElement()
        {
            string output = ConsoleRunner.Run("1", "1 3 5 7 9", "9", "0");
            StringAssert.Contains(output, "Шаг 3: low = 4, high = 4, mid = 4, a[4] = 9 = 9 → элемент найден");
            StringAssert.Contains(output, "Элемент найден: I = 4. Шагов: 3.");
        }
    }
}
