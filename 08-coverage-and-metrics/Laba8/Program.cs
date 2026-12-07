using System;
using System.Text;

namespace Laba8
{
    /// <summary>
    /// Лабораторная работа №8 «Метрики кода. Покрытие кода тестами».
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
