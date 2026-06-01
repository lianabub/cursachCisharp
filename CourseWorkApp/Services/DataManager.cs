using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using CourseWorkApp.Models;

namespace CourseWorkApp.Services
{
    // 3.2 Класс DataManager + 3.8 Делегаты/События + 3.10 Потоки
    public class DataManager
    {
        // 3.8 События
        public event EventHandler<DataLoadedEventArgs>? DataLoaded;
        public event EventHandler<string>? ErrorOccurred;

        private readonly string _dataPath;
        private List<User> _users = new();
        private List<Product> _products = new();
        private List<Order> _orders = new();

        public List<User> Users => _users;
        public List<Product> Products => _products;
        public List<Order> Orders => _orders;

        public DataManager(string dataPath)
        {
            _dataPath = dataPath;
        }

        // 3.10 Многопоточная загрузка данных
        public async Task LoadAllDataAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    LoadUsersFromJson();
                    LoadProductsFromCsv();
                    LoadOrdersFromXml();
                });

                OnDataLoaded(new DataLoadedEventArgs
                {
                    UserCount = _users.Count,
                    ProductCount = _products.Count,
                    OrderCount = _orders.Count
                });
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        // 3.1 JSON файлы
        private void LoadUsersFromJson()
        {
            string path = Path.Combine(_dataPath, "users.json");
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                _users = JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
            }
            else
            {
                // Создаём тестовые данные
                _users = GetDefaultUsers();
                SaveUsersToJson();
            }
        }

        public void SaveUsersToJson()
        {
            string path = Path.Combine(_dataPath, "users.json");
            string json = JsonConvert.SerializeObject(_users, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        // 3.1 CSV файлы
        private void LoadProductsFromCsv()
        {
            string path = Path.Combine(_dataPath, "products.csv");
            if (File.Exists(path))
            {
                var lines = File.ReadAllLines(path).Skip(1);
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 4)
                    {
                        _products.Add(new Product
                        {
                            Id = int.Parse(parts[0]),
                            Name = parts[1],
                            Category = parts[2],
                            Price = decimal.Parse(parts[3]),
                            Stock = int.Parse(parts[4])
                        });
                    }
                }
            }
            else
            {
                _products = GetDefaultProducts();
                SaveProductsToCsv();
            }
        }

        public void SaveProductsToCsv()
        {
            string path = Path.Combine(_dataPath, "products.csv");
            var lines = new List<string> { "Id,Name,Category,Price,Stock" };
            foreach (var p in _products)
            {
                lines.Add($"{p.Id},{p.Name},{p.Category},{p.Price},{p.Stock}");
            }
            File.WriteAllText(path, string.Join("\n", lines));
        }

        // 3.1 XML файлы
        private void LoadOrdersFromXml()
        {
            string path = Path.Combine(_dataPath, "orders.xml");
            if (File.Exists(path))
            {
                // Простая парсинг XML (для примера)
                var xml = System.Xml.Linq.XDocument.Load(path);
                foreach (var elem in xml.Root?.Elements("Order") ?? Enumerable.Empty<System.Xml.Linq.XElement>())
                {
                    _orders.Add(new Order
                    {
                        Id = int.Parse(elem.Element("Id")?.Value ?? "0"),
                        UserId = int.Parse(elem.Element("UserId")?.Value ?? "0"),
                        ProductId = int.Parse(elem.Element("ProductId")?.Value ?? "0"),
                        Quantity = int.Parse(elem.Element("Quantity")?.Value ?? "1"),
                        Status = (OrderStatus)int.Parse(elem.Element("Status")?.Value ?? "0")
                    });
                }
            }
            else
            {
                _orders = GetDefaultOrders();
                SaveOrdersToXml();
            }
        }

        public void SaveOrdersToXml()
        {
            string path = Path.Combine(_dataPath, "orders.xml");
            var xml = new System.Xml.Linq.XDocument(
                new System.Xml.Linq.XElement("Orders",
                    from o in _orders
                    select new System.Xml.Linq.XElement("Order",
                        new System.Xml.Linq.XElement("Id", o.Id),
                        new System.Xml.Linq.XElement("UserId", o.UserId),
                        new System.Xml.Linq.XElement("ProductId", o.ProductId),
                        new System.Xml.Linq.XElement("Quantity", o.Quantity),
                        new System.Xml.Linq.XElement("Status", (int)o.Status)
                    )
                )
            );
            xml.Save(path);
        }

        // 3.9 Обработка исключений
        public User? Authenticate(string username, string password)
        {
            try
            {
                var user = _users.FirstOrDefault(u => 
                    u.Username == username && u.PasswordHash == HashPassword(password));
                
                if (user != null)
                {
                    user.LastLogin = DateTime.Now;
                    SaveUsersToJson();
                }
                return user;
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"Ошибка аутентификации: {ex.Message}");
                return null;
            }
        }

        private string HashPassword(string password)
        {
            // Простой хеш для демонстрации (в реальности использовать bcrypt/Argon2)
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private List<User> GetDefaultUsers()
        {
            return new List<User>
            {
                new User("admin", "admin@test.com", UserRole.Admin) { PasswordHash = HashPassword("admin123") },
                new User("manager", "manager@test.com", UserRole.Manager) { PasswordHash = HashPassword("manager123") },
                new User("user", "user@test.com", UserRole.User) { PasswordHash = HashPassword("user123") }
            };
        }

        private List<Product> GetDefaultProducts()
        {
            return new List<Product>
            {
                new Product("Ноутбук", "Электроника", 50000, 10),
                new Product("Смартфон", "Электроника", 30000, 25),
                new Product("Наушники", "Электроника", 5000, 50),
                new Product("Клавиатура", "Электроника", 3000, 30),
                new Product("Мышь", "Электроника", 1500, 40)
            };
        }

        private List<Order> GetDefaultOrders()
        {
            return new List<Order>
            {
                new Order(1, 1, 1) { Status = OrderStatus.Completed },
                new Order(3, 2, 2) { Status = OrderStatus.Processing },
                new Order(2, 3, 1) { Status = OrderStatus.New }
            };
        }

        protected virtual void OnDataLoaded(DataLoadedEventArgs e)
        {
            DataLoaded?.Invoke(this, e);
        }

        protected virtual void OnErrorOccurred(string message)
        {
            ErrorOccurred?.Invoke(this, message);
        }
    }

    // 3.6 Аргументы события
    public class DataLoadedEventArgs : EventArgs
    {
        public int UserCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
    }
}
