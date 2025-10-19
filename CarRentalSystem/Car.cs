using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class Car : Vehicle
    {
        private int Doors { get; set; }
        private int PassengersNumber { get; set; }

        public Car(string brandModel, string licensePlate, int year, string color, int doors, int passengers)
            : base(brandModel, licensePlate, year, color)
        {
            this.Doors = doors;
            this.PassengersNumber = passengers;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nNúmeros de Portas: {this.Doors}\nNúmero de Passageiros: {this.PassengersNumber}";
        }

    }
}
