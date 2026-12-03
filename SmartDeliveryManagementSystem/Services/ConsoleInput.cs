using System.Globalization;
using SmartDeliveryManagementSystem.Models;

namespace SmartDeliveryManagementSystem.Services;

public static class ConsoleInput
{
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("This field is required. Try again.");
        }
    }

    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            decimal value = ReadDecimal(prompt);

            if (value > 0)
            {
                return value;
            }

            Console.WriteLine("Value must be greater than 0.");
        }
    }

    public static decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            decimal value = ReadDecimal(prompt);

            if (value >= 0)
            {
                return value;
            }

            Console.WriteLine("Value cannot be negative.");
        }
    }

    public static int ReadInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    public static DeliveryAddress ReadDeliveryAddress()
    {
        string city = ReadRequiredString("Enter City: ");
        string street = ReadRequiredString("Enter Street: ");
        int buildingNumber = ReadInteger("Enter Building Number: ");

        return new DeliveryAddress(city, street, buildingNumber);
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value) ||
                decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
