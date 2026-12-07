using System;

namespace laba6
{
    /// <summary>
    /// Прогоняет набор тестов (TestCases.All) через методы LoopAlgorithms и печатает
    /// таблицу «Результаты тестирования» для каждого задания:
    /// № | Входные данные | Что проверяется | Ожидаемый результат | Результат работы программы.
    /// </summary>
    public static class TestTableRunner
    {
        public static void PrintResultsTable()
        {
            int total = 0, passed = 0;

            foreach (var (task, title) in TestCases.Tasks)
            {
                Console.WriteLine();
                Console.WriteLine($"=== Задание {task}. {title} ===");
                Console.WriteLine();

                foreach (var tc in TestCases.ForTask(task))
                {
                    var (actual, ok) = tc.Execute();
                    total++;
                    if (ok) passed++;

                    Console.WriteLine($"Тест {task}.{tc.Number}: {tc.Input}");
                    Console.WriteLine($"   Что проверяется:      {tc.WhatIsChecked}");
                    Console.WriteLine($"   Ожидаемый результат:  {tc.ExpectedResult}");
                    Console.WriteLine($"   Результат программы:  {actual}");
                    Console.WriteLine($"   Пройден:              {(ok ? "ДА" : "НЕТ")}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine($"Итого: пройдено {passed} из {total} тестов.");
        }
    }
}
