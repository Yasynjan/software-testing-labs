using System.Collections.Generic;

namespace Laba7
{
    /// <summary>
    /// Тестовый вариант (ТВ) способа тестирования базового пути:
    /// исходные данные (ИД) и ожидаемый результат (ОЖ.РЕЗ.) — индекс элемента и путь по графу.
    /// </summary>
    public class PathTestCase
    {
        public string Name { get; init; } = "";
        public int BasisPath { get; init; }
        public int[] Array { get; init; } = System.Array.Empty<int>();
        public int Key { get; init; }
        public int ExpectedIndex { get; init; }
        public string ExpectedPath { get; init; } = "";
        public string WhatIsChecked { get; init; } = "";

        public string Input => $"{Format.Array(Array)}; key = {Key}";
        public string Expected => $"{Format.Index(ExpectedIndex)}; путь {ExpectedPath}";

        /// <summary>Выполняет тест: фактический результат программы и признак совпадения с ожидаемым.</summary>
        public (string Actual, bool Passed) Execute()
        {
            var r = BinarySearcher.SearchWithPath(Array, Key);
            string actual = $"{Format.Index(r.Index)}; путь {Format.Path(r.Path)}";
            return (actual, actual == Expected);
        }
    }

    public static class TestCases
    {
        private static readonly int[] A = { 1, 3, 5 };

        /// <summary>
        /// ТВ1–ТВ4 покрывают базовое множество из V(G) = 4 независимых путей.
        /// ТВ5 — дополнительный: ключ отсутствует в непустом массиве, и цикл
        /// завершается по условию low > high после нескольких проходов.
        /// </summary>
        public static IReadOnlyList<PathTestCase> All { get; } = new[]
        {
            new PathTestCase { Name = "ТВ1", BasisPath = 1, Array = System.Array.Empty<int>(), Key = 5, ExpectedIndex = -1,
                ExpectedPath = "1-2-9-10", WhatIsChecked = "Путь 1: цикл не выполняется (пустой массив)" },
            new PathTestCase { Name = "ТВ2", BasisPath = 2, Array = A, Key = 3, ExpectedIndex = 1,
                ExpectedPath = "1-2-3-4-10", WhatIsChecked = "Путь 2: ключ найден на первом проходе (array[mid] == key)" },
            new PathTestCase { Name = "ТВ3", BasisPath = 3, Array = A, Key = 5, ExpectedIndex = 2,
                ExpectedPath = "1-2-3-5-6-8-2-3-4-10", WhatIsChecked = "Путь 3: array[mid] < key, поиск в правой половине" },
            new PathTestCase { Name = "ТВ4", BasisPath = 4, Array = A, Key = 1, ExpectedIndex = 0,
                ExpectedPath = "1-2-3-5-7-8-2-3-4-10", WhatIsChecked = "Путь 4: array[mid] > key, поиск в левой половине" },
            new PathTestCase { Name = "ТВ5", BasisPath = 0, Array = A, Key = 4, ExpectedIndex = -1,
                ExpectedPath = "1-2-3-5-6-8-2-3-5-7-8-2-9-10", WhatIsChecked = "Доп.: ключ отсутствует (между элементами), выход по low > high" },
        };
    }

    public static class Format
    {
        public static string Array(int[] a) => "{" + string.Join(", ", a) + "}";
        public static string Index(int i) => i >= 0 ? $"индекс = {i}" : "не найден (-1)";
        public static string Path(IEnumerable<int> p) => string.Join("-", p);
    }
}
