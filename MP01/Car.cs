namespace MP01;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

public class Car
{
  public static int Count = 0; //Atr. klasowy
  public int CarId { get; set; }
  public string Brand { get; set; }
  public string Model { get; set; }
  public int Year { get; set; }
  public string? Color { get; set; } //Atr. opcjonalny
  
  public List<String> Options { get; set; }//Atr. złożony
  public Engine Engine { get; set; } //Atr. złożony
  
  public Car()
  {
    Count++;
    CarId = Count;
    Options = new List<String>();
  }
  
  
  /**
   * Przesunięcie
   */
  public override string ToString() 
  {
      string options = string.Join(", ", Options);
      string color = string.IsNullOrEmpty(Color) ? "N/A" : Color;
      return $"[=-=-=-=-=-=-=-=-= CAR INFO ({CarId}) =-=-=-=-=-=-=-=-= ]\n" +
             $"Marka: {Brand}\nModel: {Model}\nRok produkcji: {Year}\nKolor: {color}\nDodatki: {options}\nSilnik: {Engine.Type}\nMoc: {Engine.HorsePower}KM\nPojemność: {Engine.Capacity}L\n" +
             $"[=-=-=-=-=-=-=-=-= CAR INFO ({CarId}) =-=-=-=-=-=-=-=-= ]";
  }
  
}