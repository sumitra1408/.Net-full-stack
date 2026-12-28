
using System;

namespace CourierManagement.Exceptions
{
    public class InvalidShipmentException : Exception
    {
        public InvalidShipmentException(string message)
            : base(message)
        {
        }
    }
}