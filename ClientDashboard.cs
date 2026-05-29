using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class ClientDashboard : Form
    {
        private DatabaseHelper db;
        private int clientID;
        private string clientName;

        public ClientDashboard(DatabaseHelper dbHelper, int clientId, string name)
        {
            InitializeComponent();
            db = dbHelper;
            clientID = clientId;
            clientName = name;
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                lblWelcome.Text = $"Здравствуйте, {clientName}!";

                string statsQuery = $@"
                    SELECT 
                        (SELECT COUNT(*) FROM Bookings WHERE ClientID = {clientID}) as TotalBookings,
                        (SELECT COUNT(*) FROM Bookings WHERE ClientID = {clientID} AND Status = 'Confirmed') as ConfirmedBookings";

                DataTable stats = db.ExecuteQuery(statsQuery);
                if (stats.Rows.Count > 0)
                {
                    lblTotalBookings.Text = $"Всего бронирований: {stats.Rows[0]["TotalBookings"]}";
                    lblConfirmedBookings.Text = $"Подтверждено: {stats.Rows[0]["ConfirmedBookings"]}";
                }

                string upcomingQuery = $@"
                    SELECT d.Country || ' - ' || d.City as Direction, b.TravelDate, b.Status
                    FROM Bookings b
                    LEFT JOIN Destinations d ON b.DestinationID = d.DestinationID
                    WHERE b.ClientID = {clientID} AND b.TravelDate >= date('now')
                    ORDER BY b.TravelDate LIMIT 3";

                dataGridViewUpcoming.DataSource = db.ExecuteQuery(upcomingQuery);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnTours_Click(object sender, EventArgs e) => new ClientToursForm(db, clientID, clientName).ShowDialog();
        private void BtnBookings_Click(object sender, EventArgs e) => new ClientBookingsForm(db, clientID, clientName).ShowDialog();
        private void BtnProfile_Click(object sender, EventArgs e) => new ClientProfileForm(db, clientID, clientName).ShowDialog();
        private void BtnSupport_Click(object sender, EventArgs e) => new ClientSupportForm(db, clientID, clientName).ShowDialog();

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}