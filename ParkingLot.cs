using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parking_System
{
    public class ParkingLot
    {
        private List<Vehicle> ParkedVehiclesList = new List<Vehicle>(); //for iteration and listing
        private Dictionary<string,Vehicle> ParkedVehiclesDict= new Dictionary<string, Vehicle> (); //for search

        public void AddVehicle (Vehicle v) 
        {
            ParkedVehiclesList.Add(v);
            ParkedVehiclesDict[v.GetLicensePlate()]= v;
        }
        public void RemoveVehicle(string licensePlate) 
        {
            if (ParkedVehiclesDict.TryGetValue(licensePlate, out Vehicle vehicle))
            {
          
                if (vehicle is IPrintable printable) 
                {
                    printable.PrintReciept();
                }
                ParkedVehiclesList.Remove(vehicle);
                ParkedVehiclesDict.Remove(licensePlate);


            }
            else
            {
                Console.WriteLine("Invalid Licinse Plate!!");
            }
        
        }
        public void ListAllVehicles()
        {
            foreach (Vehicle v in ParkedVehiclesList) 
            {
                v.PrintVehicleInfo();
            }
        }
    }
}
