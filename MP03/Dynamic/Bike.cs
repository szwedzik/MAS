namespace MP3.Dynamic;

public class Bike : Vehicle
{
    private int _numberOfGears;
    private bool _hasBasket;
    
    public Bike(string brand, string model, int year, double price, int numberOfGears, bool hasBasket)
        : base( brand,  model,  year,  price)
    {
        _numberOfGears = numberOfGears;
        _hasBasket = hasBasket;
    }
    
    public Bike(Vehicle prevVehicle, int numberOfGears, bool hasBasket)
        : base(prevVehicle.Brand, prevVehicle.Model, prevVehicle.Year, prevVehicle.Price)
    {
        _numberOfGears = numberOfGears;
        _hasBasket = hasBasket;
    }
    
    public int NumberOfGears
    {
        get { return _numberOfGears; }
        set { _numberOfGears = value; }
    }

    public bool HasBasket
    {
        get { return _hasBasket; }
        set { _hasBasket = value; }
    }
    
    public override double CalculateRentalCost()
    {
        return Price;
    }
}