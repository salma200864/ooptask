using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public  class Truck : Vehicle

    {
        public Truck(string licensePlate, string brand, string model)
                : base(licensePlate, brand, model)
        {
        }
        public override decimal CalculateHourlyRate()
        {
            return 40;
        }
        public override bool CanFitIn(SlotType slotType)
        {
            return slotType == SlotType.Large;
        }
    }
}
