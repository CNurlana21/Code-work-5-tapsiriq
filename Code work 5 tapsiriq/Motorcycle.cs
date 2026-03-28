using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Code_work_5_tapsiriq
{
    internal class Motorcycle:Vehicle
    { public string FuelType { get; set; }
        public int EngineSize {  get; set; }
        public Motorcycle (string brand, string name, int year, string fuelType, int doorCount,
            int enginesize)
            : base(brand, name, year)
        {
            FuelType=fuelType;
            EngineSize = enginesize;


        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Fuel: {FuelType}, Engin: {EngineSize}";
        }
    }
}
