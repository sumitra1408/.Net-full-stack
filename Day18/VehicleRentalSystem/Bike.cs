
using System;

public class Bike : Vehicle
{
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public double Mileage { get; set; }

    public Bike() : this(0, "Default Bike", 500, 150, true, 45)
    {
    }

    public Bike(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        int engineCapacity,
        bool helmetAvailable,
        double mileage)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        EngineCapacity = engineCapacity;
        HelmetAvailable = helmetAvailable;
        Mileage = mileage;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal helmetCharge = 100;

        return baseAmount + helmetCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type: Bike");
        Console.WriteLine($"Engine Capacity: {EngineCapacity} CC");
        Console.WriteLine($"Helmet Available: {(HelmetAvailable ? "Yes" : "No")}");
        Console.WriteLine($"Mileage: {Mileage} KM/L");
    }
}
