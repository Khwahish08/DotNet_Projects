using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace assetManagementSystem
{
    internal class Hardware: Asset
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int WarrantyYears { get; set; }

        public Hardware(int serial, string name, string manufacturer, int warranty)
            : base(serial)
        {
            Name = name;
            Manufacturer = manufacturer;
            WarrantyYears = warranty;
        }

        public override void Display()
        {
            Console.WriteLine($"{SerialNumber}\t{Name}\t{Manufacturer}\t{WarrantyYears}");
        }
        public override void Displayheader()
        {
            Console.WriteLine("Serial Number\tName\tManufacturer\tWarranty Years");
        }
    }
}
