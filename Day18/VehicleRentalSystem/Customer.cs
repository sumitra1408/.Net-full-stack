
using System;
using System.Linq;

public class Customer
{
    private string customerPin = "";

    // Auto-implemented properties
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public int Age { get; set; }
    public string City { get; set; } = "";

    // Write-only property
    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 && value.All(char.IsDigit))
            {
                customerPin = value;
                Console.WriteLine("Customer PIN assigned successfully.");
            }
            else
            {
                Console.WriteLine("PIN must contain exactly four digits.");
            }
        }
    }

    public bool VerifyPin(string enteredPin)
    {
        return customerPin == enteredPin;
    }

    public void DisplayCustomerDetails()
    {
        Console.WriteLine("\n----- Customer Details -----");
        Console.WriteLine($"Name: {CustomerName}");
        Console.WriteLine($"Email: {CustomerEmail}");
        Console.WriteLine($"Phone: {PhoneNumber}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"City: {City}");
    }
}
