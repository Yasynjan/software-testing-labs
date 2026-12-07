using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba9;

namespace Laba9.Tests
{
    /// <summary>Тестовые варианты ТВ1–ТВ10 бинарного поиска и сценарии консольного меню.</summary>
    [TestClass]
    public class SearchTests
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

        [TestMethod] // ТВ5
        public void KeyBetweenElements_NotFound() =>
            Assert.AreEqual(-1, BinarySearcher.Search(Odd5, 4), "Ключа 4 нет в массиве: ожидается I = −1");

        [TestMethod] // ТВ6
        public void KeyGreaterThanMax_NotFound() =>
            Assert.AreEqual(-1, BinarySearcher.Search(Odd5, 10), "Ключ 10 больше максимума: ожидается I = −1");

        [TestMethod] // ТВ7
        public void EmptyArray_NotFound() =>
            Assert.AreEqual(-1, BinarySearcher.Search(InputParser.ParseArray(""), 5), "Пустой массив: ожидается I = −1");

        [TestMethod] // ТВ8
        public void UnsortedArray_ShowsError()
        {
            var ex = Assert.ThrowsExactly<ArgumentException>(() => BinarySearcher.EnsureSorted(new[] { 5, 1, 3 }));
            Assert.AreEqual("Ошибка: массив должен быть упорядочен по возрастанию.", Format.Error(ex));
            // Проверка вынесена из Search, но пользователь по-прежнему получает сообщение об ошибке.
            Assert.AreEqual("Ошибка: массив должен быть упорядочен по возрастанию.", Format.Answer("5 1 3", "1"));
        }

        [TestMethod] // ТВ9
        public void ArrayWithWord_ShowsError()
        {
            var ex = Assert.ThrowsExactly<FormatException>(() => InputParser.ParseArray("1 два 3"));
            Assert.AreEqual("Ошибка: «два» не является целым числом.", Format.Error(ex));
        }

        [TestMethod] // ТВ10
        public void KeyNotANumber_ShowsError()
        {
            var ex = Assert.ThrowsExactly<FormatException>(() => InputParser.ParseKey("abc"));
            Assert.AreEqual("Ошибка: искомый элемент должен быть целым числом.", Format.Error(ex));
        }

        [TestMethod] // Меню: поиск существующего элемента с выводом шагов
        public void Console_SearchExistingElement()
        {
            string output = ConsoleRunner.Run("1", "1 3 5 7 9", "9", "0");
            StringAssert.Contains(output, "Шаг 3: low = 4, high = 4, mid = 4, a[4] = 9 = 9 → элемент найден");
            StringAssert.Contains(output, "Элемент найден: I = 4. Шагов: 3.");
        }

        [TestMethod] // Меню: неверный пункт, ошибки ввода с повтором и поиск отсутствующего элемента
        public void Console_WrongInput_AsksAgain()
        {
            string output = ConsoleRunner.Run("5", "1", "1 два 3", "5 1 3", "1 3 5 7 9", "abc", "4", "0");
            StringAssert.Contains(output, "Неизвестный пункт меню, попробуйте снова.");
            StringAssert.Contains(output, "Ошибка: «два» не является целым числом. Повторите ввод.");
            StringAssert.Contains(output, "Ошибка: массив должен быть упорядочен по возрастанию. Повторите ввод.");
            StringAssert.Contains(output, "Ошибка: искомый элемент должен быть целым числом. Повторите ввод.");
            StringAssert.Contains(output, "Элемент не найден: I = −1. Шагов: 3.");
        }

        [TestMethod] // Меню: таблица тестовых вариантов ТВ1–ТВ10
        public void Console_TestTable_AllPassed() =>
            StringAssert.Contains(ConsoleRunner.Run("2", "0"), "Итого: пройдено 10 из 10.");

        [TestMethod] // Ввод оборвался (Ctrl+Z) — программа завершается без аварийного сообщения
        public void Console_InputEnds_ExitsWithoutError() =>
            StringAssert.Contains(ConsoleRunner.Run("1", "1 3 5"), "Ввод завершён.");
    }
}
