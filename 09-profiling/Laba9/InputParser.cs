using System;

namespace Laba9
{
    /// <summary>Разбор строк, которые вводит пользователь.</summary>
    public static class InputParser
    {
        private static readonly char[] Separators = { ' ', '\t', ';', ',' };

        /// <summary>Строка целых чисел через пробел превращается в массив; пустая строка — в пустой массив.</summary>
        public static int[] ParseArray(string line)
        {
            string[] parts = line.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            var values = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out values[i]))
                {
                    throw new FormatException($"«{parts[i]}» не является целым числом.");
                }
            }

            return values;
        }

        public static int ParseKey(string line)
        {
            if (!int.TryParse(line.Trim(), out int key))
            {
                throw new FormatException("Искомый элемент должен быть целым числом.");
            }

            return key;
        }
    }
}
