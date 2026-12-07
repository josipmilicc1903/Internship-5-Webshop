using app.Helpers;
using app.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace app.Services
{
    internal class OrderServices
    {
        DataStore _DataStore;

        public OrderServices(DataStore dataStore)
        {
            _DataStore = dataStore;
        }

        public void RunOrderMenu()
        {
            while (true)
            {
                string? input = Pages.PrintOrderMenu();
                switch (input)
                {
                    case "1":
                        
                        break;

                    case "2":
                      
                        break;

                    case "3":
                      
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Wrong input entered");
                        break;
                }
            }

        }



    }
}
