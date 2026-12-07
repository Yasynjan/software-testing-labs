using System;
using System.Collections.Generic;
using System.Linq;

namespace Laba4
{
    /// <summary>
    /// Тестовый вариант из таблицы 3 задания: исходные данные, ожидаемый результат (постусловие),
    /// предусловия и что проверяется. Варианты построены разбиением по эквивалентности
    /// и анализом граничных значений.
    /// </summary>
    public class TestCase
    {
        public int Number { get; init; }
        public int[]? Array { get; init; }
        public int Key { get; init; }
        public string Expected { get; init; } = "";
        public string Preconditions { get; init; } = "";
        public string WhatIsChecked { get; init; } = "";

        public string Input => $"M = {Format.Array(Array)}; Key = {Format.Key(Key)}";

        /// <summary>Выполняет поиск; исключение записывается как имя его типа.</summary>
        public (string Actual, bool Passed) Execute()
        {
            string actual;
            try { actual = Format.Result(BinarySearcher.Search(Array!, Key)); }
            catch (Exception ex) { actual = Format.Error(ex); }
            return (actual, actual == Expected);
        }
    }

    public static class TestCases
    {
        private static readonly int[] Even4 = { 17, 21, 23, 29 };

        public static IReadOnlyList<TestCase> All { get; } = Build();

        private static List<TestCase> Build()
        {
            var list = new List<TestCase>();
            void Add(int[]? array, int key, string expected, string pre, string what) => list.Add(new TestCase
            {
                Number = list.Count + 1, Array = array, Key = key, Expected = expected, Preconditions = pre, WhatIsChecked = what,
            });

            Add(new[] { 17 }, 17, "I = 0", "Массив отсортирован, 1 элемент. Искомый элемент находится в массиве", "Граница: массив из одного элемента, элемент найден");
            Add(new[] { 17 }, 0, "I = −1", "Массив отсортирован, 1 элемент. Искомого элемента нет в массиве", "Граница: массив из одного элемента, элемент не найден");
            Add(Even4, 17, "I = 0", "Массив отсортирован, чётное кол-во элементов (4). Искомый элемент в массиве", "Граница: ключ — первый элемент");
            Add(Even4, 29, "I = 3", "Массив отсортирован, чётное кол-во элементов (4). Искомый элемент в массиве", "Граница: ключ — последний элемент");
            Add(Even4, 16, "I = −1", "Массив отсортирован, чётное кол-во элементов (4). Искомого элемента нет", "Граница: ключ на 1 меньше минимального элемента");
            Add(Even4, 30, "I = −1", "Массив отсортирован, чётное кол-во элементов (4). Искомого элемента нет", "Граница: ключ на 1 больше максимального элемента");
            Add(new[] { 17, 18, 21, 23, 29, 38, 41 }, 23, "I = 3", "Массив отсортирован, нечётное кол-во элементов (7). Искомый элемент в массиве", "Класс: нечётное кол-во, ключ — средний элемент");
            Add(new[] { 21, 23, 29, 33, 38 }, 25, "I = −1", "Массив отсортирован, нечётное кол-во элементов (5). Искомого элемента нет", "Класс: ключ между элементами массива");
            Add(System.Array.Empty<int>(), 5, "I = −1", "Массив пустой", "Граница: массив нулевой длины");
            Add(new[] { 17, 29, 21, 23 }, 17, "Ошибка: массив должен быть упорядочен по возрастанию.", "Массив не отсортирован и имеет не менее одного элемента. Искомый элемент в массиве", "Класс: предусловие не выполнено");
            return list;
        }
    }

    public static class Format
    {
        /// <summary>Понятное пользователю сообщение об ошибке — одно и то же в меню программы и в таблице тестов.</summary>
        public static string Error(Exception ex)
        {
            if (ex is ArgumentNullException) return "Ошибка: массив не задан.";
            string text = System.Text.RegularExpressions.Regex.Replace(ex.Message, @"\s*\(Parameter '[^']*'\)\s*$", "");
            return "Ошибка: " + char.ToLower(text[0]) + text[1..];
        }

        public static string Array(int[]? a)
        {
            if (a == null) return "null";
            if (a.Length <= 8) return "{" + string.Join(", ", a.Select(Key)) + "}";
            return "{" + string.Join(", ", a.Take(3)) + ", …, " + a[^1] + "} (" + a.Length + " эл.)";
        }

        public static string Key(int k) => k switch { int.MaxValue => "int.MaxValue", int.MinValue => "int.MinValue", _ => k.ToString() };

        public static string Result(int index) => index >= 0 ? $"I = {index}" : "I = −1";
    }
}
