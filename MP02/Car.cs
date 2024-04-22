namespace MP02;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

public class Car
{
   public int CarId { get; set; }
   public string Model { get; set; }
   public string Brand { get; set; }
   public string PlateNumber { get; set; }
   public int Year { get; set; }
   
   public override string ToString()
   {
       return $"{Brand} {Model} {PlateNumber} ({Year})";
   }
}