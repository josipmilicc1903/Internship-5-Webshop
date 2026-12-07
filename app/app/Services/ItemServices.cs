using app.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace app.Services
{
    internal class ItemServices
    {
        DataStore _DataStore { get; set; }

        public ItemServices (DataStore dataStore)
        {
            _DataStore = dataStore;
        }
    }
}
