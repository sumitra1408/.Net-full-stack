
namespace CourierManagement.Services
{
    public class DeliveryService
    {
        // Calculate shipment bill using Tuple
        public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
            CalculateShipmentBill(
                decimal deliveryCharge,
                decimal insuranceCharge,
                decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge + insuranceCharge + customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // Get shipment statistics using Tuple
        public (int TotalShipments, int DeliveredShipments,
            int PendingShipments, int CancelledShipments)
            GetShipmentStatistics()
        {
            int total = 10;
            int delivered = 5;
            int pending = 3;
            int cancelled = 2;

            return (total, delivered, pending, cancelled);
        }
    }
}
