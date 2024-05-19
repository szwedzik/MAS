namespace MP3.Dynamic;

public abstract class Vehicle
{
    protected string _brand;
    protected string _model;
    protected int _year;
    protected double _price;

    public Vehicle(string brand, string model, int year, double price)
    {
        _brand = brand;
        _model = model;
        _year = year;
        _price = price;
    }
    
    public string Brand
    {
        get { return _brand; }
        set { _brand = value; }
    }
    
    public string Model
    {
        get { return _model; }
        set { _model = value; }
    }
    
    public int Year
    {
        get { return _year; }
        set { _year = value; }
    }
    
    public double Price
    {
        get { return _price; }
        set { _price = value; }
    }
    
    public abstract double CalculateRentalCost();
    
    public override string ToString()
    {
        return GetType().Name + ": " + _brand + " " + _model;
    }
}