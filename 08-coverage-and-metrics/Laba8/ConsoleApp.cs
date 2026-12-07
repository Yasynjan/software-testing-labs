using System;
using System.IO;

namespace Laba8
{
    /// <summary>
    /// Консольное меню программы. Ввод и вывод передаются через TextReader и TextWriter,
    /// поэтому меню проверяется модульными тестами и попадает в анализ покрытия кода.
    /// </summary>
    public sealed class ConsoleApp
    {
        private readonly TextReader _input;
        private readonly TextWriter _output;

        public ConsoleApp(TextReader input, TextWriter output)
        {
            _input = input;
            _output = output;
        }

        public void Run()
        {
            try
            {
                while (true)
                {
                    _output.WriteLine();
                    _output.WriteLine("Лабораторная работа №8. Бинарный поиск");
                    _output.WriteLine(" 1 - Выполнить бинарный поиск");
                    _output.WriteLine(" 2 - Показать тестовые варианты и результаты");
                    _output.WriteLine(" 0 - Выход");
                    _output.Write("Выберите пункт меню: ");

                    switch (ReadLine().Trim())
                    {
                        case "1": RunSearch(); break;
                        case "2": _output.Write(TestReport.Build(TestCases.All)); break;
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
