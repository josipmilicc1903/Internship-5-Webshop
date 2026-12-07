using System;
using System.Collections.Generic;
using System.Text;
using app.Enums;

namespace app.Models
{
    internal class Order
    {
        static int NextId = 1;
        public int Id { get; init; }

        public int UserId { get; init; }
        public DateOnly CreatedAt { get; init; }

        public OrderStatus OrderStatus { get; set; }

        public Order(int userId)
        {
            Id = NextId;
            NextId++;

            UserId = userId;
            CreatedAt = DateOnly.FromDateTime(DateTime.Today);
            OrderStatus = OrderStatus.Processing;
        }
    }
}
