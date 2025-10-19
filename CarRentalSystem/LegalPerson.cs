using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class LegalPerson : Person
    {
        public string? CNPJ { get; private set; }

        public LegalPerson(string name, string phone, string cnpj) 
            : base(name, phone)
        {
            this.CNPJ = cnpj;
        }

        public override string ToString()
        { 
           return base.ToString() + $"\nCNPJ: {this.CNPJ}";

        }
    }
}
