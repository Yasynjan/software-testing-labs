using System.Collections.Generic;
using System.Linq;

namespace Laba7
{
    /// <summary>Узел потокового графа: номер, операторы программы и признак предикатного узла.</summary>
    public readonly record struct Node(int Number, string Statements, bool IsPredicate);

    /// <summary>Независимый путь базового множества и условие его запуска.</summary>
    public readonly record struct BasisPath(int Number, string Route, string Condition);

    /// <summary>
    /// Потоковый граф метода BinarySearcher.Search (рис. 1 отчёта).
    /// По графу вычисляется цикломатическая сложность тремя способами.
    /// </summary>
    public static class FlowGraph
    {
        public static IReadOnlyList<Node> Nodes { get; } = new[]
        {
            new Node(1, "low = 0; high = array.Length - 1", false),
            new Node(2, "while (low <= high)", true),
            new Node(3, "mid = low + (high - low) / 2; if (array[mid] == key)", true),
            new Node(4, "return mid", false),
            new Node(5, "if (array[mid] < key)", true),
            new Node(6, "low = mid + 1", false),
            new Node(7, "high = mid - 1", false),
            new Node(8, "конец если; конец тела цикла (фиктивный узел)", false),
            new Node(9, "return -1", false),
            new Node(10, "конец метода (выход)", false),
        };

        /// <summary>Дуги графа (передачи управления).</summary>
        public static IReadOnlyList<(int From, int To)> Edges { get; } = new[]
        {
            (1, 2), (2, 3), (2, 9), (3, 4), (3, 5), (5, 6), (5, 7), (6, 8), (7, 8), (8, 2), (4, 10), (9, 10),
        };

        /// <summary>Регионы графа (замкнутые области) — см. рис. 1; R4 — окружающая граф область.</summary>
        public static IReadOnlyList<string> Regions { get; } = new[]
        {
            "R1: 5-6-8-7-5 (ветвление if-else внутри цикла)",
            "R2: 2-3-5-6-8-2 (тело цикла while и обратная дуга)",
            "R3: 2-3-4-10-9-2 (выход из цикла по return mid или по условию low > high)",
            "R4: внешняя область, окружающая граф",
        };

        public static int NodeCount => Nodes.Count;
        public static int EdgeCount => Edges.Count;
        public static int PredicateCount => Nodes.Count(n => n.IsPredicate);

        /// <summary>Способ 1: V(G) = число регионов.</summary>
        public static int ComplexityByRegions => Regions.Count;

        /// <summary>Способ 2: V(G) = E - N + 2.</summary>
        public static int ComplexityByEdges => EdgeCount - NodeCount + 2;

        /// <summary>Способ 3: V(G) = p + 1.</summary>
        public static int ComplexityByPredicates => PredicateCount + 1;

        /// <summary>Базовое множество независимых путей (от самого короткого к самому длинному).</summary>
        public static IReadOnlyList<BasisPath> BasisPaths { get; } = new[]
        {
            new BasisPath(1, "1-2-9-10", "low > high сразу: пустой массив"),
            new BasisPath(2, "1-2-3-4-10", "array[mid] == key на первом проходе"),
            new BasisPath(3, "1-2-3-5-6-8-2-…", "array[mid] < key (поиск продолжается справа)"),
            new BasisPath(4, "1-2-3-5-7-8-2-…", "array[mid] > key (поиск продолжается слева)"),
        };
    }
}
