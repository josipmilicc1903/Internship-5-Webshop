using app.Models;
using System;
using System.Collections.Generic;
using System.Text;
using app.Helpers;

namespace app
{
    internal class Webshop
    {
        DataStore DataStore { get; set; }

        public Webshop(DataStore dataStore)
        {
            DataStore = dataStore;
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
