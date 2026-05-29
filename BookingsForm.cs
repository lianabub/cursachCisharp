using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace TravelLatte
{
    public partial class BookingsForm : Form
    {
        private DatabaseHelper db;
        private bool isEditing = false;
        private int currentBookingId = -1;

        public BookingsForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            LoadClients();
            LoadDestinations();
            LoadBookings();
        }

        private void LoadClients()
        {
            try
            {
                DataTable dt = db.ExecuteQuery("SELECT ClientID, FullName FROM Clients ORDER BY FullName");
                cmbClients.DataSource = dt;
                cmbClients.DisplayMember = "FullName";
                cmbClients.ValueMember = "ClientID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void LoadDestinations()
        {
            try
            {
                DataTable dt = db.ExecuteQuery("SELECT DestinationID, Country || ' - ' || City as Name FROM Destinations ORDER BY Country, City");
                cmbDestinations.DataSource = dt;
                cmbDestinations.DisplayMember = "Name";
                cmbDestinations.ValueMember = "DestinationID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки направлений: " + ex.Message);
            }
        }

        private void LoadBookings()
        {
            try
            {
                string query = @"
                    SELECT b.BookingID as 'ID', c.FullName as 'Клиент', d.Country || ' - ' || d.City as 'Направление',
                           b.TravelDate as 'Дата поездки', b.ParticipantsCount as 'Человек', 
                           b.TotalPrice as 'Стоимость', b.Status as 'Статус'
                    FROM Bookings b
                    LEFT JOIN Clients c ON b.ClientID = c.ClientID
                    LEFT JOIN Destinations d ON b.DestinationID = d.DestinationID
                    ORDER BY b.BookingDate DESC";

                DataTable dt = db.ExecuteQuery(query);
                dataGridViewBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки бронирований: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            cmbClients.SelectedIndex = 0;
            cmbDestinations.SelectedIndex = 0;
            dtpTravelDate.Value = DateTime.Now;
            txtParticipants.Text = "1";
            txtTotalPrice.Text = "0";
            cmbStatus.Text = "Pending";
            isEditing = false;
            currentBookingId = -1;
        }

        private void CalculatePrice()
        {
            try
            {
                if (cmbDestinations.SelectedValue != null && int.TryParse(txtParticipants.Text, out int participants))
                {
                    // ИСПРАВЛЕНИЕ: получаем значение правильно
                    DataRowView selectedRow = cmbDestinations.SelectedItem as DataRowView;
                    if (selectedRow != null)
                    {
                        int destId = Convert.ToInt32(selectedRow["DestinationID"]);
                        DataTable dt = db.ExecuteQuery($"SELECT BasePrice FROM Destinations WHERE DestinationID = {destId}");

                        if (dt.Rows.Count > 0)
                        {
                            decimal basePrice = Convert.ToDecimal(dt.Rows[0]["BasePrice"]);
                            decimal totalPrice = basePrice * participants;
                            txtTotalPrice.Text = totalPrice.ToString("F2");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета стоимости: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbClients.SelectedValue == null || cmbDestinations.SelectedValue == null)
                {
                    MessageBox.Show("Выберите клиента и направление");
                    return;
                }

                // ИСПРАВЛЕНИЕ: получаем значения правильно
                DataRowView clientRow = cmbClients.SelectedItem as DataRowView;
                DataRowView destRow = cmbDestinations.SelectedItem as DataRowView;

                if (clientRow == null || destRow == null)
                {
                    MessageBox.Show("Ошибка выбора данных");
                    return;
                }

                int clientId = Convert.ToInt32(clientRow["ClientID"]);
                int destId = Convert.ToInt32(destRow["DestinationID"]);
                string travelDate = dtpTravelDate.Value.ToString("yyyy-MM-dd");
                int participants = Convert.ToInt32(txtParticipants.Text);
                decimal totalPrice = Convert.ToDecimal(txtTotalPrice.Text);
                string status = cmbStatus.Text;

                string query = $@"
                    INSERT INTO Bookings (ClientID, DestinationID, EmployeeID, BookingDate, TravelDate, ParticipantsCount, TotalPrice, Status)
                    VALUES ({clientId}, {destId}, 1, datetime('now'), '{travelDate}', {participants}, {totalPrice}, '{status}')";

                db.ExecuteCommand(query);
                MessageBox.Show("Бронирование успешно добавлено!");
                LoadBookings();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!isEditing || currentBookingId == -1)
            {
                MessageBox.Show("Выберите бронирование для редактирования из таблицы");
                return;
            }

            try
            {
                DataRowView clientRow = cmbClients.SelectedItem as DataRowView;
                DataRowView destRow = cmbDestinations.SelectedItem as DataRowView;

                if (clientRow == null || destRow == null)
                {
                    MessageBox.Show("Ошибка выбора данных");
                    return;
                }

                int clientId = Convert.ToInt32(clientRow["ClientID"]);
                int destId = Convert.ToInt32(destRow["DestinationID"]);
                string travelDate = dtpTravelDate.Value.ToString("yyyy-MM-dd");
                int participants = Convert.ToInt32(txtParticipants.Text);
                decimal totalPrice = Convert.ToDecimal(txtTotalPrice.Text);
                string status = cmbStatus.Text;

                string query = $@"
                    UPDATE Bookings SET 
                        ClientID = {clientId},
                        DestinationID = {destId},
                        TravelDate = '{travelDate}',
                        ParticipantsCount = {participants},
                        TotalPrice = {totalPrice},
                        Status = '{status}'
                    WHERE BookingID = {currentBookingId}";

                db.ExecuteCommand(query);
                MessageBox.Show("Бронирование успешно обновлено!");
                LoadBookings();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBookings.CurrentRow == null)
            {
                MessageBox.Show("Выберите бронирование для удаления");
                return;
            }

            DialogResult result = MessageBox.Show("Удалить выбранное бронирование?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int bookingId = Convert.ToInt32(dataGridViewBookings.CurrentRow.Cells["ID"].Value);
                    string query = $"DELETE FROM Bookings WHERE BookingID = {bookingId}";
                    db.ExecuteCommand(query);
                    MessageBox.Show("Бронирование удалено!");
                    LoadBookings();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbDestinations_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void txtParticipants_TextChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void dataGridViewBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dataGridViewBookings.Rows[e.RowIndex];

                    currentBookingId = Convert.ToInt32(row.Cells["ID"].Value);
                    isEditing = true;

                    // Найти клиента в ComboBox
                    string clientName = row.Cells["Клиент"].Value.ToString();
                    for (int i = 0; i < cmbClients.Items.Count; i++)
                    {
                        DataRowView item = (DataRowView)cmbClients.Items[i];
                        if (item["FullName"].ToString() == clientName)
                        {
                            cmbClients.SelectedIndex = i;
                            break;
                        }
                    }

                    // Найти направление в ComboBox
                    string destName = row.Cells["Направление"].Value.ToString();
                    for (int i = 0; i < cmbDestinations.Items.Count; i++)
                    {
                        DataRowView item = (DataRowView)cmbDestinations.Items[i];
                        if (item["Name"].ToString() == destName)
                        {
                            cmbDestinations.SelectedIndex = i;
                            break;
                        }
                    }

                    dtpTravelDate.Value = Convert.ToDateTime(row.Cells["Дата поездки"].Value);
                    txtParticipants.Text = row.Cells["Человек"].Value.ToString();
                    txtTotalPrice.Text = row.Cells["Стоимость"].Value.ToString();
                    cmbStatus.Text = row.Cells["Статус"].Value.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                }
            }
        }
    }
}