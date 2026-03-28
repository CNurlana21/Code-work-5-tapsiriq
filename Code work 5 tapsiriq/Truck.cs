using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Code_work_5_tapsiriq
{
    internal class Truck:Vehicle
    {public int LoadCapacity {  get; set; }
         public Truck(string brand, string name, int year, string fuelType, int doorCount,
             int loadCapacity)
            : base(brand, name, year)
        {
            LoadCapacity=loadCapacity;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $", LoadCapacity: {LoadCapacity}";
        }
    }
}
