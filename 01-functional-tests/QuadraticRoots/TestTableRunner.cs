using System;

namespace QuadraticRoots
{
    /// <summary>
    /// Прогоняет минимальный набор тестов (TestCase.All) через QuadraticSolver.Solve
    /// и печатает таблицу «Результаты тестирования» в формате, требуемом заданием
    /// лабораторной работы: № | a | b | c | Ожидаемый результат | Что проверяется | Результат работы программы.
    /// </summary>
    public static class TestTableRunner
    {
        public static void PrintResultsTable()
        {
            Console.WriteLine();
            Console.WriteLine("--- Результаты тестирования (минимальный набор тестов) ---");
            Console.WriteLine();

            foreach (var t in TestCases())
            {
                Console.WriteLine($"Тест {t.Number}: a={t.Case.A}, b={t.Case.B}, c={t.Case.C}");
                Console.WriteLine($"   Что проверяется:      {t.Case.WhatIsChecked}");
                Console.WriteLine($"   Ожидаемый результат:  {t.Case.ExpectedResult}");
                Console.WriteLine($"   Результат программы:  {t.ActualDescription}");
                Console.WriteLine($"   Пройден:              {(t.Passed ? "ДА" : "НЕТ")}");
                Console.WriteLine();
            }
        }

        /// <summary>Возвращает вычисленные фактические результаты по каждому тесту (используется тестовым проектом и отчётом).</summary>
        public static System.Collections.Generic.IEnumerable<(int Number, TestCase Case, string ActualDescription, bool Passed)> TestCases()
        {
            foreach (var tc in TestCase.All)
            {
                var result = QuadraticSolver.Solve(tc.A, tc.B, tc.C);
                string actual = QuadraticSolver.Describe(result);
                bool passed = EvaluatePass(tc.Number, result);
                yield return (tc.Number, tc, actual, passed);
            }
        }

        /// <summary>Соответствие фактического SolutionType ожидаемому классу для каждого из 10 тестов (см. отчёт).</summary>
        private static bool EvaluatePass(int number, QuadraticResult result)
        {
            return number switch
            {
                1 => result.Type == SolutionType.TwoRealRoots,
                2 => result.Type == SolutionType.TwoRealRoots,
                3 => result.Type == SolutionType.NoRealRoots,
                4 => result.Type == SolutionType.OneRealRoot,
                5 => result.Type == SolutionType.OneRealRoot,
                6 => result.Type == SolutionType.LinearSingleRoot,
                7 => result.Type == SolutionType.NoSolution,
                8 => result.Type == SolutionType.InfiniteSolutions,
                9 => result.Type == SolutionType.TwoRealRoots,
                10 => result.Type == SolutionType.Error,
                _ => false
            };
        }
    }
}
