
using System;

public class Vehicle
{
    // Instance fields
    private int vehicleId;
    public string vehicleName;
    public string registrationNumber = string.Empty;
    private decimal rentalPricePerDay;
    public bool isAvailable;

    // Static fields
    public static string companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    // Constant fields
    public const decimal GST_RATE = 18;
    public const int MAX_RENTAL_DAYS = 30;

    // Readonly field
    public readonly DateTime registrationDate;

    private static int copyId = 9000;

    // Auto-implemented properties
    public string VehicleName { get; set; } = "";
    public string VehicleColor { get; set; } = "";

    // Read-only property
    public int VehicleId
    {
        get { return vehicleId; }
    }

    // Read-write property
    public decimal RentalPricePerDay
    {
        get { return rentalPricePerDay; }
        set
        {
            if (value > 0)
            {
                rentalPricePerDay = value;
            }
            else
            {
                Console.WriteLine("Rental price must be greater than zero.");
            }
        }
    }

    // Init-only property
    public string RegistrationNumber { get; init; } = "";

    // Computed properties
    public int RentalDays { get; set; } = 1;

    public decimal TotalRentalAmount =>
        RentalPricePerDay * RentalDays;

    public decimal GSTAmount =>
        TotalRentalAmount * GST_RATE / 100;

    // Static constructor
    static Vehicle()
    {
        companyName = "Smart Wheels Rental Company";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0;

        Console.WriteLine("Vehicle class initialized.");
    }

    // Parameterless constructor
    public Vehicle() : this(0, "Default Vehicle", 500)
    {
        Console.WriteLine("Parameterless constructor executed.");
    }

    // Two-parameter constructor
    public Vehicle(int vehicleId, string vehicleName)
        : this(vehicleId, vehicleName, 500)
    {
        Console.WriteLine("Two-parameter constructor executed.");
    }

    // Parameterized constructor
    public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.vehicleName = vehicleName;
        this.VehicleName = vehicleName;

        this.RentalPricePerDay = rentalPricePerDay;

        this.isAvailable = true;
        this.registrationDate = DateTime.Now;

        totalVehicles++;

        Console.WriteLine("Three-parameter constructor executed.");
    }

    // Copy constructor
    public Vehicle(Vehicle existingVehicle)
        : this(++copyId, existingVehicle.vehicleName,
               existingVehicle.rentalPricePerDay)
    {
        this.VehicleColor = existingVehicle.VehicleColor;
        this.RegistrationNumber = "COPY" + copyId;
        this.registrationNumber = this.RegistrationNumber;

        Console.WriteLine("Copy constructor executed.");
    }

    // Static method
    public static void DisplayCompanyDetails()
    {
        Console.WriteLine("\n----- Company Details -----");
        Console.WriteLine($"Company: {companyName}");
        Console.WriteLine($"GST Rate: {GST_RATE}%");
        Console.WriteLine($"Maximum Rental Days: {MAX_RENTAL_DAYS}");
    }

    public static void DisplayStatistics()
    {
        Console.WriteLine("\n----- Company Statistics -----");
        Console.WriteLine($"Total Vehicles: {totalVehicles}");
        Console.WriteLine($"Total Bookings: {totalBookings}");
        Console.WriteLine($"Total Revenue: Rs. {totalRevenue:F2}");
    }

    public static decimal CalculateGST(decimal amount)
    {
        return amount * GST_RATE / 100;
    }

    public static bool ValidateRentalDays(int days)
    {
        return days > 0 && days <= MAX_RENTAL_DAYS;
    }

    // Non-static method
    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine("\n----- Vehicle Details -----");
        Console.WriteLine($"Vehicle ID: {VehicleId}");
        Console.WriteLine($"Vehicle Name: {VehicleName}");
        Console.WriteLine($"Registration Number: {RegistrationNumber}");
        Console.WriteLine($"Rental Price/Day: Rs. {RentalPricePerDay}");
        Console.WriteLine($"Color: {VehicleColor}");
        Console.WriteLine($"Registration Date: {registrationDate}");
        Console.WriteLine($"Availability: {(isAvailable ? "Available" : "Rented")}");
    }

    public void RentVehicle()
    {
        if (isAvailable)
        {
            isAvailable = false;
            Console.WriteLine("Vehicle rented successfully.");
        }
        else
        {
            Console.WriteLine("Vehicle is not available.");
        }
    }

    public void ReturnVehicle()
    {
        isAvailable = true;
        Console.WriteLine("Vehicle returned successfully.");
    }

    // Virtual method
    public virtual decimal CalculateRental(int days)
    {
        return RentalPricePerDay * days;
    }

    public void UpdateRentalPrice(decimal price)
    {
        RentalPricePerDay = price;
    }
}
