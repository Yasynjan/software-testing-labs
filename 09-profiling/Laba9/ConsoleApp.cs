using System;
using System.IO;

namespace Laba9
{
    /// <summary>
    /// Консольное меню программы. Ввод и вывод передаются через TextReader и TextWriter,
    /// поэтому меню проверяется модульными тестами.
    /// </summary>
    public sealed class ConsoleApp
    {
        /// <summary>Размер массива для замера скорости поиска.</summary>
        public const int DefaultBenchmarkSize = 1_000_000;

        /// <summary>Сколько ключей ищется в массиве при замере.</summary>
        public const int DefaultBenchmarkSearches = 2_000;

        private readonly TextReader _input;
        private readonly TextWriter _output;
        private readonly int _benchmarkSize;
        private readonly int _benchmarkSearches;

        public ConsoleApp(TextReader input, TextWriter output,
            int benchmarkSize = DefaultBenchmarkSize, int benchmarkSearches = DefaultBenchmarkSearches)
        {
            _input = input;
            _output = output;
            _benchmarkSize = benchmarkSize;
            _benchmarkSearches = benchmarkSearches;
        }

        public void Run()
        {
            try
            {
                while (true)
                {
                    _output.WriteLine();
                    _output.WriteLine("Лабораторная работа №9. Профилирование программы бинарного поиска");
                    _output.WriteLine(" 1 - Выполнить бинарный поиск");
                    _output.WriteLine(" 2 - Показать тестовые варианты и результаты");
                    _output.WriteLine(" 3 - Замерить скорость поиска на большом массиве");
                    _output.WriteLine(" 0 - Выход");
                    _output.Write("Выберите пункт меню: ");

                    switch (ReadLine().Trim())
                    {
                        case "1": RunSearch(); break;
                        case "2": _output.Write(TestReport.Build(TestCases.All)); break;
                        case "3": RunBenchmark(); break;
                        case "0": return;
                        default: _output.WriteLine("Неизвестный пункт меню, попробуйте снова."); break;
                    }
                }
            }
            catch (EndOfStreamException)
            {
                // Ввод закрыт (Ctrl+Z) — завершаем программу без аварийного сообщения.
                _output.WriteLine("Ввод завершён.");
            }
        }

        private void RunSearch()
        {
            int[] array = Ask("Введите упорядоченный по возрастанию массив целых чисел через пробел (можно пустой):", line =>
            {
                int[] values = InputParser.ParseArray(line);
                BinarySearcher.EnsureSorted(values);
                return values;
            });
            int key = Ask("Искомый элемент:", InputParser.ParseKey);

            int steps = 0;
            int index = BinarySearcher.Search(array, key, s =>
            {
                steps = s.Number;
                _output.WriteLine(Format.Step(s, key));
            });

            string verdict = index >= 0 ? "Элемент найден" : "Элемент не найден";
            _output.WriteLine($"{verdict}: {Format.Result(index)}. Шагов: {steps}.");
        }

        /// <summary>
        /// Создаёт большой упорядоченный массив, ждёт нажатия Enter, ищет одни и те же ключи линейным
        /// и бинарным поиском, выводит время каждого и ещё раз ждёт Enter, прежде чем освободить массив.
        /// </summary>
        private void RunBenchmark()
        {
            int[] array = Benchmark.CreateSortedArray(_benchmarkSize, Benchmark.Seed);
            int[] keys = Benchmark.PickKeys(array, _benchmarkSearches, Benchmark.Seed);
            _output.WriteLine($"Создан упорядоченный массив из {Format.Int(array.Length)} элементов ({Format.Size((long)array.Length * sizeof(int))}).");
            _output.WriteLine($"Количество поисков: {Format.Int(keys.Length)}.");
            _output.Write("Нажмите Enter, чтобы начать замер.");
            ReadLine();

            BenchmarkResult result = Benchmark.Run(array, keys);
            _output.WriteLine(Format.Timing("Линейный поиск", result.LinearTime, keys.Length));
            _output.WriteLine(Format.Timing("Бинарный поиск", result.BinaryTime, keys.Length));
            _output.WriteLine(result.Mismatches == 0
                ? "Индексы, найденные линейным и бинарным поиском, совпадают для всех ключей."
                : $"Индексы различаются для ключей: {Format.Int(result.Mismatches)}.");
            _output.WriteLine(Format.Ratio(result.LinearTime, result.BinaryTime));

            // Массив остаётся в памяти до нажатия Enter: в этот момент удобно снять снимок памяти с результатами на экране.
            _output.Write("Нажмите Enter, чтобы освободить массив и вернуться в меню.");
            ReadLine();
            GC.KeepAlive(array);
            GC.KeepAlive(keys);
        }

        /// <summary>Запрашивает значение, пока ввод не будет разобран без ошибки.</summary>
        private T Ask<T>(string prompt, Func<string, T> parse)
        {
            while (true)
            {
                _output.WriteLine(prompt);
                string line = ReadLine();
                try
                {
                    return parse(line);
                }
                catch (Exception ex) when (ex is FormatException or ArgumentException)
                {
                    _output.WriteLine(Format.Error(ex) + " Повторите ввод.");
                }
            }
        }

        private string ReadLine() => _input.ReadLine() ?? throw new EndOfStreamException();
    }
}
