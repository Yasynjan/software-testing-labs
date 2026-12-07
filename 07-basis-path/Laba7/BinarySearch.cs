using System;
using System.Collections.Generic;

namespace Laba7
{
    /// <summary>Результат бинарного поиска: индекс элемента (-1 — не найден) и пройденный путь по узлам потокового графа.</summary>
    public readonly record struct SearchResult(int Index, IReadOnlyList<int> Path);

    /// <summary>
    /// Лабораторная работа №7 «Способ тестирования базового пути».
    /// Модуль под тестированием — бинарный поиск элемента в упорядоченном массиве.
    /// Номера в комментариях // [N] — номера узлов потокового графа (см. FlowGraph и отчёт).
    /// Каждый узел записывает свой номер в path, поэтому тест может проверить,
    /// по какому именно независимому пути прошло выполнение.
    /// </summary>
    public static class BinarySearcher
    {
        /// <summary>Бинарный поиск без трассировки пути.</summary>
        public static int Search(int[] array, int key)
        {
            InputValidator.EnsureSorted(array);
            return Search(array, key, new List<int>());
        }

        /// <summary>Бинарный поиск с трассировкой: возвращает индекс и список пройденных узлов графа.</summary>
        public static SearchResult SearchWithPath(int[] array, int key)
        {
            InputValidator.EnsureSorted(array);
            var path = new List<int>();
            int index = Search(array, key, path);
            return new SearchResult(index, path);
        }

        /// <summary>
        /// Тестируемый алгоритм. Цикломатическая сложность V(G) = 4:
        /// три предикатных узла (2 — while, 3 — if ==, 5 — if &lt;) + 1.
        /// </summary>
        private static int Search(int[] array, int key, List<int> path)
        {
            path.Add(1);
            int low = 0;                          // [1]
            int high = array.Length - 1;          // [1]

            path.Add(2);
            while (low <= high)                   // [2] предикатный узел
            {
                path.Add(3);
                int mid = low + (high - low) / 2; // [3]
                if (array[mid] == key)            // [3] предикатный узел
                {
                    path.Add(4);
                    path.Add(10);
                    return mid;                   // [4] -> [10]
                }

                path.Add(5);
                if (array[mid] < key)             // [5] предикатный узел
                {
                    path.Add(6);
                    low = mid + 1;                // [6]
                }
                else
                {
                    path.Add(7);
                    high = mid - 1;               // [7]
                }

                path.Add(8);                      // [8] конец если / конец тела цикла
                path.Add(2);
            }

            path.Add(9);
            path.Add(10);
            return -1;                            // [9] -> [10]
        }
    }
}
