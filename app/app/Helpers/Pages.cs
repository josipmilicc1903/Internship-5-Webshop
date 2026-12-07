using System;
using System.Collections.Generic;
using System.Text;

namespace app.Helpers
{
    internal static class Pages
    {
        public static string? PrintMainMenu()
        {
            string template = """
                MAIN MENU

                1 - Items

                2 - Orders

                3 - Close application

                """;

            string? option = InputHelpers.ReturnInput(template);
            return option;

        }

        public static string? PrintItemMenu()
        {
            string template = """
                ITEM MENU

                1 - List all Items

                2 - Add new Item

                3 - Search Item

                4 - Back to main menu

                """;

            string? option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string? PrintSearchItemMenu()
        {
            string template = """
                SEARCH ITEM 

                1 - Search by name

                2 - Search by category

                3 - Back 

                """;

            string? option = InputHelpers.ReturnInput(template);
            return option;
        }

        public static string? PrintOrderMenu()
        {
            string template = """
                ORDER MENU

                1 - List all orders

                2 - Create new order

                3 - Edit order

                4 - Back to main menu

                """;

            string? option = InputHelpers.ReturnInput(template);
            return option;
        }
    }

}
