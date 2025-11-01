using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parking_System
{
    public class Truck :Vehicle,IPrintable
    {
        public int fee = 3;
        public Truck(string licensePlate, string brand, DateTime entryTime)
       : base(licensePlate, brand, entryTime) { }
        public override double CalculateFee(TimeSpan duration)
        {
            if ((duration.TotalMinutes) / 60 < 1) { return fee; }
            else { return (duration.TotalHours) * fee / 60; }
        }
        public void PrintReciept()
        {
            Console.WriteLine("######## Truck Parking Summary ########");
            Console.WriteLine($"Truck ID: {LicensePlate}");
            Console.WriteLine($"Brand   : {Brand}");
            Console.WriteLine($"Stayed  : {GetParkingDuration().TotalMinutes:F0} minutes");
            Console.WriteLine($"Charge  : ${CalculateFee(GetParkingDuration()):F2}");
            Console.WriteLine("#######################################");
        }
    }
}
