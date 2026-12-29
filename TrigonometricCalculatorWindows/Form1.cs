using System.Globalization;

namespace TrigonometricCalculatorWindows
{
    public partial class Form1 : Form
    {
        private readonly GraphCanvas _canvas;
        private readonly ComboBox _functionBox;
        private readonly TextBox _angleBox;
        private readonly Label _valueLabel;

        public Form1()
        {
            InitializeComponent();
            Text = "Trigonometric Functions Calculator";
            Width = 920;
            Height = 560;

            _canvas = new GraphCanvas { Dock = DockStyle.Fill };

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(8, 7, 8, 4),
                AutoSize = false
            };

            _functionBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 90
            };
            _functionBox.Items.AddRange(["sin", "cos", "tan", "cotan"]);
            _functionBox.SelectedItem = "tan";

            _angleBox = new TextBox { Width = 80, Text = "30" };

            var plotButton = new Button { Text = "Plot", Width = 70 };
            plotButton.Click += (_, _) => UpdateGraph();
            _functionBox.SelectedIndexChanged += (_, _) => UpdateGraph();

            _valueLabel = new Label
            {
                AutoSize = true,
                Margin = new Padding(12, 5, 0, 0)
            };

            topBar.Controls.Add(new Label { Text = "Function:", AutoSize = true, Margin = new Padding(0, 5, 4, 0) });
            topBar.Controls.Add(_functionBox);
            topBar.Controls.Add(new Label { Text = "Degrees:", AutoSize = true, Margin = new Padding(10, 5, 4, 0) });
            topBar.Controls.Add(_angleBox);
            topBar.Controls.Add(plotButton);
            topBar.Controls.Add(_valueLabel);

            Controls.Add(_canvas);
            Controls.Add(topBar);

            AcceptButton = plotButton;
            UpdateGraph();
        }

        private void UpdateGraph()
        {
            string func = _functionBox.SelectedItem?.ToString() ?? "sin";
            _canvas.Function = func;

            bool isBounded = func is "sin" or "cos";
            _canvas.MinY = isBounded ? -1.2 : -3.0;
            _canvas.MaxY = isBounded ? 1.2 : 3.0;

            string[] tokens = _angleBox.Text.Split([' '], ':', StringSplitOptions.RemoveEmptyEntries);

            var parsedAngles = new List<double>();

            foreach ( var angle in tokens )
            {
                string normalized = angle.Trim().Replace(',',';');
                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double deg))
                {
                    if (!parsedAngles.Contains(deg))
                    {
                        parsedAngles.Add(deg);
                    }
                }
            }

            _canvas.HighlightedDeg = parsedAngles;

            if(parsedAngles.Count > 0)
            {
                _canvas.MinDeg = Math.Min(-180, parsedAngles.Min() - 90);
                _canvas.MaxDeg = Math.Max(360, parsedAngles.Max() + 90);
                _valueLabel.Text = $"{parsedAngles.Count} point(s) on {func}";
            }
            else
            {
                _canvas.MinDeg = -180;
                _canvas.MaxDeg = 360;
                _valueLabel.Text = string.Empty;

            }
            
            _canvas.Invalidate();
        }
    }
}
