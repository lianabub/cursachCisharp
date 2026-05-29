using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class RegisterForm : Form
    {
        private DatabaseHelper db;

        public RegisterForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CenterControls();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterControls();
        }

        private void CenterControls()
        {
            lblTitle.Location = new Point(180, 30);

            int btnWidth = 200;
            int btnGap = 20;
            int totalWidth = 2 * btnWidth + btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnRegister.Location = new Point(startX, 310);
            btnCancel.Location = new Point(startX + btnWidth + btnGap, 310);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3) { MessageBox.Show("Имя пользователя (мин. 3 символа)"); return; }
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4) { MessageBox.Show("Пароль (мин. 4 символа)"); return; }
            if (password != confirmPassword) { MessageBox.Show("Пароли не совпадают"); return; }
            if (string.IsNullOrWhiteSpace(fullName)) { MessageBox.Show("Введите ФИО"); return; }

            try
            {
                DataTable dt = db.ExecuteQuery($"SELECT COUNT(*) FROM Users WHERE Username = '{username}'");
                if (Convert.ToInt32(dt.Rows[0][0]) > 0) { MessageBox.Show("Пользователь существует"); return; }

                db.ExecuteCommand($"INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES ('{username}', '{password}', '{fullName.Replace("'", "''")}', 'Client', 1)");
                db.ExecuteCommand($"INSERT INTO Clients (FullName, PhoneNumber, Email, LoyaltyLevel, RegistrationDate) VALUES ('{fullName.Replace("'", "''")}', '', '', 'Newbie', datetime('now'))");

                MessageBox.Show($"Пользователь '{username}' зарегистрирован!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnCancel_Click(object sender, EventArgs e) => this.DialogResult = DialogResult.Cancel;
        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e) { if (e.KeyChar == (char)Keys.Enter) BtnRegister_Click(sender, e); }
    }
}