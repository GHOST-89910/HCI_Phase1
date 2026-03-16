using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiFitnessApp
{
    public sealed class SignInForm : Form
    {
        private readonly TUIOManager _tuioManager;
        private readonly Label _greetingLabel;
        private readonly Label _debugLabel;

        public SignInForm(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;

            Text = "AI Fitness App - Sign In";
            ClientSize = new Size(520, 420);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var titleLabel = new Label
            {
                Text = "AI Fitness App",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true
            };

            var usernameLabel = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true
            };

            var usernameTextBox = new TextBox
            {
                Width = 280
            };

            var passwordLabel = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true
            };

            var passwordTextBox = new TextBox
            {
                Width = 280,
                UseSystemPasswordChar = true
            };

            var signInButton = new Button
            {
                Text = "Sign In",
                Width = 140,
                Height = 36
            };

            _greetingLabel = new Label
            {
                Text = "Please sign in",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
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
                RowCount = 9,
                Padding = new Padding(24),
                AutoSize = true
            };

            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(usernameLabel, 0, 2);
            layout.Controls.Add(usernameTextBox, 0, 3);
            layout.Controls.Add(passwordLabel, 0, 5);
            layout.Controls.Add(passwordTextBox, 0, 6);
            layout.Controls.Add(signInButton, 0, 7);
            layout.Controls.Add(_greetingLabel, 0, 8);

            var outerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            outerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            outerLayout.Controls.Add(layout, 0, 0);
            outerLayout.Controls.Add(_debugLabel, 0, 1);

            Controls.Add(outerLayout);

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
