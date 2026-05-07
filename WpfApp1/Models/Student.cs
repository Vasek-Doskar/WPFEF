using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Surname { get; set; }

        public int AddressId { get; set; } //FK na Address

        // navigation property
        public Address? Address { get; set; }

        public override string ToString()
        {
            return $"{Name} {Surname} ({Address?.Street}, {Address?.Number})";
        }
    }
}
