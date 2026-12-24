
using System;

public class RentalConfiguration
{
    public decimal DefaultGST { get; private set; }
    public int MaximumRentalDays { get; private set; }

    // Private constructor
    private RentalConfiguration()
    {
        DefaultGST = 18;
        MaximumRentalDays = 30;
    }

    // Static method creates and returns an object
    public static RentalConfiguration CreateConfiguration()
    {
        return new RentalConfiguration();
    }

    public void DisplayConfiguration()
    {
        Console.WriteLine("\n----- Rental Configuration -----");
        Console.WriteLine($"GST: {DefaultGST}%");
        Console.WriteLine($"Maximum Rental Days: {MaximumRentalDays}");
    }
}
