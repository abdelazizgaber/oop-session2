namespace SmartDeliveryManagementSystem.Models;

public class Shipment
{
    private string _description;
    private decimal _weight;

    public string TrackingCode { get; }

    public string Description
    {
        get => _description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _description = value.Trim();
            }
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value > 0)
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee { get; private set; }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1m, 50m, default)
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.", nameof(description));
        }

        if (weight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than 0.");
        }

        if (deliveryFee <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee must be greater than 0.");
        }

        TrackingCode = trackingCode.Trim();
        _description = description.Trim();
        _weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code      : {TrackingCode}");
        Console.WriteLine($"Description        : {Description}");
        Console.WriteLine($"Weight             : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee       : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
    }
}
