namespace SmartDeliveryManagementSystem.Models;

public struct DeliveryAddress
{
    private string _city = string.Empty;
    private string _street = string.Empty;
    private int _buildingNumber;

    public string City
    {
        readonly get => _city;
        set => _city = value?.Trim() ?? string.Empty;
    }

    public string Street
    {
        readonly get => _street;
        set => _street = value?.Trim() ?? string.Empty;
    }

    public int BuildingNumber
    {
        readonly get => _buildingNumber;
        set => _buildingNumber = value;
    }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        _city = city?.Trim() ?? string.Empty;
        _street = street?.Trim() ?? string.Empty;
        _buildingNumber = buildingNumber;
    }

    public readonly string GetFullAddress()
    {
        string streetPart = Street;

        if (BuildingNumber > 0)
        {
            streetPart = $"{BuildingNumber} {streetPart}".Trim();
        }

        if (string.IsNullOrWhiteSpace(streetPart))
        {
            return City;
        }

        if (string.IsNullOrWhiteSpace(City))
        {
            return streetPart;
        }

        return $"{streetPart}, {City}";
    }

    public override readonly string ToString()
    {
        return GetFullAddress();
    }
}
