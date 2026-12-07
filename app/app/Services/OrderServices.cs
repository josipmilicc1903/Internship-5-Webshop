using app.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace app.Services
{
    internal class OrderServices
    {
        DataStore _DataSet;

        public OrderServices(DataStore dataset)
        {
            _DataSet = dataset;
        }

    }
}
