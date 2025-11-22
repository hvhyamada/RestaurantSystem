using System;

namespace RestaurantSystem
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var restaurant = new Restaurant();

            restaurant.AddToMenu(new Dish(1, "Піца Маргарита", 185, "Гаряче"));
            restaurant.AddToMenu(new Dish(2, "Салат Цезар", 150, "Салат"));
            restaurant.AddToMenu(new Drink(3, "Лимонад домашній", 65, "Напій", 300, false));
            restaurant.AddToMenu(new Drink(4, "Кола", 55, "Напій", 330, false));
            restaurant.AddToMenu(new Drink(5, "Вино червоне", 120, "Алкоголь", 150, true));

            restaurant.PrintMenu();

            var order = restaurant.CreateOrder(12);
            Console.WriteLine($"\nСтворено замовлення для столика №{order.TableNumber}");

            order.AddItem(restaurant.GetMenuItemById(1)); // Піца
            order.AddItem(restaurant.GetMenuItemById(3)); // Лимонад
            order.AddItem(restaurant.GetMenuItemById(5)); // Вино

            Console.WriteLine($"Поточна сума: {order.CalculateTotal()} грн");

            order.ChangeStatus(OrderStatus.InProgress);
            order.ChangeStatus(OrderStatus.Ready);

            Console.WriteLine("Клієнт оплатив замовлення.");
            order.ChangeStatus(OrderStatus.Paid);

            Console.WriteLine();
            restaurant.PrintAllOrders();

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}