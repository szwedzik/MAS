namespace MP04.Bag;

public class Car
{
    private string _vin;
    private string _brand;
    private string _model;
    private int _year;
    
    public string VIN
    {
        get { return _vin; }
        set { _vin = value; }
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
    
    public Car(string vin, string brand, string model, int year)
    {
        VIN = vin;
        Brand = brand;
        Model = model;
        Year = year;
    }
    
    public override string ToString()
    {
        return $"{Brand} {Model} ({Year}) with VIN: {VIN}";
    }
}