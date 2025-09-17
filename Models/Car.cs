using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarRentalSystem.Models; // Assuming the namespace for Car class and CarType enum

namespace CarRentalSystem.Models   
{
    public abstract class Car (string make, decimal pricePerDay, CarType type)
    {
        public string Make { get; set; } = make;          
        public decimal PricePerDay { get; set; } = pricePerDay;    
        public CarType type { get; set; } = type;
        public object Model { get; set; } = make; // Assuming Model is the same as Make for simplicity

        public virtual decimal CalculateRentalCost(int days) // Method to calculate rental cost based on days rented.
        {
            return PricePerDay * days;                       // Returns the total cost for the rental period.
        }




    }

}
