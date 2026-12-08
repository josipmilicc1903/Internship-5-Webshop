using app.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace app.Services
{
    internal class UserService
    {
        DataStore _DataStore;
        public UserService(DataStore dataStore) {
            _DataStore = dataStore;
        }


        public void PrintUsers(List<User> users)
        {
            foreach (var user in users)
                Console.WriteLine($"{user.Id}   {user.FirstName} {user.LastName}  OIB:{user.Oib}");
        }
    }
}
