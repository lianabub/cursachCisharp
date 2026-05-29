using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Drawing;

namespace TravelLatte
{
    public partial class UserManagementForm : Form
    {
        private DatabaseHelper db;

        public UserManagementForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            LoadUsers();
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
            lblTitle.Location = new Point(30, 25);

            int gridWidth = Math.Min(820, this.ClientSize.Width - 100);
            dataGridViewUsers.Size = new Size(gridWidth, dataGridViewUsers.Height);
            dataGridViewUsers.Location = new Point((this.ClientSize.Width - gridWidth) / 2, 10);

            int btnWidth = 150;
            int btnGap = 20;
            int totalWidth = 5 * btnWidth + 4 * btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnChangeRole.Location = new Point(startX, 20);
            btnDeactivate.Location = new Point(startX + btnWidth + btnGap, 20);
            btnActivate.Location = new Point(startX + 2 * (btnWidth + btnGap), 20);
            btnRefresh.Location = new Point(startX + 3 * (btnWidth + btnGap), 20);
            btnClose.Location = new Point(startX + 4 * (btnWidth + btnGap), 20);
        }

        private void LoadUsers()
        {
            string query = @"
                SELECT u.UserID as 'ID', u.Username as 'Логин', u.FullName as 'ФИО', u.Role as 'Роль',
                       CASE WHEN u.IsActive = 1 THEN 'Активен' ELSE 'Неактивен' END as 'Статус',
                       c.PhoneNumber as 'Телефон', c.Email as 'Email'
                FROM Users u LEFT JOIN Clients c ON u.FullName = c.FullName ORDER BY u.UserID";
            dataGridViewUsers.DataSource = db.ExecuteQuery(query);
        }

        private void BtnChangeRole_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null) { MessageBox.Show("Выберите пользователя"); return; }

            int userId = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["ID"].Value);
            string username = dataGridViewUsers.CurrentRow.Cells["Логин"].Value.ToString();
            string currentRole = dataGridViewUsers.CurrentRow.Cells["Роль"].Value.ToString();

            if (username == "admin") { MessageBox.Show("Нельзя изменить роль администратора!"); return; }

            string newRole = "";
            DialogResult result;

            if (currentRole == "Client")
            {
                result = MessageBox.Show("Да - Manager, Нет - Admin, Отмена - отмена", "Изменить роль", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Yes) newRole = "Manager";
                else if (result == DialogResult.No) newRole = "Admin";
                else return;
            }
            else
            {
                result = MessageBox.Show("Да - Admin, Нет - Client, Отмена - отмена", "Изменить роль", MessageBoxButtons.YesNoCancel);
                if (result == DialogResult.Yes) newRole = "Admin";
                else if (result == DialogResult.No) newRole = "Client";
                else return;
            }

            db.ExecuteCommand($"UPDATE Users SET Role = '{newRole}' WHERE UserID = {userId}");
            MessageBox.Show($"Роль изменена на {newRole}");
            LoadUsers();
        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null) { MessageBox.Show("Выберите пользователя"); return; }
            string username = dataGridViewUsers.CurrentRow.Cells["Логин"].Value.ToString();
            if (username == "admin") { MessageBox.Show("Нельзя деактивировать администратора!"); return; }

            if (MessageBox.Show($"Деактивировать {username}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int userId = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["ID"].Value);
                db.ExecuteCommand($"UPDATE Users SET IsActive = 0 WHERE UserID = {userId}");
                LoadUsers();
            }
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null) { MessageBox.Show("Выберите пользователя"); return; }
            int userId = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["ID"].Value);
            db.ExecuteCommand($"UPDATE Users SET IsActive = 1 WHERE UserID = {userId}");
            LoadUsers();
        }

        private void BtnRefresh_Click(object sender, EventArgs e) => LoadUsers();
        private void BtnClose_Click(object sender, EventArgs e) => this.Close();
    }
}