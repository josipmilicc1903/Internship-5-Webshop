using app.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace app
{
    internal class Webshop
    {
        List<Item> Items { get; set; }
        List<User> Users { get; set; }

        public Webshop(List<Item> items, List<User> users)
        {
            Items = items;
            Users = users;
        }

    }
}
