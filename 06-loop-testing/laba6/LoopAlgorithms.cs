using System;

namespace laba6
{
    /// <summary>Результат суммирования положительных элементов (задание 1.1, цикл for).</summary>
    public readonly record struct SumResult(double Sum, int Iterations);

    /// <summary>Результат бинарного поиска (задание 1.2, цикл while). Index = -1, если элемент не найден.</summary>
    public readonly record struct SearchResult(int Index, int Iterations);

    /// <summary>
    /// Результат пузырьковой сортировки (задание 2.1, вложенные циклы).
    /// OuterPasses — число проходов внешнего цикла, InnerIterations — общее число
    /// проходов внутреннего цикла (сравнений), FirstPassComparisons — число
    /// проходов внутреннего цикла на первом проходе внешнего.
    /// </summary>
    public readonly record struct SortResult(int[] Sorted, int OuterPasses, int InnerIterations, int FirstPassComparisons);

    /// <summary>
    /// Результат суммирования матрицы по столбцам (задание 2.2, вложенные циклы).
    /// OuterPasses — число проходов внешнего цикла (по столбцам),
    /// InnerIterations — общее число проходов внутреннего цикла (по строкам).
    /// </summary>
    public readonly record struct ColumnSumsResult(int[] Sums, int OuterPasses, int InnerIterations);

    /// <summary>
    /// Модуль с алгоритмами, реализующими циклы, — «программа под тестированием» (SUT)
    /// для лабораторной работы №6 «Тестирование циклов». Каждый метод, помимо
    /// результата, возвращает счётчики проходов циклов: именно число проходов
    /// (0, 1, 2, m, n-1, n, n+1) проверяется методикой тестирования циклов
    /// («белый ящик»).
    /// </summary>
    public static class LoopAlgorithms
    {
        /// <summary>Максимальная длина последовательности для задания 1.1 (n — максимальное число проходов цикла for).</summary>
        public const int SumMaxLength = 10;

        /// <summary>Максимальная длина массива для задания 1.2.</summary>
        public const int SearchMaxLength = 7;

        /// <summary>Максимальное число проходов цикла while при длине массива 7: floor(log2(7)) + 1 = 3.</summary>
        public const int SearchMaxIterations = 3;

        /// <summary>Максимальная длина массива для задания 2.1.</summary>
        public const int SortMaxLength = 10;

        /// <summary>Максимальное число строк и столбцов матрицы для задания 2.2.</summary>
        public const int MatrixMaxSize = 10;

        /// <summary>
        /// Задание 1.1. Сумма положительных элементов числовой последовательности (простой цикл for).
        /// Число проходов цикла равно длине последовательности (0..10).
        /// </summary>
        public static SumResult SumPositive(double[] sequence)
        {
            ArgumentNullException.ThrowIfNull(sequence);
            if (sequence.Length > SumMaxLength)
            {
                throw new ArgumentException(
                    $"Длина последовательности не должна превышать {SumMaxLength}.", nameof(sequence));
            }

            double sum = 0;
            int iterations = 0;

            for (int i = 0; i < sequence.Length; i++)
            {
                iterations++;
                if (sequence[i] > 0)
                {
                    sum += sequence[i];
                }
            }

            return new SumResult(sum, iterations);
        }

        /// <summary>
        /// Задание 1.2. Бинарный поиск элемента в упорядоченном по возрастанию массиве (простой цикл while).
        /// Число проходов цикла — от 0 (пустой массив) до 3 (массив из 7 элементов).
        /// </summary>
        public static SearchResult BinarySearch(int[] sorted, int key)
        {
            ArgumentNullException.ThrowIfNull(sorted);
            if (sorted.Length > SearchMaxLength)
            {
                throw new ArgumentException(
                    $"Длина массива не должна превышать {SearchMaxLength}.", nameof(sorted));
            }
            for (int i = 1; i < sorted.Length; i++)
            {
                if (sorted[i - 1] > sorted[i])
                {
                    throw new ArgumentException("Массив должен быть упорядочен по возрастанию.", nameof(sorted));
                }
            }

            int low = 0;
            int high = sorted.Length - 1;
            int iterations = 0;

            while (low <= high)
            {
                iterations++;
                int mid = low + (high - low) / 2;

                if (sorted[mid] == key)
                {
                    return new SearchResult(mid, iterations);
                }

                if (sorted[mid] < key)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return new SearchResult(-1, iterations);
        }

        /// <summary>
        /// Задание 2.1. Сортировка массива методом пузырька (вложенные циклы for).
        /// Внешний цикл — проходы по массиву (не более n-1, с досрочным выходом, если
        /// за проход не было обменов); внутренний цикл — сравнение соседних элементов.
        /// Исходный массив не изменяется.
        /// </summary>
        public static SortResult BubbleSort(int[] source)
        {
            ArgumentNullException.ThrowIfNull(source);
            if (source.Length > SortMaxLength)
            {
                throw new ArgumentException(
                    $"Длина массива не должна превышать {SortMaxLength}.", nameof(source));
            }

            int[] a = (int[])source.Clone();
            int outerPasses = 0;
            int innerIterations = 0;
            int firstPassComparisons = 0;

            for (int i = 0; i < a.Length - 1; i++)
            {
                outerPasses++;
                bool swapped = false;

                for (int j = 0; j < a.Length - 1 - i; j++)
                {
                    innerIterations++;
                    if (i == 0)
                    {
                        firstPassComparisons++;
                    }

                    if (a[j] > a[j + 1])
                    {
                        (a[j], a[j + 1]) = (a[j + 1], a[j]);
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break;
                }
            }

            return new SortResult(a, outerPasses, innerIterations, firstPassComparisons);
        }

        /// <summary>
        /// Задание 2.2. Суммирование элементов матрицы по столбцам (вложенные циклы for).
        /// Внешний цикл — по столбцам, внутренний (вложенный) — по строкам.
        /// </summary>
        public static ColumnSumsResult ColumnSums(int[,] matrix)
        {
            ArgumentNullException.ThrowIfNull(matrix);
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows > MatrixMaxSize || cols > MatrixMaxSize)
            {
                throw new ArgumentException(
                    $"Размер матрицы не должен превышать {MatrixMaxSize}x{MatrixMaxSize}.", nameof(matrix));
            }

            int[] sums = new int[cols];
            int outerPasses = 0;
            int innerIterations = 0;

            for (int j = 0; j < cols; j++)
            {
                outerPasses++;
                for (int i = 0; i < rows; i++)
                {
                    innerIterations++;
                    sums[j] += matrix[i, j];
                }
            }

            return new ColumnSumsResult(sums, outerPasses, innerIterations);
        }
    }
}
