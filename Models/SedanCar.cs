using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarRentalSystem.Models; // Assuming the namespace for Car class and CarType enum

namespace CarRentalSystem.Models
{
    public class SedanCar : Car
    {
        public SedanCar(string model) : base(model, 500, CarType.Sedan) { }
    }
}
