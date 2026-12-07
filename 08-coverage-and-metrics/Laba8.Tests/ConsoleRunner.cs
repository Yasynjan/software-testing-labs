using System;
using System.IO;
using Laba8;

namespace Laba8.Tests
{
    /// <summary>Запускает консольное меню на заранее заданных строках ввода и возвращает весь вывод.</summary>
    internal static class ConsoleRunner
    {
        public static string Run(params string[] lines)
        {
            var output = new StringWriter();
            new ConsoleApp(new StringReader(string.Join(Environment.NewLine, lines)), output).Run();
            return output.ToString();
        }
    }
}
