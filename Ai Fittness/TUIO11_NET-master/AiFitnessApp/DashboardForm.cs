using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiFitnessApp
{
    public sealed class DashboardForm : Form
    {
        private readonly TUIOManager _tuioManager;
        private readonly Label _debugLabel;

        public DashboardForm(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;

            Text = "Exercise Dashboard";
            ClientSize = new Size(600, 420);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "Exercise Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true
            };

            var pushUpsButton = new Button
            {
                Text = "Push Ups",
                Width = 180,
                Height = 48
            };

            var pullUpsButton = new Button
            {
                Text = "Pull Ups",
                Width = 180,
                Height = 48
            };

            var squatsButton = new Button
            {
                Text = "Squats",
                Width = 180,
                Height = 48
            };

            var buttonPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 20, 0, 0)
            };
            buttonPanel.Controls.Add(pushUpsButton);
            buttonPanel.Controls.Add(pullUpsButton);
            buttonPanel.Controls.Add(squatsButton);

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
            layout.Controls.Add(buttonPanel, 0, 1);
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
