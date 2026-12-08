using app.Enums;
using app.Services;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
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

        public static List<string?> InputNewItem()
        {
            Console.Write("\nEnter item name: ");
            string? inputName = Console.ReadLine();

            Console.Write("\nEnter item category: ");
            string? inputCategory = Console.ReadLine();

            Console.Write("\nEnter item price: ");
            string? inputPrice = Console.ReadLine();

            Console.Write("\nEnter stock: ");
            string? stockInput = Console.ReadLine();

            return new List<string?> { inputName, inputCategory, inputPrice, stockInput };

        }

        public static bool IsValidInput(List<string?> dataList,out ItemCategory category, out double price, out int stock)
        {
            category = default;
            price = default;
            stock = default;

            if (!Enum.TryParse<ItemCategory>(dataList[1], true, out category)){
                Console.WriteLine("\nError, entered category does not exist");
                return false;
            }

            if (!double.TryParse(dataList[2], out price) || dataList[2].Contains('.'))
            {
                Console.WriteLine("\nError, price must be number and use \",\" for decimal");
                return false;
            }

            if (!int.TryParse(dataList[3], out stock))
            {
                Console.WriteLine("\nError, stock must be number");
                return false;
            }

            if(price < 0 || stock  < 0)
            {
                Console.WriteLine("\nError, stock and price can't be lower than 0");
                return false;
            }

            return true;
        }

        public static bool IsEmptyInput(List<string?> dataList)
        {
            if (dataList.Contains(null))
                return false;

            foreach (var data in dataList)
            {
                if (data.Length == 0 || data.IsWhiteSpace())
                {
                    Console.WriteLine("\nError, inputs cannot be empty");
                    return false;
                }
            }

            return true;
        }

        public static bool IsValidInputId(out int id)
        {
            id = default;
            Console.Write("\nChoose id of order to change: ");
            string? inputId = Console.ReadLine();

            if (inputId == null)
                return false;

            if(!int.TryParse(inputId,out id))
            {
                Console.WriteLine("\nError, enter number");
                return false;
            }
            return true;

        }

        public static bool TryInputOrderStatus(out OrderStatus status)
        {
            status = default;
            Console.Write("Change status: ");
            string? inputStatus = Console.ReadLine();

            if (inputStatus == null)
                return false;

            if (!Enum.TryParse<OrderStatus>(inputStatus, true, out status))
            {
                Console.WriteLine("\nError, entered category does not exist");
                return false;
            }

            return true;
        }

        public static bool TryInputUserId(out int userId)
        {
            userId = default;

            Console.Write("\nEnter user id: ");
            string? inputId = Console.ReadLine();

            if(!int.TryParse(inputId,out userId))
            {
                Console.WriteLine("\nError, enter number for id");
                return false;
            }

            return true;

        }

        public static bool ChooseItemId(out int itemId)
        {
            itemId = default;

            Console.Write("\nChoose item by id: ");
            string inputId = Console.ReadLine();

            if (inputId == null)
                return false;

            if(!int.TryParse(inputId,out itemId))
            {
                Console.WriteLine("\nError, enter number for id");
                return false;
            }
            return true;   
        }

        public static bool ChooseQuantity(out int quantity)
        {
            quantity = default;
            Console.Write("\nChoose quantity: ");
            string inputQuantity=Console.ReadLine();

            if(inputQuantity == null)
            {
                return false;
            }

            if(!int.TryParse(inputQuantity,out quantity))
            {
                Console.WriteLine("\nError, enter number for id");
                return false;
            }

            if(quantity <= 0)
            {
                Console.WriteLine("\nError, quantity can't be lower than 1");
                return false;
            }
            return true;

        }

        public static bool IsVerified(string action)
        {
            Console.Write($"\n{action}: ");
            string? input = Console.ReadLine();
            if (input.ToLower() == "yes")
                return true;

            return false;
        }


    }
}
