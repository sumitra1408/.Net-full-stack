
using System;
using System.Collections.Generic;
using System.Linq;
using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        private readonly List<Shipment> shipments = new List<Shipment>();

        // Add Shipment
        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                throw new InvalidShipmentException(
                    "Shipment cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(shipment.ShipmentId))
            {
                throw new InvalidShipmentException(
                    "Shipment ID cannot be empty.");
            }

            if (shipment.Weight <= 0)
            {
                throw new InvalidShipmentException(
                    "Shipment weight must be greater than zero.");
            }

            if (shipments.Any(s => s.ShipmentId == shipment.ShipmentId))
            {
                throw new InvalidShipmentException(
                    "Shipment ID already exists.");
            }

            shipments.Add(shipment);

            Console.WriteLine("Shipment added successfully!");
        }

        // View All Shipments
        public void ViewAllShipments()
        {
            if (shipments.Count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            foreach (Shipment shipment in shipments)
            {
                shipment.DisplayShipmentDetails();
                Console.WriteLine("-------------------------");
            }
        }

        // Search Shipment
        public Shipment GetShipmentById(string shipmentId)
        {
            Shipment? shipment = shipments.FirstOrDefault(
                s => s.ShipmentId == shipmentId);

            if (shipment == null)
            {
                throw new ShipmentNotFoundException(
                    $"Shipment with ID {shipmentId} was not found.");
            }

            return shipment;
        }

        // Update Shipment Status
        public void UpdateShipmentStatus(
            string shipmentId, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new InvalidShipmentException(
                    "Status cannot be empty.");
            }

            Shipment shipment = GetShipmentById(shipmentId);

            shipment.UpdateDeliveryStatus(status);

            Console.WriteLine("Shipment status updated successfully!");
        }

        // Delete Shipment
        public void DeleteShipment(string shipmentId)
        {
            Shipment shipment = GetShipmentById(shipmentId);

            shipments.Remove(shipment);

            Console.WriteLine("Shipment deleted successfully!");
        }
    }
}
