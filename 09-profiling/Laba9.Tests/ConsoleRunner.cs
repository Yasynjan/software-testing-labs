using System.IO;
using Laba9;

namespace Laba9.Tests
{
    /// <summary>Запускает консольное меню с заранее заданными строками ввода и возвращает весь вывод.</summary>
    internal static class ConsoleRunner
    {
        /// <summary>Размеры замера в тестах уменьшены, чтобы пункт меню 3 выполнялся за доли секунды.</summary>
        public const int BenchmarkSize = 1_000;
        public const int BenchmarkSearches = 50;

        public static string Run(params string[] lines)
        {
            using var input = new StringReader(string.Join("\n", lines));
            using var output = new StringWriter();
            new ConsoleApp(input, output, BenchmarkSize, BenchmarkSearches).Run();
            return output.ToString();
        }
    }
}
