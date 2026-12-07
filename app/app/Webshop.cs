using app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using app.Helpers;

namespace app
{
    internal class Webshop
    {
        List<Item> Items { get; set; }
        List<User> Users { get; set; }

        public Webshop(List<Item> items, List<User> users)
        {
            Items = items;
            Users = users;
        }


        public void RunApplication()
        {
            while (true)
            {
                string? input = Pages.PrintMainMenu();
                switch (input)
                {
                    case "1":
                        break;

                    case "2":
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Wrong input entered");
                        break;
                }
            }
        }

    }
}
