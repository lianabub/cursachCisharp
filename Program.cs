using System;
using System.Data;
using System.Windows.Forms;

namespace TravelLatte
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseHelper db = new DatabaseHelper();

            LoginForm loginForm = new LoginForm(db);

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                int userID = loginForm.CurrentUserID;
                string userName = loginForm.CurrentUserName;
                string userRole = loginForm.CurrentUserRole;

                // Проверяем роль
                if (userRole == "Client")
                {
                    // Получаем ClientID из Clients
                    int clientId = GetClientIdByUsername(db, userName);

                    // Открываем кабинет клиента
                    ClientDashboard clientDashboard = new ClientDashboard(db, clientId, userName);
                    Application.Run(clientDashboard);
                }
                else
                {
                    // Открываем форму для менеджера/админа
                    Form1 mainForm = new Form1(db, userID, userName, userRole);
                    Application.Run(mainForm);
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private static int GetClientIdByUsername(DatabaseHelper db, string userName)
        {
            try
            {
                string query = $"SELECT ClientID FROM Clients WHERE FullName = '{userName}'";
                DataTable dt = db.ExecuteQuery(query);
                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["ClientID"]);
                }
            }
            catch { }
            return 1;
        }
    }
}