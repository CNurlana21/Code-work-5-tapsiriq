using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Code_work_5_tapsiriq
{
    internal class Garage
    {
        private List<Vehicle> vehicle = new List<Vehicle>();
        public void AddVehicle(Vehicle v)
        {
            vehicle.Add(v);
        }
        public void ShowAllVehicles()
        {
            foreach (var v in vehicle)
            {
                Console.WriteLine(v.GetInfo());
            }
        }
    }
}

