using System;
using System.Data;
using System.Windows.Forms;

namespace TravelLatte
{
    public partial class DestinationsForm : Form
    {
        private DatabaseHelper db;

        public DestinationsForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            db = dbHelper;
            LoadDestinationsData();
        }

        private void LoadDestinationsData()
        {
            try
            {
                string query = "SELECT DestinationID as 'ID', Country as 'Страна', City as 'Город', " +
                              "HotelName as 'Отель', BasePrice as 'Цена', DurationDays as 'Дней', " +
                              "ComfortLevel as 'Комфорт' FROM Destinations ORDER BY DestinationID";
                DataTable dt = db.ExecuteQuery(query);
                dataGridViewDestinations.DataSource = dt;

                dataGridViewDestinations.Columns["ID"].Width = 50;
                dataGridViewDestinations.Columns["Страна"].Width = 120;
                dataGridViewDestinations.Columns["Город"].Width = 120;
                dataGridViewDestinations.Columns["Отель"].Width = 150;
                dataGridViewDestinations.Columns["Цена"].Width = 80;
                dataGridViewDestinations.Columns["Дней"].Width = 60;
                dataGridViewDestinations.Columns["Комфорт"].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "TravelLatte",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            DestinationDetailForm detailForm = new DestinationDetailForm(db, -1);
            if (detailForm.ShowDialog() == DialogResult.OK)
            {
                LoadDestinationsData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow == null)
            {
                MessageBox.Show("Выберите направление для редактирования", "TravelLatte",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int destId = Convert.ToInt32(dataGridViewDestinations.CurrentRow.Cells["ID"].Value);
            DestinationDetailForm detailForm = new DestinationDetailForm(db, destId);
            if (detailForm.ShowDialog() == DialogResult.OK)
            {
                LoadDestinationsData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow == null)
            {
                MessageBox.Show("Выберите направление для удаления", "TravelLatte",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Удалить выбранное направление?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int destId = Convert.ToInt32(dataGridViewDestinations.CurrentRow.Cells["ID"].Value);
                    string query = $"DELETE FROM Destinations WHERE DestinationID = {destId}";
                    db.ExecuteCommand(query);
                    MessageBox.Show("Направление удалено", "TravelLatte",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDestinationsData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "TravelLatte",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}