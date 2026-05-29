using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Drawing;

namespace TravelLatte
{
    public partial class ClientBookingsForm : Form
    {
        private DatabaseHelper db;
        private int clientID;
        private string clientName;

        public ClientBookingsForm(DatabaseHelper dbHelper, int clientId, string name)
        {
            InitializeComponent();
            db = dbHelper;
            clientID = clientId;
            clientName = name;
            LoadBookings();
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
            dataGridViewBookings.Size = new Size(gridWidth, dataGridViewBookings.Height);
            dataGridViewBookings.Location = new Point((this.ClientSize.Width - gridWidth) / 2, 10);

            int btnWidth = 200;
            int btnGap = 20;
            int totalWidth = 2 * btnWidth + btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnCancelBooking.Location = new Point(startX, 20);
            btnClose.Location = new Point(startX + btnWidth + btnGap, 20);
        }

        private void LoadBookings()
        {
            string query = $@"
                SELECT b.BookingID as 'ID', d.Country || ' - ' || d.City as 'Направление',
                       b.TravelDate as 'Дата поездки', b.ParticipantsCount as 'Человек', 
                       b.TotalPrice as 'Стоимость', b.Status as 'Статус'
                FROM Bookings b
                LEFT JOIN Destinations d ON b.DestinationID = d.DestinationID
                WHERE b.ClientID = {clientID}
                ORDER BY b.BookingDate DESC";
            dataGridViewBookings.DataSource = db.ExecuteQuery(query);
        }

        private void BtnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dataGridViewBookings.CurrentRow == null) { MessageBox.Show("Выберите бронирование"); return; }

            string status = dataGridViewBookings.CurrentRow.Cells["Статус"].Value.ToString();
            if (status != "Pending") { MessageBox.Show("Можно отменить только ожидающие бронирования"); return; }

            if (MessageBox.Show("Отменить бронирование?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int bookingId = Convert.ToInt32(dataGridViewBookings.CurrentRow.Cells["ID"].Value);
                db.ExecuteCommand($"UPDATE Bookings SET Status = 'Cancelled' WHERE BookingID = {bookingId}");
                MessageBox.Show("Бронирование отменено");
                LoadBookings();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();
    }
}