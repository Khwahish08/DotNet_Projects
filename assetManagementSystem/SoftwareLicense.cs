using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace assetManagementSystem
{
    internal class SoftwareLicense : Asset
    {
        public string Name { get; set; }
        public string LicenseKey { get; set; }
        public DateTime ExpiryDate { get; set; }

        public SoftwareLicense(int serial, string name, string key, DateTime expiry)
            : base(serial)
        {
            Name = name;
            LicenseKey = key;
            ExpiryDate = expiry;
        }

        public override void Display()
        {
            Console.WriteLine($"{SerialNumber}\t{Name}\t{LicenseKey}\t{ExpiryDate:dd-MM-yyyy}");
        }
        public override void Displayheader()
        {
            Console.WriteLine("SerialNumber\tName\tLicenseKey\tExpiryDate");
        }
    }
}
