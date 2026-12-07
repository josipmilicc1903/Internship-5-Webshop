using System;
using System.Collections.Generic;
using System.Text;

namespace app.Models
{
    internal class User
    {
        static int NextId { get; set; } = 1;

        public int Id { get; init; }
        public string FirstName { get; init; }

        public string LastName { get; init; }

        public string Oib { get; init; }

        public User(string firstName, string lastName, string oib)
        {
            Id = NextId;
            NextId++;

            FirstName = firstName;
            LastName = lastName;
            Oib = oib;
        }
    }
}
