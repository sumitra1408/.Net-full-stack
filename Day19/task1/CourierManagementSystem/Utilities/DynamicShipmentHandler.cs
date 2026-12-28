
namespace CourierManagementSystem.Utilities
{
    public class DynamicShipmentHandler
    {
        public void DisplayDetails(dynamic shipment)
        {
            try
            {
                Console.WriteLine("\nDynamic Shipment Details");
                Console.WriteLine("------------------------");

                Console.WriteLine($"Tracking ID: {shipment.TrackingId}");
                Console.WriteLine($"Destination: {shipment.Destination}");
                Console.WriteLine($"Status: {shipment.Status}");
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
            {
                Console.WriteLine("Error displaying shipment: " + ex.Message);
            }
        }
    }
}
