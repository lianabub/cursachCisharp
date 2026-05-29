using System;
using System.Data;
using System.Windows.Forms;

namespace TravelLatte
{
    public partial class ClientForm : Form
    {
        private DatabaseHelper db;
        private int clientId;
        private bool isEdit;

        public ClientForm(DatabaseHelper dbHelper, int id)
        {
            InitializeComponent();
            db = dbHelper;
            clientId = id;
            isEdit = (id != -1);

            if (isEdit)
            {
                this.Text = "Редактирование клиента";
                LoadClientData();
            }
            else
            {
                this.Text = "Добавление нового клиента";
            }
        }

        private void LoadClientData()
        {
            try
            {
                string query = $"SELECT * FROM Clients WHERE ClientID = {clientId}";
                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    txtFullName.Text = dt.Rows[0]["FullName"].ToString();
                    txtPhone.Text = dt.Rows[0]["PhoneNumber"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                    cmbLoyaltyLevel.Text = dt.Rows[0]["LoyaltyLevel"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Поле ФИО обязательно для заполнения!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Поле Телефон обязательно для заполнения!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Поле Email обязательно для заполнения!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Валидация формата email
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный Email (пример: name@example.com)!", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                string query;
                if (isEdit)
                {
                    query = $"UPDATE Clients SET " +
                           $"FullName = '{txtFullName.Text.Replace("'", "''")}', " +
                           $"PhoneNumber = '{txtPhone.Text.Replace("'", "''")}', " +
                           $"Email = '{txtEmail.Text.Replace("'", "''")}', " +
                           $"LoyaltyLevel = '{cmbLoyaltyLevel.Text}' " +
                           $"WHERE ClientID = {clientId}";
                }
                else
                {
                    query = $"INSERT INTO Clients (FullName, PhoneNumber, Email, LoyaltyLevel) VALUES (" +
                           $"'{txtFullName.Text.Replace("'", "''")}', " +
                           $"'{txtPhone.Text.Replace("'", "''")}', " +
                           $"'{txtEmail.Text.Replace("'", "''")}', " +
                           $"'{cmbLoyaltyLevel.Text}')";
                }

                db.ExecuteCommand(query);
                MessageBox.Show("Клиент успешно сохранен!", "TravelLatte",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}