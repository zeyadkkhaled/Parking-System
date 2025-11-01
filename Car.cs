using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parking_System
{
    public class Car :Vehicle,IPrintable
    {

        public int fee = 2;
        public Car(string licensePlate, string brand, DateTime entryTime)
       : base(licensePlate, brand, entryTime) { }
        public  override double CalculateFee(TimeSpan duration) 
        {
            if ((duration.TotalMinutes)/60 < 1) { return fee; }
            else { return (duration.TotalMinutes)*fee/ 60; }
        }
        public void PrintReciept()
        {
            Console.WriteLine("===== Car Parking Receipt =====");
            Console.WriteLine($"License Plate : {LicensePlate}");
            Console.WriteLine($"Brand         : {Brand}");
            Console.WriteLine($"Type          : Car");
            Console.WriteLine($"Duration      : {GetParkingDuration().TotalMinutes:F0} minutes");
            Console.WriteLine($"Total Fee     : ${CalculateFee(GetParkingDuration()):F2}");
            Console.WriteLine("================================");
        }
    }
}
