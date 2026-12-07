using System;
using System.Collections.Generic;
using System.Text;

namespace app.Helpers
{
    internal class InputHelpers
    {
        public static string? ReturnInput(string template)
        {
            Console.WriteLine("\n\n\n");
            Console.WriteLine(template);
            Console.Write("Input: ");
            string? option = Console.ReadLine();
            Console.WriteLine("");
            return option;
        }
    }
}
