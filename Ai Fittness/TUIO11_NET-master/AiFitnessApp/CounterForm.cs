using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiFitnessApp
{
    public sealed class CounterForm : Form
    {
        private const float RotationThreshold = 0.05f;

        private readonly TUIOManager _tuioManager;
        private readonly Label _countLabel;
        private readonly Label _debugLabel;

        private int _count;
        private float? _lastAngle;

        public CounterForm(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;

            Text = "Rep Counter";
            ClientSize = new Size(480, 320);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "Rep Counter",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true
            };

            _countLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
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
            layout.Controls.Add(_countLabel, 0, 1);
            layout.Controls.Add(_debugLabel, 0, 2);

            Controls.Add(layout);

            _tuioManager.MarkerDetected += OnMarkerDetected;
            _tuioManager.MarkerRotated += OnMarkerRotated;
            FormClosed += OnFormClosed;
        }

        private void OnMarkerDetected(int markerId)
        {
            if (markerId == 4)
            {
                _lastAngle = null;
            }

            UpdateDebug(markerId, null);
        }

        private void OnMarkerRotated(int markerId, float angle)
        {
            if (markerId == 4)
            {
                HandleRotation(angle);
            }

            UpdateDebug(markerId, angle);
        }

        private void HandleRotation(float angle)
        {
            if (!_lastAngle.HasValue)
            {
                _lastAngle = angle;
                return;
            }

            // Compare the current angle against the previous angle to detect rotation direction.
            float delta = NormalizeDelta(angle - _lastAngle.Value);
            _lastAngle = angle;

            if (Math.Abs(delta) < RotationThreshold)
            {
                return;
            }

            if (delta > 0)
            {
                _count++;
            }
            else
            {
                _count = Math.Max(0, _count - 1);
            }

            SafeUi(() => _countLabel.Text = _count.ToString());
        }

        private static float NormalizeDelta(float delta)
        {
            while (delta > Math.PI)
            {
                delta -= (float)(Math.PI * 2);
            }

            while (delta < -Math.PI)
            {
                delta += (float)(Math.PI * 2);
            }

            return delta;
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
