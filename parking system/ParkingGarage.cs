using parking_system;
using System;
using System.Collections.Generic;
using System.Text;

namespace parking_system
{
     

public class ParkingGarage
    {
        private List<ParkingSlot> slots;
        private List<Vehicle> parkedVehicles;
        private Dictionary<string, ParkingSlot> vehicleSlots;
        private Dictionary<string, ParkingTicket> activeTickets;

        public ParkingGarage()
        {
            vehicleSlots = new Dictionary<string, ParkingSlot>();
            slots = new List<ParkingSlot>();
            parkedVehicles = new List<Vehicle>();
            activeTickets = new Dictionary<string, ParkingTicket>();
        }

        public void ParkVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            
            if (vehicleSlots.ContainsKey(vehicle.LicensePlate))
                throw new InvalidOperationException(
                    "Vehicle is already parked.");

            
            ParkingSlot availableSlot = null;

            foreach (ParkingSlot slot in slots)
            {
                if (slot.Status == SlotStatus.Available &&
                    vehicle.CanFitIn(slot.Type))
                {
                    availableSlot = slot;
                    break;
                }
            }

            
            if (availableSlot == null)
                throw new InvalidOperationException(
                    "No suitable parking slot available.");

            
            availableSlot.Occupy();

            
            parkedVehicles.Add(vehicle);

            
            vehicleSlots.Add(vehicle.LicensePlate, availableSlot);

            
            ParkingTicket ticket = new ParkingTicket(vehicle);
            activeTickets.Add(vehicle.LicensePlate, ticket);
        }

        public decimal ExitVehicle(string licensePlate)
        {
            // Check if the license plate is valid
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("License Plate is required.");

            // Check if the vehicle is parked
            if (!activeTickets.ContainsKey(licensePlate))
                throw new InvalidOperationException(
                    "Vehicle is not parked.");

            // Get the parking ticket
            ParkingTicket ticket = activeTickets[licensePlate];

            // Record the exit time
            ticket.RecordExit();

            // Calculate the parking fee
            decimal fee = ticket.CalculateTotalFee();

            // Get the vehicle's parking slot
            ParkingSlot slot = vehicleSlots[licensePlate];

            // Release the parking slot
            slot.Release();

            // Remove the vehicle from the garage
            parkedVehicles.Remove(ticket.Vehicle);

            // Remove the vehicle's records
            vehicleSlots.Remove(licensePlate);
            activeTickets.Remove(licensePlate);

            return fee;
        }
        public void AddSlot(ParkingSlot slot)
        {
            if (slot == null)
                throw new ArgumentNullException(nameof(slot));

            // Check for duplicate Slot ID
            foreach (ParkingSlot existingSlot in slots)
            {
                if (existingSlot.SlotID == slot.SlotID)
                    throw new InvalidOperationException(
                        "Slot ID already exists.");
            }

            slots.Add(slot);
        }
        public void DisplayParkedVehicles()
        {
            foreach (Vehicle vehicle in parkedVehicles)
            {
                Console.WriteLine(
                    "License Plate: " + vehicle.LicensePlate +
                    " | Brand: " + vehicle.Brand +
                    " | Model: " + vehicle.Model);
            }
        }
        public void DisplaySlots()
        {
            foreach (ParkingSlot slot in slots)
            {
                Console.WriteLine(
                    "Slot ID: " + slot.SlotID +
                    " | Type: " + slot.Type +
                    " | Status: " + slot.Status);
            }
        }

    }
}


