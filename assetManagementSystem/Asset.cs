using System;
using System.Collections.Generic;
using System.Text;

namespace assetManagementSystem
{
    internal abstract class Asset
    {
        public int SerialNumber { get; }

        protected Asset(int serialNumber)
        {
            SerialNumber = serialNumber;
        }
        public abstract void Display();
        public abstract void Displayheader();
    }
}
