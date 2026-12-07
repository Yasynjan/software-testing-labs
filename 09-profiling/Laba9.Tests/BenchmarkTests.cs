using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Laba9;

namespace Laba9.Tests
{
    /// <summary>Проверки режима замера: данные для замера, линейный поиск и вывод результатов.</summary>
    [TestClass]
    public class BenchmarkTests
    {
        [TestMethod]
        public void CreateSortedArray_IsStrictlyIncreasing()
        {
            int[] array = Benchmark.CreateSortedArray(10_000, Benchmark.Seed);
            Assert.AreEqual(10_000, array.Length);
            for (int i = 1; i < array.Length; i++)
            {
                Assert.IsTrue(array[i - 1] < array[i], $"a[{i - 1}] = {array[i - 1]} не меньше a[{i}] = {array[i]}");
            }
        }

        [TestMethod]
        public void CreateSortedArray_SameSeed_SameArray() =>
            CollectionAssert.AreEqual(Benchmark.CreateSortedArray(100, 7), Benchmark.CreateSortedArray(100, 7));

        [TestMethod]
        public void PickKeys_EveryKeyIsInArray()
        {
            int[] array = Benchmark.CreateSortedArray(1_000, Benchmark.Seed);
            foreach (int key in Benchmark.PickKeys(array, 200, Benchmark.Seed))
            {
                Assert.IsTrue(Array.BinarySearch(array, key) >= 0, $"Ключа {key} нет в массиве");
            }
        }

        [TestMethod]
        public void LinearSearch_GivesSameIndexAsBinary()
        {
            int[] array = { 2, 4, 6, 8, 10, 12 };
            for (int key = 0; key <= 13; key++)
            {
                Assert.AreEqual(BinarySearcher.Search(array, key), LinearSearcher.Search(array, key), $"Ключ {key}");
            }
        }

        [TestMethod]
        public void LinearSearch_EmptyArray_NotFound() =>
            Assert.AreEqual(-1, LinearSearcher.Search(Array.Empty<int>(), 5));

        [TestMethod]
        public void Run_AllAnswersMatch()
        {
            int[] array = Benchmark.CreateSortedArray(10_000, Benchmark.Seed);
            BenchmarkResult result = Benchmark.Run(array, Benchmark.PickKeys(array, 500, Benchmark.Seed));
            Assert.AreEqual(0, result.Mismatches);
        }

        [TestMethod]
        public void Ratio_UsesCorrectWordForm()
        {
            TimeSpan ms(double v) => TimeSpan.FromMilliseconds(v);
            Assert.AreEqual("Бинарный поиск быстрее линейного в 25 раз.", Format.Ratio(ms(100), ms(4)));
            Assert.AreEqual("Бинарный поиск быстрее линейного в 22 раза.", Format.Ratio(ms(220), ms(10)));
            Assert.AreEqual("Бинарный поиск быстрее линейного в 2,0 раза.", Format.Ratio(ms(100), ms(50)));
            Assert.AreEqual("Бинарный поиск медленнее линейного в 2,5 раза.", Format.Ratio(ms(40), ms(100)));
            Assert.AreEqual("Бинарный поиск быстрее линейного в 12 раз.", Format.Ratio(ms(120), ms(10)));
        }

        /// <summary>Перед каждой строкой ввода выполняет полную сборку мусора и запоминает размер управляемой кучи.</summary>
        private sealed class HeapProbeReader : TextReader
        {
            private readonly Queue<string> _lines;

            public HeapProbeReader(params string[] lines) => _lines = new Queue<string>(lines);

            public List<long> HeapBytes { get; } = new();

            public override string? ReadLine()
            {
                HeapBytes.Add(GC.GetTotalMemory(forceFullCollection: true));
                return _lines.Count > 0 ? _lines.Dequeue() : null;
            }
        }

        [TestMethod] // Память: массив из 1 000 000 элементов занят во время замера и освобождается после возврата в меню
        public void Benchmark_ArrayIsReleasedAfterReturnToMenu()
        {
            var reader = new HeapProbeReader("3", "", "", "0");
            new ConsoleApp(reader, TextWriter.Null, benchmarkSize: 1_000_000, benchmarkSearches: 10).Run();

            // [0] — меню, [1] — пауза перед замером, [2] — пауза после замера, [3] — снова меню
            long[] heap = reader.HeapBytes.ToArray();
            Console.WriteLine($"Куча, КБ: меню {heap[0] / 1024.0:F1}; перед замером {heap[1] / 1024.0:F1}; после замера {heap[2] / 1024.0:F1}; снова меню {heap[3] / 1024.0:F1}");
            const long arrayBytes = 1_000_000L * sizeof(int);
            // Порог — 90 % размера массива: среда тестов между измерениями тоже освобождает несколько килобайт своих объектов.
            const long held = arrayBytes * 9 / 10;
            Assert.IsTrue(heap[1] - heap[0] >= held, $"На паузе перед замером куча выросла только на {heap[1] - heap[0]} байт");
            Assert.IsTrue(heap[2] - heap[0] >= held, $"На паузе после замера куча выросла только на {heap[2] - heap[0]} байт");
            Assert.IsTrue(heap[3] - heap[0] < arrayBytes / 4, $"После возврата в меню в куче осталось {heap[3] - heap[0]} лишних байт");
        }

        [TestMethod] // Меню: пункт 3 выводит размер массива, время обоих поисков и сравнение
        public void Console_Benchmark_PrintsTimes()
        {
            string output = ConsoleRunner.Run("3", "", "", "0");
            StringAssert.Contains(output, "Создан упорядоченный массив из 1 000 элементов (3,9 КБ).");
            StringAssert.Contains(output, "Количество поисков: 50.");
            StringAssert.Contains(output, "Линейный поиск: ");
            StringAssert.Contains(output, "Бинарный поиск: ");
            StringAssert.Contains(output, "Индексы, найденные линейным и бинарным поиском, совпадают для всех ключей.");
            StringAssert.Contains(output, "линейного в ");
            StringAssert.Contains(output, "Нажмите Enter, чтобы освободить массив и вернуться в меню.");
        }
    }
}
