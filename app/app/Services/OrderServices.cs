using app.Helpers;
using app.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using app.Enums;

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
                        ListOrders();
                        break;

                    case "2":
                      
                        break;

                    case "3":
                        ChangeOrderStatus();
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


        void ListOrders()
        {
            foreach (var order in _DataStore.Orders)
            {
                var OrderInfo = GetOrderInfo(order);
                Console.WriteLine($"{order.Id}   {OrderInfo.user.FirstName} {OrderInfo.user.LastName} |" +
                    $" Item count: {OrderInfo.itemCount} | {OrderInfo.price} | {order.CreatedAt} | {order.OrderStatus} ");
                
            }

        }

        bool HasEnoughStock(int stock,int quantity,OrderStatus status)
        {
            if (stock < quantity && status != OrderStatus.Cancelled)
            {
                Console.WriteLine("\nCan't change status due to stock shortage");
                return false;
            }
            return true;
        }

        bool StockChangeRules(OrderStatus status1, OrderStatus status2)
        {
            if (status1 == OrderStatus.Cancelled && status2 != OrderStatus.Cancelled)
                return true;

            if (status2 == OrderStatus.Cancelled && status1 != OrderStatus.Cancelled)
                return true;

            return false;
        }

        void UpdateStock(List<(Item item, OrderItem orderItem)> list, OrderStatus status)
        {
            foreach(var tuple in list)
            {
                if (status == OrderStatus.Cancelled)
                    tuple.item.Stock = tuple.item.Stock + tuple.orderItem.Quantity;

                else
                    tuple.item.Stock = tuple.item.Stock - tuple.orderItem.Quantity;

            }
            
        }

        bool IsStatusChangable(List<(Item item, OrderItem orderItem)> list,OrderStatus status)
        {
            foreach(var pair in list)
            {
                if (!HasEnoughStock(pair.item.Stock, pair.orderItem.Quantity, status))
                    return false;
            }
            return true;
        }

        List<(Item item,OrderItem orderItem)> CreateItemOrderTuple(Order order)
        {
            var list = new List<(Item item, OrderItem orderItem)>();
            var orderItemlist = _DataStore.OrderItem.Where(oi => oi.OrderId == order.Id).ToList();

            foreach (var orderItem in orderItemlist)
            {
                var item = _DataStore.Items.FirstOrDefault(i => i.Id == orderItem.ItemId);
                if (item == null)
                    continue;

                list.Add((item, orderItem));

            }
            return list;
        }



        void ChangeOrderStatus()
        {
            ListOrders();

            if (!InputHelpers.IsValidInputId(out int id))
                return;

            var order = _DataStore.Orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                Console.WriteLine("\nError, entered id does not exist");
                return;
            }

            if (!InputHelpers.TryInputOrderStatus(out OrderStatus status))
                return;

            var list = CreateItemOrderTuple(order);

            if (StockChangeRules(status, order.OrderStatus))
            {
                if (!IsStatusChangable(list, status))
                    return;

                UpdateStock(list, status);

            }
            order.OrderStatus = status;
            Console.WriteLine("\nOrder succesfully edited");
        }

    }
}
