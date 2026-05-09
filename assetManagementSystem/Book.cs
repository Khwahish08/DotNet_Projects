using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace assetManagementSystem
{
    internal class Book : Asset
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }

        public Book(int serial, string name, string author, DateTime publishDate)
            : base(serial)
        {
            Name = name;
            Author = author;
            PublishDate = publishDate;
        }

        public override void Display()
        {
            Console.WriteLine($"{SerialNumber}\t{Name}\t{Author}\t{PublishDate:dd-MM-yyyy}");
        }
        public override void Displayheader()
        {
            Console.WriteLine("SerialNumber\tName\tAuthor\tPublishDate");
        }
    }
}
