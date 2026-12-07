using System;
using System.Collections.Generic;
using System.Text;

namespace app.Models
{
    internal class OrderItem
    {
        static int NextId = 1;
        public int Id { get; init; }
        public int OrderId { get; init; }
        public int ItemId { get; init; }
        public int Quantity { get; internal set; }

        public int Price { get; internal set; }

        public OrderItem(int orderId, int itemId, int quantity, int price)
        {
            Id = NextId;
            NextId++;

            OrderId = orderId;
            ItemId = itemId;
            Quantity = quantity;
            Price = price;
        }
    }
}
