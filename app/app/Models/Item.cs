using System;
using System.Collections.Generic;
using System.Text;
using app.Enums;

namespace app.Models
{
    internal class Item
    {
        static int NextId { get; set; } = 1;

        public int Id { get; init; }
        public string ItemName { get; init; }

        public ItemCategory Category { get; init; }

        public double Price { get; init; }

        public int Stock { get; init; }

        public Item(string itemName, ItemCategory category, double price, int stock)
        {
            Id = NextId;
            NextId++;

            ItemName = itemName;
            Category = category;
            Price = price;
            Stock = stock;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"{Id}  {ItemName} | {Category} | {Price} EUR | stock: {Stock}");
        }
    }
}
