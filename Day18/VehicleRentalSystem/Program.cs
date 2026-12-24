
using System;

public class Program
{
    public static void Main(string[] args)
    {
        RentalService service = new RentalService();

        // Private constructor demonstration
        RentalConfiguration configuration =
            RentalConfiguration.CreateConfiguration();

        configuration.DisplayConfiguration();

        // Display company details
        Vehicle.DisplayCompanyDetails();

        // Demonstrate constructor types
        DemonstrateConstructors();

        // Create at least two Cars
        Car car1 = new Car(
            101, "Hyundai Creta", 1500, 5, "Petrol", true)
        {
            VehicleColor = "White",
            RegistrationNumber = "AP39AB1234"
        };

        Car car2 = new Car(
            102, "Tata Nexon", 1800, 5, "Diesel", true)
        {
            VehicleColor = "Black",
            RegistrationNumber = "AP39CD5678"
        };

        // Create at least two Bikes
        Bike bike1 = new Bike(
            201, "Royal Enfield", 500, 350, true, 35)
        {
            VehicleColor = "Black",
            RegistrationNumber = "AP39EF1234"
        };

        Bike bike2 = new Bike(
            202, "Honda Shine", 400, 125, true, 55)
        {
            VehicleColor = "Red",
            RegistrationNumber = "AP39GH5678"
        };

        // Create at least two Trucks
        Truck truck1 = new Truck(
            301, "Tata Truck", 3000, 5, 6, 10)
        {
            VehicleColor = "Blue",
            RegistrationNumber = "AP39IJ1234"
        };

        Truck truck2 = new Truck(
            302, "Ashok Leyland", 3500, 8, 10, 15)
        {
            VehicleColor = "White",
            RegistrationNumber = "AP39KL5678"
        };

        // Add all vehicles
        service.AddVehicle(car1);
        service.AddVehicle(car2);
        service.AddVehicle(bike1);
        service.AddVehicle(bike2);
        service.AddVehicle(truck1);
        service.AddVehicle(truck2);

        Console.WriteLine(
            $"\nTotal vehicles created: {Vehicle.totalVehicles}");

        // Add sample customer
        Customer sampleCustomer = new Customer
        {
            CustomerName = "Ravi Kumar",
            CustomerEmail = "ravi@gmail.com",
            PhoneNumber = "9876543210",
            Age = 25,
            City = "Gudlavalleru"
        };

        sampleCustomer.CustomerPin = "1234";

        service.Customers.Add(sampleCustomer);

        // Demonstrate parameter concepts
        service.DemonstrateParams();
        service.DemonstrateOutParameter();
        service.DemonstrateOverloading();

        // Demonstrate type casting and polymorphism
        DemonstrateTypeCasting(service);

        int choice;

        do
        {
            Console.WriteLine(
                "\n========================================");

            Console.WriteLine("      VEHICLE RENTAL MANAGEMENT");

            Console.WriteLine(
                "========================================");

            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Rental Bill");
            Console.WriteLine("9. Display Booking History");
            Console.WriteLine("10. Display Company Statistics");
            Console.WriteLine("11. Exit");

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                choice = 0;
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddVehicle(service);
                    break;

                case 2:
                    service.DisplayAllVehicles();
                    break;

                case 3:
                    service.DisplayAvailableVehicles();
                    break;

                case 4:
                    RegisterCustomer(service);
                    break;

                case 5:
                    SearchVehicle(service);
                    break;

                case 6:
                    BookVehicle(service);
                    break;

                case 7:
                    ReturnVehicle(service);
                    break;

                case 8:
                    CalculateBill(service);
                    break;

                case 9:
                    service.DisplayBookingHistory();
                    break;

                case 10:
                    Vehicle.DisplayStatistics();
                    break;

                case 11:
                    Console.WriteLine(
                        "Thank you for using Vehicle Rental Management System!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

        } while (choice != 11);
    }

    // Demonstrate constructors
    public static void DemonstrateConstructors()
    {
        Console.WriteLine("\n----- Constructor Demonstration -----");

        Vehicle first = new Vehicle();

        Vehicle second = new Vehicle(
            999, "Constructor Demo");

        Vehicle copied = new Vehicle(second);

        Console.WriteLine(
            $"Original Vehicle ID: {second.VehicleId}");

        Console.WriteLine(
            $"Copied Vehicle ID: {copied.VehicleId}");
    }

    // Add vehicle
    public static void AddVehicle(RentalService service)
    {
        Console.WriteLine("\nSelect Vehicle Type:");
        Console.WriteLine("1. Car");
        Console.WriteLine("2. Bike");
        Console.WriteLine("3. Truck");

        Console.Write("Enter choice: ");

        if (!int.TryParse(Console.ReadLine(), out int type) ||
            type < 1 || type > 3)
        {
            Console.WriteLine("Invalid vehicle type.");
            return;
        }

        Console.Write("Enter Vehicle ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid vehicle ID.");
            return;
        }

        if (service.FindVehicle(id) != null)
        {
            Console.WriteLine("Vehicle ID already exists.");
            return;
        }

        Console.Write("Enter Vehicle Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Rental Price Per Day: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
            price <= 0)
        {
            Console.WriteLine("Invalid rental price.");
            return;
        }

        Console.Write("Enter Registration Number: ");
        string registration = Console.ReadLine() ?? "";

        Console.Write("Enter Vehicle Color: ");
        string color = Console.ReadLine() ?? "";

        Vehicle? vehicle = null;

        switch (type)
        {
            case 1:
            {
                Console.Write("Enter Number of Seats: ");

                if (!int.TryParse(Console.ReadLine(), out int seats))
                    return;

                Console.Write("Enter Fuel Type: ");
                string fuel = Console.ReadLine() ?? "";

                Console.Write("Is AC Available? (true/false): ");

                if (!bool.TryParse(Console.ReadLine(), out bool ac))
                    return;

                vehicle = new Car(
                    id, name, price, seats, fuel, ac)
                {
                    RegistrationNumber = registration,
                    VehicleColor = color
                };

                break;
            }

            case 2:
            {
                Console.Write("Enter Engine Capacity: ");

                if (!int.TryParse(Console.ReadLine(), out int engine))
                    return;

                Console.Write("Is Helmet Available? (true/false): ");

                if (!bool.TryParse(Console.ReadLine(), out bool helmet))
                    return;

                Console.Write("Enter Mileage: ");

                if (!double.TryParse(Console.ReadLine(), out double mileage))
                    return;

                vehicle = new Bike(
                    id, name, price, engine, helmet, mileage)
                {
                    RegistrationNumber = registration,
                    VehicleColor = color
                };

                break;
            }

            case 3:
            {
                Console.Write("Enter Loading Capacity: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal capacity))
                    return;

                Console.Write("Enter Number of Wheels: ");

                if (!int.TryParse(Console.ReadLine(), out int wheels))
                    return;

                Console.Write("Enter Maximum Load: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal load))
                    return;

                vehicle = new Truck(
                    id, name, price, capacity, wheels, load)
                {
                    RegistrationNumber = registration,
                    VehicleColor = color
                };

                break;
            }
        }

        if (vehicle != null)
        {
            service.AddVehicle(vehicle);
        }
    }

    // Register customer using named arguments
    public static void RegisterCustomer(RentalService service)
    {
        Console.Write("Enter customer name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Enter phone number: ");
        string phone = Console.ReadLine() ?? "";

        Console.Write("Enter age: ");

        if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
        {
            Console.WriteLine("Invalid age.");
            return;
        }

        Console.Write("Enter city: ");
        string city = Console.ReadLine() ?? "";

        service.RegisterCustomer(
            customerName: name,
            email: email,
            phoneNumber: phone,
            age: age,
            city: city
        );

        Console.WriteLine(
            "Customer registration completed using named arguments.");
    }

    // Search vehicle
    public static void SearchVehicle(RentalService service)
    {
        Console.WriteLine("\n----- Search Vehicle -----");
        Console.WriteLine("1. Search by ID");
        Console.WriteLine("2. Search by Name");
        Console.WriteLine("3. Search by Maximum Rental Price");

        Console.Write("Enter choice: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        switch (choice)
        {
            case 1:
                Console.Write("Enter Vehicle ID: ");

                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    service.SearchVehicle(id);
                }
                else
                {
                    Console.WriteLine("Invalid vehicle ID.");
                }
                break;

            case 2:
                Console.Write("Enter Vehicle Name: ");
                string name = Console.ReadLine() ?? "";

                service.SearchVehicle(name);
                break;

            case 3:
                Console.Write("Enter Maximum Rental Price: ");

                if (decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    service.SearchVehicle(price);
                }
                else
                {
                    Console.WriteLine("Invalid price.");
                }
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }

    // Book vehicle
    public static void BookVehicle(RentalService service)
    {
        Console.Write("Enter vehicle ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Console.Write("Enter customer name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter rental days: ");

        if (!int.TryParse(Console.ReadLine(), out int days))
            return;

        Console.Write("Insurance required? (true/false): ");

        if (!bool.TryParse(Console.ReadLine(), out bool insurance))
            return;

        Console.Write("Enter discount percentage: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal discount))
            return;

        service.BookVehicle(
            vehicleId: id,
            customerName: name,
            rentalDays: days,
            insuranceRequired: insurance,
            discountPercentage: discount
        );
    }

    // Return vehicle
    public static void ReturnVehicle(RentalService service)
    {
        Console.Write("Enter booking ID: ");

        if (int.TryParse(Console.ReadLine(), out int bookingId))
        {
            service.ReturnVehicle(bookingId);
        }
        else
        {
            Console.WriteLine("Invalid booking ID.");
        }
    }

    // Calculate rental bill using out parameters
    public static void CalculateBill(RentalService service)
    {
        Console.Write("Enter rental price per day: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
            price <= 0)
        {
            Console.WriteLine("Invalid rental price.");
            return;
        }

        Console.Write("Enter rental days: ");

        if (!int.TryParse(Console.ReadLine(), out int days) ||
            !Vehicle.ValidateRentalDays(days))
        {
            Console.WriteLine("Invalid rental days.");
            return;
        }

        service.CalculateRentalBill(
            price,
            days,
            out decimal baseAmount,
            out decimal gst,
            out decimal finalAmount
        );

        Console.WriteLine("\n----- Rental Bill -----");
        Console.WriteLine($"Base Amount: Rs. {baseAmount}");
        Console.WriteLine($"GST: Rs. {gst}");
        Console.WriteLine($"Final Amount: Rs. {finalAmount}");
    }

    // Demonstrate implicit, explicit casting and polymorphism
    public static void DemonstrateTypeCasting(RentalService service)
    {
        Console.WriteLine("\n----- Implicit Type Casting -----");

        byte smallNumber = 10;
        int integerNumber = smallNumber;

        int number = 100;
        long longNumber = number;
        double doubleNumber = number;

        char character = 'A';
        int characterValue = character;

        Console.WriteLine($"Byte: {smallNumber}, Int: {integerNumber}");
        Console.WriteLine($"Int: {number}, Long: {longNumber}");
        Console.WriteLine($"Int: {number}, Double: {doubleNumber}");
        Console.WriteLine($"Char: {character}, Int: {characterValue}");

        Console.WriteLine("\n----- Explicit Type Casting -----");

        double decimalNumber = 25.75;
        int convertedDouble = (int)decimalNumber;

        decimal money = 1500.90m;
        int convertedMoney = (int)money;

        long largeNumber = 50000;
        int convertedLong = (int)largeNumber;

        int charNumber = 65;
        char convertedChar = (char)charNumber;

        Console.WriteLine(
            $"Double: {decimalNumber}, Int: {convertedDouble}");

        Console.WriteLine(
            $"Decimal: {money}, Int: {convertedMoney}");

        Console.WriteLine(
            $"Long: {largeNumber}, Int: {convertedLong}");

        Console.WriteLine(
            $"Int: {charNumber}, Char: {convertedChar}");

        Console.WriteLine("\n----- Upcasting and Runtime Polymorphism -----");

        foreach (Vehicle vehicle in service.Vehicles)
        {
            Vehicle vehicleReference = vehicle;

            vehicleReference.DisplayVehicleDetails();

            Console.WriteLine(
                $"Rental for 2 days: Rs. {vehicleReference.CalculateRental(2)}");
        }

        Console.WriteLine("\n----- Downcasting -----");

        foreach (Vehicle vehicle in service.Vehicles)
        {
            if (vehicle is Car car)
            {
                Console.WriteLine(
                    $"Car seats: {car.NumberOfSeats}");
            }
            else if (vehicle is Bike bike)
            {
                Console.WriteLine(
                    $"Bike engine: {bike.EngineCapacity} CC");
            }
            else if (vehicle is Truck truck)
            {
                Console.WriteLine(
                    $"Truck wheels: {truck.NumberOfWheels}");
            }
        }

        Console.WriteLine("\n----- in Parameter Demonstration -----");

        decimal rentalPrice = 1500;

        service.DisplayRentalPrice(in rentalPrice);
    }
}
