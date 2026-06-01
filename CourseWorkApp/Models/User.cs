using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace CourseWorkApp.Models
{
    // 3.2 Классы + 3.7 Интерфейсы + 3.5 Regex валидация
    public class User : IComparable<User>, IValidatable, IExportable
    {
        private string _username;
        private string _email;
        private UserRole _role;

        // 3.3 Get/Set через свойства
        public int Id { get; set; }

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя пользователя не может быть пустым");
                _username = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
            }
        }

        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role
        {
            get => _role;
            set => _role = value;
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastLogin { get; set; }

        // 3.4 Методы классов
        public User() { }

        public User(string username, string email, UserRole role)
        {
            Username = username;
            Email = email;
            Role = role;
        }

        // 3.5 Регулярные выражения для валидации
        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Username))
            {
                errors.Add("Имя пользователя обязательно");
                isValid = false;
            }
            else if (!Regex.IsMatch(Username, @"^[a-zA-Z0-9_]{3,20}$"))
            {
                errors.Add("Имя пользователя должно содержать 3-20 символов (буквы, цифры, _)");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                errors.Add("Email обязателен");
                isValid = false;
            }
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errors.Add("Некорректный формат Email");
                isValid = false;
            }

            return isValid;
        }

        // 3.7 Реализация IComparable
        public int CompareTo(User? other)
        {
            if (other == null) return 1;
            return string.Compare(Username, other.Username, StringComparison.Ordinal);
        }

        // 3.4 Метод экспорта
        public string ExportToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        public string ExportToCsv()
        {
            return $"{Id},{Username},{Email},{Role},{CreatedAt}";
        }

        public string ExportToXml()
        {
            return $"<User><Id>{Id}</Id><Username>{Username}</Username><Email>{Email}</Email><Role>{Role}</Role></User>";
        }

        public override string ToString()
        {
            return $"{Username} ({Role})";
        }
    }
}
