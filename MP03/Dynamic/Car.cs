namespace MP3.Dynamic;

public class Car : Vehicle
{
    private int _numberOfSeats;
    private bool _isAutomatic;
    
    public Car(string brand, string model, int year, double price, int numberOfSeats, bool isAutomatic)
        : base( brand,  model,  year,  price)
    {
        _numberOfSeats = numberOfSeats;
        _isAutomatic = isAutomatic;
    }
    
    public Car(Vehicle prevVehicle, int numberOfSeats, bool isAutomatic)
        : base(prevVehicle.Brand, prevVehicle.Model, prevVehicle.Year, prevVehicle.Price)
    {
        _numberOfSeats = numberOfSeats;
        _isAutomatic = isAutomatic;
    }
    
    public int NumberOfSeats
    {
        get { return _numberOfSeats; }
        set { _numberOfSeats = value; }
    }

    public bool IsAutomatic
    {
        get { return _isAutomatic; }
        set { _isAutomatic = value; }
    }
    
    public override double CalculateRentalCost()
    {
        return Price;
    }
}