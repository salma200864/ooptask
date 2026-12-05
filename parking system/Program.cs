namespace parking_system
{
    internal class Program
    {
        static void Main(string[] args)
        {



            {
                static void Main(string[] args)
                {
                    ParkingGarage garage = new ParkingGarage();

                    // Create parking slots
                    garage.AddSlot(new ParkingSlot(1, SlotType.Small));
                    garage.AddSlot(new ParkingSlot(2, SlotType.Medium));
                    garage.AddSlot(new ParkingSlot(3, SlotType.Large));

                    bool running = true;

                    while (running)
                    {
                        Console.WriteLine("\n===== Parking Garage System =====");
                        Console.WriteLine("1. Park Vehicle");
                        Console.WriteLine("2. Exit Vehicle");
                        Console.WriteLine("3. Display Parking Slots");
                        Console.WriteLine("4. Display Parked Vehicles");
                        Console.WriteLine("5. Exit Program");
                        Console.Write("Choose an option: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                Console.WriteLine("\nChoose Vehicle Type:");
                                Console.WriteLine("1. Car");
                                Console.WriteLine("2. Motorcycle");
                                Console.WriteLine("3. Truck");
                                Console.Write("Enter type: ");

                                string type = Console.ReadLine();

                                Console.Write("Enter License Plate: ");
                                string plate = Console.ReadLine();

                                Console.Write("Enter Brand: ");
                                string brand = Console.ReadLine();

                                Console.Write("Enter Model: ");
                                string model = Console.ReadLine();

                                Vehicle vehicle = null;

                                switch (type)
                                {
                                    case "1":
                                        vehicle = new Car(plate, brand, model);
                                        break;

                                    case "2":
                                        vehicle = new Motorcycle(plate, brand, model);
                                        break;

                                    case "3":
                                        vehicle = new Truck(plate, brand, model);
                                        break;

                                    default:
                                        Console.WriteLine("Invalid vehicle type.");
                                        break;
                                }

                                if (vehicle != null)
                                {
                                    try
                                    {
                                        garage.ParkVehicle(vehicle);
                                        Console.WriteLine("Vehicle parked successfully!");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Error: " + ex.Message);
                                    }
                                }

                                break;

                            case "2":
                                Console.Write("Enter License Plate: ");
                                string exitPlate = Console.ReadLine();

                                try
                                {
                                    decimal fee = garage.ExitVehicle(exitPlate);

                                    Console.WriteLine("Vehicle exited successfully!");
                                    Console.WriteLine("Parking Fee: " + fee + " EGP");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Error: " + ex.Message);
                                }

                                break;

                            case "3":
                                garage.DisplaySlots();
                                break;

                            case "4":
                                garage.DisplayParkedVehicles();
                                break;

                            case "5":
                                running = false;
                                Console.WriteLine("Goodbye!");
                                break;

                            default:
                                Console.WriteLine("Invalid choice. Try again.");
                                break;
                        }
                    }
                }
            }
        }
    }
}



            
             

