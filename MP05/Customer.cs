using System.ComponentModel.DataAnnotations;

namespace MP05;

public class Customer
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public ICollection<Rental> Rentals { get; set; }
}