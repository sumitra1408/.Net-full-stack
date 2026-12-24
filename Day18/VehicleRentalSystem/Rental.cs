
using System;

public class Rental
{
    public int BookingId { get; set; }
    public Vehicle BookedVehicle { get; set; }
    public Customer BookedCustomer { get; set; }
    public int RentalDays { get; set; }
    public decimal BaseRentalAmount { get; set; }
    public decimal ExtraCharges { get; set; }
    public decimal DiscountPercentage { get; set; }
    public bool IsReturned { get; set; }

    public decimal Subtotal =>
        BaseRentalAmount + ExtraCharges;

    public decimal DiscountAmount =>
        Subtotal * DiscountPercentage / 100;

    public decimal TaxableAmount =>
        Subtotal - DiscountAmount;

    public decimal GSTAmount =>
        TaxableAmount * Vehicle.GST_RATE / 100;

    public decimal TotalRentalAmount =>
        TaxableAmount + GSTAmount;

    public Rental(
        int bookingId,
        Vehicle vehicle,
        Customer customer,
        int rentalDays,
        decimal baseRentalAmount,
        decimal extraCharges,
        decimal discountPercentage)
    {
        BookingId = bookingId;
        BookedVehicle = vehicle;
        BookedCustomer = customer;
        RentalDays = rentalDays;
        BaseRentalAmount = baseRentalAmount;
        ExtraCharges = extraCharges;
        DiscountPercentage = discountPercentage;
        IsReturned = false;
    }

    public void DisplayInvoice()
    {
        Console.WriteLine("\n========== RENTAL INVOICE ==========");

        Console.WriteLine($"Booking ID: {BookingId}");
        Console.WriteLine($"Customer Name: {BookedCustomer.CustomerName}");
        Console.WriteLine($"Vehicle Name: {BookedVehicle.VehicleName}");
        Console.WriteLine($"Rental Days: {RentalDays}");

        Console.WriteLine("------------------------------------");
        Console.WriteLine($"Base Rental Amount: Rs. {BaseRentalAmount:F2}");
        Console.WriteLine($"Additional Charges: Rs. {ExtraCharges:F2}");
        Console.WriteLine($"Subtotal: Rs. {Subtotal:F2}");
        Console.WriteLine($"Discount ({DiscountPercentage}%): Rs. {DiscountAmount:F2}");
        Console.WriteLine($"Taxable Amount: Rs. {TaxableAmount:F2}");
        Console.WriteLine($"GST (18%): Rs. {GSTAmount:F2}");

        Console.WriteLine("------------------------------------");
        Console.WriteLine($"Final Rental Amount: Rs. {TotalRentalAmount:F2}");
        Console.WriteLine("Vehicle Booked Successfully!");
    }
}
