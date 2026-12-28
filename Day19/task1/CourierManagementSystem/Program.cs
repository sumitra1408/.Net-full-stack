
using CourierManagement.Utilities;
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Exceptions;

ShipmentService shipmentService = new ShipmentService();
DeliveryService deliveryService = new DeliveryService();

bool running = true;

while (running)
{
    Console.WriteLine("\n===== COURIER MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Shipment");
    Console.WriteLine("2. View All Shipments");
    Console.WriteLine("3. Search Shipment");
    Console.WriteLine("4. Update Shipment Status");
    Console.WriteLine("5. Delete Shipment");
    Console.WriteLine("6. Calculate Shipment Bill");
    Console.WriteLine("7. Shipment Statistics");
    Console.WriteLine("8. Exit");

    int choice = InputHelper.GetInt("Enter your choice: ");

    try
    {
        switch (choice)
        {
            // 1. Add Shipment
            case 1:
                Console.WriteLine("\n--- Add Shipment ---");

                Console.WriteLine("1. Normal Shipment");
                Console.WriteLine("2. Domestic Shipment");
                Console.WriteLine("3. International Shipment");
                Console.WriteLine("4. Express Shipment");

                int type = InputHelper.GetInt("Select shipment type: ");

                if (type < 1 || type > 4)
                {
                    Console.WriteLine("Invalid shipment type.");
                    break;
                }

                string id = InputHelper.GetString("Enter Shipment ID: ");
                string sender = InputHelper.GetString("Enter Sender Name: ");
                string receiver = InputHelper.GetString("Enter Receiver Name: ");
                string source = InputHelper.GetString("Enter Source: ");
                string destination = InputHelper.GetString("Enter Destination: ");

                double weight = (double)InputHelper.GetDecimal("Enter Weight (kg): ");

                Shipment? shipment = null;

                switch (type)
                {
                    case 1:
                        shipment = new Shipment(
                            id, sender, receiver,
                            source, destination, weight);
                        break;

                    case 2:
                        double distance = (double)InputHelper.GetDecimal("Enter Distance (km): ");
                        string state = InputHelper.GetString("Enter State: ");

                        shipment = new DomesticShipment(
                            id, sender, receiver,
                            source, destination, weight,
                            distance, state);
                        break;

                    case 3:
                        shipment = new InternationalShipment(
                            id, sender, receiver,
                            source, destination, weight);
                        break;

                    case 4:
                        double expressDistance = (double)InputHelper.GetDecimal("Enter Distance (km): ");
                        string expressState = InputHelper.GetString("Enter State: ");
                        string priority = InputHelper.GetString("Enter Priority Level: ");
                        int hours = InputHelper.GetInt("Enter Expected Delivery Hours: ");

                        shipment = new ExpressShipment(
                            id, sender, receiver,
                            source, destination, weight,
                            expressDistance, expressState,
                            priority, hours);
                        break;
                }

                if (shipment != null)
                {
                    shipmentService.AddShipment(shipment);
                }

                break;

            // 2. View All Shipments
            case 2:
                Console.WriteLine("\n--- All Shipments ---");

                shipmentService.ViewAllShipments();

                break;

            // 3. Search Shipment
            case 3:
                Console.WriteLine("\n--- Search Shipment ---");

                string searchId = InputHelper.GetString("Enter Shipment ID: ");

                Shipment foundShipment =
                    shipmentService.GetShipmentById(searchId);

                foundShipment.DisplayShipmentDetails();

                break;

            // 4. Update Shipment Status
            case 4:
                Console.WriteLine("\n--- Update Shipment Status ---");

                string updateId = InputHelper.GetString("Enter Shipment ID: ");
                string status = InputHelper.GetString("Enter New Status: ");

                shipmentService.UpdateShipmentStatus(updateId, status);

                break;

            // 5. Delete Shipment
            case 5:
                Console.WriteLine("\n--- Delete Shipment ---");

                string deleteId = InputHelper.GetString("Enter Shipment ID: ");

                shipmentService.DeleteShipment(deleteId);

                break;

            // 6. Calculate Shipment Bill
            case 6:
                Console.WriteLine("\n--- Calculate Shipment Bill ---");

                string billId = InputHelper.GetString("Enter Shipment ID: ");

                Shipment billShipment =
                    shipmentService.GetShipmentById(billId);

                decimal deliveryCharge =
                    billShipment.CalculateDeliveryCharge();

                decimal insuranceCharge =
                    InputHelper.GetDecimal("Enter Insurance Charge: ");

                decimal customsCharge =
                    InputHelper.GetDecimal("Enter Customs Charge: ");

                var bill = deliveryService.CalculateShipmentBill(
                    deliveryCharge,
                    insuranceCharge,
                    customsCharge);

                Console.WriteLine("\n===== SHIPMENT BILL =====");
                Console.WriteLine($"Shipment ID: {billShipment.ShipmentId}");
                Console.WriteLine($"Delivery Charge: {deliveryCharge}");
                Console.WriteLine($"Insurance Charge: {insuranceCharge}");
                Console.WriteLine($"Customs Charge: {customsCharge}");
                Console.WriteLine($"Subtotal: {bill.Subtotal}");
                Console.WriteLine($"GST (18%): {bill.GSTAmount}");
                Console.WriteLine($"Final Amount: {bill.FinalAmount}");

                break;

            // 7. Shipment Statistics
            case 7:
                Console.WriteLine("\n--- Shipment Statistics ---");

                var statistics =
                    deliveryService.GetShipmentStatistics();

                Console.WriteLine($"Total Shipments: {statistics.TotalShipments}");
                Console.WriteLine($"Delivered: {statistics.DeliveredShipments}");
                Console.WriteLine($"Pending: {statistics.PendingShipments}");
                Console.WriteLine($"Cancelled: {statistics.CancelledShipments}");

                break;

            // 8. Exit
            case 8:
                running = false;

                Console.WriteLine("Thank you for using Courier Management System!");

                break;

            default:
                Console.WriteLine("Invalid choice. Please try again.");

                break;
        }
    }
    catch (ShipmentNotFoundException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (InvalidShipmentException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Something went wrong: {ex.Message}");
    }
}
