namespace MP3.MultipleInheritance;

public class Vehicle
{
    public string Brand { get; }
    public string Model { get; }
    public float RentalPrice { get; }

    public Vehicle(string brand, string model, float rentalPrice)
    {
        Brand = brand;
        Model = model;
        RentalPrice = rentalPrice;
    }
}