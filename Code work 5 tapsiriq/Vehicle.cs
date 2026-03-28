using Microsoft.VisualBasic;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text;

namespace Code_work_5_tapsiriq
{
    internal class Vehicle
    {
      public string Brand {  get; set; }
        public string Name { get; set; }

        private int year;
        public int Year
        {
            get { return year; }
            set
            {
                if (value < 1900)
                
                    Console.WriteLine("Year 1900 den kicik ola bilmez");
                else
                    year = value;
            }
        }
        public Vehicle( string brand,string name, int year)
        {
            Brand = brand;
            Name = name;
            Year = year;
        }
        public virtual string GetInfo()
        {
            return $"Brand: {Brand}, Name: {Name}, Year: {Year}";
        }
    }
}
