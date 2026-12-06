using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab7_Flyweight.Patterns
{
    /// <summary>
    /// Легковаговик: внутрішній (спільний) стан шарика — назва, колір і заготовлене зображення.
    /// Один об'єкт BallType використовується всіма шариками свого виду на полі.
    /// </summary>
    public sealed class BallType
    {
        public BallKind Kind { get; }
        public string Name { get; }
        public Color Color { get; }
        public int Points { get; }
        private readonly Dictionary<int, Bitmap> _spriteCache = new();

        internal BallType(BallKind kind, string name, Color color, int points)
        {
            Kind = kind; Name = name; Color = color; Points = points;
        }

        /// <summary>Малює шарик у клітинці. Позиція і розмір — зовнішній стан, що передається ззовні.</summary>
        public void Draw(Graphics g, int x, int y, int cellSize)
        {
            if (!_spriteCache.TryGetValue(cellSize, out var sprite))
            {
                sprite = CreateSprite(cellSize);
                _spriteCache[cellSize] = sprite;
            }
            g.DrawImageUnscaled(sprite, x, y);
        }

        private Bitmap CreateSprite(int size)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int pad = Math.Max(2, size / 8);
            var rect = new Rectangle(pad, pad, size - 2 * pad, size - 2 * pad);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using var brush = new PathGradientBrush(path)
                {
                    CenterColor = Color.White,
                    SurroundColors = new[] { Color },
                    CenterPoint = new PointF(rect.X + rect.Width * 0.35f, rect.Y + rect.Height * 0.35f)
                };
                g.FillEllipse(brush, rect);
            }
            using var pen = new Pen(ControlPaint.Dark(Color), 1);
            g.DrawEllipse(pen, rect);
            return bmp;
        }
    }
}
