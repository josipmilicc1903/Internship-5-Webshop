using app.Enums;
using app.Models;

namespace app
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Item> items = new List<Item>
            {
                new Item("Laptop", ItemCategory.Electronic, 899.99, 15),
                new Item("AMD Ryzen 7 Processor", ItemCategory.Electronic, 329.99, 10),
                new Item("RTX 4070 Graphics Card", ItemCategory.Electronic, 599.99, 5),
                new Item("Logitech G502 Mouse", ItemCategory.Periphery, 59.99, 30),
                new Item("Mechanical Keyboard", ItemCategory.Periphery, 89.99, 20),
                new Item("Samsung 27 Monitor", ItemCategory.Periphery, 249.99, 12),
                new Item("Windows 11 Pro", ItemCategory.Software, 149.99, 40),
                new Item("Microsoft Office 2024", ItemCategory.Software, 129.99, 25),
                new Item("USB Flash Drive 64GB", ItemCategory.Other, 9.99, 100),
                new Item("HDMI Cable", ItemCategory.Other, 7.99, 75)
            };

            List<Order> orders = new List<Order>
            {
                new Order(),
                new Order(),
                new Order()
            };



            List<OrderItem> orderItems = new List<OrderItem>
            {
                // Order 1
                new OrderItem(1, 1, 1, 899.99),
                new OrderItem(1, 4, 2, 59.99),
                new OrderItem(1, 9, 3, 9.99),

                // Order 2
                new OrderItem(2, 2, 1, 329.99),
                new OrderItem(2, 5, 1, 89.99),
                new OrderItem(2, 6, 2, 249.99),
                new OrderItem(2, 10, 2, 7.99),

                // Order 3
                new OrderItem(3, 3, 1, 599.99),
                new OrderItem(3, 7, 1, 149.99),
                new OrderItem(3, 8, 2, 129.99)
            };


            List<User> users = new List<User>
            {
                new User("Marko", "Horvat", "12345678901"),
                new User("Ivan", "Kovač", "23456789012"),
                new User("Ana", "Marić", "34567890123"),
                new User("Petra", "Babić", "45678901234"),
                new User("Luka", "Novak", "56789012345")
            };

            var dataStore = new DataStore(items, users, new List<Order>(),new List<OrderItem>());
            var webShop = new Webshop(dataStore);

            webShop.RunApplication();


        }
    }
}
