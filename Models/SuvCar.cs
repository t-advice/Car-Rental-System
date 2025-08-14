using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarRentalSystem.Models; // Assuming the namespace for Car class and CarType enum

namespace CarRentalSystem.Models
{
    public class SuvCar : Car
    {
        public SuvCar(string model) : base(model, 800, CarType.Suv) { }    // Constructor to initialize SUV car with model, price, and type
    }
}
