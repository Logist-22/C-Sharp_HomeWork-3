using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class Person
    {        
        public string Name {  get; set; }
        public Address Address { get; set; } = new Address();

        public Person() { }

        public Person(string Name) : this(Name, new Address()) { }
        public Person(string Name, Address Address)
        {
            this.Name = Name;
            this.Address = Address;
        }
    }
}
