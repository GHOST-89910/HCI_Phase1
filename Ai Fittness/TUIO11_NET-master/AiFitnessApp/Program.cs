using System;
using System.Windows.Forms;

namespace AiFitnessApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // TUIO client listens for marker updates on port 3333.
            using (var tuioManager = new TUIOManager(3333))
            {
                var context = new FitnessAppContext(tuioManager);
                Application.Run(context);
            }
        }
    }

    internal sealed class FitnessAppContext : ApplicationContext
    {
        private readonly TUIOManager _tuioManager;
        private Form _currentForm;

        public FitnessAppContext(TUIOManager tuioManager)
        {
            _tuioManager = tuioManager;
            _tuioManager.MarkerDetected += OnMarkerDetected;

            ShowForm(new SignInForm(_tuioManager));
        }

        private void OnMarkerDetected(int markerId)
        {
            if (_currentForm != null && _currentForm.InvokeRequired)
            {
                _currentForm.BeginInvoke(new Action(() => HandleMarkerNavigation(markerId)));
                return;
            }

            HandleMarkerNavigation(markerId);
        }

        private void HandleMarkerNavigation(int markerId)
        {
            switch (markerId)
            {
                case 0:
                    ShowForm(new WelcomeForm(_tuioManager));
                    break;
                case 1:
                    ShowForm(new DashboardForm(_tuioManager));
                    break;
                case 2:
                    ShowForm(new PushUpsForm(_tuioManager));
                    break;
                case 3:
                    ShowForm(new PullUpsForm(_tuioManager));
                    break;
                case 4:
                    ShowForm(new CounterForm(_tuioManager));
                    break;
            }
        }

        private void ShowForm(Form form)
        {
            if (_currentForm != null)
            {
                _currentForm.FormClosed -= OnFormClosed;
                _currentForm.Hide();
                _currentForm.Dispose();
            }

            _currentForm = form;
            _currentForm.FormClosed += OnFormClosed;
            _currentForm.StartPosition = FormStartPosition.CenterScreen;
            _currentForm.Show();
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            _tuioManager.MarkerDetected -= OnMarkerDetected;
            ExitThread();
        }
    }
}
