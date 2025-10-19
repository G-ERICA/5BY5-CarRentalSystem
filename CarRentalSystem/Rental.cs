using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem
{
    internal class Rental
    {
        public Person? Person {  get; private set; }
        public Vehicle? Vehicle { get; private set; }

        public int RentalDays { get; set; }
        public int DayValue { get; private set; }
      

        public Rental(Person persons, Vehicle vehicles, int rentalDays, int dayValue) 
        {
            Person = persons;
            Vehicle = vehicles;
            RentalDays = rentalDays;
            DayValue = dayValue;
        }

        public void ShowRental() 
        {
            Console.WriteLine($"Parceiro Locador:\n {this.Person}" +
                $"\nVeículo locado:\n {this.Vehicle} " +
                $"\nDias locados: {this.RentalDays}  Valor da Diária: {this.DayValue:C}" +
                $"\nValor total da locação: {this.RentalDays * this.DayValue:C}");
        }

    }
}
