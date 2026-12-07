using System;
using System.Collections.Generic;
using System.Text;
using app.Enums;

namespace app.Models
{
    internal class Order
    {
        static int NextId = 0;
        public int Id { get; init; }
        DateOnly CreatedAt { get; init; }

        OrderStatus OrderStatus { get; set; }

        public Order(int id, OrderStatus orderStatus)
        {
            Id = id;
            NextId++;

            CreatedAt = DateOnly.FromDateTime(DateTime.Today);
            OrderStatus = orderStatus;
        }
    }
}
