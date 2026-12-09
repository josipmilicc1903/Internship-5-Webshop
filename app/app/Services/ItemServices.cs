using app.Helpers;
using app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using app.Enums;

namespace app.Services
{
    internal class ItemServices
    {
        DataStore _DataStore { get; set; }

        public ItemServices (DataStore dataStore)
        {
            _DataStore = dataStore;
        }

        public void RunItemMenu()
        {
            while (true)
            {
                string? input = Pages.PrintItemMenu();
                switch (input)
                {
                    case "1":
                        ListAllItems(_DataStore.Items);
                        break;

                    case "2":
                        AddNewItem();
                        break;

                    case "3":
                        SearchItem();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Wrong input entered");
                        break;
                }
            }

        }

        public void ListAllItems(List<Item> items)
        {
            foreach(var item in items)
            {
                item.PrintInfo();
            }
        }

        

        void AddNewItem()
        {
            var dataList = InputHelpers.InputNewItem();

            if (!InputHelpers.IsEmptyInput(dataList))
                return;

            if (!InputHelpers.IsValidInput(dataList, out ItemCategory category, out double price, out int stock))
                return;

            _DataStore.Items.Add(new Item(dataList[0].Trim(), category, price, stock));

            Console.WriteLine("\nItem succesfully added");

        }

        void SearchItem()
        {
            while (true)
            {
                string? input = Pages.PrintSearchItemMenu();
                switch (input)
                {
                    case "1":
                        SearchByItemName();
                        break;

                    case "2":
                        SearchByItemCategory();
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Wrong input entered");
                        break;
                }

            }
        }

        void SearchByItemName()
        {
            Console.Write("\nSearch by name: ");
            string? input = Console.ReadLine();

            if (input == null)
                return;

            var list = _DataStore.Items.Where(i => i.ItemName.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();

            ListAllItems(list);

        }


        void SearchByItemCategory()
        {
            Console.Write("\nSearch by category (electronic,periphery,software,other): ");
            string? input = Console.ReadLine();

            if (input == null)
                return;

            if (!Enum.TryParse<ItemCategory>(input, true, out ItemCategory category))
            {
                Console.WriteLine("\nEntered non existed category");
                return;
            }
               

            var list = _DataStore.Items.Where(i => i.Category == category).ToList();

            ListAllItems(list);

        }


    }
}
