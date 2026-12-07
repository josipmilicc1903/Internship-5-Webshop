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



    }
}
