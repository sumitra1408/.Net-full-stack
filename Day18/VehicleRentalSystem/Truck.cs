
using System;

public class Truck : Vehicle
{
    public decimal LoadingCapacity { get; set; }
    public int NumberOfWheels { get; set; }
    public decimal MaximumLoad { get; set; }

    public Truck() : this(0, "Default Truck", 3000, 5, 6, 10)
    {
    }

    public Truck(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        decimal loadingCapacity,
        int numberOfWheels,
        decimal maximumLoad)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        LoadingCapacity = loadingCapacity;
        NumberOfWheels = numberOfWheels;
        MaximumLoad = maximumLoad;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal loadingCharge = 1000;

        return baseAmount + loadingCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine("Vehicle Type: Truck");
        Console.WriteLine($"Loading Capacity: {LoadingCapacity} Tons");
        Console.WriteLine($"Number of Wheels: {NumberOfWheels}");
        Console.WriteLine($"Maximum Load: {MaximumLoad} Tons");
    }
}
