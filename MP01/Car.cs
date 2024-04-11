namespace MP01;


/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 * 
 */
public class Car
{
    // Atrybuty klasowe
    public int CarId { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string? Color { get; set; } // Atr. opcjonalny 

    public List<string> Options { get; set; } // Atr. powtarzalny
    public Engine Engine { get; set; } // Atr. Złożony

    public Car(List<string> options)
    {
        Options = options;
    }
     
    public override string ToString() // Przesunięcie
    {
        string options = string.Join(", ", Options);
        string color = string.IsNullOrEmpty(Color) ? "N/A" : Color;
        return $"[=-=-=-=-=-=-=-=-= CAR INFO ({CarId}) =-=-=-=-=-=-=-=-= ]\n" +
               $"Marka: {Brand}\nModel: {Model}\nRok produkcji: {Year}\nKolor: {color}\nDodatki: {options}\nSilnik: {Engine.Type}\nMoc: {Engine.HorsePower}KM\nPojemność: {Engine.Capacity}L\n" +
               $"[=-=-=-=-=-=-=-=-= CAR INFO ({CarId}) =-=-=-=-=-=-=-=-= ]";
    }
    
    // Przeciążenie operatora ==
    public static bool operator ==(Car car1, Car car2)
    {
        if (ReferenceEquals(car1, car2))
            return true;

        if (ReferenceEquals(car1, null) || ReferenceEquals(car2, null))
            return false;

        return car1.CarId == car2.CarId;
    }

    // Przeciążenie operatora !=
    public static bool operator !=(Car car1, Car car2)
    {
        return !(car1 == car2);
    }
}