using System;
using System.Data;
using System.Drawing;  // <-- ДОБАВИТЬ ЭТУ СТРОКУ!
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class ClientProfileForm : Form
    {
        private DatabaseHelper db;
        private int clientID;
        public string UpdatedName { get; private set; }

        public ClientProfileForm(DatabaseHelper dbHelper, int clientId, string name)
        {
            InitializeComponent();
            db = dbHelper;
            clientID = clientId;
            UpdatedName = name;
            LoadProfileData();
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

            int btnWidth = 180;
            int btnGap = 20;
            int totalWidth = 2 * btnWidth + btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnSave.Location = new Point(startX, 20);
            btnClose.Location = new Point(startX + btnWidth + btnGap, 20);
        }

        private void LoadProfileData()
        {
            try
            {
                string query = $@"
                    SELECT c.FullName, c.PhoneNumber, c.Email, c.LoyaltyLevel,
                           (SELECT COUNT(*) FROM Bookings WHERE ClientID = {clientID}) as BookingsCount,
                           (SELECT COALESCE(SUM(TotalPrice), 0) FROM Bookings WHERE ClientID = {clientID} AND Status = 'Completed') as TotalSpent
                    FROM Clients c WHERE c.ClientID = {clientID}";

                DataTable dt = db.ExecuteQuery(query);
                if (dt.Rows.Count > 0)
                {
                    txtFullName.Text = dt.Rows[0]["FullName"].ToString();
                    txtPhone.Text = dt.Rows[0]["PhoneNumber"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                    lblLoyaltyLevel.Text = $"Статус: {dt.Rows[0]["LoyaltyLevel"]}";
                    lblBookingsCount.Text = $"Бронирований: {dt.Rows[0]["BookingsCount"]}";
                    lblTotalSpent.Text = $"Потрачено: {Convert.ToDecimal(dt.Rows[0]["TotalSpent"]).ToString("F2")} ₽";
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Введите ФИО"); return; }
            try
            {
                string query = $@"
                    UPDATE Clients SET FullName = '{txtFullName.Text.Replace("'", "''")}',
                        PhoneNumber = '{txtPhone.Text.Replace("'", "''")}', Email = '{txtEmail.Text.Replace("'", "''")}'
                    WHERE ClientID = {clientID}";
                db.ExecuteCommand(query);
                UpdatedName = txtFullName.Text;
                MessageBox.Show("Данные обновлены");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();
    }
}