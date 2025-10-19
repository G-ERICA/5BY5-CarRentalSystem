using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    abstract class Person
    {
        private string? Name {  get; set; }
        public string? Phone { get; set; }

        public Person(string name, string phone ) 
        {  
            this.Name = name;
            this.Phone = phone;                
        }

        public override string ToString( ) 
        {
            return $"Nome: {this.Name}\nContato: {this.Phone}";
        }
    }
}
