using System;
using System.Runtime.CompilerServices;

namespace Laba9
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
    /// Бинарный поиск элемента в упорядоченном по возрастанию массиве (программа из лабораторной работы №8).
    /// </summary>
    public static class BinarySearcher
    {
        /// <summary>Проверяет, что массив упорядочен по возрастанию.</summary>
        /// <remarks>
        /// Встраивание запрещено: в конфигурации Release JIT-компилятор встраивает этот метод в Search,
        /// и тогда профилировщик не показывает проверку отдельной функцией.
        /// </remarks>
        [MethodImpl(MethodImplOptions.NoInlining)]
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
        /// <remarks>
        /// Массив должен быть упорядочен по возрастанию. Упорядоченность проверяет EnsureSorted один раз —
        /// при вводе массива или перед серией поисков. Раньше проверка выполнялась внутри Search при каждом вызове
        /// и просматривала весь массив, из-за чего бинарный поиск работал медленнее линейного
        /// (это показало профилирование в лабораторной работе №9).
        /// </remarks>
        /// <param name="onStep">Необязательный обработчик: вызывается на каждом шаге, чтобы показать ход поиска.</param>
        public static int Search(int[] array, int key, Action<SearchStep>? onStep = null)
        {
            ArgumentNullException.ThrowIfNull(array);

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
