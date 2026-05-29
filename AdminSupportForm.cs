using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class AdminSupportForm : Form
    {
        private DatabaseHelper db;

        public AdminSupportForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            LoadMessages();
        }

        private void LoadMessages()
        {
            try
            {
                string query = @"
                    SELECT 
                        m.MessageID as 'ID',
                        m.ClientName as 'Клиент',
                        m.Subject as 'Тема',
                        m.Message as 'Сообщение',
                        m.SentDate as 'Дата',
                        CASE WHEN m.IsRead = 1 THEN 'Прочитано' ELSE 'Не прочитано' END as 'Статус',
                        m.Response as 'Ответ'
                    FROM SupportMessages m
                    ORDER BY m.SentDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridViewMessages.DataSource = dt;

                dataGridViewMessages.Columns["ID"].Width = 50;
                dataGridViewMessages.Columns["Клиент"].Width = 150;
                dataGridViewMessages.Columns["Тема"].Width = 200;
                dataGridViewMessages.Columns["Сообщение"].Width = 300;
                dataGridViewMessages.Columns["Дата"].Width = 120;
                dataGridViewMessages.Columns["Статус"].Width = 100;
                dataGridViewMessages.Columns["Ответ"].Width = 200;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void dataGridViewMessages_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewMessages.Rows[e.RowIndex];
                txtResponse.Text = row.Cells["Ответ"].Value.ToString();

                int messageId = Convert.ToInt32(row.Cells["ID"].Value);
                db.ExecuteCommand($"UPDATE SupportMessages SET IsRead = 1 WHERE MessageID = {messageId}");
                LoadMessages();
            }
        }

        private void BtnSendResponse_Click(object sender, EventArgs e)
        {
            if (dataGridViewMessages.CurrentRow == null)
            {
                MessageBox.Show("Выберите сообщение для ответа");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtResponse.Text))
            {
                MessageBox.Show("Введите ответ");
                return;
            }

            try
            {
                int messageId = Convert.ToInt32(dataGridViewMessages.CurrentRow.Cells["ID"].Value);
                string query = $@"
                    UPDATE SupportMessages 
                    SET Response = '{txtResponse.Text.Replace("'", "''")}',
                        ResponseDate = datetime('now'),
                        IsRead = 1
                    WHERE MessageID = {messageId}";

                db.ExecuteCommand(query);
                MessageBox.Show("Ответ отправлен!");
                LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMessages();
        }
    }
}