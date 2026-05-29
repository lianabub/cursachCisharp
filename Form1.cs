using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class Form1 : Form
    {
        private DatabaseHelper db;
        private int currentUserID;
        private string currentUserName;
        private string currentUserRole;
        private ToolTip toolTip;

        public Form1()
        {
            InitializeComponent();
            db = new DatabaseHelper();
            LoadClientsData();
            AddToolTips();
            SetupHotkeys();
        }

        public Form1(DatabaseHelper dbHelper, int userID, string userName, string userRole)
        {
            InitializeComponent();
            db = dbHelper;
            currentUserID = userID;
            currentUserName = userName;
            currentUserRole = userRole;
            this.Text = $"TravelLatte - Система управления турами ({currentUserName} - {currentUserRole})";
            SetupPermissions();
            LoadClientsData();
            AddToolTips();
            SetupHotkeys();
        }

        private void SetupPermissions()
        {
            if (currentUserRole == "Manager" || currentUserRole == "Client")
            {
                btnReports.Visible = false;
                btnUserManagement.Visible = false;
                btnSupport.Visible = false;
            }
            else
            {
                btnReports.Visible = true;
                btnUserManagement.Visible = true;
                btnSupport.Visible = true;
            }
        }

        private void AddToolTips()
        {
            toolTip = new ToolTip();

            // ToolTip для кнопок панели
            toolTip.SetToolTip(this.btnClients, "Показать список клиентов");
            toolTip.SetToolTip(this.btnDestinations, "Управление направлениями");
            toolTip.SetToolTip(this.btnBookings, "Управление бронированиями");
            toolTip.SetToolTip(this.btnReports, "Просмотр отчётов и статистики");
            toolTip.SetToolTip(this.btnUserManagement, "Управление пользователями");
            toolTip.SetToolTip(this.btnSupport, "Техническая поддержка");
            toolTip.SetToolTip(this.btnExit, "Выйти из программы");

            // ToolTip для кнопок управления клиентами
            toolTip.SetToolTip(this.btnAddClient, "Добавить нового клиента (Ctrl+N)");
            toolTip.SetToolTip(this.btnEditClient, "Изменить выбранного клиента (Ctrl+E)");
            toolTip.SetToolTip(this.btnDeleteClient, "Удалить выбранного клиента (Delete)");
        }

        private void SetupHotkeys()
        {
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(this.Form1_KeyDown);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // F5 - Обновить данные
            if (e.KeyCode == Keys.F5)
            {
                LoadClientsData();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Ctrl+N - Новый клиент
            if (e.Control && e.KeyCode == Keys.N)
            {
                BtnAddClient_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Ctrl+E - Редактировать
            if (e.Control && e.KeyCode == Keys.E)
            {
                BtnEditClient_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Delete - Удалить (только если DataGridView в фокусе)
            if (e.KeyCode == Keys.Delete && dataGridViewClients.Focused)
            {
                BtnDeleteClient_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Ctrl+S - Сохранить
            if (e.Control && e.KeyCode == Keys.S)
            {
                MessageBox.Show("Данные автоматически сохраняются в базу", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Escape - Закрыть форму
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void BtnClients_Click(object sender, EventArgs e) => LoadClientsData();

        private void LoadClientsData()
        {
            try
            {
                string query = "SELECT ClientID as 'ID', FullName as 'ФИО', PhoneNumber as 'Телефон', " +
                              "Email as 'Email', LoyaltyLevel as 'Статус', RegistrationDate as 'Дата регистрации' " +
                              "FROM Clients ORDER BY ClientID";
                DataTable dt = db.ExecuteQuery(query);
                dataGridViewClients.DataSource = dt;

                dataGridViewClients.Columns["ID"].Width = 50;
                dataGridViewClients.Columns["ФИО"].Width = 200;
                dataGridViewClients.Columns["Телефон"].Width = 120;
                dataGridViewClients.Columns["Email"].Width = 200;
                dataGridViewClients.Columns["Статус"].Width = 100;
                dataGridViewClients.Columns["Дата регистрации"].Width = 150;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            var form = new ClientForm(db, -1);
            if (form.ShowDialog() == DialogResult.OK) LoadClientsData();
        }

        private void BtnEditClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для редактирования");
                return;
            }
            int id = Convert.ToInt32(dataGridViewClients.CurrentRow.Cells["ID"].Value);
            var form = new ClientForm(db, id);
            if (form.ShowDialog() == DialogResult.OK) LoadClientsData();
        }

        private void BtnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для удаления");
                return;
            }
            if (MessageBox.Show("Вы уверены, что хотите удалить клиента?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dataGridViewClients.CurrentRow.Cells["ID"].Value);
                db.ExecuteCommand($"DELETE FROM Clients WHERE ClientID = {id}");
                LoadClientsData();
            }
        }

        private void BtnDestinations_Click(object sender, EventArgs e) => new DestinationsForm(db).ShowDialog();

        private void BtnBookings_Click(object sender, EventArgs e) => new BookingsForm(db).ShowDialog();

        private void BtnReports_Click(object sender, EventArgs e) => new ReportsForm(db).ShowDialog();

        private void BtnUserManagement_Click(object sender, EventArgs e) => new UserManagementForm(db).ShowDialog();

        private void BtnSupport_Click(object sender, EventArgs e) => new AdminSupportForm(db).ShowDialog();

        // Метод для кнопки "Выход"
        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из программы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void MenuStripAuthor_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Бублис Л.И.\n" +
                "Группа: 82 ТП, курс III\n" +
                "Минский государственный колледж цифровых технологий\n" +
                "2026 год",
                "Автор",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void MenuStripHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "TravelLatte - Система управления туристической компанией\n\n" +
                "Основные функции:\n" +
                "• Управление клиентами\n" +
                "• Бронирование туров\n" +
                "• Отчёты и статистика\n" +
                "• Техническая поддержка\n\n" +
                "Горячие клавиши:\n" +
                "F5 - Обновить данные\n" +
                "Ctrl+N - Новый клиент\n" +
                "Ctrl+E - Редактировать\n" +
                "Delete - Удалить\n" +
                "Ctrl+S - Сохранить\n" +
                "Esc - Закрыть окно",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Question);
        }

        private void MenuStripAbout_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }
    }
}