using System;
using System.Drawing;
using System.Windows.Forms;
using CourseWorkApp.Services;

namespace CourseWorkApp.Forms
{
    // 2.1 Прелоадер (интро)
    public class PreloaderForm : Form
    {
        private ProgressBar _progressBar;
        private Label _statusLabel;
        private Timer _timer;
        private int _progress = 0;

        public PreloaderForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 300);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ShowInTaskbar = false;
            this.TopMost = true;

            var logoLabel = new Label
            {
                Text = "📊 CourseWork App",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(60, 50)
            };

            _progressBar = new ProgressBar
            {
                Location = new Point(50, 150),
                Size = new Size(300, 20),
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            _statusLabel = new Label
            {
                Text = "Загрузка...",
                Font = new Font("Arial", 10),
                ForeColor = Color.LightGray,
                AutoSize = true,
                Location = new Point(150, 180)
            };

            this.Controls.Add(logoLabel);
            this.Controls.Add(_progressBar);
            this.Controls.Add(_statusLabel);

            _timer = new Timer { Interval = 50 };
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _progress += 5;
            _progressBar.Value = _progress;

            if (_progress >= 100)
            {
                _timer.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                _statusLabel.Text = $"Загрузка... {_progress}%";
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _timer.Start();
        }
    }
}
