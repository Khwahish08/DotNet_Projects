using System;
using System.Collections.Generic;
using System.Text;

namespace assetManagementSystem
{
    internal class AssetManager
    {
        List<Book> books = new(); 
        List<SoftwareLicense> softwareLicenses = new(); 
        List<Hardware> hardwareAssets = new();
        int nextSerialNumber = 1; 
        private int GenerateSerial()
        { 
            return nextSerialNumber++; 
        }

        public int AddBook(string name, string author, DateTime publishDate) 
        {
            int serial = GenerateSerial(); 
            books.Add(new Book(serial, name, author, publishDate)); 
            return serial; 
        }

        public int AddSoftwareLicense(string name, string key, DateTime expiry) 
        {
            int serial = GenerateSerial();
            softwareLicenses.Add(new SoftwareLicense(serial, name, key, expiry));
            return serial; 
        }

        public int AddHardware(string name, string manufacturer, int warranty) 
        { 
            int serial = GenerateSerial(); 
            hardwareAssets.Add(new Hardware(serial, name, manufacturer, warranty)); 
            return serial;
        }

        public Asset? Search(int type, int serial)
        {
            if (type == 1) 
            { 
                foreach (Book book in books) 
                { 
                    if (book.SerialNumber == serial) 
                        return book; 
                } 
            } 
            else if (type == 2) 
            {
                foreach (SoftwareLicense software in softwareLicenses) 
                {
                    if (software.SerialNumber == serial) 
                        return software; 
                }
            } 
            else if (type == 3)
            {
                foreach (Hardware hardware in hardwareAssets) 
                {
                    if (hardware.SerialNumber == serial)
                        return hardware; 
                } 
            } 
            return null;
        }

        public bool Delete(int type, int serial) 
        {
            if (type == 1) 
            {
                for (int index = 0; index < books.Count; index++)
                {
                    if (books[index].SerialNumber == serial) 
                    {
                        books.RemoveAt(index);
                        return true; 
                    }
                }
            }
            else if (type == 2) 
            {
                for (int index = 0; index < softwareLicenses.Count; index++) 
                {
                    if (softwareLicenses[index].SerialNumber == serial) 
                    {
                        softwareLicenses.RemoveAt(index); 
                        return true; 
                    } 
                }
            }
            else if (type == 3) 
            {
                for (int index = 0; index < hardwareAssets.Count; index++) 
                {
                    if (hardwareAssets[index].SerialNumber == serial) 
                    {
                        hardwareAssets.RemoveAt(index);
                        return true; 
                    }
                }
            }
            return false;
        }

        public bool ListAllBooks() 
        {
            if (books.Count == 0)
                return false;

            books[0].Displayheader();

            foreach (Book book in books) 
            {
                book.Display(); 
            }
            return true;
        }

        public bool ListAllSoftware()
        {
            if (softwareLicenses.Count == 0)
                return false;

            softwareLicenses[0].Displayheader();

            foreach (SoftwareLicense software in softwareLicenses)
            {
                software.Display();
            }
            return true;
        }

        public bool ListAllHardware()
        {
            if (hardwareAssets.Count == 0)
                return false;

            hardwareAssets[0].Displayheader();

            foreach (Hardware hardware in hardwareAssets)
            {
                hardware.Display();
            }
            return true;
        }

        public bool UpdateBookName(int serial, string name)
        {
            foreach (var book in books)
                if (book.SerialNumber == serial)
                {
                    book.Name = name;
                    return true;
                }
            return false;
        }

        public bool UpdateBookAuthor(int serial, string author)
        {
            foreach (var book in books)
                if (book.SerialNumber == serial)
                {
                    book.Author = author;
                    return true;
                }
            return false;
        }

        public bool UpdateBookPublishDate(int serial, DateTime date)
        {
            foreach (var book in books)
                if (book.SerialNumber == serial)
                {
                    book.PublishDate = date;
                    return true;
                }
            return false;
        }

        public bool UpdateSoftwareName(int serial, string name)
        {
            foreach (var software in softwareLicenses)
                if (software.SerialNumber == serial)
                {
                    software.Name = name;
                    return true;
                }
            return false;
        }

        public bool UpdateSoftwareLicenseKey(int serial, string key)
        {
            foreach (var software in softwareLicenses)
                if (software.SerialNumber == serial)
                {
                    software.LicenseKey = key;
                    return true;
                }
            return false;
        }

        public bool UpdateSoftwareExpiryDate(int serial, DateTime expiry)
        {
            foreach (var software in softwareLicenses)
                if (software.SerialNumber == serial)
                {
                    software.ExpiryDate = expiry;
                    return true;
                }
            return false;
        }


        public bool UpdateHardwareName(int serial, string name)
        {
            foreach (var hardware in hardwareAssets)
                if (hardware.SerialNumber == serial)
                {
                    hardware.Name = name;
                    return true;
                }
            return false;
        }

        public bool UpdateHardwareManufacturer(int serial, string manufacturer)
        {
            foreach (var hardware in hardwareAssets)
                if (hardware.SerialNumber == serial)
                {
                    hardware.Manufacturer = manufacturer;
                    return true;
                }
            return false;
        }

        public bool UpdateHardwareWarranty(int serial, int warrantyYears)
        {
            foreach (var hardware in hardwareAssets)
                if (hardware.SerialNumber == serial)
                {
                    hardware.WarrantyYears = warrantyYears;
                    return true;
                }
            return false;
        }
    }
}
