using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Linq;

namespace TravelLatte
{
    public partial class ReportsForm : Form
    {
        private DatabaseHelper db;

        public ReportsForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            LoadReports();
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
            int btnGap = 15;
            int totalWidth = 5 * btnWidth + 4 * btnGap;
            int startX = (this.ClientSize.Width - totalWidth) / 2;

            btnExportClients.Location = new Point(startX, 20);
            btnExportDestinations.Location = new Point(startX + btnWidth + btnGap, 20);
            btnExportBookings.Location = new Point(startX + 2 * (btnWidth + btnGap), 20);
            btnRefresh.Location = new Point(startX + 3 * (btnWidth + btnGap), 20);
            btnClose.Location = new Point(startX + 4 * (btnWidth + btnGap), 20);
        }

        private void LoadReports()
        {
            try
            {
                DataTable stats = db.ExecuteQuery(@"
                    SELECT (SELECT COUNT(*) FROM Clients) as Clients,
                           (SELECT COUNT(*) FROM Destinations) as Destinations,
                           (SELECT COUNT(*) FROM Bookings) as Bookings,
                           (SELECT COALESCE(SUM(TotalPrice), 0) FROM Bookings) as Revenue");

                if (stats.Rows.Count > 0)
                {
                    lblTotalClients.Text = $"Клиентов: {stats.Rows[0]["Clients"]}";
                    lblTotalDestinations.Text = $"Направлений: {stats.Rows[0]["Destinations"]}";
                    lblTotalBookings.Text = $"Бронирований: {stats.Rows[0]["Bookings"]}";
                    lblTotalRevenue.Text = $"Доход: {Convert.ToDecimal(stats.Rows[0]["Revenue"]).ToString("F2")} ₽";
                }

                dataGridViewStatus.DataSource = db.ExecuteQuery("SELECT Status, COUNT(*) as Count FROM Bookings GROUP BY Status");
                dataGridViewPopular.DataSource = db.ExecuteQuery("SELECT d.Country || ' - ' || d.City as Direction, COUNT(*) as BookingsCount FROM Bookings b JOIN Destinations d ON b.DestinationID = d.DestinationID GROUP BY b.DestinationID ORDER BY BookingsCount DESC LIMIT 5");
                dataGridViewMonthly.DataSource = db.ExecuteQuery("SELECT strftime('%Y-%m', BookingDate) as Month, SUM(TotalPrice) as Revenue FROM Bookings GROUP BY Month ORDER BY Month DESC LIMIT 6");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnExportClients_Click(object sender, EventArgs e) => ExportToCSV("Clients", "SELECT * FROM Clients");
        private void BtnExportDestinations_Click(object sender, EventArgs e) => ExportToCSV("Destinations", "SELECT * FROM Destinations");
        private void BtnExportBookings_Click(object sender, EventArgs e) => ExportToCSV("Bookings", "SELECT * FROM Bookings");
        private void BtnRefresh_Click(object sender, EventArgs e) => LoadReports();
        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void ExportToCSV(string fileName, string query)
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"{fileName}_{DateTime.Now:yyyyMMdd}.csv" };
                if (save.ShowDialog() == DialogResult.OK)
                {
                    DataTable dt = db.ExecuteQuery(query);
                    System.IO.StreamWriter sw = new System.IO.StreamWriter(save.FileName);
                    string header = string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
                    sw.WriteLine(header);
                    foreach (DataRow row in dt.Rows)
                        sw.WriteLine(string.Join(",", row.ItemArray));
                    sw.Close();
                    MessageBox.Show($"Экспорт завершен: {save.FileName}");
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка экспорта: " + ex.Message); }
        }
    }
}