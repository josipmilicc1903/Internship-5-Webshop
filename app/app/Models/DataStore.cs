using System;
using System.Collections.Generic;
using System.Text;

namespace app.Models
{
    internal class DataStore
    {
        List<Item> Items { get; set; }
        List<User> Users { get; set; }

        public DataStore(List<Item> items, List<User> users)
        {
            Items = items;
            Users = users;
        }
    }
}
