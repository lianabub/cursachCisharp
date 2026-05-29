using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Drawing;

namespace TravelLatte
{
    public partial class ClientToursForm : Form
    {
        private DatabaseHelper db;
        private int clientID;
        private string clientName;

        public ClientToursForm(DatabaseHelper dbHelper, int clientId, string name)
        {
            InitializeComponent();
            db = dbHelper;
            clientID = clientId;
            clientName = name;
            LoadTours();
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

            int gridWidth = Math.Min(700, this.ClientSize.Width - 100);
            dataGridViewTours.Size = new Size(gridWidth, dataGridViewTours.Height);
            dataGridViewTours.Location = new Point((this.ClientSize.Width - gridWidth) / 2, 10);

            int btnWidth = 180;
            int btnGap = 20;
            int totalWidth = 2 * btnWidth + btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnBook.Location = new Point(startX, 20);
            btnCancel.Location = new Point(startX + btnWidth + btnGap, 20);
        }

        private void LoadTours()
        {
            string query = "SELECT DestinationID as 'ID', Country as 'Страна', City as 'Город', " +
                          "HotelName as 'Отель', BasePrice as 'Цена', DurationDays as 'Дней', ComfortLevel as 'Комфорт' " +
                          "FROM Destinations ORDER BY Country";
            dataGridViewTours.DataSource = db.ExecuteQuery(query);
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewTours.CurrentRow == null) { MessageBox.Show("Выберите тур"); return; }
            try
            {
                int destId = Convert.ToInt32(dataGridViewTours.CurrentRow.Cells["ID"].Value);
                string query = $@"
                    INSERT INTO Bookings (ClientID, DestinationID, EmployeeID, BookingDate, TravelDate, ParticipantsCount, TotalPrice, Status)
                    VALUES ({clientID}, {destId}, 1, datetime('now'), '{dtpTravelDate.Value:yyyy-MM-dd}', {numParticipants.Value}, 
                            (SELECT BasePrice FROM Destinations WHERE DestinationID = {destId}) * {numParticipants.Value}, 'Pending')";
                db.ExecuteCommand(query);
                MessageBox.Show("Заявка создана! Ожидайте подтверждения.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}