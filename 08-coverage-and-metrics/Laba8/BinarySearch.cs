using System;

namespace Laba8
{
    /// <summary>Один шаг поиска: номер, границы low/high, середина mid и значение в ней.</summary>
    public readonly struct SearchStep
    {
        public SearchStep(int number, int low, int high, int mid, int value)
        {
            Number = number;
            Low = low;
            High = high;
            Mid = mid;
            Value = value;
        }

        public int Number { get; }
        public int Low { get; }
        public int High { get; }
        public int Mid { get; }
        public int Value { get; }
    }

    /// <summary>
    /// Лабораторная работа №8 «Метрики кода. Покрытие кода тестами».
    /// Тестируемый модуль — бинарный поиск элемента в упорядоченном по возрастанию массиве.
    /// </summary>
    public static class BinarySearcher
    {
        /// <summary>Проверяет, что массив упорядочен по возрастанию.</summary>
        public static void EnsureSorted(int[] array)
        {
            ArgumentNullException.ThrowIfNull(array);
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i])
                {
                    throw new ArgumentException("Массив должен быть упорядочен по возрастанию.");
                }
            }
        }

        /// <summary>Возвращает индекс элемента, равного key, или −1, если такого элемента нет.</summary>
        /// <param name="onStep">Необязательный обработчик: вызывается на каждом шаге, чтобы показать ход поиска.</param>
        public static int Search(int[] array, int key, Action<SearchStep>? onStep = null)
        {
            EnsureSorted(array);

            int low = 0;
            int high = array.Length - 1;
            int step = 0;
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                onStep?.Invoke(new SearchStep(++step, low, high, mid, array[mid]));
                if (array[mid] == key)
                {
                    return mid;
                }

                if (array[mid] < key)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return -1;
        }
    }
}
