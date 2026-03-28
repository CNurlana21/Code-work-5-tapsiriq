using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Code_work_5_tapsiriq
{
    class Car:Vehicle
    {
        public string FuelType {  get; set; }
        public int DoorCount {  get; set; }
      
        public Car(string brand, string name, int year, string fuelType, int doorCount)
            : base(brand, name, year)
        {
            FuelType = fuelType;
            DoorCount=doorCount;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $", Fuel: {FuelType}, Doors: {DoorCount}";
        }
    }
}
