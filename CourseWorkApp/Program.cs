using System;
using System.Windows.Forms;
using CourseWorkApp.Forms;
using CourseWorkApp.Services;

namespace CourseWorkApp
{
    // Точка входа приложения
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем прелоадер (2.1)
            var preloader = new PreloaderForm();
            if (preloader.ShowDialog() == DialogResult.OK)
            {
                // Инициализация менеджера данных
                string dataPath = AppDomain.CurrentDomain.BaseDirectory + "Data";
                if (!System.IO.Directory.Exists(dataPath))
                    System.IO.Directory.CreateDirectory(dataPath);

                var dataManager = new DataManager(dataPath);
                
                // Загрузка данных в фоне (3.10 потоки)
                dataManager.LoadAllDataAsync().Wait();

                // Форма входа
                var loginForm = new LoginForm(dataManager);
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInUser != null)
                {
                    // Главная форма
                    var mainForm = new MainForm(dataManager, loginForm.LoggedInUser);
                    Application.Run(mainForm);
                }
            }
        }
    }
}
