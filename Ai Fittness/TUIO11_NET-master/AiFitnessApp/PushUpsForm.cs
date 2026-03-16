using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiFitnessApp
{
    public sealed class PushUpsForm : Form
    {
        private readonly TUIOManager _tuioManager;
        private readonly Label _debugLabel;

        public PushUpsForm(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;

            Text = "Push Ups";
            ClientSize = new Size(560, 380);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "Push Ups Exercise",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true
            };

            var repCounterLabel = new Label
            {
                Text = "Rep Counter",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true
            };

            var statusLabel = new Label
            {
                Text = "Exercise Status",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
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
                RowCount = 4,
                Padding = new Padding(24)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(repCounterLabel, 0, 1);
            layout.Controls.Add(statusLabel, 0, 2);
            layout.Controls.Add(_debugLabel, 0, 3);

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
