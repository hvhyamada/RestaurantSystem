using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public enum OrderStatus { New, InProgress, Ready, Paid }
    public class Order
    {
        private readonly List<MenuItem> _items = new();

        public int Id { get; }
        public int TableNumber { get; }
        public OrderStatus Status { get; private set; }

        private static int _nextId = 100;

        public Order(int tableNumber)
        {
            Id = ++_nextId;
            TableNumber = tableNumber;
            Status = OrderStatus.New;
        }

        public void AddItem(MenuItem item)
        {
            _items.Add(item);
            Console.WriteLine($"Додано: {item.Name}");
        }

        public decimal CalculateTotal()
        {
            return _items.Sum(i => i.Price);
        }

        public void ChangeStatus(OrderStatus status)
        {
            Status = status;
            Console.WriteLine($"> Статус → {Status}");
        }

        public string GetShortInfo()
        {
            return $"ID: {Id} | Стіл: {TableNumber} | Статус: {Status} | Сума: {CalculateTotal()} грн";
        }
    }
}
