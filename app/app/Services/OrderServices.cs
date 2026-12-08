using app.Enums;
using app.Helpers;
using app.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace app.Services
{
    internal class OrderServices
    {
        DataStore _DataStore;
        UserService UserService { get; init; }

        ItemServices ItemServices { get; init; }

        public OrderServices(DataStore dataStore,UserService userService,ItemServices itemServices)
        {
            _DataStore = dataStore;
            UserService = userService;
            ItemServices = itemServices;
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
                        CreateOrder();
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

        bool HasEnoughStock(int stock,int quantity)
        {
            if (stock < quantity)
            {
                Console.WriteLine("\nError, stock shortage");
                return false;
            }
            return true;
        }

        bool StockChangeRules(OrderStatus status1, OrderStatus status2)
        {
            if (status1 != OrderStatus.Cancelled && status2 == OrderStatus.Cancelled)
                return true;

            if (status1 == OrderStatus.Cancelled && status2 != OrderStatus.Cancelled)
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
            if (status == OrderStatus.Cancelled)
                return true;

            foreach(var pair in list)
            {

                if (!HasEnoughStock(pair.item.Stock, pair.orderItem.Quantity))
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
                    throw new Exception("Item from Orderitem table does not exist");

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

        void UpdateTemporaryOrderList(List<OrderItem> list,Item item,int orderId,int quantity)
        {
            var orderItem = list.FirstOrDefault(oi => oi.ItemId == item.Id);
            if (orderItem == null)
                list.Add(new OrderItem(orderId, item.Id, quantity, item.Price));

            else
            {
                orderItem.Quantity = orderItem.Quantity + quantity;
                orderItem.Price = orderItem.Quantity * item.Price;
            }
        }


        List<OrderItem> ChooseItemsForOrder(int orderId)
        {
            var list = new List<OrderItem>();
            while (true)
            {
                if (!InputHelpers.IsVerified("Enter yes to continue ordering"))
                    break;

                ItemServices.ListAllItems(_DataStore.Items);
                if (!InputHelpers.ChooseItemId(out int itemId))
                    continue;

                var item = _DataStore.Items.FirstOrDefault(i => i.Id == itemId);
                if (item == null)
                {
                    Console.WriteLine("\nError, entered non-existent id");
                    continue;
                }

                if (!InputHelpers.ChooseQuantity(out int quantity))
                    continue;

                if (InputHelpers.IsVerified("Confirm with yes to add in order"))
                {
                    UpdateTemporaryOrderList(list, item, orderId, quantity);
                }

            }
            return list;
        }

        bool IsValidOrder(List<OrderItem> list)
        {
            foreach(var el in list)
            {
                var item = _DataStore.Items.FirstOrDefault(i => i.Id == el.ItemId);
                if (item == null)
                    throw new Exception ("Comparing with non-existent item id");

                if (!HasEnoughStock(item.Stock, el.Quantity))
                    return false;
            }
            return true;
        }


        void CreateOrder()
        {
            UserService.PrintUsers(_DataStore.Users);

            if (!InputHelpers.TryInputUserId(out int userId))
                return;

            if (!_DataStore.Users.Any(u => u.Id == userId))
            {
                Console.WriteLine("\nUser id does not exist");
                return;
            }

            var order = new Order(userId);

            var list = ChooseItemsForOrder(order.Id);

            if (!IsValidOrder(list))
                return;

            if (!InputHelpers.IsVerified("Type yes to confirm order"))
                return;

            _DataStore.OrderItem.AddRange(list);
            var tuple = CreateItemOrderTuple(order);
            UpdateStock(tuple, order.OrderStatus);
            _DataStore.Orders.Add(order);
            Console.WriteLine("\nOrder created succesfully");

        }

    }
}
