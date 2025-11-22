using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystem
{
    public class Restaurant
    {
        private readonly List<MenuItem> _menu = new();
        private readonly List<Order> _orders = new();

        public void AddToMenu(MenuItem item) => _menu.Add(item);

        public void PrintMenu()
        {
            Console.WriteLine("--- МЕНЮ ---");
            foreach (var m in _menu)
                Console.WriteLine($"{m.Id}. {m.GetInfo()}");
        }

        public MenuItem GetMenuItemById(int id)
        {
            return _menu.FirstOrDefault(x => x.Id == id);
        }

        public Order CreateOrder(int tableNumber)
        {
            var order = new Order(tableNumber);
            _orders.Add(order);
            return order;
        }

        public void PrintAllOrders()
        {
            Console.WriteLine("--- УСІ ЗАМОВЛЕННЯ ---");
            foreach (var o in _orders)
                Console.WriteLine(o.GetShortInfo());
        }
    }
}
