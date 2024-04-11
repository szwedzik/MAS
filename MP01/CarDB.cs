using Newtonsoft.Json;

namespace MP01;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 *
 */

public class CarDb
{
    public List<Car> Cars { get; set; } // Ekstensja

    public CarDb()
    {
        Cars = new List<Car>();
    }
    
    public void AddCar(Car car)
    {
        Cars.Add(car);
    }

    public override string ToString()
    {
        return $"Number of cars in db: {Cars.Count}";
    }

    // trwałość ekstensji
    public void Save(string fileName)
    {
        string json = JsonConvert.SerializeObject(Cars);
        try
        {
            File.WriteAllText(fileName, json);
        } catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }

    public void Load(string fileName)
    {
        if (!File.Exists(fileName)) Console.WriteLine("File not found");

        try
        {
            string json = File.ReadAllText(fileName);
            Cars = JsonConvert.DeserializeObject<List<Car>>(json);
        } catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
        
    }
}