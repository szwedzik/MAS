namespace MP3.Dynamic;

public class Truck : Vehicle
{
    private float _loadCapacity;
    
    public Truck(string brand, string model, int year, double price, float loadCapacity)
        : base(brand, model, year, price)
    {
        _loadCapacity = loadCapacity;
    }
    
    public Truck(Vehicle prevVehicle, float loadCapacity)
        : base(prevVehicle.Brand, prevVehicle.Model, prevVehicle.Year, prevVehicle.Price)
    {
        _loadCapacity = loadCapacity;
    }
    
    public float LoadCapacity
    {
        get { return _loadCapacity; }
        set { _loadCapacity = value; }
    }
    
    public override double CalculateRentalCost()
    {
        return Price;
    }
}