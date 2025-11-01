using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parking_System
{
    public class motorcycle : Vehicle, IPrintable
    {
        private int fee = 1;
        public motorcycle(string licensePlate, string brand, DateTime entryTime)
       : base(licensePlate, brand, entryTime) { }
        public override double CalculateFee(TimeSpan duration)
        {
            if ((duration.TotalMinutes) / 60 < 1) { return fee; }
            else { return (duration.TotalMinutes) * fee / 60; }
        }
        public void PrintReciept() 
        {
            Console.WriteLine("***** Motorcycle Parking Receipt *****");
            Console.WriteLine($"Plate: {LicensePlate} | Brand: {Brand}");
            Console.WriteLine($"Parked for: {GetParkingDuration().TotalMinutes:F0} mins");
            Console.WriteLine($"Amount Due: ${CalculateFee(GetParkingDuration()):F2}");
            Console.WriteLine("****************************************");
        }
    }
}
