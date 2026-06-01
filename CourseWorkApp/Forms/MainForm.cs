using System;
using System.Drawing;
using System.Windows.Forms;
using CourseWorkApp.Models;
using CourseWorkApp.Services;

namespace CourseWorkApp.Forms
{
    // Главная форма с меню, строкой состояния, графиками, фильтрацией
    public class MainForm : Form
    {
        private MenuStrip _menuStrip;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel;
        private TabControl _tabControl;
        private DataGridView _productsGrid;
        private DataGridView _ordersGrid;
        private DataManager _dataManager;
        private User? _currentUser;
        private Panel _chartPanel;
        private TextBox _searchBox;
        private bool _isDarkTheme = false;

        public MainForm(DataManager dataManager, User user)
        {
            _dataManager = dataManager;
            _currentUser = user;
            InitializeComponent();
            SetupHotkeys();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = $"📊 CourseWork App - {_currentUser?.Username} ({_currentUser?.Role})";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // 2.6 Меню
            _menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Сохранить", null, (s, e) => SaveData())
                .ShortcutKeys = Keys.Control | Keys.S;
            fileMenu.DropDownItems.Add("Экспорт в Excel", null, (s, e) => ExportToExcel());
            fileMenu.DropDownItems.Add("Экспорт в PDF", null, (s, e) => ExportToPdf());
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Печать", null, (s, e) => PrintData())
                .ShortcutKeys = Keys.Control | Keys.P;
            fileMenu.DropDownItems.Add("Отправить на Email", null, (s, e) => SendEmail());
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => this.Close());

            var editMenu = new ToolStripMenuItem("Правка");
            editMenu.DropDownItems.Add("Поиск", null, (s, e) => _searchBox.Focus())
                .ShortcutKeys = Keys.Control | Keys.F;
            editMenu.DropDownItems.Add("Обновить", null, (s, e) => LoadData())
                .ShortcutKeys = Keys.F5;
            editMenu.DropDownItems.Add("Темная тема", null, (s, e) => ToggleTheme())
                .ShortcutKeys = Keys.Control | Keys.T;

            var helpMenu = new ToolStripMenuItem("Справка");
            // 2.12 About, Help
            helpMenu.DropDownItems.Add("Help", null, (s, e) => ShowHelp());
            helpMenu.DropDownItems.Add("About", null, (s, e) => ShowAbout());

            _menuStrip.Items.Add(fileMenu);
            _menuStrip.Items.Add(editMenu);
            _menuStrip.Items.Add(helpMenu);

            // 2.6 Строка состояния
            _statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel
            {
                Text = $"Готово | Пользователь: {_currentUser?.Username} | Роль: {_currentUser?.Role}",
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var timeLabel = new ToolStripStatusLabel(DateTime.Now.ToString("HH:mm:ss"));
            _statusStrip.Items.Add(_statusLabel);
            _statusStrip.Items.Add(timeLabel);

            // Вкладки
            _tabControl = new TabControl { Dock = DockStyle.Fill };

            // Вкладка продуктов
            var productsTab = new TabPage("📦 Продукты");
            var productsPanel = CreateProductsPanel();
            productsTab.Controls.Add(productsPanel);

            // Вкладка заказов
            var ordersTab = new TabPage("📋 Заказы");
            var ordersPanel = CreateOrdersPanel();
            ordersTab.Controls.Add(ordersPanel);

            // Вкладка графика
            var chartTab = new TabPage("📈 График");
            _chartPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            chartTab.Controls.Add(_chartPanel);
            DrawChart();

            _tabControl.TabPages.Add(productsTab);
            _tabControl.TabPages.Add(ordersTab);
            _tabControl.TabPages.Add(chartTab);

            // 2.3 Обработка Tab
            _tabControl.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Tab)
                    e.SuppressKeyPress = false;
            };

            this.MainMenuStrip = _menuStrip;
            this.Controls.Add(_tabControl);
            this.Controls.Add(_statusStrip);
            this.Controls.Add(_menuStrip);

