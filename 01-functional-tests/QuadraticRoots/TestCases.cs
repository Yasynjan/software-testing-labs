using System.Collections.Generic;

namespace QuadraticRoots
{
    /// <summary>
    /// Один тест из минимального набора тестов (см. отчёт по лабораторной работе №1).
    /// Набор построен методом «чёрного ящика»: классы эквивалентности входных данных
    /// (a = 0 / a != 0, знак дискриминанта, нулевой корень, знак a) + граничные значения
    /// (D = 0 как граница между «есть корни» и «корней нет», переполнение double).
    /// </summary>
    public class TestCase
    {
        public int Number { get; init; }
        public double A { get; init; }
        public double B { get; init; }
        public double C { get; init; }
        public string ExpectedResult { get; init; } = "";
        public string WhatIsChecked { get; init; } = "";

        /// <summary>Минимальный набор тестов, требуемый заданием лабораторной работы.</summary>
        public static IReadOnlyList<TestCase> All { get; } = new List<TestCase>
        {
            new TestCase
            {
                Number = 1, A = 1, B = -3, C = 2,
                ExpectedResult = "x1 = 2; x2 = 1 (D = 1 > 0)",
                WhatIsChecked = "Случай вещественных корней (D > 0), класс a != 0"
            },
            new TestCase
            {
                Number = 2, A = 1, B = -5, C = 0,
                ExpectedResult = "x1 = 5; x2 = 0 (D = 25 > 0)",
                WhatIsChecked = "Нулевой корень (c = 0) — граничное значение выходного класса"
            },
            new TestCase
            {
                Number = 3, A = 1, B = 2, C = 5,
                ExpectedResult = "вещественных корней нет (D = -16 < 0)",
                WhatIsChecked = "Случай комплексных (мнимых) корней, класс D < 0"
            },
            new TestCase
            {
                Number = 4, A = 1, B = -4, C = 4,
                ExpectedResult = "x = 2 (кратный корень, D = 0)",
                WhatIsChecked = "Граница между D > 0 и D < 0 — критерий С1 (ветвь D = 0)"
            },
            new TestCase
            {
                Number = 5, A = 2, B = 0, C = 0,
                ExpectedResult = "x = 0 (кратный корень, D = 0)",
                WhatIsChecked = "Оба корня равны нулю (b = 0, c = 0) — граничное значение"
            },
            new TestCase
            {
                Number = 6, A = 0, B = 3, C = -9,
                ExpectedResult = "x = 3 (уравнение линейное)",
                WhatIsChecked = "Вырождение в линейное уравнение, класс a = 0, b != 0"
            },
            new TestCase
            {
                Number = 7, A = 0, B = 0, C = 7,
                ExpectedResult = "решений нет (0 = 7)",
                WhatIsChecked = "Класс a = 0, b = 0, c != 0 — уравнение-противоречие"
            },
            new TestCase
            {
                Number = 8, A = 0, B = 0, C = 0,
                ExpectedResult = "решений бесконечно много (0 = 0)",
                WhatIsChecked = "Класс a = 0, b = 0, c = 0 — тождество"
            },
            new TestCase
            {
                Number = 9, A = -1, B = 2, C = 3,
                ExpectedResult = "x1 = -1; x2 = 3 (D = 16 > 0)",
                WhatIsChecked = "Отрицательный старший коэффициент a < 0 — корректность знаков"
            },
            new TestCase
            {
                Number = 10, A = 1e200, B = 1e200, C = 1e200,
                ExpectedResult = "программа не должна упасть — ошибка вычисления (переполнение double)",
                WhatIsChecked = "Граничное значение типа double: b*b и 4ac переполняются (Infinity/NaN)"
            },
        };
    }
}
