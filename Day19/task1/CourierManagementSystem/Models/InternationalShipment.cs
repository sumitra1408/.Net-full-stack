
namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight)
            : base(
                shipmentId,
                senderName,
                receiverName,
                source,
                destination,
                weight)
        {
        }

        public override decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 150;
        }

        public override void DisplayShipmentDetails()
        {
            Console.WriteLine("\nInternational Shipment");
            base.DisplayShipmentDetails();
        }
    }
}
