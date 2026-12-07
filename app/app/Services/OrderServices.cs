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
                        PrintOrders();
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

        double GetOrderPrice(int orderId)
        {
            double price = 0;
            foreach(var orderItem in _DataStore.OrderItem)
            {
                if (orderItem.OrderId == orderId)
                    price = price + orderItem.Price;
            }

            return price;
        }

        (User user, double price, int itemCount) GetOrderInfo(Order order)
        {
            var user = _DataStore.Users.Where(u => u.Id == order.UserId).FirstOrDefault();
            double price = GetOrderPrice(order.Id);
            int itemCount = _DataStore.OrderItem.Count(oi => oi.OrderId == order.Id);

            return (user, price, itemCount);
        }


        void PrintOrders()
        {
            foreach (var order in _DataStore.Orders)
            {
                var OrderInfo = GetOrderInfo(order);
                Console.WriteLine($"{order.Id}   {OrderInfo.user.FirstName} {OrderInfo.user.LastName} |" +
                    $" Item count: {OrderInfo.itemCount} | {OrderInfo.price} | {order.CreatedAt} | {order.OrderStatus} ");
                
            }

        }



    }
}
