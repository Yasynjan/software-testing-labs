using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba8;

namespace Laba8.Tests
{
    /// <summary>
    /// Этап 2 — тесты, добавленные по результатам первого анализа покрытия. Они выполняют блоки,
    /// которые этап 1 не затронул: «элемент не найден», проверку упорядоченности, ошибки ввода,
    /// неизвестный пункт меню, таблицу тестовых вариантов и обрыв ввода.
    /// </summary>
    [TestClass]
    public class Stage2Tests
    {
        private static readonly int[] Odd5 = { 1, 3, 5, 7, 9 };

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
            var ex = Assert.ThrowsExactly<ArgumentException>(() => BinarySearcher.Search(new[] { 5, 1, 3 }, 1));
            Assert.AreEqual("Ошибка: массив должен быть упорядочен по возрастанию.", Format.Error(ex));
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

        [TestMethod] // Меню: неверный пункт, ошибки ввода с повтором и поиск отсутствующего элемента
        public void Console_WrongInput_AsksAgain()
        {
            string output = ConsoleRunner.Run("5", "1", "1 два 3", "5 1 3", "1 3 5 7 9", "abc", "4", "0");
            StringAssert.Contains(output, "Неизвестный пункт меню, попробуйте снова.");
            StringAssert.Contains(output, "Ошибка: «два» не является целым числом. Повторите ввод.");
            StringAssert.Contains(output, "Ошибка: массив должен быть упорядочен по возрастанию. Повторите ввод.");
            StringAssert.Contains(output, "Ошибка: искомый элемент должен быть целым числом. Повторите ввод.");
            StringAssert.Contains(output, "a[2] = 5 > 4 → ищем левее, high = 1");
            StringAssert.Contains(output, "Элемент не найден: I = −1. Шагов: 3.");
        }

        [TestMethod] // Меню: таблица тестовых вариантов ТВ1–ТВ10
        public void Console_TestTable_AllPassed() =>
            StringAssert.Contains(ConsoleRunner.Run("2", "0"), "Итого: пройдено 10 из 10.");

        [TestMethod] // Таблица действительно отмечает непройденный вариант
        public void TestReport_MarksFailedCase()
        {
            var wrong = new TestCase { Number = 1, ArrayInput = "1 3 5", KeyInput = "3", Expected = "I = 0", WhatIsChecked = "Неверный ожидаемый результат" };
            string report = TestReport.Build(new[] { wrong });
            StringAssert.Contains(report, "Получено:  I = 1 — не пройден");
            StringAssert.Contains(report, "Итого: пройдено 0 из 1.");
        }

        [TestMethod] // Ввод оборвался (Ctrl+Z) — программа завершается без аварийного сообщения
        public void Console_InputEnds_ExitsWithoutError() =>
            StringAssert.Contains(ConsoleRunner.Run("1", "1 3 5"), "Ввод завершён.");
    }
}
