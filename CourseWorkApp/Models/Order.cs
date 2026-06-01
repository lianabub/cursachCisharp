using System;
using System.Collections.Generic;

namespace CourseWorkApp.Models
{
    // 3.2 Класс Order (третья взаимосвязанная таблица)
    public class Order : IComparable<Order>, IValidatable
    {
        private int _userId;
        private int _productId;

        public int Id { get; set; }

        public int UserId
        {
            get => _userId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("ID пользователя должен быть положительным");
                _userId = value;
            }
        }

        public int ProductId
        {
            get => _productId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("ID продукта должен быть положительным");
                _productId = value;
            }
        }

        public int Quantity { get; set; } = 1;
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.New;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }

        public User? User { get; set; }
        public Product? Product { get; set; }

        public Order() { }

        public Order(int userId, int productId, int quantity)
        {
            UserId = userId;
            ProductId = productId;
            Quantity = quantity;
        }

        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();
            bool isValid = true;

            if (UserId <= 0)
            {
                errors.Add("Некорректный ID пользователя");
                isValid = false;
            }

            if (ProductId <= 0)
            {
                errors.Add("Некорректный ID продукта");
                isValid = false;
            }

            if (Quantity <= 0)
            {
                errors.Add("Количество должно быть положительным");
                isValid = false;
            }

            return isValid;
        }

        public int CompareTo(Order? other)
        {
            if (other == null) return 1;
            return OrderDate.CompareTo(other.OrderDate);
        }

        public override string ToString()
        {
            return $"Заказ #{Id} от {OrderDate:dd.MM.yyyy} - {Status}";
        }
    }
}
