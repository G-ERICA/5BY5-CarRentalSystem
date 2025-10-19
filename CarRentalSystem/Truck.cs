using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class Truck : Vehicle
    {
        private int Axle {  get; set; }
        private int LoadCapacity { get; set; }

        public Truck(string brandModel, string licensePlate, int year, string color, int axle, int load)
            : base(brandModel, licensePlate, year, color)
        {
            this.Axle = axle;
            this.LoadCapacity = load;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nEixos: {this.Axle}\n Capacidade de Carga: {this.LoadCapacity}";
        }
    }
}
