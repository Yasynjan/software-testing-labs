using System;

namespace QuadraticRoots
{
    /// <summary>
    /// Тип результата решения уравнения a*x^2 + b*x + c = 0.
    /// </summary>
    public enum SolutionType
    {
        /// <summary>a = 0, b = 0, c = 0  ->  0 = 0, решений бесконечно много.</summary>
        InfiniteSolutions,

        /// <summary>a = 0, b = 0, c != 0  ->  0 = c, решений нет.</summary>
        NoSolution,

        /// <summary>a = 0, b != 0  ->  уравнение вырождается в линейное, один корень.</summary>
        LinearSingleRoot,

        /// <summary>a != 0, D &lt; 0  ->  вещественных корней нет.</summary>
        NoRealRoots,

        /// <summary>a != 0, D = 0  ->  один (кратный) вещественный корень.</summary>
        OneRealRoot,

        /// <summary>a != 0, D &gt; 0  ->  два различных вещественных корня.</summary>
        TwoRealRoots,

        /// <summary>Некорректные входные данные или переполнение при вычислениях (NaN/Infinity).</summary>
        Error
    }

    /// <summary>
    /// Результат работы решателя. Поля X1/X2/Discriminant заполняются только
    /// когда это осмысленно для конкретного Type (см. комментарии SolutionType).
    /// </summary>
    public readonly struct QuadraticResult
    {
        public SolutionType Type { get; }
        public double? X1 { get; }
        public double? X2 { get; }
        public double? Discriminant { get; }

        public QuadraticResult(SolutionType type, double? x1 = null, double? x2 = null, double? discriminant = null)
        {
            Type = type;
            X1 = x1;
            X2 = x2;
            Discriminant = discriminant;
        }
    }

    /// <summary>
    /// Модуль, реализующий решение квадратного уравнения a*x^2 + b*x + c = 0.
    /// Это и есть «программа под тестированием» (SUT) для лабораторной работы №1:
    /// вся логика собрана в одном чистом методе Solve, что упрощает применение
    /// методов «чёрного ящика» (разбиение по классам эквивалентности + граничные значения).
    /// </summary>
    public static class QuadraticSolver
    {
        public static QuadraticResult Solve(double a, double b, double c)
        {
            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c) ||
                double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
            {
                return new QuadraticResult(SolutionType.Error);
            }

            // Вырожденный случай: a = 0 -> это уже не квадратное, а линейное (или тождество) уравнение.
            if (a == 0)
            {
                if (b == 0)
                {
                    return c == 0
                        ? new QuadraticResult(SolutionType.InfiniteSolutions)
                        : new QuadraticResult(SolutionType.NoSolution);
                }

                double x = -c / b;
                return new QuadraticResult(SolutionType.LinearSingleRoot, x1: x);
            }

            double d = b * b - 4 * a * c;

            if (double.IsNaN(d) || double.IsInfinity(d))
            {
                return new QuadraticResult(SolutionType.Error, discriminant: d);
            }

            if (d > 0)
            {
                double sqrtD = Math.Sqrt(d);
                double x1 = (-b + sqrtD) / (2 * a);
                double x2 = (-b - sqrtD) / (2 * a);
                return new QuadraticResult(SolutionType.TwoRealRoots, x1, x2, d);
            }

            if (d == 0)
            {
                double x1 = -b / (2 * a);
                return new QuadraticResult(SolutionType.OneRealRoot, x1, discriminant: d);
            }

            return new QuadraticResult(SolutionType.NoRealRoots, discriminant: d);
        }

        /// <summary>Человекочитаемое описание результата — используется и в меню программы, и в таблице результатов тестирования.</summary>
        public static string Describe(QuadraticResult r)
        {
            return r.Type switch
            {
                SolutionType.InfiniteSolutions => "0 = 0, решений бесконечно много (любое x)",
                SolutionType.NoSolution => "0 = c (c != 0), решений нет",
                SolutionType.LinearSingleRoot => $"уравнение линейное, x = {Fmt(r.X1)}",
                SolutionType.NoRealRoots => $"вещественных корней нет (D = {Fmt(r.Discriminant)} < 0)",
                SolutionType.OneRealRoot => $"один кратный корень x = {Fmt(r.X1)} (D = 0)",
                SolutionType.TwoRealRoots => $"x1 = {Fmt(r.X1)}; x2 = {Fmt(r.X2)} (D = {Fmt(r.Discriminant)})",
                SolutionType.Error => "ошибка вычисления (переполнение/некорректные данные)",
                _ => "неизвестно"
            };
        }

        private static string Fmt(double? v)
        {
            if (!v.HasValue) return "-";
            double value = v.Value == 0 ? 0 : v.Value; // убираем отображение "-0"
            return value.ToString("0.######");
        }
    }
}
