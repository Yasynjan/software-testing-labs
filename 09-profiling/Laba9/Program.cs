using System;
using System.Text;

namespace Laba9
{
    /// <summary>
    /// Лабораторная работа №9 «Профилирование».
    /// Точка входа: подключает консольное меню к настоящей консоли.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            new ConsoleApp(Console.In, Console.Out).Run();
        }
    }
}
