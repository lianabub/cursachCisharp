using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace TravelLatte
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TravelLatte.db");

            if (!File.Exists(dbPath))
            {
                MessageBox.Show($"База данных не найдена: {dbPath}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            connectionString = $"Data Source={dbPath};Version=3;";
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            return dt;
        }

        public int ExecuteCommand(string query)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}