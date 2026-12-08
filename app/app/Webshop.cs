using app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using app.Helpers;
using app.Services;

namespace app
{
    internal class Webshop
    {
        DataStore DataStore { get; set; }

        ItemServices ItemServices { get; set; }

        OrderServices OrderServices { get; set; }

        UserService UserService { get; set; }

        public Webshop(DataStore dataStore)
        {
            DataStore = dataStore;
            UserService = new UserService(dataStore);
            ItemServices = new ItemServices(dataStore);
            OrderServices = new OrderServices(dataStore,UserService,ItemServices);

        }

        public void RunApplication()
        {
            while (true)
            {
                string? input = Pages.PrintMainMenu();
                switch (input)
                {
                    case "1":
                        ItemServices.RunItemMenu();
                        break;

                    case "2":
                        OrderServices.RunOrderMenu();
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
