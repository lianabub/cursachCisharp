using System;
using System.Data;
using System.Windows.Forms;

namespace TravelLatte
{
    public partial class DestinationDetailForm : Form
    {
        private DatabaseHelper db;
        private int destId;
        private bool isEdit;

        public DestinationDetailForm(DatabaseHelper dbHelper, int id)
        {
            InitializeComponent();
            db = dbHelper;
            destId = id;
            isEdit = (id != -1);

            if (isEdit)
            {
                this.Text = "Редактирование направления";
                LoadDestinationData();
            }
            else
            {
                this.Text = "Добавление направления";
            }
        }

        private void LoadDestinationData()
        {
            try
            {
                string query = $"SELECT * FROM Destinations WHERE DestinationID = {destId}";
                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    txtCountry.Text = dt.Rows[0]["Country"].ToString();
                    txtCity.Text = dt.Rows[0]["City"].ToString();
                    txtHotel.Text = dt.Rows[0]["HotelName"].ToString();
                    txtPrice.Text = dt.Rows[0]["BasePrice"].ToString();
                    txtDuration.Text = dt.Rows[0]["DurationDays"].ToString();
                    cmbComfortLevel.Text = dt.Rows[0]["ComfortLevel"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCountry.Text) || string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("Введите страну и город", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal price = 0;
                int duration = 0;

                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Неверный формат цены", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtDuration.Text, out duration))
                {
                    MessageBox.Show("Неверный формат длительности", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query;
                if (isEdit)
                {
                    query = $"UPDATE Destinations SET " +
                           $"Country = '{txtCountry.Text.Replace("'", "''")}', " +
                           $"City = '{txtCity.Text.Replace("'", "''")}', " +
                           $"HotelName = '{txtHotel.Text.Replace("'", "''")}', " +
                           $"BasePrice = {price}, " +
                           $"DurationDays = {duration}, " +
                           $"ComfortLevel = '{cmbComfortLevel.Text}' " +
                           $"WHERE DestinationID = {destId}";
                }
                else
                {
                    query = $"INSERT INTO Destinations (Country, City, HotelName, BasePrice, DurationDays, ComfortLevel) VALUES (" +
                           $"'{txtCountry.Text.Replace("'", "''")}', " +
                           $"'{txtCity.Text.Replace("'", "''")}', " +
                           $"'{txtHotel.Text.Replace("'", "''")}', " +
                           $"{price}, " +
                           $"{duration}, " +
                           $"'{cmbComfortLevel.Text}')";
                }

                db.ExecuteCommand(query);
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