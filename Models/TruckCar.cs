using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarRentalSystem.Models; // Assuming the namespace for Car class and CarType enum

namespace CarRentalSystem.Models
{
    public class TruckCar : Car
    {
        public TruckCar(string model) : base(model, 1050, CarType.Truck) { } 
        public override decimal CalculateRentalCost(int days)  // this method applies a surcharge to truck rentals. 
        {
            decimal baseCost = base.CalculateRentalCost(days);
            return baseCost * 1.10m; // 10% surcharge   ,   i am just using an example here.

        }
    }
}
