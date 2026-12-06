using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab7_Flyweight.Patterns
{
    /// <summary>Контекст: ігрове поле n×n. Кожна клітинка зберігає лише посилання на легковаговик (або null).</summary>
    public class GameField
    {
        private readonly BallFactory _factory;
        private BallType[,] _cells;
        private readonly Random _rnd = new();

        public int Size { get; private set; }

        public GameField(BallFactory factory) { _factory = factory; }

        public void Generate(int n, int fillPercent)
        {
            Size = n;
            _cells = new BallType[n, n];
            var kinds = Enum.GetValues<BallKind>();
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    if (_rnd.Next(100) < fillPercent)
                        _cells[r, c] = _factory.Get(kinds[_rnd.Next(kinds.Length)]);
        }

        public void Place(int row, int col, BallKind kind)
        {
            if (_cells == null || row < 0 || col < 0 || row >= Size || col >= Size) return;
            _cells[row, col] = _factory.Get(kind);
        }

        public void Remove(int row, int col)
        {
            if (_cells == null || row < 0 || col < 0 || row >= Size || col >= Size) return;
            _cells[row, col] = null;
        }

        public BallType this[int row, int col] => _cells?[row, col];

        public int BallCount
        {
            get
            {
                int count = 0;
                if (_cells == null) return 0;
                foreach (var b in _cells) if (b != null) count++;
                return count;
            }
        }

        public Dictionary<string, int> CountByKind()
        {
            var d = new Dictionary<string, int>();
            if (_cells == null) return d;
            foreach (var b in _cells)
                if (b != null) d[b.Name] = d.TryGetValue(b.Name, out var v) ? v + 1 : 1;
            return d;
        }

        public void Draw(Graphics g, int cellSize)
        {
            if (_cells == null) return;
            using var gridPen = new Pen(Color.Gainsboro);
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    g.DrawRectangle(gridPen, c * cellSize, r * cellSize, cellSize, cellSize);
                    _cells[r, c]?.Draw(g, c * cellSize, r * cellSize, cellSize);
                }
        }
    }
}
