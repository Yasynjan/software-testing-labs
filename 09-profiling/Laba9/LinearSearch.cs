namespace Laba9
{
    /// <summary>Линейный поиск: просматривает элементы по порядку. Нужен для сравнения скорости с бинарным поиском.</summary>
    public static class LinearSearcher
    {
        /// <summary>Возвращает индекс первого элемента, равного key, или −1, если такого элемента нет.</summary>
        public static int Search(int[] array, int key)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == key)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
