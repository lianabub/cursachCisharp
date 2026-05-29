using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper db;
        public int CurrentUserID { get; private set; }
        public string CurrentUserName { get; private set; }
        public string CurrentUserRole { get; private set; }

        public LoginForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            CurrentUserID = -1;
            CurrentUserName = "";
            CurrentUserRole = "";
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            try
            {
                string query = $"SELECT UserID, FullName, Role FROM Users WHERE Username = '{username}' AND Password = '{password}' AND IsActive = 1";
                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    CurrentUserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                    CurrentUserName = dt.Rows[0]["FullName"].ToString();
                    CurrentUserRole = dt.Rows[0]["Role"].ToString();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(db);
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите в систему.");
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }
    }
}