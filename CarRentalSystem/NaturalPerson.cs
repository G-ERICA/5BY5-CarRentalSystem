using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class NaturalPerson : Person
    {
        public string? CPF { get; private set; }

        public NaturalPerson(string name, string phone, string cpf)
            : base(name, phone)
        {
            this.CPF = cpf;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nCPF: {this.CPF}";
        }
    }
}
