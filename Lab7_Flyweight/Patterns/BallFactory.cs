using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab7_Flyweight.Patterns
{
    /// <summary>Фабрика легковаговиків: створює кожен вид шарика лише один раз і повторно його видає.</summary>
    public class BallFactory
    {
        private readonly Dictionary<BallKind, BallType> _pool = new();

        public int CreatedCount => _pool.Count;

        public BallType Get(BallKind kind)
        {
            if (!_pool.TryGetValue(kind, out var type))
            {
                type = kind switch
                {
                    BallKind.Red => new BallType(kind, "Червоний", Color.Red, 10),
                    BallKind.Green => new BallType(kind, "Зелений", Color.LimeGreen, 20),
                    BallKind.Blue => new BallType(kind, "Синій", Color.DodgerBlue, 30),
                    BallKind.Yellow => new BallType(kind, "Жовтий", Color.Gold, 40),
                    _ => new BallType(kind, "Фіолетовий", Color.MediumPurple, 50),
                };
                _pool[kind] = type;
            }
            return type;
        }
    }
}
