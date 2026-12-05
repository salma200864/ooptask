using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public  class Motorcycle : Vehicle
    {
        public Motorcycle(string licensePlate, string brand, string model)
            : base(licensePlate, brand, model)
        {
        }

        public override decimal CalculateHourlyRate()
        {
            return 10;
        }
        public override bool CanFitIn(SlotType slotType)
        {
            return true;
        }
    }
}
