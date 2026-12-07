using System;

namespace Laba7
{
    /// <summary>
    /// Проверка предусловия бинарного поиска: массив задан и упорядочен по возрастанию.
    /// Вынесена в отдельный класс, чтобы не менять потоковый граф и цикломатическую
    /// сложность тестируемого метода BinarySearcher.Search.
    /// </summary>
    public static class InputValidator
    {
        public static void EnsureSorted(int[] array)
        {
            ArgumentNullException.ThrowIfNull(array);
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i - 1] > array[i])
                {
                    throw new ArgumentException("Массив должен быть упорядочен по возрастанию.", nameof(array));
                }
            }
        }
    }
}
