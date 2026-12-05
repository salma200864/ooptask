using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public abstract class Vehicle : IParkable
    
    {
    public  string LicensePlate{ get; private set;} 
    public  string Brand{ get; private set;} 
     public  string Model{ get; private set;}
        public Vehicle(string licensePlate, string brand, string model)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License Plate is required.");

            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand is required.");

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model is required.");

            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
        }
        public abstract bool CanFitIn(SlotType slotType);

        public abstract decimal CalculateHourlyRate();
    }
}

