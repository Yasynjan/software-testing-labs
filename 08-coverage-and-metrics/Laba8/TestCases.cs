using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Laba8
{
    /// <summary>Тестовый вариант: строки, которые вводит пользователь, и ответ, который он должен увидеть.</summary>
    public sealed class TestCase
    {
        public int Number { get; init; }
        public string ArrayInput { get; init; } = "";
        public string KeyInput { get; init; } = "";
        public string Expected { get; init; } = "";
        public string WhatIsChecked { get; init; } = "";

        public (string Actual, bool Passed) Execute()
        {
            string actual = Format.Answer(ArrayInput, KeyInput);
            return (actual, actual == Expected);
        }
    }

    public static class TestCases
    {
        public static IReadOnlyList<TestCase> All { get; } = Build();

        private static List<TestCase> Build()
        {
            var list = new List<TestCase>();
            void Add(string array, string key, string expected, string what) => list.Add(new TestCase
            {
                Number = list.Count + 1, ArrayInput = array, KeyInput = key, Expected = expected, WhatIsChecked = what,
            });

            // Этап 1: искомый элемент есть в массиве
            Add("1 3 5 7 9", "5", "I = 2", "Ключ — средний элемент, найден на первом шаге");
            Add("1 3 5 7 9", "9", "I = 4", "Ключ — последний элемент, поиск идёт вправо");
            Add("1 3 5 7 9", "1", "I = 0", "Ключ — первый элемент, поиск идёт влево");
            Add("17", "17", "I = 0", "Массив из одного элемента, ключ найден");
            // Этап 2: элемента нет и ошибки ввода
            Add("1 3 5 7 9", "4", "I = −1", "Ключа нет, значение между элементами");
            Add("1 3 5 7 9", "10", "I = −1", "Ключ больше максимального элемента");
            Add("", "5", "I = −1", "Пустой массив");
            Add("5 1 3", "1", "Ошибка: массив должен быть упорядочен по возрастанию.", "Массив не упорядочен");
            Add("1 два 3", "2", "Ошибка: «два» не является целым числом.", "В массиве есть не число");
            Add("1 3 5", "abc", "Ошибка: искомый элемент должен быть целым числом.", "Ключ не является числом");
            return list;
        }
    }

    /// <summary>Текст таблицы тестовых вариантов с отметкой «пройден» / «не пройден».</summary>
    public static class TestReport
    {
        public static string Build(IReadOnlyList<TestCase> cases)
        {
            var sb = new StringBuilder();
            int passed = 0;
            foreach (var t in cases)
            {
                var (actual, ok) = t.Execute();
                if (ok)
                {
                    passed++;
                }

                sb.AppendLine($"ТВ{t.Number}: {t.WhatIsChecked}");
                sb.AppendLine($"   Массив: «{t.ArrayInput}», ключ: «{t.KeyInput}»");
                sb.AppendLine($"   Ожидается: {t.Expected}");
                sb.AppendLine($"   Получено:  {actual} — {(ok ? "пройден" : "не пройден")}");
            }

            sb.AppendLine($"Итого: пройдено {passed} из {cases.Count}.");
            return sb.ToString();
        }
    }

    public static class Format
    {
        /// <summary>Разбирает ввод, выполняет поиск и возвращает ответ так, как его видит пользователь.</summary>
        public static string Answer(string arrayLine, string keyLine)
        {
            try
            {
                return Result(BinarySearcher.Search(InputParser.ParseArray(arrayLine), InputParser.ParseKey(keyLine)));
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException)
            {
                return Error(ex);
            }
        }

        public static string Result(int index) => index >= 0 ? $"I = {index}" : "I = −1";

        /// <summary>Понятное пользователю сообщение об ошибке — одно и то же в меню и в таблице тестов.</summary>
        public static string Error(Exception ex) => "Ошибка: " + char.ToLower(ex.Message[0]) + ex.Message[1..];

        public static string Step(SearchStep s, int key)
        {
            string head = $"Шаг {s.Number}: low = {s.Low}, high = {s.High}, mid = {s.Mid}, a[{s.Mid}] = {s.Value}";
            if (s.Value == key)
            {
                return head + $" = {key} → элемент найден";
            }

            if (s.Value < key)
            {
                return head + $" < {key} → ищем правее, low = {s.Mid + 1}";
            }

            return head + $" > {key} → ищем левее, high = {s.Mid - 1}";
        }
    }
}
