namespace SmartDeliveryManagementSystem.Models;

public class InternationalShipment : Shipment
{
    private string _destinationCountry;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _destinationCountry = value.Trim();
            }
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value >= 0)
            {
                _customsFee = value;
            }
        }
    }

    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            throw new ArgumentException("Destination country cannot be empty.", nameof(destinationCountry));
        }

        if (customsFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(customsFee), "Customs fee cannot be negative.");
        }

        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code      : {TrackingCode}");
        Console.WriteLine($"Description        : {Description}");
        Console.WriteLine($"Weight             : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee       : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee        : {CustomsFee:0.##} EGP");
        Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
    }
}
