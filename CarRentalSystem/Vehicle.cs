using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    abstract class Vehicle
    {   
        private string? BrandModel { get; set; }
        public string? LicensePlate { get; private set; }
        private int Year { get; set; }
        private string? Color { get; set; }

        public Vehicle(string brandModel, string licensePlate, int year, string color) 
        {
            this.BrandModel = brandModel;
            this.LicensePlate = licensePlate;
            this.Year = year;
            this.Color = color;
        }

        public override string ToString()
        {
            return $"Marca - Modelo: {this.BrandModel}\nPlaca: {this.LicensePlate}\nAno: {this.Year}\nCor: {this.Color}";
        }
    }
}