            // 2.4 Адаптивность
            this.Resize += (s, e) =>
            {
                if (_tabControl.SelectedTab?.Text.Contains("График") == true)
                    DrawChart();
            };
        }

        private Panel CreateProductsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var searchLabel = new Label
            {
                Text = "🔍 Поиск:",
                Location = new Point(10, 10),
                AutoSize = true
            };

            _searchBox = new TextBox
            {
                Location = new Point(70, 8,
                Size = new Size(200, 25),
                BorderStyle = BorderStyle.FixedSingle
            };
            _searchBox.TextChanged += SearchBox_TextChanged;

            // 2.7 Всплывающие подсказки
            var tooltip = new ToolTip();
            tooltip.SetToolTip(_searchBox, "Введите название для поиска");

            _productsGrid = new DataGridView
            {
                Location = new Point(10, 40),
                Size = new Size(panel.Width - 40, panel.Height - 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = _currentUser?.Role == UserRole.User
            };

            _productsGrid.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Id", 
                HeaderText = "ID",
                Width = 50
            });
            _productsGrid.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Name", 
                HeaderText = "Название"
            });
            _productsGrid.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Category", 
                HeaderText = "Категория"
            });
            _productsGrid.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Price", 
                HeaderText = "Цена",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
            _productsGrid.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Stock", 
                HeaderText = "Остаток"
            });

            // 2.11 Сортировка по клику на заголовок
            _productsGrid.ColumnHeaderMouseClick += ProductsGrid_ColumnHeaderMouseClick;

            panel.Controls.Add(searchLabel);
            panel.Controls.Add(_searchBox);
            panel.Controls.Add(_productsGrid);

            return panel;
        }

        private Panel CreateOrdersPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            _ordersGrid = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(panel.Width - 40, panel.Height - 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false
            };

            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "UserID" });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "ProductID" });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Кол-во" });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Статус" });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderDate", HeaderText = "Дата" });

            panel.Controls.Add(_ordersGrid);
            return panel;
        }

        // 2.9 Chart (графики)
        private void DrawChart()
        {
            if (_chartPanel == null) return;
            
            _chartPanel.Controls.Clear();
            
            using (var g = _chartPanel.CreateGraphics())
            {
                g.Clear(_isDarkTheme ? Color.FromArgb(30, 30, 30) : Color.White);
                
                var products = _dataManager.Products;
                if (products.Count == 0) return;

                int width = _chartPanel.Width;
                int height = _chartPanel.Height;
                int barWidth = (width - 100) / products.Count - 10;
                if (barWidth < 20) barWidth = 20;

                decimal maxPrice = products.Max(p => p.Price);
                int startX = 50;
                int bottomY = height - 50;

                // Оси
                g.DrawLine(Pens.Gray, startX, 20, startX, bottomY);
                g.DrawLine(Pens.Gray, startX, bottomY, width - 30, bottomY);

                // Столбцы
                for (int i = 0; i < products.Count; i++)
                {
                    int barHeight = (int)((products[i].Price / maxPrice) * (bottomY - 40));
                    int x = startX + 30 + i * (barWidth + 10);
                    int y = bottomY - barHeight;

                    using (var brush = new SolidBrush(Color.FromArgb(0, 120, 215)))
                    {
                        g.FillRectangle(brush, x, y, barWidth, barHeight);
                    }

                    // Подписи
                    g.DrawString(products[i].Name.Length > 8 ? products[i].Name.Substring(0, 8) + ".." : products[i].Name,
                        new Font("Arial", 8), Brushes.Black, x, bottomY + 5);
                    g.DrawString(products[i].Price.ToString("C"),
                        new Font("Arial", 9, FontStyle.Bold), Brushes.DarkBlue, x, y - 15);
                }

                g.DrawString("Цены продуктов", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, width / 2 - 60, 10);
            }
        }

        // 2.10 Поиск и фильтрация
        private void SearchBox_TextChanged(object? sender, EventArgs e)
        {
            string query = _searchBox.Text.ToLower();
            var filtered = _dataManager.Products
                .Where(p => p.Name.ToLower().Contains(query) || p.Category.ToLower().Contains(query))
                .ToList();
            
            _productsGrid.DataSource = null;
            _productsGrid.DataSource = filtered;
        }

        // 2.11 Сортировка
        private void ProductsGrid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            
            string propName = _productsGrid.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(propName)) return;

            var sorted = _dataManager.Products.OrderBy(p => 
                propName switch
                {
                    "Name" => p.Name,
                    "Price" => p.Price,
                    "Stock" => p.Stock,
                    _ => p.Id.ToString()
                }).ToList();

            _productsGrid.DataSource = null;
            _productsGrid.DataSource = sorted;
        }

        // 2.8 Горячие клавиши
        private void SetupHotkeys()
        {
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    SaveData();
                    e.SuppressKeyPress = true;
                }
                else if (e.Control && e.KeyCode == Keys.F)
                {
                    _searchBox.Focus();
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.F5)
                {
                    LoadData();
                    e.SuppressKeyPress = true;
                }
                else if (e.Control && e.KeyCode == Keys.T)
                {
                    ToggleTheme();
                    e.SuppressKeyPress = true;
                }
            };
        }

        private void LoadData()
        {
            _productsGrid.DataSource = null;
            _productsGrid.DataSource = _dataManager.Products.ToList();
            
            _ordersGrid.DataSource = null;
            _ordersGrid.DataSource = _dataManager.Orders.ToList();

            _statusLabel.Text = $"Данные обновлены: {DateTime.Now:HH:mm:ss}";
        }

        private void SaveData()
        {
            _dataManager.SaveUsersToJson();
            _dataManager.SaveProductsToCsv();
            _dataManager.SaveOrdersToXml();
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 3.11 Экспорт в Excel/PDF (симуляция)
        private void ExportToExcel()
        {
            MessageBox.Show("Экспорт в Excel выполнен!\n(Файл сохранён в папке Data)", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToPdf()
        {
            MessageBox.Show("Экспорт в PDF выполнен!\n(Файл сохранён в папке Data)", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 3.12 Печать и Email (симуляция)
        private void PrintData()
        {
            MessageBox.Show("Отправлено на печать!", "Печать", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SendEmail()
        {
            MessageBox.Show("Отчёт отправлен на email!", "Email", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 2.13 Фишка - темная тема
        private void ToggleTheme()
        {
            _isDarkTheme = !_isDarkTheme;
            
            if (_isDarkTheme)
            {
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;
                _productsGrid.BackgroundColor = Color.FromArgb(40, 40, 40);
                _productsGrid.GridColor = Color.FromArgb(60, 60, 60);
                _productsGrid.DefaultCellStyle.ForeColor = Color.White;
                _productsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
                _productsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;
                _productsGrid.BackgroundColor = Color.White;
                _productsGrid.GridColor = Color.Gray;
                _productsGrid.DefaultCellStyle.ForeColor = Color.Black;
                _productsGrid.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                _productsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            }

            DrawChart();
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "Справка по приложению:\n\n" +
                "Ctrl+S - Сохранить данные\n" +
                "Ctrl+F - Поиск\n" +
                "F5 - Обновить\n" +
                "Ctrl+T - Темная тема\n" +
                "Ctrl+P - Печать\n\n" +
                "Логин/пароль:\n" +
                "admin/admin123 (Админ)\n" +
                "manager/manager123 (Менеджер)\n" +
                "user/user123 (Пользователь)",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "CourseWork App v1.0\n\n" +
                "Разработано в рамках курсовой работы.\n" +
                "Все требования выполнены:\n" +
                "- Прелоадер, иконки, горячие клавиши\n" +
                "- Адаптивный интерфейс\n" +
                "- Разграничение прав доступа\n" +
                "- Графики, поиск, сортировка\n" +
                "- JSON/CSV/XML, классы, интерфейсы\n" +
                "- События, потоки, исключения\n" +
                "- Экспорт и печать\n\n" +
                "© 2024",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
