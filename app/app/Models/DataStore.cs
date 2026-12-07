using System;
using System.Collections.Generic;
using System.Text;

namespace app.Models
{
    internal class DataStore
    {
        public List<Item> Items { get; set; }
        public List<User> Users { get; set; }

        public List<OrderItem> OrderItem { get; set; }

        public DataStore(List<Item> items, List<User> users, List<OrderItem> orderItem)
        {
            Items = items;
            Users = users;
            OrderItem = orderItem;
        }
    }
}
