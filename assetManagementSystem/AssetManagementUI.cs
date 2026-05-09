using System;
using System.Collections.Generic;
using System.Text;

namespace assetManagementSystem
{
    internal class AssetManagementUI
    {
        AssetManager assetManager = new AssetManager(); 
        public void Run() 
        { 
            while (true)
            {
                ShowMenu(); 
                int choice = ReadInt("Enter your choice: "); 
                switch (choice) 
                { 
                    case 1: 
                        AddAsset();
                        break;
                    case 2: 
                        SearchAsset();
                        break;
                    case 3: 
                        UpdateAsset();
                        break; 
                    case 4: 
                        DeleteAsset();
                        break;
                    case 5: 
                        ListAssets(); 
                        break; 
                    case 6: 
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }

        private void ShowMenu() 
        { 
            Console.WriteLine("\n--- Asset Management System ---");
            Console.WriteLine("1. Add an asset");
            Console.WriteLine("2. Search an asset"); 
            Console.WriteLine("3. Update an asset"); 
            Console.WriteLine("4. Delete an asset"); 
            Console.WriteLine("5. List all available assets"); 
            Console.WriteLine("6. Exit");
        }

        private void AddAsset() 
        { 
            int type = ReadInt("Asset Type (1-Book, 2-Software, 3-Hardware): "); 
            if (type < 1 || type > 3)
            {
                Console.WriteLine("Invalid asset type."); 
                return; 
            }
            int serial = -1;
            switch (type) 
            {
                case 1:
                    serial = assetManager.AddBook(ReadString("Name: "), ReadString("Author: "), ReadDate("Publish Date (dd-mm-yyyy): "));
                    break; 
                case 2: 
                    serial = assetManager.AddSoftwareLicense(ReadString("Name: "), ReadString("License Key: "), ReadDate("Expiry Date (dd-mm-yyyy): "));
                    break; 
                case 3: 
                    serial = assetManager.AddHardware(ReadString("Name: "), ReadString("Manufacturer: "), ReadInt("Warranty Years: "));
                    break; 
                default: 
                    Console.WriteLine("Invalid asset type."); 
                    return; 
            }
            Console.WriteLine($"Asset added successfully. Serial number for the asset is: {serial}");
        }

        private void SearchAsset() 
        { 
            int type = ReadInt("Asset Type (1-Book, 2-Software, 3-Hardware): "); 
            if (type < 1 || type > 3) 
            {
                Console.WriteLine("Invalid asset type.");
                return;
            } 
            int serial = ReadInt("Serial Number: "); 
            var asset = assetManager.Search(type, serial);
            if (asset == null)
                Console.WriteLine("Asset not found.");
            else
            {
                asset.Displayheader();
                asset.Display();
            }
        }

        private void UpdateAsset() 
        {
            int type = ReadInt("Asset Type (1-Book, 2-Software, 3-Hardware): ");
            switch (type) 
            {
                case 1:
                    UpdateBook(); 
                    break; 
                case 2:
                    UpdateSoftwareLicense();
                    break; 
                case 3:
                    UpdateHardware();
                    break; 
                default:
                    Console.WriteLine("Invalid Asset type");
                    break; 
            }
        }

        private void UpdateBook()
        {
            int serial = ReadInt("Serial Number (cannot change): ");

            var asset = assetManager.Search(1, serial);
            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                return;
            }

            asset.Displayheader();
            asset.Display();

            Console.WriteLine("\nWhat do you want to update?");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. Author");
            Console.WriteLine("3. Publish Date");

            int choice = ReadInt("Enter choice: ");
            bool updated = false;

            switch (choice)
            {
                case 1:
                    updated = assetManager.UpdateBookName(serial, ReadString("New Name: "));
                    break;
                case 2:
                    updated = assetManager.UpdateBookAuthor(serial, ReadString("New Author: "));
                    break;
                case 3:
                    updated = assetManager.UpdateBookPublishDate(serial, ReadDate("New Publish Date(dd-mm-yyyy): "));
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            Console.WriteLine(updated ? "Asset updated." : "Update failed.");
        }

        private void UpdateSoftwareLicense()
        {
            int serial = ReadInt("Serial Number (cannot change): ");

            var asset = assetManager.Search(2, serial);
            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                return;
            }

            asset.Displayheader();
            asset.Display();

            Console.WriteLine("\nWhat do you want to update?");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. License Key");
            Console.WriteLine("3. Expiry Date");

            int choice = ReadInt("Enter choice: ");
            bool updated = false;

            switch (choice)
            {
                case 1:
                    updated = assetManager.UpdateSoftwareName(serial, ReadString("New Name: "));
                    break;
                case 2:
                    updated = assetManager.UpdateSoftwareLicenseKey(serial, ReadString("New License Key: "));
                    break;
                case 3:
                    updated = assetManager.UpdateSoftwareExpiryDate(serial, ReadDate("New Expiry Date(dd-mm-yyyy): "));
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            Console.WriteLine(updated ? "Asset updated." : "Update failed.");
        }


        private void UpdateHardware()
        {
            int serial = ReadInt("Serial Number (cannot change): ");

            var asset = assetManager.Search(3, serial);
            if (asset == null)
            {
                Console.WriteLine("Asset not found.");
                return;
            }

            asset.Displayheader();
            asset.Display();

            Console.WriteLine("\nWhat do you want to update?");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. Manufacturer");
            Console.WriteLine("3. Warranty Years");

            int choice = ReadInt("Enter choice: ");
            bool updated = false;

            switch (choice)
            {
                case 1:
                    updated = assetManager.UpdateHardwareName(serial, ReadString("New Name: "));
                    break;
                case 2:
                    updated = assetManager.UpdateHardwareManufacturer(serial, ReadString("New Manufacturer: "));
                    break;
                case 3:
                    updated = assetManager.UpdateHardwareWarranty(serial, ReadInt("New Warranty Years: "));
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }
            Console.WriteLine(updated ? "Asset updated." : "Update failed.");
        }


        private void DeleteAsset() 
        { 
            int type = ReadInt("Asset Type (1-Book, 2-Software, 3-Hardware): "); 
            if (type < 1 || type > 3) 
            { Console.WriteLine("Invalid asset type.");
                return;
            }
            int serial = ReadInt("Serial Number: ");
            bool deleted = assetManager.Delete(type, serial);
            Console.WriteLine(deleted ? "Asset deleted." : "Asset not found."); 
        }

        private void ListAssets()
        {
            bool found = false;

            if (assetManager.ListAllBooks())
            {
                Console.WriteLine();
                found = true;
            }

            if (assetManager.ListAllSoftware())
            {
                Console.WriteLine();
                found = true;
            }

            if (assetManager.ListAllHardware())
            {
                Console.WriteLine();
                found = true;
            }

            if (!found)
                Console.WriteLine("No asset found");
        }


        public int ReadInt(string message) 
        { 
            while (true) 
            { 
                Console.Write(message);
                string? input = Console.ReadLine(); 
                if (input != null && int.TryParse(input, out int value)) 
                    return value;
                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }

        public string ReadString(string message) 
        { 
            while (true) 
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) 
                    return input;
                Console.WriteLine("Input cannot be empty. Please try again");
            }
        }

        public DateTime ReadDate(string message) 
        { 
            while (true) 
            { 
                Console.Write(message);
                string? input = Console.ReadLine(); 

                if (input != null && DateTime.TryParse(input, out DateTime date)) 
                    return date;
                Console.WriteLine("Invalid date. Please enter a valid date"); 
            }
        }
    }
}

