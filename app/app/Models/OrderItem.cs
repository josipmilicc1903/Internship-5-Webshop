using System;
using System.Collections.Generic;
using System.Text;

namespace app.Models
{
    internal class OrderItem
    {
        public int OrderId { get; init; }
        public int ItemId { get; init; }
        public int Quantity { get; internal set; }

        public int Price { get; internal set; }

        public OrderItem(int orderId, int itemId, int quantity, int price)
        {
            OrderId = orderId;
            ItemId = itemId;
            Quantity = quantity;
            Price = price;
        }
    }
}
