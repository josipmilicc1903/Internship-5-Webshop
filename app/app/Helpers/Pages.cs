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
    }
}
