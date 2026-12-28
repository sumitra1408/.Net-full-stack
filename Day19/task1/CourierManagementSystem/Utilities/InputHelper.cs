
using System;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        public static string GetString(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? "";
        }

        public static int GetInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        public static decimal GetDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid amount.");
            }
        }
    }
}