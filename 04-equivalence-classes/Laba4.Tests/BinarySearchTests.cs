using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba4;

namespace Laba4.Tests
{
    /// <summary>
    /// Модульные тесты бинарного поиска (ЛР №4). Каждый метод соответствует строкам таблицы 1 отчёта (форма «Таблица 3» из задания)
    /// и использует Assert.AreEqual / Assert.AreNotEqual с поясняющим комментарием.
    /// </summary>
    [TestClass]
    public class BinarySearchTests
    {
        private static readonly int[] Even4 = { 17, 21, 23, 29 };

        [TestMethod] // Тесты 1–2: массив из одного элемента
        public void SingleElement()
        {
            Assert.AreEqual(0, BinarySearcher.Search(new[] { 17 }, 17), "Один элемент, ключ есть: ожидается I = 0");
            Assert.AreEqual(-1, BinarySearcher.Search(new[] { 17 }, 0), "Один элемент, ключа нет: ожидается I = −1");
        }

        [TestMethod] // Тесты 3–6: граничные значения на массиве с чётным числом элементов
        public void BoundaryValues_EvenCount()
        {
            Assert.AreEqual(0, BinarySearcher.Search(Even4, 17), "Ключ — первый элемент: ожидается I = 0");
            Assert.AreEqual(3, BinarySearcher.Search(Even4, 29), "Ключ — последний элемент: ожидается I = 3");
            Assert.AreEqual(-1, BinarySearcher.Search(Even4, 16), "Ключ на 1 меньше минимума: ожидается I = −1");
            Assert.AreEqual(-1, BinarySearcher.Search(Even4, 30), "Ключ на 1 больше максимума: ожидается I = −1");
        }

        [TestMethod] // Тест 7: нечётное число элементов, ключ — средний элемент
        public void OddCount_MiddleElement() =>
            Assert.AreEqual(3, BinarySearcher.Search(new[] { 17, 18, 21, 23, 29, 38, 41 }, 23), "Ключ — средний элемент: ожидается I = 3");

        [TestMethod] // Тест 8: ключа нет, значение между элементами
        public void KeyBetweenElements()
        {
            int i = BinarySearcher.Search(new[] { 21, 23, 29, 33, 38 }, 25);
            Assert.AreEqual(-1, i, "Ключа 25 нет в массиве: ожидается I = −1");
            Assert.AreNotEqual(1, i, "Нельзя возвращать индекс соседнего элемента 23");
        }

        [TestMethod] // Тест 9: массив нулевой длины
        public void EmptyArray() =>
            Assert.AreEqual(-1, BinarySearcher.Search(Array.Empty<int>(), 5), "Пустой массив: ожидается I = −1");

        [TestMethod] // Тест 10: массив не отсортирован
        public void UnsortedArray_Throws() =>
            Assert.ThrowsExactly<ArgumentException>(() => BinarySearcher.Search(new[] { 17, 29, 21, 23 }, 17), "Неотсортированный массив: ожидается ArgumentException");

        [TestMethod] // Assert.AreNotEqual: найденный элемент не даёт −1, отсутствующий не даёт индекс крайнего элемента
        public void FoundAndNotFound_AreNotEqual()
        {
            Assert.AreNotEqual(-1, BinarySearcher.Search(Even4, 23), "Элемент 23 есть в массиве — результат не должен быть −1");
            Assert.AreNotEqual(0, BinarySearcher.Search(Even4, 16), "Элемента 16 нет — нельзя возвращать индекс первого элемента");
            Assert.AreNotEqual(3, BinarySearcher.Search(Even4, 30), "Элемента 30 нет — нельзя возвращать индекс последнего элемента");
        }

        [TestMethod] // Таблица 3 из отчёта совпадает с фактической работой программы
        public void AllTableCasesPass()
        {
            var failed = TestCases.All.Where(t => !t.Execute().Passed).Select(t => t.Number).ToList();
            Assert.AreEqual(0, failed.Count, "Не пройдены тесты: " + string.Join(", ", failed));
        }
    }
}
