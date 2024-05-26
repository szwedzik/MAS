using System.ComponentModel.DataAnnotations;

namespace MP05;

public abstract class Vehicle
{
    [Key]
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string PlateNumber { get; set; }
    public decimal PricePerDay { get; set; }
    public ICollection<Rental> Rentals { get; set; }
    
}