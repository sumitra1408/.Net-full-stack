
using System;
using System.Collections.Generic;

public class RentalService
{
    public List<Vehicle> Vehicles = new List<Vehicle>();
    public List<Customer> Customers = new List<Customer>();
    public List<Rental> BookingHistory = new List<Rental>();

    private int nextBookingId = 1001;

    // Add vehicle
    public void AddVehicle(Vehicle vehicle)
    {
        foreach (Vehicle existing in Vehicles)
        {
            if (existing.VehicleId == vehicle.VehicleId)
            {
                Console.WriteLine("Vehicle ID already exists.");
                Vehicle.totalVehicles--;
                return;
            }
        }

        Vehicles.Add(vehicle);
        Console.WriteLine("Vehicle added successfully!");
    }

    // Register customer using named arguments
    public void RegisterCustomer(
        string customerName,
        string email,
        string phoneNumber,
        int age,
        string city)
    {
        Customer customer = new Customer();

        customer.CustomerName = customerName;
        customer.CustomerEmail = email;
        customer.PhoneNumber = phoneNumber;
        customer.Age = age;
        customer.City = city;

        Console.Write("Create a four-digit customer PIN: ");
        customer.CustomerPin = Console.ReadLine() ?? "";

        Customers.Add(customer);

        Console.WriteLine("Customer registered successfully!");
    }

    // Find customer
    public Customer? FindCustomer(string customerName)
    {
        foreach (Customer customer in Customers)
        {
            if (customer.CustomerName.Equals(
                customerName,
                StringComparison.OrdinalIgnoreCase))
            {
                return customer;
            }
        }

        return null;
    }

    // Find vehicle by ID
    public Vehicle? FindVehicle(int vehicleId)
    {
        foreach (Vehicle vehicle in Vehicles)
        {
            if (vehicle.VehicleId == vehicleId)
            {
                return vehicle;
            }
        }

        return null;
    }

    // Method overloading: CalculateBill
    public decimal CalculateBill(decimal price)
    {
        return price;
    }

    public decimal CalculateBill(decimal price, int days)
    {
        return price * days;
    }

    public decimal CalculateBill(
        decimal price,
        int days,
        decimal discount)
    {
        decimal amount = price * days;
        return amount - (amount * discount / 100);
    }

    // Method overloading: SearchVehicle
    public Vehicle? SearchVehicle(int vehicleId)
    {
        return FindVehicle(vehicleId);
    }

    public Vehicle? SearchVehicle(string vehicleName)
    {
        foreach (Vehicle vehicle in Vehicles)
        {
            if (vehicle.VehicleName.Equals(
                vehicleName,
                StringComparison.OrdinalIgnoreCase))
            {
                return vehicle;
            }
        }

        return null;
    }

    public Vehicle? SearchVehicle(decimal maximumRentalPrice)
    {
        foreach (Vehicle vehicle in Vehicles)
        {
            if (vehicle.RentalPricePerDay <= maximumRentalPrice)
            {
                return vehicle;
            }
        }

        return null;
    }

    // Method overloading: DisplayBooking
    public void DisplayBooking(int bookingId, string customerName)
    {
        Console.WriteLine(
            $"Booking ID: {bookingId}, Customer: {customerName}");
    }

    public void DisplayBooking(string customerName, int bookingId)
    {
        Console.WriteLine(
            $"Customer: {customerName}, Booking ID: {bookingId}");
    }

    // Static method overloading
    public static decimal CalculateServiceFee(decimal amount)
    {
        return amount * 0.02m;
    }

    public static decimal CalculateServiceFee(
        decimal amount,
        int days)
    {
        return amount * 0.02m * days;
    }

    // in parameter
    public void DisplayRentalPrice(in decimal rentalPrice)
    {
        Console.WriteLine($"Rental Price Per Day: Rs. {rentalPrice}");

        // rentalPrice = 500; // Not allowed: in parameter is read-only.
    }

    // params parameter
    public decimal CalculateTotalAdditionalCharges(
        params decimal[] charges)
    {
        decimal total = 0;

        foreach (decimal charge in charges)
        {
            total += charge;
        }

        return total;
    }

    // out parameter
    public void CalculateRentalBill(
        decimal rentalPrice,
        int rentalDays,
        out decimal baseRentalAmount,
        out decimal gstAmount,
        out decimal finalRentalAmount)
    {
        baseRentalAmount = rentalPrice * rentalDays;

        gstAmount = Vehicle.CalculateGST(baseRentalAmount);

        finalRentalAmount = baseRentalAmount + gstAmount;
    }

    // Optional parameters
    public void BookVehicle(
        int vehicleId,
        string customerName,
        int rentalDays = 1,
        bool insuranceRequired = false,
        decimal discountPercentage = 0)
    {
        Vehicle? vehicle = FindVehicle(vehicleId);
        Customer? customer = FindCustomer(customerName);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found.");
            return;
        }

        if (customer == null)
        {
            Console.WriteLine("Customer not found. Register the customer first.");
            return;
        }

