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
                new TruckCar("Isuzu D-Max"),
                new TruckCar("GWM Steed 15"),
                new SedanCar("Honda Accord"),
                new SedanCar("Volkswagen Jetta"),
                new SuvCar("Nissan X-Trail"),
                new TruckCar("Toyota Hilux"),
            };


            
            Console.WriteLine("=== Welcome to Tash Car Rentals ===");                         
            
            Console.WriteLine("Available Cars:");

            for (int i = 0; i < cars.Count; i++)   // Loop through the list of cars and display them
            {
                Console.WriteLine($"{i + 1}. {cars[i].Model} ({cars[i].type}) - R{cars[i].PricePerDay} per day"); // Display car model, type, and price per day
            }

            Console.Write("\nSelect a car (1-8): ");   // Prompt user to select a car
            int choice = int.Parse(Console.ReadLine());  // the choice input . 

            Console.Write("Enter rental days: ");  // Prompt user to enter rental days
            int days = int.Parse(Console.ReadLine());  // user enters rental days .

            Car selectedCar = cars[choice - 1];   // Get the selected car based on user choice
            decimal totalCost = selectedCar.CalculateRentalCost(days);

            Console.WriteLine($"\nYou selected: {selectedCar.Model} ({selectedCar.type})");   // Display the selected car model and type
            Console.WriteLine($"Total cost for {days} days: R{totalCost}");   // Display the total rental cost
        }
    }
}
