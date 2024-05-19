namespace MP04.Xor;

public class Car
{
    public string VIN { get; set; }

    public string Brand { get; set; }

    public string Model { get; set; }

    public int Year { get; set; }

    public Car(string vin, string brand, string model, int year)
    {
        VIN = vin;
        Brand = brand;
        Model = model;
        Year = year;
    }

    public void AssignClass(Retro retro, Modern modern)
    {
        if (this.Year > 2000)
        {
            modern.addCar(this);
        }
        else
        {
            retro.addCar(this);
        }
    }
    
    public override string ToString()
    {
        return $"VIN: {VIN}, Brand: {Brand}, Model: {Model}, Year: {Year}";
    }
    
}