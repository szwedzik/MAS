namespace MP04.Unique;

public class Car
{
    private string _vin;
    private string _brand;
    private string _model;
    private int _year;
    
    public static HashSet<Car> Cars = new HashSet<Car>();

    public string VIN
    {
        get { return _vin; }
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length != 17)
                throw new ArgumentException("VIN must be exactly 17 characters long.");
            
            if (Cars.Any(c => c.VIN == value))
                throw new ArgumentException("VIN must be unique.");
            
            _vin = value;
            
            Cars.Add(this);
        }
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
        Console.WriteLine($"Car {this} created.");
    }
    
    public override string ToString()
    {
        return $"{Brand} {Model} ({Year}) with VIN: {VIN}";
    }
}