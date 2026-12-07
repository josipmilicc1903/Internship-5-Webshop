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
