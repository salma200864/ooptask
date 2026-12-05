using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
    public class ParkingTicket
    {
        public Vehicle Vehicle { get; private set; }

        public DateTime EntryTime { get; private set; }

        public DateTime? ExitTime { get; private set; }

        public ParkingTicket(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            Vehicle = vehicle;
            EntryTime = DateTime.Now;
            ExitTime = null;
        }
        public void RecordExit()
        {
            if (ExitTime != null)
                throw new InvalidOperationException(
                    "Vehicle has already exited.");

            ExitTime = DateTime.Now;
        }
        public double CalculateParkingHours()
        {
            if (ExitTime == null)
                throw new InvalidOperationException(
                    "Vehicle has not exited yet.");

            TimeSpan duration = ExitTime.Value - EntryTime;

            return Math.Ceiling(duration.TotalHours);
        }
        public decimal CalculateTotalFee()
        {
            double hours = CalculateParkingHours();

            return (decimal)hours * Vehicle.CalculateHourlyRate();
        }
    }
}
