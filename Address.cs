using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class Address
    {
        public string City { get; set; }

        public string Street { get; set; }

        public Address() { }
        public Address(string City):this(City, null) { }        

        public Address(string City, string Street)
        {
            this.City = City;
            this.Street = Street;
        }
    }
}