        if (!vehicle.isAvailable)
        {
            Console.WriteLine("Vehicle is already rented.");
            return;
        }

        if (!Vehicle.ValidateRentalDays(rentalDays))
        {
            Console.WriteLine("Rental days must be between 1 and 30.");
            return;
        }

        if (discountPercentage < 0 || discountPercentage > 100)
        {
            Console.WriteLine("Discount must be between 0 and 100.");
            return;
        }

        // Base amount
        decimal baseAmount =
            vehicle.RentalPricePerDay * rentalDays;

        // Vehicle-specific fixed charge through overriding
        decimal vehicleCharge =
            vehicle.CalculateRental(rentalDays) - baseAmount;

        // Optional insurance charge
        decimal insuranceCharge =
            insuranceRequired ? 500m : 0m;

        decimal additionalCharges =
            vehicleCharge + insuranceCharge;

        Rental rental = new Rental(
            nextBookingId++,
            vehicle,
            customer,
            rentalDays,
            baseAmount,
            additionalCharges,
            discountPercentage
        );

        vehicle.RentalDays = rentalDays;
        vehicle.RentVehicle();

        BookingHistory.Add(rental);

        Vehicle.totalBookings++;
        Vehicle.totalRevenue += rental.TotalRentalAmount;

        rental.DisplayInvoice();
    }

    // Return vehicle
    public void ReturnVehicle(int bookingId)
    {
        foreach (Rental rental in BookingHistory)
        {
            if (rental.BookingId == bookingId && !rental.IsReturned)
            {
                rental.BookedVehicle.ReturnVehicle();
                rental.IsReturned = true;
                return;
            }
        }

        Console.WriteLine("Active booking not found.");
    }

    // Display all vehicles
    public void DisplayAllVehicles()
    {
        if (Vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles available.");
            return;
        }

        foreach (Vehicle vehicle in Vehicles)
        {
            vehicle.DisplayVehicleDetails();
        }
    }

    // Display available vehicles
    public void DisplayAvailableVehicles()
    {
        foreach (Vehicle vehicle in Vehicles)
        {
            if (vehicle.isAvailable)
            {
                vehicle.DisplayVehicleDetails();
            }
        }
    }

    // Display booking history
    public void DisplayBookingHistory()
    {
        if (BookingHistory.Count == 0)
        {
            Console.WriteLine("No booking history available.");
            return;
        }

        foreach (Rental rental in BookingHistory)
        {
            rental.DisplayInvoice();

            Console.WriteLine(
                $"Returned: {(rental.IsReturned ? "Yes" : "No")}");
        }
    }

    // Demonstrate optional parameter calls
    public void DemonstrateOptionalParameters()
    {
        // Required parameters only
        BookVehicle(-1, "Demo Customer");

        // All parameters
        BookVehicle(
            -1,
            "Demo Customer",
            5,
            true,
            10
        );

        // Named optional arguments
        BookVehicle(
            vehicleId: -1,
            customerName: "Demo Customer",
            rentalDays: 3,
            discountPercentage: 5
        );
    }

    // Demonstrate params
    public void DemonstrateParams()
    {
        Console.WriteLine("\n----- Params Demonstration -----");

        Console.WriteLine(
            $"Zero arguments: Rs. {CalculateTotalAdditionalCharges()}");

        Console.WriteLine(
            $"Two arguments: Rs. {CalculateTotalAdditionalCharges(100, 500)}");

        Console.WriteLine(
            $"Three arguments: Rs. {CalculateTotalAdditionalCharges(100, 500, 200)}");

        Console.WriteLine(
            $"Five arguments: Rs. {CalculateTotalAdditionalCharges(100, 500, 200, 300, 400)}");
    }

    // Demonstrate method overloading
    public void DemonstrateOverloading()
    {
        Console.WriteLine("\n----- CalculateBill Overloading -----");

        Console.WriteLine(CalculateBill(1000));
        Console.WriteLine(CalculateBill(1000, 5));
        Console.WriteLine(CalculateBill(1000, 5, 10));

        Console.WriteLine("\n----- DisplayBooking Overloading -----");

        DisplayBooking(1001, "Ravi Kumar");
        DisplayBooking("Ravi Kumar", 1001);

        Console.WriteLine("\n----- Static Method Overloading -----");

        Console.WriteLine(CalculateServiceFee(5000));
        Console.WriteLine(CalculateServiceFee(5000, 3));
    }

    // Display a bill using out parameters
    public void DemonstrateOutParameter()
    {
        CalculateRentalBill(
            1000,
            5,
            out decimal baseAmount,
            out decimal gst,
            out decimal finalAmount
        );

        Console.WriteLine("\n----- Out Parameter Demonstration -----");
        Console.WriteLine($"Base Rental: Rs. {baseAmount}");
        Console.WriteLine($"GST: Rs. {gst}");
        Console.WriteLine($"Final Rental: Rs. {finalAmount}");
    }
}
