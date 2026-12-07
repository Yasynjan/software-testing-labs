using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuadraticRoots;

namespace QuadraticRoots.Tests
{
    /// <summary>
    /// Автоматическая проверка минимального набора тестов из отчёта по лабораторной
    /// работе №1 (методы «чёрного ящика»: классы эквивалентности + граничные значения).
    /// Каждый метод соответствует одной строке итоговой таблицы тестов.
    /// </summary>
    [TestClass]
    public class SolverTests
    {
        private const double Eps = 1e-9;

        [TestMethod] // Тест 1: случай вещественных корней (D > 0)
        public void Test01_TwoRealRoots()
        {
            var r = QuadraticSolver.Solve(1, -3, 2);
            Assert.AreEqual(SolutionType.TwoRealRoots, r.Type);
            Assert.AreEqual(2.0, r.X1!.Value, Eps);
            Assert.AreEqual(1.0, r.X2!.Value, Eps);
        }

        [TestMethod] // Тест 2: нулевой корень (c = 0)
        public void Test02_ZeroRoot()
        {
            var r = QuadraticSolver.Solve(1, -5, 0);
            Assert.AreEqual(SolutionType.TwoRealRoots, r.Type);
            Assert.AreEqual(5.0, r.X1!.Value, Eps);
            Assert.AreEqual(0.0, r.X2!.Value, Eps);
        }

        [TestMethod] // Тест 3: случай комплексных корней (D < 0)
        public void Test03_NoRealRoots()
        {
            var r = QuadraticSolver.Solve(1, 2, 5);
            Assert.AreEqual(SolutionType.NoRealRoots, r.Type);
            Assert.IsTrue(r.Discriminant < 0);
        }

        [TestMethod] // Тест 4: граница D = 0 -> один кратный корень
        public void Test04_OneRepeatedRoot()
        {
            var r = QuadraticSolver.Solve(1, -4, 4);
            Assert.AreEqual(SolutionType.OneRealRoot, r.Type);
            Assert.AreEqual(2.0, r.X1!.Value, Eps);
        }

        [TestMethod] // Тест 5: оба корня равны нулю (b = 0, c = 0)
        public void Test05_BothRootsZero()
        {
            var r = QuadraticSolver.Solve(2, 0, 0);
            Assert.AreEqual(SolutionType.OneRealRoot, r.Type);
            Assert.AreEqual(0.0, r.X1!.Value, Eps);
        }

        [TestMethod] // Тест 6: вырождение в линейное уравнение (a = 0, b != 0)
        public void Test06_DegeneratesToLinear()
        {
            var r = QuadraticSolver.Solve(0, 3, -9);
            Assert.AreEqual(SolutionType.LinearSingleRoot, r.Type);
            Assert.AreEqual(3.0, r.X1!.Value, Eps);
        }

        [TestMethod] // Тест 7: a = 0, b = 0, c != 0 -> решений нет
        public void Test07_NoSolution()
        {
            var r = QuadraticSolver.Solve(0, 0, 7);
            Assert.AreEqual(SolutionType.NoSolution, r.Type);
        }

        [TestMethod] // Тест 8: a = 0, b = 0, c = 0 -> решений бесконечно много
        public void Test08_InfiniteSolutions()
        {
            var r = QuadraticSolver.Solve(0, 0, 0);
            Assert.AreEqual(SolutionType.InfiniteSolutions, r.Type);
        }

        [TestMethod] // Тест 9: отрицательный старший коэффициент a < 0
        public void Test09_NegativeLeadingCoefficient()
        {
            var r = QuadraticSolver.Solve(-1, 2, 3);
            Assert.AreEqual(SolutionType.TwoRealRoots, r.Type);
            Assert.AreEqual(-1.0, r.X1!.Value, Eps);
            Assert.AreEqual(3.0, r.X2!.Value, Eps);
        }

        [TestMethod] // Тест 10: граничное значение double -> переполнение не должно приводить к падению программы
        public void Test10_OverflowIsHandledGracefully()
        {
            var r = QuadraticSolver.Solve(1e200, 1e200, 1e200);
            Assert.AreEqual(SolutionType.Error, r.Type);
        }

        [TestMethod]
        public void AllTableTestCasesPassAutomatedCheck()
        {
            foreach (var t in TestTableRunner.TestCases())
            {
                Assert.IsTrue(t.Passed, $"Тест №{t.Number} не пройден: ожидалось «{t.Case.WhatIsChecked}», " +
                                         $"фактический результат: {t.ActualDescription}");
            }
        }
    }
}
