using SmartDeliveryManagementSystem.Models;
using SmartDeliveryManagementSystem.Services;

namespace SmartDeliveryManagementSystem;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string centerName = ConsoleInput.ReadRequiredString("Enter Delivery Center Name: ");
        DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);

        Console.WriteLine();
        Console.WriteLine("Enter Standard Shipment Data");
        StandardShipment standardShipment = CreateStandardShipment();
        PrintAddResult(deliveryCenter.AddShipment(standardShipment));

        Console.WriteLine();
        Console.WriteLine("Enter Express Shipment Data");
        ExpressShipment expressShipment = CreateExpressShipment();
        PrintAddResult(deliveryCenter.AddShipment(expressShipment));

        Console.WriteLine();
        Console.WriteLine("Enter International Shipment Data");
        InternationalShipment internationalShipment = CreateInternationalShipment();
        PrintAddResult(deliveryCenter.AddShipment(internationalShipment));

        deliveryCenter.PrintAllShipments();

        Console.WriteLine();
        string searchCode = ConsoleInput.ReadRequiredString("Enter Tracking Code to Search: ");
        Shipment? foundShipment = deliveryCenter[searchCode];

        if (foundShipment is null)
        {
            Console.WriteLine("Shipment Not Found.");
        }
        else
        {
            Console.WriteLine("Shipment Found.");
            foundShipment.PrintShipment();
        }

        Console.WriteLine();
        string removeCode = ConsoleInput.ReadRequiredString("Enter Tracking Code to Remove: ");
        bool removed = deliveryCenter.RemoveShipment(removeCode);
        Console.WriteLine(removed ? "Shipment Removed Successfully." : "Shipment Not Found.");

        Console.WriteLine();
        Console.WriteLine("Remaining Shipments");
        deliveryCenter.PrintAllShipments();

        DemonstrateAddressCopy();
    }

    private static StandardShipment CreateStandardShipment()
    {
        ShipmentInput data = ReadShipmentInput();

        return new StandardShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination);
    }

    private static ExpressShipment CreateExpressShipment()
    {
        ShipmentInput data = ReadShipmentInput();
        decimal extraFee = ConsoleInput.ReadNonNegativeDecimal("Enter Extra Fee (EGP): ");

        return new ExpressShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination,
            extraFee);
    }

    private static InternationalShipment CreateInternationalShipment()
    {
        ShipmentInput data = ReadShipmentInput();
        string destinationCountry = ConsoleInput.ReadRequiredString("Enter Destination Country: ");
        decimal customsFee = ConsoleInput.ReadNonNegativeDecimal("Enter Customs Fee (EGP): ");

        return new InternationalShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination,
            destinationCountry,
            customsFee);
    }

    private static ShipmentInput ReadShipmentInput()
    {
        string trackingCode = ConsoleInput.ReadRequiredString("Enter Tracking Code: ");
        string description = ConsoleInput.ReadRequiredString("Enter Description: ");
        decimal weight = ConsoleInput.ReadPositiveDecimal("Enter Weight (KG): ");
        decimal deliveryFee = ConsoleInput.ReadPositiveDecimal("Enter Delivery Fee (EGP): ");
        DeliveryAddress destination = ConsoleInput.ReadDeliveryAddress();

        return new ShipmentInput(trackingCode, description, weight, deliveryFee, destination);
    }

    private static void DemonstrateAddressCopy()
    {
        DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copiedAddress = originalAddress;
        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine();
        Console.WriteLine("Struct Copy Test");
        Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
        Console.WriteLine($"Copied Address  : {copiedAddress.GetFullAddress()}");
    }

    private static void PrintAddResult(bool added)
    {
        Console.WriteLine(added ? "Shipment Added Successfully." : "Delivery Center Is Full.");
    }

    private sealed record ShipmentInput(
        string TrackingCode,
        string Description,
        decimal Weight,
        decimal DeliveryFee,
        DeliveryAddress Destination);
}
