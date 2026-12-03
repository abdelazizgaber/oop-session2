using SmartDeliveryManagementSystem.Models;

namespace SmartDeliveryManagementSystem.Services;

public class DeliveryCenter
{
    private const int MaximumShipments = 20;
    private readonly Shipment?[] _shipments = new Shipment?[MaximumShipments];

    public string CenterName { get; }

    public int ShipmentCount => _shipments.Count(shipment => shipment is not null);

    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= MaximumShipments)
            {
                return default;
            }

            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < MaximumShipments)
            {
                _shipments[index] = value;
            }
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return default;
            }

            for (int i = 0; i < MaximumShipments; i++)
            {
                Shipment? shipment = this[i];

                if (shipment is not null && string.Equals(
                    shipment.TrackingCode,
                    trackingCode.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            return default;
        }
    }

    public DeliveryCenter(string centerName)
    {
        if (string.IsNullOrWhiteSpace(centerName))
        {
            throw new ArgumentException("Center name cannot be empty.", nameof(centerName));
        }

        CenterName = centerName.Trim();
    }

    public bool AddShipment(Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);

        for (int i = 0; i < MaximumShipments; i++)
        {
            if (this[i] is null)
            {
                this[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            return false;
        }

        for (int i = 0; i < MaximumShipments; i++)
        {
            Shipment? shipment = this[i];

            if (shipment is not null && string.Equals(
                shipment.TrackingCode,
                trackingCode.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                for (int j = i; j < MaximumShipments - 1; j++)
                {
                    this[j] = this[j + 1];
                }

                this[MaximumShipments - 1] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 48));
        Console.WriteLine($"Delivery Center: {CenterName}");
        Console.WriteLine(new string('=', 48));

        if (ShipmentCount == 0)
        {
            Console.WriteLine("No shipments are currently stored.");
            return;
        }

        for (int i = 0; i < MaximumShipments; i++)
        {
            Shipment? shipment = this[i];

            if (shipment is not null)
            {
                shipment.PrintShipment();
                Console.WriteLine(new string('-', 48));
            }
        }
    }
}
