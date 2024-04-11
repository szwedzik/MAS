namespace MP01;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 *
 */

public static class Program
{
    private static void Main()
    {
        var car1 = new Car(new List<string>{"Air conditioning", "Electric windows"})
        {
            CarId = 1,
            Brand = "Toyota",
            Model = "Corolla",
            Year = 2010,
            Color = "Black",
            Engine = new Engine
            {
                Type = "Diesel",
                HorsePower = 120,
                Capacity = 1.8,
                Turbo = false,
                IsElectric = false
            }
        };

        var car2 = new Car(new List<string>{"Air conditioning", "Electric windows"})
        {
            CarId = 2,
            Brand = "Ford",
            Model = "Focus",
            Year = 2015,
            Color = "Red",
            Engine = new Engine
            {
                Type = "Gasoline",
                HorsePower = 150,
                Capacity = 1.6,
                Turbo = false,
                IsElectric = false
            }
        };

        var car3 = new Car(new List<string>{"Air conditioning", "Electric windows"})
        {
            CarId = 3,
            Brand = "BMW",
            Model = "M3 Competition",
            Year = 2024,
            Color = "Boston Green",
            Engine = new Engine
            {
                Type = "Gasoline",
                HorsePower = 510,
                Capacity = 3.0,
                Turbo = true,
                IsElectric = false
            }
        };

        var car4 = new Car(new List<string>{"Air conditioning", "Electric windows"})
        {
            CarId = 4,
            Brand = "Tesla",
            Model = "S",
            Year = 2024,
            Engine = new Engine
            {
                Type = "Electric",
                HorsePower = 670,
                Capacity = 0.0,
                Turbo = true,
                IsElectric = true
            }
        };

        // Tworzenie obiektów, dodanie ich do listy i zapisanie do pliku
        var database = new CarDb();
        database.AddCar(car1);
        database.AddCar(car2);
        database.AddCar(car3);
        database.AddCar(car4);
        database.Save("cars.json");
        
        
        // Ładowanie danych z pliku
        var loadedDatabase = new CarDb();
        loadedDatabase.Load("cars.json");
        Console.WriteLine(loadedDatabase);

        // Wyświetlanie wczytanych danych
        foreach (var car in loadedDatabase.Cars)
        {
            Console.WriteLine(car);
        }
        
        // Testowanie przeciążonych operatorów
        Console.WriteLine(car1 == car2);
        Console.WriteLine(car1 != car2);
        Console.WriteLine(car1 == car3);
        Console.WriteLine(car1 != car3);
    }
}