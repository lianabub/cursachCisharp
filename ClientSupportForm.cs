using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class ClientSupportForm : Form
    {
        private DatabaseHelper db;
        private int clientID;
        private string clientName;

        public ClientSupportForm(DatabaseHelper dbHelper, int clientId, string name)
        {
            InitializeComponent();
            db = dbHelper;
            clientID = clientId;
            clientName = name;
            LoadMessages();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        private void LoadMessages()
        {
            try
            {
                string query = $@"
                    SELECT MessageID as 'ID', Subject as 'Тема', SentDate as 'Дата',
                           CASE WHEN IsRead = 1 THEN 'Прочитано' ELSE 'Не прочитано' END as 'Статус',
                           Response as 'Ответ'
                    FROM SupportMessages WHERE ClientID = {clientID} ORDER BY SentDate DESC";
                dataGridViewMessages.DataSource = db.ExecuteQuery(query);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text)) { MessageBox.Show("Введите тему"); return; }
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) { MessageBox.Show("Введите сообщение"); return; }

            try
            {
                string query = $@"
                    INSERT INTO SupportMessages (ClientID, ClientName, Subject, Message, IsRead)
                    VALUES ({clientID}, '{clientName.Replace("'", "''")}', '{txtSubject.Text.Replace("'", "''")}', '{txtMessage.Text.Replace("'", "''")}', 0)";
                db.ExecuteCommand(query);
                MessageBox.Show("Сообщение отправлено!");
                txtSubject.Clear();
                txtMessage.Clear();
                LoadMessages();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();
    }
}