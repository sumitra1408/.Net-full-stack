
using System;

public class Car : Vehicle
{
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    public Car() : this(0, "Default Car", 1000, 5, "Petrol", true)
    {
    }

    public Car(
        int vehicleId,
        string vehicleName,
        decimal rentalPricePerDay,
        int numberOfSeats,
        string fuelType,
        bool isACAvailable)
        : base(vehicleId, vehicleName, rentalPricePerDay)
    {
        NumberOfSeats = numberOfSeats;
        FuelType = fuelType;
        IsACAvailable = isACAvailable;
    }

    public override decimal CalculateRental(int days)
    {
        decimal baseAmount = base.CalculateRental(days);
        decimal insuranceCharge = 500;

        return baseAmount + insuranceCharge;
    }

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();

        Console.WriteLine($"Vehicle Type: Car");
        Console.WriteLine($"Number of Seats: {NumberOfSeats}");
        Console.WriteLine($"Fuel Type: {FuelType}");
        Console.WriteLine($"AC Available: {(IsACAvailable ? "Yes" : "No")}");
    }
}
