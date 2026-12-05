using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
      public interface IParkable
    {
        decimal CalculateHourlyRate();

        bool CanFitIn(SlotType slotType);
    }
}
