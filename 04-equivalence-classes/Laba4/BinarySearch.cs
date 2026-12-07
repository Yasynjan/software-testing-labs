using System;

namespace Laba4
{
    /// <summary>
    /// Лабораторная работа №4 «Тестирование программ методами чёрного ящика».
    /// Бинарный поиск: в упорядоченном по возрастанию массиве M ищется элемент,
    /// равный ключу Key, и возвращается его индекс I (или −1, если элемента нет).
    /// </summary>
    /// <summary>Один шаг поиска: границы low/high, середина mid и значение в ней (для пошагового показа в консоли).</summary>
    public readonly record struct SearchStep(int Number, int Low, int High, int Mid, int Value);

    public static class BinarySearcher
    {
        /// <param name="onStep">Необязательный обработчик: вызывается на каждом шаге цикла, чтобы показать ход поиска.</param>
        public static int Search(int[] array, int key, Action<SearchStep>? onStep = null)
        {
            ArgumentNullException.ThrowIfNull(array);
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i])
                {
                    throw new ArgumentException("Массив должен быть упорядочен по возрастанию.", nameof(array));
                }
            }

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
