using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parking_System
{
    public abstract class Vehicle
    {
        protected string LicensePlate { get; }
        protected string Brand;
        protected DateTime EntryTime { get; }

        protected Vehicle (string LicensePlate, string Brand, DateTime EntryTime)
        {
            this.LicensePlate = LicensePlate;
            this.Brand = Brand;
            this.EntryTime = EntryTime;
        }
        public abstract double CalculateFee(TimeSpan duration);
        public TimeSpan GetParkingDuration() 
        {
            return DateTime.Now - EntryTime;
        }
        public string GetLicensePlate()
        {
            return LicensePlate;
        }
        public void PrintVehicleInfo()
        {
            Console.WriteLine($"Vehicle's License Plate is {this.LicensePlate},Brand is {this.Brand} and Entry Time is {this.EntryTime} n" );
        }
    }
}
