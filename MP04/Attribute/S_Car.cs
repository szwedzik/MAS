namespace MP04.Attribute;

public class SCar
{
    private string _vin;
    private string _brand;
    private string _model;
    private int _year;

    public string VIN
    {
        get { return _vin; }
        set
        {
            if (string.IsNullOrEmpty(value) || value.Length != 17)
                throw new ArgumentException("VIN must be exactly 17 characters long.");
            _vin = value;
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

    public int Year // Ograniczenie własne
    {
        get { return _year; }
        set
        {
            if(value < 1900 || value > DateTime.Now.Year)
                throw new ArgumentException("Year must be between 1900 and current year.");
            _year = value;
        }
    }

    public SCar(string vin, string brand, string model, int year)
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