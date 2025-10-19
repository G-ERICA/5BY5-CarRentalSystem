using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class Motorcycle : Vehicle
    {
        private string? Type { get; set; }
        private string? GasType { get; set; }

        public Motorcycle(string brandModel, string licensePlate, int year, string color, string type, string gas)
            : base(brandModel, licensePlate, year, color)
        {
            this.Type = type;
            this.GasType = gas;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nTipo: {this.Type}\n Tipo de Combustível: {this.GasType}";
        }

    }
}
