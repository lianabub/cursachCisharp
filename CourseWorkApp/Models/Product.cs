using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CourseWorkApp.Models
{
    // 3.2 Класс Product
    public class Product : IComparable<Product>, IValidatable
    {
        private string _name;
        private decimal _price;

        public int Id { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название продукта не может быть пустым");
                _name = value;
            }
        }

        public string Category { get; set; } = string.Empty;

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");
                _price = value;
            }
        }

        public int Stock { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Product() { }

        public Product(string name, string category, decimal price, int stock)
        {
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }

        // 3.5 Валидация с Regex
        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Name))
            {
                errors.Add("Название обязательно");
                isValid = false;
            }
            else if (!Regex.IsMatch(Name, @"^[a-zA-Zа-яА-Я0-9\s\-]{2,50}$"))
            {
                errors.Add("Название должно содержать 2-50 символов");
                isValid = false;
            }

            if (Price <= 0)
            {
                errors.Add("Цена должна быть положительной");
                isValid = false;
            }

            return isValid;
        }

        // 3.7 IComparable
        public int CompareTo(Product? other)
        {
            if (other == null) return 1;
            return string.Compare(Name, other.Name, StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return $"{Name} - {Price:C} ({Category})";
        }
    }
}
