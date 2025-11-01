using System;
using System.Threading;

namespace Smart_Parking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingLot parkingLot = new ParkingLot();

            // Add some vehicles
            Vehicle car = new Car("CAR123", "Toyota", DateTime.Now);
            Vehicle bike = new motorcycle("MOTO456", "Yamaha", DateTime.Now);
            Vehicle truck = new Truck("TRK789", "Volvo", DateTime.Now);

            parkingLot.AddVehicle(car);
            parkingLot.AddVehicle(bike);
            parkingLot.AddVehicle(truck);

            Console.WriteLine("=== Current Vehicles in Parking Lot ===");
            parkingLot.ListAllVehicles();

            Console.WriteLine("\n⏳ Simulating parking time...");
            Thread.Sleep(3000); // wait 3 seconds

            Console.WriteLine("\n🚗 Removing CAR123...");
            parkingLot.RemoveVehicle("CAR123");

            Console.WriteLine("\n=== Remaining Vehicles ===");
            parkingLot.ListAllVehicles();

            Console.WriteLine("\n✅ Test completed successfully.");
        }
    }
}
