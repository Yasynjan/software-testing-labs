using System;
using System.Diagnostics;

namespace Laba9
{
    /// <summary>Результат замера: время серии линейных и бинарных поисков и число несовпавших ответов.</summary>
    public sealed class BenchmarkResult
    {
        public BenchmarkResult(TimeSpan linearTime, TimeSpan binaryTime, int mismatches)
        {
            LinearTime = linearTime;
            BinaryTime = binaryTime;
            Mismatches = mismatches;
        }

        public TimeSpan LinearTime { get; }
        public TimeSpan BinaryTime { get; }
        public int Mismatches { get; }
    }

    /// <summary>Замер скорости поиска на большом упорядоченном массиве.</summary>
    public static class Benchmark
    {
        /// <summary>Начальное значение генератора случайных чисел: при каждом запуске массив и ключи одинаковы.</summary>
        public const int Seed = 2026;

        /// <summary>Строго возрастающий массив: каждый следующий элемент больше предыдущего на 1–3.</summary>
        public static int[] CreateSortedArray(int size, int seed)
        {
            var random = new Random(seed);
            var array = new int[size];
            int value = 0;
            for (int i = 0; i < size; i++)
            {
                value += random.Next(1, 4);
                array[i] = value;
            }

            return array;
        }

        /// <summary>Ключи для поиска — случайные элементы массива, поэтому каждый ключ будет найден.</summary>
        public static int[] PickKeys(int[] array, int count, int seed)
        {
            var random = new Random(seed + 1);
            var keys = new int[count];
            for (int i = 0; i < count; i++)
            {
                keys[i] = array[random.Next(array.Length)];
            }

            return keys;
        }

        /// <summary>Ищет каждый ключ сначала линейным, затем бинарным поиском и сравнивает найденные индексы.</summary>
        public static BenchmarkResult Run(int[] array, int[] keys)
        {
            var linearIndexes = new int[keys.Length];
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < keys.Length; i++)
            {
                linearIndexes[i] = LinearSearcher.Search(array, keys[i]);
            }

            TimeSpan linearTime = stopwatch.Elapsed;

            int mismatches = 0;
            stopwatch.Restart();
            // Упорядоченность проверяется один раз на всю серию поисков; это время входит в замер бинарного поиска.
            BinarySearcher.EnsureSorted(array);
            for (int i = 0; i < keys.Length; i++)
            {
                if (BinarySearcher.Search(array, keys[i]) != linearIndexes[i])
                {
                    mismatches++;
                }
            }

            TimeSpan binaryTime = stopwatch.Elapsed;
            return new BenchmarkResult(linearTime, binaryTime, mismatches);
        }
    }
}
