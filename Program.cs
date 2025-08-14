using CarRentalSystem.Models;
using System.Collections.Generic;
using System;


namespace CarRentalSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Car> cars = new List<Car>    // List to hold available cars
            {
                new SedanCar("Toyota Corolla"),
                new SuvCar("Ford Everest"),
                new TruckCar("Isuzu D-Max")
            };


            
            Console.WriteLine("=== Welcome to Tash Car Rentals ===");                          
            
            Console.WriteLine("Available Cars:");

            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {cars[i].Model} ({cars[i].type}) - R{cars[i].PricePerDay} per day");
            }

            Console.Write("\nSelect a car (1-3): ");
            int choice = int.Parse(Console.ReadLine());

            Console.Write("Enter rental days: ");
            int days = int.Parse(Console.ReadLine());

            Car selectedCar = cars[choice - 1];
            decimal totalCost = selectedCar.CalculateRentalCost(days);

            Console.WriteLine($"\nYou selected: {selectedCar.Model} ({selectedCar.type})");   // Display the selected car model and type
            Console.WriteLine($"Total cost for {days} days: R{totalCost}");
        }
    }
}
