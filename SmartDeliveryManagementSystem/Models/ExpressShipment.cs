namespace SmartDeliveryManagementSystem.Models;

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value >= 0)
            {
                _extraFee = value;
            }
        }
    }

    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(extraFee), "Extra fee cannot be negative.");
        }

        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code      : {TrackingCode}");
        Console.WriteLine($"Description        : {Description}");
        Console.WriteLine($"Weight             : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee       : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Extra Fee          : {ExtraFee:0.##} EGP");
        Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
    }
}
