using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public  class Car : Vehicle
    {
        
        public Car(string licensePlate, string brand, string model)
        : base(licensePlate, brand, model)
        {
        }


        public override decimal CalculateHourlyRate()
        {
            return 20;
        }
        public override bool CanFitIn(SlotType slotType)
        {
            return slotType == SlotType.Medium ||
                   slotType == SlotType.Large;
        }
    }
}
