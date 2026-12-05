using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public  class ParkingSlot
    {

        

            public int SlotID { get; private set; }

            public SlotType Type { get; private set; }

            public SlotStatus Status { get; private set; }

            public ParkingSlot(int slotID, SlotType type)
            {
                if (slotID <= 0)
                    throw new ArgumentException("Invalid Slot ID.");

                SlotID = slotID;
                Type = type;
                Status = SlotStatus.Available;
            }

            public void Occupy()
            {
                if (Status == SlotStatus.Occupied)
                    throw new InvalidOperationException("Slot is already occupied.");

                Status = SlotStatus.Occupied;
            }

            public void Release()
            {
                if (Status == SlotStatus.Available)
                    throw new InvalidOperationException("Slot is already available.");

                Status = SlotStatus.Available;
            }
        }

    }

