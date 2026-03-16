using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiFitnessApp
{
    public sealed class WelcomeForm : Form
    {
        private readonly TUIOManager _tuioManager;
        private readonly Label _debugLabel;

        public WelcomeForm(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;

            Text = "Welcome";
            ClientSize = new Size(520, 320);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "Welcome",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true
            };

            var greetingLabel = new Label
            {
                Text = "Hello Abdallah!",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                AutoSize = true
            };

            _debugLabel = new Label
            {
                Text = "Marker: -, Angle: -",
                Font = new Font("Consolas", 9, FontStyle.Regular),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(24)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(greetingLabel, 0, 1);
            layout.Controls.Add(_debugLabel, 0, 2);

            Controls.Add(layout);

            _tuioManager.MarkerDetected += OnMarkerDetected;
            _tuioManager.MarkerRotated += OnMarkerRotated;
            FormClosed += OnFormClosed;
        }

        private void OnMarkerDetected(int markerId)
        {
            UpdateDebug(markerId, null);
        }

        private void OnMarkerRotated(int markerId, float angle)
        {
            UpdateDebug(markerId, angle);
        }

        private void UpdateDebug(int markerId, float? angle)
        {
            string angleText = angle.HasValue ? angle.Value.ToString("0.00") + " rad" : "-";
            SafeUi(() => _debugLabel.Text = $"Marker: {markerId}, Angle: {angleText}");
        }

        private void SafeUi(Action action)
        {
            if (InvokeRequired)
            {
                BeginInvoke(action);
                return;
            }

            action();
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            _tuioManager.MarkerDetected -= OnMarkerDetected;
            _tuioManager.MarkerRotated -= OnMarkerRotated;
        }
    }
}
