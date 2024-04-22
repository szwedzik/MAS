namespace MP02;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

public class Customer
{
  public int CustomerId { get; set; }
  public string Name { get; set; }
  public string Email { get; set; }
  
  public override string ToString()
  {
      return $"{Name} ({Email})";
  }
}