using Lab7_Flyweight.Patterns;

namespace Lab7_Flyweight
{
    public partial class MainForm : Form
    {
        private readonly BallFactory _factory = new BallFactory();
        private readonly GameField _field;

        public MainForm()
        {
            InitializeComponent();
            _field = new GameField(_factory);
            foreach (BallKind k in Enum.GetValues(typeof(BallKind)))
                cbKind.Items.Add(k);
            cbKind.SelectedIndex = 0;
            _field.Generate((int)nudN.Value, (int)nudFill.Value);
            UpdateView();
        }

        private int CellSize()
        {
            if (_field.Size == 0) return 0;
            return Math.Max(4, Math.Min(pbField.ClientSize.Width, pbField.ClientSize.Height) / _field.Size);
        }

        private void UpdateView()
        {
            pbField.Invalidate();
            string byKind = string.Join(", ", _field.CountByKind().Select(kv => $"{kv.Key}: {kv.Value}"));
            lblStats.Text = $"Шариків на полі: {_field.BallCount}; створено об'єктів-легковаговиків: {_factory.CreatedCount} (замість {_field.BallCount})."
                            + Environment.NewLine + byKind;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            _field.Generate((int)nudN.Value, (int)nudFill.Value);
            UpdateView();
        }

        private void pbField_Paint(object sender, PaintEventArgs e)
        {
            _field.Draw(e.Graphics, CellSize());
        }

        private void pbField_Resize(object sender, EventArgs e)
        {
            pbField.Invalidate();
        }

        private void pbField_MouseClick(object sender, MouseEventArgs e)
        {
            int cs = CellSize();
            if (cs == 0) return;
            int col = e.X / cs;
            int row = e.Y / cs;
            if (e.Button == MouseButtons.Left)
                _field.Place(row, col, (BallKind)cbKind.SelectedItem);
            else
                _field.Remove(row, col);
            UpdateView();
        }
    }
}
