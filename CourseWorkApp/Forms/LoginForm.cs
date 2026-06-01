using System;
using System.Drawing;
using System.Windows.Forms;
using CourseWorkApp.Models;
using CourseWorkApp.Services;

namespace CourseWorkApp.Forms
{
    // Форма входа с валидацией
    public class LoginForm : Form
    {
        private TextBox _usernameTextBox;
        private TextBox _passwordTextBox;
        private Button _loginButton;
        private Label _errorLabel;
        private DataManager _dataManager;

        public User? LoggedInUser { get; private set; }

        public LoginForm(DataManager dataManager)
        {
            _dataManager = dataManager;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "🔐 Вход в систему";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            var titleLabel = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(100, 30)
            };

            var usernameLabel = new Label
            {
                Text = "Логин:",
                Location = new Point(50, 80),
                AutoSize = true
            };

            _usernameTextBox = new TextBox
            {
                Location = new Point(50, 105),
                Size = new Size(230, 25),
                BorderStyle = BorderStyle.FixedSingle
            };

            var passwordLabel = new Label
            {
                Text = "Пароль:",
                Location = new Point(50, 140),
                AutoSize = true
            };

            _passwordTextBox = new TextBox
            {
                Location = new Point(50, 165),
                Size = new Size(230, 25),
                PasswordChar = '•',
                BorderStyle = BorderStyle.FixedSingle
            };

            _loginButton = new Button
            {
                Text = "Войти",
                Location = new Point(120, 205),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _loginButton.Click += LoginButton_Click;

            _errorLabel = new Label
            {
                Text = "",
                Location = new Point(50, 250),
                Size = new Size(230, 30),
                ForeColor = Color.Red,
                Font = new Font("Arial", 9),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2.3 Обработка Enter
            _passwordTextBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    LoginButton_Click(s, e);
            };

            // 2.3 Обработка Esc
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };

            this.Controls.Add(titleLabel);
            this.Controls.Add(usernameLabel);
            this.Controls.Add(_usernameTextBox);
            this.Controls.Add(passwordLabel);
            this.Controls.Add(_passwordTextBox);
            this.Controls.Add(_loginButton);
            this.Controls.Add(_errorLabel);
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string username = _usernameTextBox.Text.Trim();
            string password = _passwordTextBox.Text;

            try
            {
                LoggedInUser = _dataManager.Authenticate(username, password);

                if (LoggedInUser != null)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    _errorLabel.Text = "❌ Неверный логин или пароль";
                    // 2.5 Разграничение прав - обработка ошибок
                    MessageBox.Show("Ошибка аутентификации!\nПроверьте логин и пароль.", 
                        "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                _errorLabel.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}
